"""`qarapp` signatures: ES384 (ECDSA P-384 over SHA-384) is what a release produces, ML-DSA-87 is
verified and made by local keys, ECDSA P-256 is refused. The key vault path signs the SHA-384 digest
and answers raw r||s."""

from __future__ import annotations

import base64
import hashlib
import json
import unittest

from .helpers import NEEDS_SIGNING, SIGNING_AVAILABLE, Scratch, make_adaptation

from qaros_adaptation import qarapp  # noqa: E402


def _profile(folder) -> dict:
    return json.loads((folder / "profile.json").read_text(encoding="utf-8"))


def _write_profile(folder, profile: dict) -> None:
    (folder / "profile.json").write_bytes(qarapp.pretty_json(profile))


@NEEDS_SIGNING
class SigningTests(Scratch):
    def test_a_p384_key_signs_es384_and_verifies(self) -> None:
        folder = make_adaptation(self.dir)
        key = qarapp.keygen()
        self.assertEqual(key.algorithm, "ES384")
        qarapp.sign_folder(folder, "Quaternar", key.sign, key.public_der)
        self.assertEqual(_profile(folder)["Signature"]["Algorithm"], "ES384")
        result = qarapp.verify_folder(folder, [("Quaternar", key.public_der)])
        self.assertTrue(result.signed)

    def test_an_es384_signature_is_deterministic(self) -> None:
        key = qarapp.keygen()
        self.assertEqual(key.sign(b"message"), key.sign(b"message"))

    def test_an_ml_dsa_87_key_signs_and_verifies(self) -> None:
        folder = make_adaptation(self.dir)
        key = qarapp.keygen(qarapp.ALGORITHM_ML_DSA_87)
        qarapp.sign_folder(folder, "Acme", key.sign, key.public_der)
        block = _profile(folder)["Signature"]
        self.assertEqual(block["Algorithm"], "ML-DSA-87")
        self.assertEqual(len(base64.b64decode(block["Value"])), 4627)
        self.assertTrue(qarapp.verify_folder(folder, [("Acme", key.public_der)]).signed)
        # The same signature renamed to ES384 does not verify with an ML-DSA-87 key.
        profile = _profile(folder)
        profile["Signature"]["Algorithm"] = "ES384"
        _write_profile(folder, profile)
        with self.assertRaisesRegex(qarapp.PackageError, "does not verify"):
            qarapp.verify_folder(folder, None)

    def test_a_pkcs8_key_round_trips_through_its_pem(self) -> None:
        for algorithm in qarapp.ACCEPTED_ALGORITHMS:
            with self.subTest(algorithm):
                key = qarapp.keygen(algorithm)
                path = self.dir / f"{algorithm}.pem"
                path.write_text(qarapp.private_key_pem(key), encoding="ascii")
                loaded = qarapp.SigningKey.load(path)
                self.assertEqual(loaded.public_der, key.public_der)
                self.assertEqual(qarapp.public_key_der_from_pem(qarapp.public_key_pem(key.public_der)), key.public_der)

    def test_a_p256_key_is_refused(self) -> None:
        _, hashes, serialization, ec, _ = qarapp._crypto()
        p256 = ec.generate_private_key(ec.SECP256R1())
        pem = p256.private_bytes(
            serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption()
        ).decode("ascii")
        with self.assertRaisesRegex(qarapp.PackageError, "P-256 is refused"):
            qarapp.SigningKey.from_pem(pem)
        public_der = p256.public_key().public_bytes(serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo)
        with self.assertRaisesRegex(qarapp.PackageError, "P-256 is refused"):
            qarapp.public_key_der_from_pem(qarapp.public_key_pem(public_der))

        # A P-256 signature a build before the move to P-384 made is refused under any name.
        folder = make_adaptation(self.dir)
        profile, message = qarapp.prepare_signing(folder)
        value = p256.sign(message, ec.ECDSA(hashes.SHA256()))
        for algorithm in ("ECDSA-P256-SHA256", "ES256", "ES384"):
            with self.subTest(algorithm):
                profile["Signature"] = qarapp.signature_block("Quaternar", public_der, value, algorithm)
                _write_profile(folder, profile)
                with self.assertRaises(qarapp.PackageError):
                    qarapp.verify_folder(folder, None)

    def test_a_key_vault_raw_r_and_s_answer_is_stored_as_der(self) -> None:
        folder = make_adaptation(self.dir)
        key = qarapp.keygen()
        _, message = qarapp.prepare_signing(folder)
        digest = hashlib.sha384(message).digest()
        self.assertEqual(len(digest), 48)
        # What `az keyvault key sign --algorithm ES384 --digest` answers: raw r||s, base64url.
        _, hashes, _, ec, _ = qarapp._crypto()
        from cryptography.hazmat.primitives.asymmetric import utils

        der = key.key.sign(digest, ec.ECDSA(utils.Prehashed(hashes.SHA384())))
        r, s = utils.decode_dss_signature(der)
        raw = r.to_bytes(48, "big") + s.to_bytes(48, "big")
        answered = base64.urlsafe_b64encode(raw).decode("ascii").rstrip("=")
        value = qarapp.raw_signature_to_der(qarapp.decode_base64(answered))
        qarapp.attach_signature(folder, "Quaternar", key.public_der, value)
        stored = base64.b64decode(_profile(folder)["Signature"]["Value"])
        self.assertEqual(stored[0], 0x30)
        self.assertTrue(qarapp.verify_folder(folder, [("Quaternar", key.public_der)]).signed)

    def test_a_signature_over_a_stale_digest_is_refused_before_writing(self) -> None:
        folder = make_adaptation(self.dir)
        key = qarapp.keygen()
        _, message = qarapp.prepare_signing(folder)
        value = key.sign(message)
        (folder / "scripts" / "site.js").write_text("window.changed = 1;\n", encoding="utf-8")
        with self.assertRaisesRegex(qarapp.PackageError, "did a file change"):
            qarapp.attach_signature(folder, "Quaternar", key.public_der, value)
        self.assertNotIn("Signature", _profile(folder))


@unittest.skipIf(SIGNING_AVAILABLE, "the 'cryptography' package is installed")
class WithoutCryptographyTests(Scratch):
    """Without `cryptography`, unsigned work goes on and signing says what to install."""

    def test_signing_names_the_missing_package(self) -> None:
        with self.assertRaisesRegex(qarapp.PackageError, "need the 'cryptography' package"):
            qarapp.keygen()

    def test_a_signed_folder_is_not_accepted_unverified(self) -> None:
        # A well-formed signature block reaches the signature check, which needs the package.
        folder = make_adaptation(self.dir)
        profile, _ = qarapp.prepare_signing(folder)
        public_der = b"\x00"
        profile["Signature"] = {
            "Signer": "Quaternar",
            "Algorithm": "ES384",
            "KeyId": qarapp.key_id(public_der),
            "PublicKey": base64.b64encode(public_der).decode("ascii"),
            "Value": "AA==",
        }
        _write_profile(folder, profile)
        with self.assertRaisesRegex(qarapp.PackageError, "need the 'cryptography' package"):
            qarapp.verify_folder(folder, None)
