"""QAROS web app adaptation packages (`.qarapp`): build, sign and verify.

Part of the QAROS adaptation kit (`qaros-adaptation package` uses it). Other tools import it as
`qaros_adaptation.qarapp`; its names and behaviour are kept stable for them.

A package is a ZIP holding

    package.json             {"content": "adaptation", "formatVersion": 1, "kind": "web-app-adaptation"}
    adaptation/profile.json  the adaptation's profile with `Files` and, when signed, `Signature`
    adaptation/...           exactly the files `Files` lists

`Files` lists every file of the adaptation folder except profile.json, sorted by path, each with its
lower-case hex SHA-256. `Signature` signs the bytes

    "QAROS-ADAPTATION-SIGNATURE-V1" NUL canonical(profile.json without "Signature")

where canonical() is JSON with sorted keys and no whitespace. Its `Algorithm` is

    ES384      ECDSA P-384 over SHA-384 of those bytes, base64 DER signature: the only algorithm a
               release produces (the QAROS release key in Azure Key Vault signs the SHA-384 digest,
               `az keyvault key sign --algorithm ES384`)
    ML-DSA-87  pure ML-DSA-87 (FIPS 204, empty context) over the bytes themselves: verified, and made
               by local keys only until the signing service supports it

ECDSA P-256 (ES256) keys and signatures are refused. The public key is base64 DER
SubjectPublicKeyInfo, and the key id the lower-case hex SHA-256 of that DER.

Signing and verifying need the `cryptography` package (47 or newer, for ML-DSA-87); building and
checking an unsigned package needs only the standard library.

The format follows the QAROS reader (`qar-adaptation-tool`); this module writes the same ZIP layout
(deflated entries in manifest order, fixed 1980-01-01 timestamps, UTF-8 names) and checks a package
the way QAROS does on import.

Command line (mirrors qar-adaptation-tool), `python -I -m qaros_adaptation.qarapp <command>`:

    qarapp.py keygen <private.pem> <public.pem> [--alg es384|ml-dsa-87]
                                                           test key pair, PKCS #8 (never for releases)
    qarapp.py key-id <public.pem>
    qarapp.py digest <folder>                              base64 SHA-384 for `az keyvault key sign --algorithm ES384`
    qarapp.py attach <folder> <public.pem> <signature> [signer]
    qarapp.py sign <folder> <private.pem> [signer]         local PEM key (tests only)
    qarapp.py export <folder> <package.qarapp>
    qarapp.py verify <package-or-folder> [--public-key <pem>] [--signer <name>]
"""

from __future__ import annotations

import argparse
import base64
import hashlib
import json
import re
import struct
import subprocess
import sys
import zlib
from dataclasses import dataclass, field
from pathlib import Path

FORMAT_VERSION = 1
PACKAGE_KIND = "web-app-adaptation"
CONTENT_FOLDER = "adaptation"
MANIFEST_NAME = "package.json"
PROFILE_NAME = "profile.json"
EXTENSION = ".qarapp"
ALGORITHM_ES384 = "ES384"
ALGORITHM_ML_DSA_87 = "ML-DSA-87"
# The algorithm a signature block names by default: the only one produced for releases.
SIGNATURE_ALGORITHM = ALGORITHM_ES384
ACCEPTED_ALGORITHMS = (ALGORITHM_ES384, ALGORITHM_ML_DSA_87)
ES384_RAW_SIGNATURE_SIZE = 96
CRYPTOGRAPHY_HINT = "signing and verifying need the 'cryptography' package (47 or newer): pip install 'cryptography>=47'"
SIGNING_DOMAIN_TAG = b"QAROS-ADAPTATION-SIGNATURE-V1"
DEFAULT_SIGNER = "Quaternar"

MAX_PATH_BYTES = 512
MAX_ID_LENGTH = 128
MAX_ENTRIES = 4096
MAX_ARCHIVE_BYTES = 256 * 1024 * 1024
MAX_TOTAL_UNCOMPRESSED_BYTES = 256 * 1024 * 1024

_PATH_CHARACTERS = re.compile(r"^[A-Za-z0-9._\-~+@()!,]+$")
_ID_CHARACTERS = re.compile(r"^[A-Za-z0-9._\-]+$")
_VERSION = re.compile(r"^([0-9]+)\.([0-9]+)\.([0-9]+)(?:-(.+))?$")


class PackageError(RuntimeError):
    """A package, folder or key that is invalid, refused or does not verify."""


# --------------------------------------------------------------------------------------------------
# Rules shared with the QAROS reader
# --------------------------------------------------------------------------------------------------


def validate_path(path: str) -> None:
    """A relative `/`-separated bundle path: 1-512 bytes, no empty, `.` or `..` segment, only
    A-Z a-z 0-9 . _ - ~ + @ ( ) ! , per segment."""
    if not path or len(path.encode("utf-8")) > MAX_PATH_BYTES:
        raise PackageError(f"path '{path}' must have 1 to {MAX_PATH_BYTES} bytes")
    for segment in path.split("/"):
        if segment in ("", ".", ".."):
            raise PackageError(f"path '{path}' is not relative or holds an empty, '.' or '..' segment")
        if not _PATH_CHARACTERS.match(segment):
            raise PackageError(f"path '{path}' holds a character other than A-Z a-z 0-9 . _ - ~ + @ ( ) ! , and '/'")


def validate_id(adaptation_id: str) -> None:
    """Reverse DNS style id: 1-128 ASCII letters, digits, `.`, `-`, `_`, starting with a letter or
    digit, not ending in `.`, not a Windows device name."""
    ok = (
        0 < len(adaptation_id) <= MAX_ID_LENGTH
        and _ID_CHARACTERS.match(adaptation_id) is not None
        and adaptation_id[0].isalnum()
        and not adaptation_id.endswith(".")
        and adaptation_id.split(".")[0].upper() not in ("CON", "PRN", "AUX", "NUL")
    )
    if not ok:
        raise PackageError(f"'{adaptation_id}' is not a valid adaptation id (e.g. com.example.viewer)")


@dataclass(frozen=True, order=False)
class Version:
    numbers: tuple[int, int, int]
    pre_release: str = ""

    @staticmethod
    def parse(text: str) -> "Version":
        match = _VERSION.match(text) if isinstance(text, str) else None
        if match is None:
            raise PackageError(f"'{text}' is not a version (major.minor.patch, e.g. 1.0.0)")
        return Version((int(match[1]), int(match[2]), int(match[3])), match[4] or "")

    def _key(self) -> tuple:
        if not self.pre_release:
            return (self.numbers, 1, ())
        identifiers = []
        for part in self.pre_release.split("."):
            # Numeric identifiers sort before alphanumeric ones and compare as numbers.
            identifiers.append((0, int(part), "") if part.isdigit() else (1, 0, part))
        return (self.numbers, 0, tuple(identifiers))

    def __lt__(self, other: "Version") -> bool:
        return self._key() < other._key()

    def __le__(self, other: "Version") -> bool:
        return self._key() <= other._key()

    def __gt__(self, other: "Version") -> bool:
        return self._key() > other._key()

    def __ge__(self, other: "Version") -> bool:
        return self._key() >= other._key()

    def __str__(self) -> str:
        core = ".".join(str(number) for number in self.numbers)
        return f"{core}-{self.pre_release}" if self.pre_release else core


# --------------------------------------------------------------------------------------------------
# JSON
# --------------------------------------------------------------------------------------------------


def canonical_json(value: object) -> bytes:
    """Sorted keys, no whitespace, UTF-8: the bytes signer and verifier hash."""
    return json.dumps(value, sort_keys=True, separators=(",", ":"), ensure_ascii=False, allow_nan=False).encode("utf-8")


def pretty_json(value: object) -> bytes:
    """profile.json and package.json as written into a package (two-space indent, sorted keys)."""
    return json.dumps(value, sort_keys=True, indent=2, ensure_ascii=False, allow_nan=False).encode("utf-8")


def parse_json_object(data: bytes, what: str) -> dict:
    try:
        value = json.loads(data.decode("utf-8"))
    except (UnicodeDecodeError, json.JSONDecodeError) as error:
        raise PackageError(f"{what} is not valid JSON: {error}") from error
    if not isinstance(value, dict):
        raise PackageError(f"{what} is not a JSON object")
    return value


def sha256_hex(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def signing_input(profile: dict) -> bytes:
    """The bytes a signature covers: the domain tag, a NUL and the canonical profile without `Signature`."""
    canonical = {key: value for key, value in profile.items() if key != "Signature"}
    return SIGNING_DOMAIN_TAG + b"\0" + canonical_json(canonical)


def signing_digest(profile: dict) -> bytes:
    """SHA-384 of `signing_input`: what an external ES384 signer (Azure Key Vault) signs."""
    return hashlib.sha384(signing_input(profile)).digest()


# --------------------------------------------------------------------------------------------------
# Signature algorithms (the `cryptography` package)
# --------------------------------------------------------------------------------------------------


def _crypto():
    """The `cryptography` modules, imported on first use so unsigned work needs none."""
    try:
        from cryptography.exceptions import InvalidSignature
        from cryptography.hazmat.primitives import hashes, serialization
        from cryptography.hazmat.primitives.asymmetric import ec, mldsa
    except ImportError as error:
        raise PackageError(CRYPTOGRAPHY_HINT) from error
    return InvalidSignature, hashes, serialization, ec, mldsa


def _algorithm_of_key(key) -> str:
    """ES384 for a P-384 key (public or private), ML-DSA-87 for an ML-DSA-87 key; anything else,
    P-256 included, is refused."""
    _, _, _, ec, mldsa = _crypto()
    if isinstance(key, (ec.EllipticCurvePublicKey, ec.EllipticCurvePrivateKey)):
        if isinstance(key.curve, ec.SECP384R1):
            return ALGORITHM_ES384
        raise PackageError(f"the key is ECDSA {key.curve.name}; adaptations are signed with P-384 (ES384) or ML-DSA-87, P-256 is refused")
    if isinstance(key, (mldsa.MLDSA87PublicKey, mldsa.MLDSA87PrivateKey)):
        return ALGORITHM_ML_DSA_87
    raise PackageError("the key is neither ECDSA P-384 nor ML-DSA-87")


def _load_public_der(public_der: bytes):
    _, _, serialization, _, _ = _crypto()
    try:
        return serialization.load_der_public_key(public_der)
    except (ValueError, TypeError) as error:
        raise PackageError(f"not a DER SubjectPublicKeyInfo this tool reads: {error}") from error


def algorithm_of_public_key(public_der: bytes) -> str:
    """The signature algorithm a DER SubjectPublicKeyInfo signs with: ES384 or ML-DSA-87."""
    return _algorithm_of_key(_load_public_der(public_der))


def verify_signature_value(algorithm: str, public_der: bytes, message: bytes, value: bytes) -> bool:
    """Whether `value` is a signature over `message` (the signed bytes, not a digest) by
    `public_der` with `algorithm`. An unknown algorithm or a key of another type does not verify."""
    if algorithm not in ACCEPTED_ALGORITHMS:
        return False
    invalid_signature, hashes, _, ec, _ = _crypto()
    try:
        key = _load_public_der(public_der)
        if _algorithm_of_key(key) != algorithm:
            return False
        if algorithm == ALGORITHM_ES384:
            key.verify(value, message, ec.ECDSA(hashes.SHA384()))
        else:
            key.verify(value, message)
    except (invalid_signature, PackageError, ValueError):
        return False
    return True


# --------------------------------------------------------------------------------------------------
# DER / PEM
# --------------------------------------------------------------------------------------------------


def _der_read(data: bytes, offset: int) -> tuple[int, bytes, int]:
    """(tag, content, next offset) of the DER element at `offset`."""
    if offset + 2 > len(data):
        raise PackageError("truncated DER")
    tag = data[offset]
    length = data[offset + 1]
    offset += 2
    if length & 0x80:
        count = length & 0x7F
        if count == 0 or count > 4 or offset + count > len(data):
            raise PackageError("unsupported DER length")
        length = int.from_bytes(data[offset : offset + count], "big")
        offset += count
    if offset + length > len(data):
        raise PackageError("truncated DER")
    return tag, data[offset : offset + length], offset + length


def _der_children(content: bytes) -> list[tuple[int, bytes]]:
    children = []
    offset = 0
    while offset < len(content):
        tag, value, offset = _der_read(content, offset)
        children.append((tag, value))
    return children


def _der_integer(value: int) -> bytes:
    body = value.to_bytes(max(1, (value.bit_length() + 7) // 8), "big")
    if body[0] & 0x80:
        body = b"\x00" + body
    return b"\x02" + bytes([len(body)]) + body


def signature_to_der(r: int, s: int) -> bytes:
    body = _der_integer(r) + _der_integer(s)
    return b"\x30" + bytes([len(body)]) + body


def signature_from_der(der: bytes) -> tuple[int, int]:
    tag, content, end = _der_read(der, 0)
    children = _der_children(content) if tag == 0x30 else []
    if end != len(der) or len(children) != 2 or any(child[0] != 0x02 for child in children):
        raise PackageError("the signature is not a DER ECDSA signature")
    return int.from_bytes(children[0][1], "big"), int.from_bytes(children[1][1], "big")


def raw_signature_to_der(signature: bytes) -> bytes:
    """A key vault ES384 signature is raw r||s (96 bytes); a package stores DER. DER passes through."""
    try:
        signature_from_der(signature)
        return signature
    except PackageError:
        if len(signature) != ES384_RAW_SIGNATURE_SIZE:
            raise
    half = ES384_RAW_SIGNATURE_SIZE // 2
    return signature_to_der(int.from_bytes(signature[:half], "big"), int.from_bytes(signature[half:], "big"))


def pem_body(text: str, label: str) -> bytes:
    match = re.search(rf"-----BEGIN {label}-----(.*?)-----END {label}-----", text, re.S)
    if match is None:
        raise PackageError(f"no '{label}' PEM block")
    return base64.b64decode("".join(match[1].split()))


def public_key_der_from_pem(text: str) -> bytes:
    """The DER SubjectPublicKeyInfo of a PEM public key: ECDSA P-384 or ML-DSA-87."""
    der = pem_body(text, "PUBLIC KEY")
    algorithm_of_public_key(der)
    return der


def public_key_pem(der: bytes) -> str:
    encoded = base64.b64encode(der).decode("ascii")
    lines = [encoded[index : index + 64] for index in range(0, len(encoded), 64)]
    return "-----BEGIN PUBLIC KEY-----\n" + "\n".join(lines) + "\n-----END PUBLIC KEY-----\n"


def key_id(public_der: bytes) -> str:
    return sha256_hex(public_der)


@dataclass(frozen=True)
class SigningKey:
    """A local private key (ECDSA P-384 or ML-DSA-87), for tests and local runs only: release keys
    stay in the key vault."""

    key: object = field(repr=False)

    @staticmethod
    def from_pem(text: str) -> "SigningKey":
        """PKCS #8 `PRIVATE KEY` (P-384 or ML-DSA-87) or SEC 1 `EC PRIVATE KEY` (P-384)."""
        _, _, serialization, _, _ = _crypto()
        try:
            key = serialization.load_pem_private_key(text.encode("ascii"), password=None)
        except (ValueError, TypeError) as error:
            raise PackageError(f"not an unencrypted PEM private key: {error}") from error
        _algorithm_of_key(key)
        return SigningKey(key)

    @staticmethod
    def load(path: Path) -> "SigningKey":
        return SigningKey.from_pem(path.read_text(encoding="ascii"))

    @property
    def algorithm(self) -> str:
        return _algorithm_of_key(self.key)

    @property
    def public_der(self) -> bytes:
        _, _, serialization, _, _ = _crypto()
        return self.key.public_key().public_bytes(serialization.Encoding.DER, serialization.PublicFormat.SubjectPublicKeyInfo)

    def private_pem(self) -> str:
        """Unencrypted PKCS #8 PEM (an ML-DSA-87 key in its seed form)."""
        _, _, serialization, _, _ = _crypto()
        return self.key.private_bytes(
            serialization.Encoding.PEM, serialization.PrivateFormat.PKCS8, serialization.NoEncryption()
        ).decode("ascii")

    def sign(self, message: bytes) -> bytes:
        """The signature over `message` (the signed bytes): ES384 DER (deterministic, RFC 6979) or
        ML-DSA-87."""
        _, hashes, _, ec, _ = _crypto()
        if self.algorithm == ALGORITHM_ES384:
            return self.key.sign(message, ec.ECDSA(hashes.SHA384(), deterministic_signing=True))
        return self.key.sign(message)


def keygen(algorithm: str = ALGORITHM_ES384) -> SigningKey:
    """A fresh key: ECDSA P-384 (ES384) or ML-DSA-87."""
    _, _, _, ec, mldsa = _crypto()
    if algorithm == ALGORITHM_ES384:
        return SigningKey(ec.generate_private_key(ec.SECP384R1()))
    if algorithm == ALGORITHM_ML_DSA_87:
        return SigningKey(mldsa.MLDSA87PrivateKey.generate())
    raise PackageError(f"'{algorithm}' is not {ALGORITHM_ES384} or {ALGORITHM_ML_DSA_87}")


def private_key_pem(key: SigningKey) -> str:
    """Unencrypted PKCS #8 PEM of a local key."""
    return key.private_pem()


@dataclass(frozen=True)
class KeyVaultKey:
    """An ECDSA P-384 key in Azure Key Vault (`az keyvault key sign --algorithm ES384`)."""

    vault: str
    name: str

    def sign_digest(self, digest: bytes) -> bytes:
        """ES384 signature of a SHA-384 `digest` by the key in Azure Key Vault, as DER."""
        if len(digest) != hashlib.sha384().digest_size:
            raise PackageError(f"an ES384 digest has 48 bytes, not {len(digest)}")
        command = [
            "az", "keyvault", "key", "sign",
            "--vault-name", self.vault, "--name", self.name,
            "--algorithm", "ES384", "--digest", base64.b64encode(digest).decode("ascii"),
            "--output", "json",
        ]
        completed = subprocess.run(command, capture_output=True, text=True, check=False, shell=sys.platform == "win32")
        if completed.returncode != 0:
            raise PackageError(f"az keyvault key sign failed: {completed.stderr.strip()}")
        answer = json.loads(completed.stdout)
        signature = answer.get("signature") or answer.get("result")
        if not signature:
            raise PackageError(f"az keyvault key sign answered no signature: {completed.stdout.strip()}")
        return raw_signature_to_der(decode_base64(signature))

    def sign(self, message: bytes) -> bytes:
        """ES384 signature over `message` (the signed bytes): their SHA-384, signed in the vault."""
        return self.sign_digest(hashlib.sha384(message).digest())


def decode_base64(value: str) -> bytes:
    """Standard or URL-safe base64, padding optional (Key Vault answers base64url without padding)."""
    value = value.strip().replace("-", "+").replace("_", "/")
    return base64.b64decode(value + "=" * (-len(value) % 4), validate=True)


def signature_block(signer: str, public_der: bytes, value_der: bytes, algorithm: str = SIGNATURE_ALGORITHM) -> dict:
    return {
        "Algorithm": algorithm,
        "KeyId": key_id(public_der),
        "PublicKey": base64.b64encode(public_der).decode("ascii"),
        "Signer": signer,
        "Value": base64.b64encode(value_der).decode("ascii"),
    }


# --------------------------------------------------------------------------------------------------
# Adaptation folders
# --------------------------------------------------------------------------------------------------


def file_manifest(folder: Path) -> list[dict]:
    """Every regular file of `folder` except profile.json, sorted by path, with its SHA-256."""
    manifest = []
    for path in folder.rglob("*"):
        relative = path.relative_to(folder).as_posix()
        if path.is_symlink() or (not path.is_file() and not path.is_dir()):
            raise PackageError(f"'{relative}' is a link or special file; an adaptation holds plain files only")
        if path.is_dir() or relative == PROFILE_NAME:
            continue
        validate_path(relative)
        manifest.append({"Path": relative, "Sha256": sha256_hex(path.read_bytes())})
    manifest.sort(key=lambda entry: entry["Path"].encode("utf-8"))
    return manifest


def read_profile(folder: Path) -> dict:
    path = folder / PROFILE_NAME
    if not path.is_file():
        raise PackageError(f"{path} does not exist")
    return parse_json_object(path.read_bytes(), str(path))


def check_profile(profile: dict, files: set[str] | None = None) -> None:
    """Id, version, panels folder and script files: what QAROS refuses on import."""
    validate_id(profile.get("Id", ""))
    Version.parse(profile.get("Version", ""))
    validate_path(profile.get("Panels", "panels"))
    for script in profile.get("Scripts", []):
        script_file = script.get("File")
        if script_file and files is not None and script_file not in files:
            raise PackageError(f"script '{script.get('Name')}' names file '{script_file}', which is not in the adaptation")


def _compare_manifest(listed: list, actual: list[dict], label: str) -> None:
    expected: dict[str, str] = {}
    for entry in listed:
        if not isinstance(entry, dict) or not isinstance(entry.get("Path"), str) or not isinstance(entry.get("Sha256"), str):
            raise PackageError(f"'{label}': the file manifest does not parse")
        if entry["Path"] in expected:
            raise PackageError(f"'{label}': the file manifest lists '{entry['Path']}' twice")
        expected[entry["Path"]] = entry["Sha256"]
    for entry in actual:
        if entry["Path"] not in expected:
            raise PackageError(f"'{label}': file '{entry['Path']}' is not in the file manifest")
        if expected.pop(entry["Path"]) != entry["Sha256"]:
            raise PackageError(f"'{label}': file '{entry['Path']}' was changed (its SHA-256 does not match the manifest)")
    if expected:
        raise PackageError(f"'{label}': file '{min(expected)}' is missing")


@dataclass(frozen=True)
class Verification:
    adaptation_id: str
    version: str
    signer: str = ""
    key_id: str = ""

    @property
    def signed(self) -> bool:
        return bool(self.signer)


def verify_profile_and_files(profile: dict, actual: list[dict], trusted: list[tuple[str, bytes]] | None) -> Verification:
    """Files exactly `Files`; a signature must verify and, when `trusted` is given, be by one of
    those (name, public key DER). With `trusted` None the signature is checked against its own key."""
    label = profile.get("Id") or profile.get("Name") or "adaptation"
    listed = profile.get("Files") or []
    if not isinstance(listed, list):
        raise PackageError(f"'{label}': the file manifest does not parse")
    _compare_manifest(listed, actual, label)
    check_profile(profile, {entry["Path"] for entry in actual})
    block = profile.get("Signature")
    if block is None:
        return Verification(profile["Id"], profile["Version"])
    if not isinstance(block, dict):
        raise PackageError(f"Adaptation '{label}': the signature block is not an object")
    algorithm = block.get("Algorithm")
    if algorithm not in ACCEPTED_ALGORITHMS:
        raise PackageError(
            f"Adaptation '{label}': unsupported signature algorithm '{algorithm}' (QAROS verifies {', '.join(ACCEPTED_ALGORITHMS)})"
        )
    try:
        public_der = base64.b64decode(block.get("PublicKey", ""), validate=True)
        value = base64.b64decode(block.get("Value", ""), validate=True)
    except ValueError as error:
        raise PackageError(f"Adaptation '{label}': the signature block is not valid base64") from error
    if key_id(public_der) != block.get("KeyId"):
        raise PackageError(f"Adaptation '{label}': the signature's key id does not match its public key")
    signer = block.get("Signer", "")
    if trusted is not None:
        names = [name for name, der in trusted if der == public_der]
        if not names:
            raise PackageError(f"Adaptation '{label}': signed by '{signer}' with key {block.get('KeyId')}, which is not trusted")
        if names[0] != signer:
            raise PackageError(f"Adaptation '{label}': the signature names '{signer}' but its key belongs to '{names[0]}'")
    if not verify_signature_value(algorithm, public_der, signing_input(profile), value):
        raise PackageError(
            f"Adaptation '{label}': its signature does not verify: profile.json or its file manifest was changed, "
            f"or the key is not a {algorithm} key"
        )
    return Verification(profile["Id"], profile["Version"], signer, block["KeyId"])


def verify_folder(folder: Path, trusted: list[tuple[str, bytes]] | None) -> Verification:
    return verify_profile_and_files(read_profile(folder), file_manifest(folder), trusted)


def prepare_signing(folder: Path) -> tuple[dict, bytes]:
    """The profile with `Files` recomputed and no `Signature`, and the bytes a signature covers
    (`signing_input`; an external ES384 signer signs their SHA-384, `signing_digest`)."""
    profile = read_profile(folder)
    files = file_manifest(folder)
    check_profile(profile, {entry["Path"] for entry in files})
    profile.pop("Signature", None)
    if files:
        profile["Files"] = files
    else:
        profile.pop("Files", None)
    return profile, signing_input(profile)


def write_manifest(folder: Path) -> dict:
    """Writes `Files` (unsigned) into the folder's profile.json."""
    profile, _ = prepare_signing(folder)
    (folder / PROFILE_NAME).write_bytes(pretty_json(profile))
    return profile


def attach_signature(folder: Path, signer: str, public_der: bytes, value: bytes) -> Verification:
    """Writes `Files` and a `Signature` made elsewhere over the folder as it is now (an ES384
    signature over `digest(folder)` from a key vault, or a signature over the signed bytes), then
    verifies. The algorithm is the key's: ES384 for P-384, ML-DSA-87."""
    profile, message = prepare_signing(folder)
    algorithm = algorithm_of_public_key(public_der)
    if not verify_signature_value(algorithm, public_der, message, value):
        raise PackageError(f"{folder}: the signature does not match the folder's digest (did a file change?)")
    profile["Signature"] = signature_block(signer, public_der, value, algorithm)
    (folder / PROFILE_NAME).write_bytes(pretty_json(profile))
    return verify_folder(folder, [(signer, public_der)])


def sign_folder(folder: Path, signer: str, sign, public_der: bytes) -> Verification:
    """`sign(message) -> signature` over the signed bytes: `SigningKey.sign` (ES384 or ML-DSA-87)
    or `KeyVaultKey.sign` (ES384, the vault signs their SHA-384)."""
    _, message = prepare_signing(folder)
    return attach_signature(folder, signer, public_der, sign(message))


# --------------------------------------------------------------------------------------------------
# ZIP
# --------------------------------------------------------------------------------------------------

_DOS_DATE = (0 << 9) | (1 << 5) | 1  # 1980-01-01
_DOS_TIME = 0
_FLAG_UTF8 = 0x0800
_FLAG_ENCRYPTED = 0x0001
_VERSION_NEEDED = 20


def _deflate(data: bytes) -> bytes:
    compressor = zlib.compressobj(9, zlib.DEFLATED, -zlib.MAX_WBITS, 8, zlib.Z_DEFAULT_STRATEGY)
    return compressor.compress(data) + compressor.flush()


def write_zip(entries: list[tuple[str, bytes]]) -> bytes:
    """Deflated entries in the given order with fixed timestamps: equal entries, equal bytes."""
    archive = bytearray()
    directory = bytearray()
    for name, data in entries:
        encoded = name.encode("utf-8")
        compressed = _deflate(data)
        crc = zlib.crc32(data) & 0xFFFFFFFF
        offset = len(archive)
        if max(len(data), len(compressed), offset) >= 0xFFFFFFFF:
            raise PackageError(f"entry '{name}' is too large for an adaptation package")
        common = struct.pack("<HHHHIII", _FLAG_UTF8, 8, _DOS_TIME, _DOS_DATE, crc, len(compressed), len(data))
        archive += struct.pack("<IH", 0x04034B50, _VERSION_NEEDED) + common + struct.pack("<HH", len(encoded), 0)
        archive += encoded + compressed
        directory += struct.pack("<IHH", 0x02014B50, _VERSION_NEEDED, _VERSION_NEEDED) + common
        directory += struct.pack("<HHHHHII", len(encoded), 0, 0, 0, 0, 0, offset) + encoded
    if len(entries) > 0xFFFF:
        raise PackageError("the adaptation has too many files for an adaptation package")
    directory_offset = len(archive)
    archive += directory
    archive += struct.pack("<IHHHHIIH", 0x06054B50, 0, 0, len(entries), len(entries), len(directory), directory_offset, 0)
    return bytes(archive)


def read_zip(archive: bytes) -> list[tuple[str, bytes]]:
    """Every file entry (directories skipped), CRC checked, under the QAROS reader's caps."""
    if len(archive) > MAX_ARCHIVE_BYTES:
        raise PackageError(f"the package is larger than {MAX_ARCHIVE_BYTES} bytes")
    if len(archive) < 22:
        raise PackageError("not a valid ZIP: the file is too short")
    eocd = archive.rfind(b"PK\x05\x06", max(0, len(archive) - 22 - 0xFFFF))
    if eocd < 0:
        raise PackageError("not a valid ZIP: no end of central directory")
    count, size, offset = struct.unpack_from("<HII", archive, eocd + 10)
    if size == 0xFFFFFFFF or offset == 0xFFFFFFFF:
        raise PackageError("ZIP64 archives are not supported")
    if count > MAX_ENTRIES:
        raise PackageError(f"the package has more than {MAX_ENTRIES} entries")
    if offset + size > eocd:
        raise PackageError("not a valid ZIP: the central directory is out of range")
    entries = []
    total = 0
    position = offset
    for _ in range(count):
        if position + 46 > eocd or archive[position : position + 4] != b"PK\x01\x02":
            raise PackageError("not a valid ZIP: a central directory entry is damaged")
        flags, method = struct.unpack_from("<HH", archive, position + 8)
        crc, compressed_size, size_ = struct.unpack_from("<III", archive, position + 16)
        name_length, extra_length, comment_length = struct.unpack_from("<HHH", archive, position + 28)
        (local,) = struct.unpack_from("<I", archive, position + 42)
        name = archive[position + 46 : position + 46 + name_length].decode("utf-8", errors="strict")
        position += 46 + name_length + extra_length + comment_length
        if position > eocd:
            raise PackageError("not a valid ZIP: a central directory entry is out of range")
        if name.endswith("/"):
            continue
        if flags & _FLAG_ENCRYPTED:
            raise PackageError(f"entry '{name}' is encrypted")
        if method not in (0, 8):
            raise PackageError(f"entry '{name}' uses compression method {method}")
        total += size_
        if total > MAX_TOTAL_UNCOMPRESSED_BYTES:
            raise PackageError(f"the package's files exceed {MAX_TOTAL_UNCOMPRESSED_BYTES} bytes")
        if local + 30 > len(archive) or archive[local : local + 4] != b"PK\x03\x04":
            raise PackageError(f"the local header of '{name}' is damaged")
        local_name, local_extra = struct.unpack_from("<HH", archive, local + 26)
        start = local + 30 + local_name + local_extra
        if start + compressed_size > len(archive):
            raise PackageError(f"the data of '{name}' is out of range")
        raw = archive[start : start + compressed_size]
        if method == 0:
            if compressed_size != size_:
                raise PackageError(f"stored entry '{name}' has two sizes")
            data = raw
        else:
            decompressor = zlib.decompressobj(-zlib.MAX_WBITS)
            data = decompressor.decompress(raw, size_ + 1)
            if not decompressor.eof or len(data) != size_:
                raise PackageError(f"entry '{name}' does not inflate to its declared size")
        if zlib.crc32(data) & 0xFFFFFFFF != crc:
            raise PackageError(f"entry '{name}' fails its CRC check")
        entries.append((name, bytes(data)))
    return entries


# --------------------------------------------------------------------------------------------------
# Packages
# --------------------------------------------------------------------------------------------------


def package_manifest_bytes() -> bytes:
    return pretty_json({"formatVersion": FORMAT_VERSION, "kind": PACKAGE_KIND, "content": CONTENT_FOLDER})


def package_file_name(adaptation_id: str, version: str) -> str:
    return f"{adaptation_id}-{version}{EXTENSION}"


def export_package(folder: Path, package: Path) -> Verification:
    """Writes `folder` (whose profile.json already holds `Files`, see write_manifest or
    sign_folder) as a package. Refuses a folder whose files do not match its manifest."""
    verification = verify_folder(folder, None)
    profile_bytes = (folder / PROFILE_NAME).read_bytes()
    profile = parse_json_object(profile_bytes, PROFILE_NAME)
    entries = [(MANIFEST_NAME, package_manifest_bytes()), (f"{CONTENT_FOLDER}/{PROFILE_NAME}", profile_bytes)]
    for entry in profile.get("Files") or []:
        entries.append((f"{CONTENT_FOLDER}/{entry['Path']}", (folder / entry["Path"]).read_bytes()))
    package.parent.mkdir(parents=True, exist_ok=True)
    temporary = package.with_name(package.name + ".tmp")
    temporary.write_bytes(write_zip(entries))
    temporary.replace(package)
    return verification


@dataclass
class PackageContents:
    format_version: int
    kind: str
    profile: dict
    verification: Verification
    files: dict[str, bytes] = field(default_factory=dict)


def read_package(package: Path, trusted: list[tuple[str, bytes]] | None) -> PackageContents:
    """Reads and verifies a package the way QAROS imports one."""
    entries = read_zip(package.read_bytes())
    manifests = [data for name, data in entries if name == MANIFEST_NAME]
    if not manifests:
        raise PackageError("the file is not an adaptation package: it has no package.json")
    manifest = parse_json_object(manifests[0], MANIFEST_NAME)
    format_version = manifest.get("formatVersion")
    if not isinstance(format_version, int) or isinstance(format_version, bool) or format_version < 1:
        raise PackageError("package.json has no formatVersion (a positive integer)")
    if format_version > FORMAT_VERSION:
        raise PackageError(f"the package format version {format_version} is newer than this tool reads ({FORMAT_VERSION})")
    kind = manifest.get("kind", "")
    if kind != PACKAGE_KIND:
        raise PackageError(f"the package kind '{kind}' is not '{PACKAGE_KIND}'")
    content = manifest.get("content", CONTENT_FOLDER)
    validate_path(content)
    prefix = content + "/"
    files: dict[str, bytes] = {}
    for name, data in entries:
        if name == MANIFEST_NAME:
            continue
        if not name.startswith(prefix):
            raise PackageError(f"the package holds '{name}', which is outside its content folder '{content}'")
        path = name[len(prefix) :]
        validate_path(path)
        if path in files:
            raise PackageError(f"the package holds '{name}' twice")
        files[path] = data
    if PROFILE_NAME not in files:
        raise PackageError(f"the package has no {content}/{PROFILE_NAME}")
    profile = parse_json_object(files[PROFILE_NAME], PROFILE_NAME)
    actual = sorted(
        ({"Path": path, "Sha256": sha256_hex(data)} for path, data in files.items() if path != PROFILE_NAME),
        key=lambda entry: entry["Path"].encode("utf-8"),
    )
    verification = verify_profile_and_files(profile, actual, trusted)
    return PackageContents(format_version, kind, profile, verification, files)


def trusted_signers(public_key: Path | None, signer: str) -> list[tuple[str, bytes]] | None:
    if public_key is None:
        return None
    return [(signer, public_key_der_from_pem(public_key.read_text(encoding="ascii")))]


# --------------------------------------------------------------------------------------------------
# Command line
# --------------------------------------------------------------------------------------------------


def _main(argv: list[str]) -> int:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    commands = parser.add_subparsers(dest="command", required=True)
    command = commands.add_parser("keygen", help="test key pair (never for releases)")
    command.add_argument("private_pem", type=Path)
    command.add_argument("public_pem", type=Path)
    command.add_argument("--alg", choices=("es384", "ml-dsa-87"), default="es384", help="ECDSA P-384 (default) or ML-DSA-87")
    command = commands.add_parser("key-id")
    command.add_argument("public_pem", type=Path)
    command = commands.add_parser("digest")
    command.add_argument("folder", type=Path)
    command = commands.add_parser("attach")
    command.add_argument("folder", type=Path)
    command.add_argument("public_pem", type=Path)
    command.add_argument("signature", help="base64 (or base64url) ES384 signature, raw r||s or DER")
    command.add_argument("signer", nargs="?", default=DEFAULT_SIGNER)
    command = commands.add_parser("sign", help="sign with a local PEM key (tests only)")
    command.add_argument("folder", type=Path)
    command.add_argument("private_pem", type=Path)
    command.add_argument("signer", nargs="?", default=DEFAULT_SIGNER)
    command = commands.add_parser("export")
    command.add_argument("folder", type=Path)
    command.add_argument("package", type=Path)
    command = commands.add_parser("verify")
    command.add_argument("target", type=Path)
    command.add_argument("--public-key", type=Path, help="trusted public key (PEM); without it a signature is checked against its own key")
    command.add_argument("--signer", default=DEFAULT_SIGNER)
    args = parser.parse_args(argv)

    if args.command == "keygen":
        key = keygen(ALGORITHM_ES384 if args.alg == "es384" else ALGORITHM_ML_DSA_87)
        args.private_pem.write_text(private_key_pem(key), encoding="ascii")
        args.public_pem.write_text(public_key_pem(key.public_der), encoding="ascii")
        print(f"key id {key_id(key.public_der)} ({key.algorithm})")
    elif args.command == "key-id":
        print(key_id(public_key_der_from_pem(args.public_pem.read_text(encoding="ascii"))))
    elif args.command == "digest":
        print(base64.b64encode(hashlib.sha384(prepare_signing(args.folder)[1]).digest()).decode("ascii"))
    elif args.command == "attach":
        public_der = public_key_der_from_pem(args.public_pem.read_text(encoding="ascii"))
        attach_signature(args.folder, args.signer, public_der, raw_signature_to_der(decode_base64(args.signature)))
        print(f"attached and verified {args.folder}")
    elif args.command == "sign":
        key = SigningKey.load(args.private_pem)
        sign_folder(args.folder, args.signer, key.sign, key.public_der)
        print(f"signed {args.folder} as {args.signer}")
    elif args.command == "export":
        profile = read_profile(args.folder)
        if not profile.get("Files"):
            write_manifest(args.folder)
        result = export_package(args.folder, args.package)
        print(f"exported {result.adaptation_id} {result.version}{' (signed)' if result.signed else ''}")
    elif args.command == "verify":
        trusted = trusted_signers(args.public_key, args.signer)
        if args.target.is_dir():
            result = verify_folder(args.target, trusted)
        else:
            result = read_package(args.target, trusted).verification
        if not result.signed:
            state = "unsigned"
        elif trusted is None:
            state = f"signature valid, claims signer '{result.signer}' (no trusted key given)"
        else:
            state = f"signed by {result.signer}"
        print(f"ok {result.adaptation_id} {result.version}, {state}")
    return 0


def main() -> int:
    try:
        return _main(sys.argv[1:])
    except (PackageError, OSError) as error:
        print(f"error: {error}", file=sys.stderr)
        return 1


if __name__ == "__main__":
    sys.exit(main())
