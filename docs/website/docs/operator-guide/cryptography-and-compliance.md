---
sidebar_position: 7.75
title: Cryptography and Compliance
description: Which cryptography QAROS uses for each purpose, its FIPS 140-3 and CNSA status, the P-384 AND ML-DSA-87 requirement and how to lower it for diagnosis, how data at rest is protected, the post-quantum roadmap, and the limits of each claim.
---

# Cryptography and Compliance

This page is for security officers and auditors. It lists every cryptographic algorithm QAROS uses, what each one protects, which library or hardware does the work, and how that maps to FIPS 140-3 and the NSA's Commercial National Security Algorithm Suite (CNSA 1.0 and 2.0). The protocols themselves are in the [Security Deep Dive](./security-deep-dive.md).

:::info Version
This page describes **QAROS 0.10.0**. Every change to an algorithm, library or claim below updates this page in the same release.
:::

## Summary

| Topic | Status in 0.10.0 |
|---|---|
| Crypto library | **AWS-LC** is the only crypto library in QAROS's own code: C++ (the `qar::sec` layer every component goes through) and the Rust parts (Zenoh QUIC, the Hub storage database). On Windows and Linux both share one AWS-LC library per process. Mbed TLS is gone. Keys that hardware holds stay in Windows CNG / the TPM, Linux TPM 2.0 and the Android Keystore. |
| FIPS 140-3 | **Not claimed.** No build uses the AWS-LC FIPS 140-3 validated module: QAROS shares one AWS-LC library between its C++ code and its Rust parts, and the validated AWS-LC line is too old for the Rust parts (see [FIPS 140-3](#fips-140-3)). The algorithms are the same as with the module. |
| CNSA 2.0 (key establishment, encryption) | Every link that can be recorded today and decrypted later by a quantum computer uses **ML-KEM-1024** and **AES-256**: session traffic, pairing, certificate renewal, member Hub join, crash dumps. |
| Signatures | Every session signature is **ECDSA P-384 AND ML-DSA-87**, and a verifier accepts only when both verify: a flaw in ML-DSA leaves P-384, a quantum computer leaves ML-DSA. Every certificate has an ML-DSA-87 **companion certificate**, every link carries an ML-DSA-87 **link proof**, and signed content carries an ML-DSA-87 signature next to its ES384 one. See [P-384 AND ML-DSA-87](#p-384-and-ml-dsa-87). The P-384 half of a Hub CA key in a TPM that cannot make P-384 keys is ECDSA P-256. |
| Requirement | **On by default** on every Hub and every device and app: a peer, link, CA or signed message without its ML-DSA-87 part is refused. Only an administrator can lower it, for diagnosis ([Lowering the requirement](#lowering-the-requirement-for-diagnosis)). |
| Release signing | Updates, web-app adaptations, publisher certificates and the web-app index are signed with **ECDSA P-384 (ES384)** alone until Azure Key Vault, which holds the release signing key, offers ML-DSA. Readers already accept the ML-DSA-87 signature. |

**What "compliant" means here.** It is a statement about algorithms only. QAROS itself has no FIPS 140-3 certificate, uses no validated cryptographic module of its own, and has no CNSA or Common Criteria certification.

## Algorithms in use

FIPS column: **AWS-LC** = an approved algorithm, run by AWS-LC outside a validated module; **OS** = done by the operating system's own module (Windows CNG, TPM, Android Keystore); **Not approved** = no FIPS-approved algorithm exists for this purpose. CNSA column: **2.0**, **1.0**, or **-** (neither).

| Use | Algorithms | Implementation | FIPS | CNSA |
|---|---|---|---|---|
| Session traffic (Zenoh over QUIC, mutual TLS) | TLS 1.3; key exchange **ML-KEM-1024** only; cipher suite **TLS_AES_256_GCM_SHA384** only; no session resumption, no 0-RTT; peers authenticate with ECDSA P-384 certificates in the handshake and then with the **link proof** (below). A peer that offers anything else is refused | AWS-LC through aws-lc-rs (rustls) | AWS-LC | **2.0** (key exchange, encryption, ML-DSA-87 link proof); 1.0 (P-384 certificates alongside) |
| Certificates and handshake signatures | ECDSA P-384 / SHA-384 for device, app and Hub certificates and the TLS CertificateVerify; certificates the CA signs carry ecdsa-with-SHA384 (ecdsa-with-SHA256 under a P-256 TPM CA key). Each P-384 certificate names its **ML-DSA-87 companion certificate** (same subject and names, its own ML-DSA-87 key, issued by the CA's ML-DSA-87 half) in a RelatedCertificate extension (RFC 9763), so the CA's P-384 signature binds the two. ML-DSA-87-only certificates, chains and TLS signature schemes are never accepted | AWS-LC (X.509, signing) | AWS-LC | **2.0** with the companion (ML-DSA-87), P-384 alongside (P-256 TPM fallback for the P-384 half) |
| Link proof | Right after the TLS handshake and before any data, each side signs with its companion's ML-DSA-87 key over a TLS exporter value of this connection (RFC 8446 section 7.5) and its own P-384 certificate, and sends the companion chain. The other side checks that the companion is the one the P-384 certificate names, that it chains to an ML-DSA-87 root of the session, and the signature. A link without a valid proof is refused; a link type that cannot carry it (anything but QUIC and TLS) is refused when a proof is required. About 20 KB each way, about one round trip | AWS-LC | AWS-LC | **2.0** |
| Hub CA keys (root, intermediate) | Two halves, both required. **P-384 half:** ECDSA P-384, non-exportable. Installed Hub on Windows: in the TPM through the Microsoft Platform Crypto Provider, or **ECDSA P-256** when the TPM cannot make P-384 keys (logged); the Microsoft Software Key Storage Provider (P-384) where no TPM is usable. Linux host: software P-384 in the encrypted store. **ML-DSA-87 half:** a root (cross-certified by the P-384 root) and an intermediate; the key is in the TPM when it supports ML-DSA-87, otherwise a software key sealed in the QAROS host's encrypted store; it moves into the TPM by itself once the TPM supports it. The CA fingerprint in pairing codes and invitations still names the P-384 root | Windows CNG / TPM; AWS-LC (ML-DSA-87 software key, Linux) | OS (the TPM's certificate is its vendor's); AWS-LC | **2.0** with the ML-DSA-87 half (P-256 fallback for the P-384 half) |
| Device and app keys | ECDSA P-384 and an ML-DSA-87 companion key, generated on the device, never sent; stored in the device's encrypted store; local apps keep theirs in memory only | AWS-LC software keys | AWS-LC | **2.0** (ML-DSA-87), P-384 alongside |
| Pairing with a code (PAKE) | **SPAKE2** (Curve25519) combined with a fresh **ML-KEM-1024** exchange in the same messages; SHA-384 transcript, HKDF-SHA384 key schedule, HMAC-SHA384 key confirmation. Suites are negotiated with a minimum (floor), and a weaker suite is never accepted | AWS-LC | **Not approved** (no approved PAKE) | ML-KEM-1024 part **2.0**; SPAKE2 is not a CNSA algorithm |
| Secure channel after pairing (enrolment) | AES-256-GCM, a key per direction, keys from HKDF-SHA384 over the pairing key and the transcript. A process the Hub launches with a provisioned key adds a fresh ML-KEM-1024 exchange (forward secrecy) | AWS-LC | AWS-LC | **2.0** |
| Certificate renewal channel | Ephemeral **ECDH P-384 + ML-KEM-1024** (hybrid), both in a transcript each side signs with its certificate key (ECDSA P-384); HKDF-SHA384 over both secrets; AES-256-GCM | AWS-LC | AWS-LC | **2.0** (key exchange, encryption); 1.0 (signatures) |
| Member Hub join | Request and reply signed with each Hub's key (ECDSA P-384); both encrypted with **ML-KEM-1024** to a key the other Hub signed, HKDF-SHA384, AES-256-GCM | AWS-LC | AWS-LC | **2.0** (encryption); 1.0 (signatures) |
| EST client to your organisation's CA | TLS 1.3 preferred (TLS 1.2 only with ECDHE and AES-GCM or ChaCha20-Poly1305); groups ML-KEM-1024, SecP384r1MLKEM1024, X25519MLKEM768, then P-384, X25519, P-256; AES-256-GCM-SHA384 first; no resumption. The server certificate and name are verified against the configured anchors only | AWS-LC (libssl) | AWS-LC | **2.0** when your EST server negotiates ML-KEM-1024 and AES-256; otherwise - |
| Secrets at rest (secure store) | AES-256-GCM per value, a key per scope, wrapped by a platform key (see [Data at rest](#data-at-rest)) | AWS-LC; key wrapping by CNG / TPM / DPAPI, TPM 2.0, Android Keystore | AWS-LC (values); OS (platform key) | AES-256: **2.0**; platform key: see below |
| Hub storage database (session data) | AES-256-GCM records; record names replaced by HMAC-SHA384 so a copy shows no app, peer or room name; keys from HKDF-SHA384 | AWS-LC through aws-lc-rs | AWS-LC | **2.0** |
| Signed session content: trust bundles, session notices, discovery replies, Hub publications, requester proofs, audit checkpoints, member join, Hub moves | `ES384` **and** an ML-DSA-87 signature over the same bytes and the ES384 signature; a reader requires both. A discovery reply from a Hub the device knows, and an audit checkpoint after the chain's first one with ML-DSA-87, must carry it whatever the requirement says. ECDSA P-256 refused | AWS-LC | AWS-LC | **2.0** (ML-DSA-87), P-384 alongside |
| Release-signed content: web-app adaptations, publisher certificates, update manifests, the web-app index | `ES384` alone today; the ML-DSA-87 signature is read and checked when present, so readers need no update once it is produced | AWS-LC; release signing key in Azure Key Vault | AWS-LC | **1.0** until Azure Key Vault offers ML-DSA |
| Licences | RSA-2048-PSS / SHA-256 verification (the licence service's scheme); the machine-bound licence file is AES-256-GCM | AWS-LC | AWS-LC | - (RSA-2048) |
| Crash dumps (release builds and the RelWithDebInfo development and C API packages) | Each dump sealed before it reaches the disk: one **ML-KEM-1024** encapsulation to a Quaternar key held outside the product, HKDF-SHA256, AES-256-GCM per chunk | AWS-LC | AWS-LC | ML-KEM-1024 and AES-256: **2.0** |
| Random numbers | AWS-LC DRBG; a failing generator fails the operation, never falls back | AWS-LC | AWS-LC | - |
| STUN / TURN (NAT traversal) | MD5 and HMAC-SHA1, fixed by RFC 5389 / 8489 for message integrity and TURN credentials; they carry only the already encrypted QUIC packets | AWS-LC, outside approved use | **Not approved** (protocol) | - |
| Embedded browser (web apps) | Chromium's BoringSSL; X25519MLKEM768 by default for web pages | Chromium | Follows Chromium | Follows Chromium |
| Downloads (app installers) | Windows TLS (WinHTTP / Schannel) | Windows | OS | Follows Windows |

- **Hard cutover.** These algorithms leave no fallback to the earlier ones: every Hub, device and app must run 0.10.0 or later to talk to each other.
- **Sessions without a Hub** (the Visualizer or a device app started on its own) use a temporary CA in memory with both halves: every certificate it issues has its companion and proves every link the same way.
- **The pairing code never travels.** SPAKE2 proves knowledge of the code; the ML-KEM-1024 exchange makes a recorded pairing unreadable to a future quantum computer.

## P-384 AND ML-DSA-87

Every session signature is ECDSA P-384 **and** ML-DSA-87, and both must verify. QAROS does not use composite (hybrid) X.509 certificates or composite TLS signature schemes: their standards are not final and no library QAROS uses supports them. It pairs standard, final algorithms instead (FIPS 204 ML-DSA-87, RFC 9763 related certificates, RFC 9881 ML-DSA in X.509).

```mermaid
sequenceDiagram
    participant A as Peer A (P-384 certificate + ML-DSA-87 companion)
    participant B as Peer B
    A->>B: TLS 1.3 handshake, ML-KEM-1024, P-384 certificate and signature
    A->>B: link proof: companion chain, ML-DSA-87 signature over this connection
    B->>A: its own link proof
    Note over A,B: each side checks the companion the other's certificate names,<br/>its chain to the session's ML-DSA-87 root, and the signature
    A->>B: session data only after both checks
```

- **The requirement is on by default** on every Hub and on every device and app (C API and C# apps included). Under it:
  - every link carries a link proof from every peer, also a direct link between two devices;
  - P-384-only peers, CAs and links are refused, and P-384-only CAs leave the trusted CA bundles;
  - signed session content without its ML-DSA-87 signature is refused;
  - a Hub whose CA has no ML-DSA-87 half does not open its session and says why.
- **After the update every device and app onboards again** (pairs again with a new code, or enrolls again on the Hub's PC): identities from earlier versions have no companion and are not carried over.
  - On its first start a Hub revokes every identity it issued without a companion. Its device list shows them as revoked with the reason "re-onboard: identity predates P-384+ML-DSA-87", and its audit log records it.
  - A device that still holds such an identity stops with that message instead of retrying. The Hub refuses to renew a certificate it did not issue with a companion, or has no record of.
  - Member Hubs join their primary again and get their own companion at the join.
- **Audit logs** keep the checkpoints a Hub wrote before the update (P-384 alone) in the hash chain and readable, but under the requirement they no longer vouch for the records; only checkpoints with the ML-DSA-87 signature do.
- **Status:** a Hub reports which Hubs of its session are not P-384 AND ML-DSA-87 yet, and where its own ML-DSA-87 key lives (TPM or software).

### Lowering the requirement for diagnosis

Only an administrator can lower the requirement, and only to diagnose a problem. Lowered, a P-384-only peer, CA or message is admitted again; a peer whose certificate names a companion must still prove it.

| Platform | Setting (the registry wins when both exist) |
|---|---|
| Windows | `HKLM\SOFTWARE\Policies\Quaternar\QAROS\Pki`, value `RequireMlDsa87` (REG_DWORD) = `0`; or `{"requireMlDsa87": false}` in `%ProgramData%\Quaternar\QAROS\policy\pki.json` |
| Linux | `{"requireMlDsa87": false}` in `/etc/qaros/policy/pki.json` |
| Android | Cannot be lowered |

- A copy of the setting that a non-administrator can change is ignored and logged. A file that does not parse, or names no value, keeps the requirement on.
- Hubs and devices on the same PC read the same setting. An app cannot lower the requirement from its own code.
- A Hub records every change of its effective requirement in its audit log (event `pki-floor-changed`; at start it records a lowered one); a device logs it.
- Remove the setting when the diagnosis is done.

## FIPS 140-3

QAROS does not claim FIPS 140-3 for any build or platform.

| Build | Library | Validated module |
|---|---|---|
| Windows, Linux (all configurations) | AWS-LC 5.12, one library shared by the C++ code, Zenoh QUIC and the Hub storage database | No |
| Android (Quest, METALENSE, Android XR) | AWS-LC 5.12, linked into each part | No |

- **Why.** The Rust parts (Zenoh QUIC, the Hub storage database) can only share QAROS's AWS-LC library from AWS-LC 5.7 on, and the newest validated AWS-LC line is older. QAROS chose one library per process (one random number generator, one version to patch) over the validation.
- The algorithms did not change: ML-KEM-1024, ML-DSA-87, AES-256-GCM, SHA-384 and ECDSA P-384 run on AWS-LC as before; only the validation is gone.
- Keys in the TPM, CNG and the Android Keystore are protected by those modules; their FIPS certificates are their vendors'.
- The PAKE (SPAKE2) is never FIPS-approved: no approved PAKE exists.
- MD5 and HMAC-SHA1 run only for STUN/TURN, which fixes them, and are outside approved use.

## CNSA status by category

| Category | CNSA 2.0 requires | QAROS 0.10.0 | Status |
|---|---|---|---|
| Key establishment | ML-KEM-1024 | ML-KEM-1024 on every QAROS link (session, pairing, enrolment, renewal, member join) and for crash dumps | **2.0** |
| Symmetric encryption | AES-256 | AES-256-GCM everywhere (traffic, channels, store, database, dumps) | **2.0** |
| Hashing | SHA-384 or SHA-512 | SHA-384 for transcripts, key derivation, HMAC and signatures. SHA-256 remains where it identifies, not secures (fingerprints, file names), for HKDF in crash dumps, for the audit log's record chain (its checkpoints are signed with ES384 and ML-DSA-87), and in licence verification | **2.0** where it secures, with the listed exceptions |
| Signatures (session) | ML-DSA-87 (LMS/XMSS for firmware) | ML-DSA-87 **and** ECDSA P-384 on every certificate, link and signed message, required by default | **2.0**, with P-384 alongside |
| Signatures (release) | ML-DSA-87 | ECDSA P-384 (ES384) until Azure Key Vault offers ML-DSA | **1.0** |
| CA keys | ML-DSA-87 | ML-DSA-87 half next to the P-384 half: in the TPM where it supports ML-DSA-87, otherwise a software key in the QAROS host's encrypted store | **2.0**; hardware custody of the ML-DSA-87 key waits for TPM support |
| External links you configure (EST) | ML-KEM-1024, AES-256 | Offered first; used when your server supports them | Depends on your server |

## Data at rest

Every secret QAROS stores goes into one encrypted store; see [Security Deep Dive: What is stored where](./security-deep-dive.md#what-is-stored-where) for which secret lives where.

```mermaid
flowchart LR
  V["each secret value"] -->|"AES-256-GCM, bound to its name"| F["value file"]
  D["key per scope<br/>(random, 256 bit)"] --> V
  K["platform key<br/>(TPM, DPAPI, keyring, Keystore)"] -->|"wraps"| D
```

| Platform | Platform key (highest available first) | Quantum view |
|---|---|---|
| Windows | TPM RSA-3072 (OAEP) **and** DPAPI, combined with HKDF-SHA384 so both are needed; TPM RSA-2048 and DPAPI where the TPM has no RSA-3072; DPAPI alone without a usable TPM. An installed Hub's secrets use a machine key that only the QAROS service can use | The TPM's RSA wrap alone is not quantum-safe; the DPAPI layer is symmetric, so a stolen disk also needs the DPAPI master key |
| Linux | TPM 2.0: a 32-byte key sealed by the TPM (ECC P-384 storage key, AES-256), or P-256 / AES-128 on TPMs without P-384; systemd credentials for the service; the login keyring; a key file as the last tier | The sealed key never leaves the TPM unencrypted |
| Android | Android Keystore AES-256-GCM key in the TEE | Symmetric |

- The values themselves, the per-scope keys and the Hub storage database are AES-256: already quantum-safe. What depends on classical public-key cryptography is the TPM's RSA wrap on Windows (covered by the DPAPI layer) and the signatures.
- The per-scope keys and the Hub storage database key can be rotated: every value is re-encrypted under a new key, and a rotation cut short is finished or rolled back on the next open, without losing a value.
- Secrets a launched process needs at start-up are handed over an inherited pipe, never in a file.

**Not encrypted**, with the reason:

| Data | Protection | Why |
|---|---|---|
| Logs and crash reports' text (`.crash.txt`) | OS file permissions | Needed for support; secrets are never logged |
| Crash report ZIP (log export) | None | Holds logs and sealed dumps only, no keys or certificates |
| Audit log | Hash-chained, checkpoints signed with the Hub's P-384 and ML-DSA-87 keys | Integrity is what matters; it holds no secrets |
| Web-app adaptation backups | SHA-256 manifest | They hold the operator's own adaptations, no secrets |
| Configuration files (`hub-state.json`, launcher configuration), CA certificates, the revoked-serials file | OS file permissions | Public or non-secret data |

## Post-quantum roadmap

Recorded traffic comes first: anything sent today can be stored and decrypted once a large quantum computer exists ("harvest now, decrypt later"). Signatures come later, because a forged signature needs a quantum computer at the time of the attack.

| Phase | Behaviour | Status |
|---|---|---|
| 1 | QUIC session traffic on ML-KEM-1024 and AES-256 only (CNSA 2.0) | Done in 0.10.0 |
| 2 | One crypto library, AWS-LC, shared by the C++ code and the Rust parts | Done in 0.10.0 on Windows and Linux; on Android the Rust parts carry their own copy. Not the validated module ([FIPS 140-3](#fips-140-3)) |
| 3 | ML-KEM-1024 for pairing (SPAKE2 + ML-KEM-1024), enrolment, certificate renewal, member join and crash dumps | Done in 0.10.0 |
| 4 | ECDSA P-384 / SHA-384 for every signature and CA key (CNSA 1.0) | Done in 0.10.0, except a TPM without P-384 |
| 5 | P-384 AND ML-DSA-87 for session authentication: an ML-DSA-87 half of every Hub CA, companion certificates, the link proof and composite signed session content, required by default | Done in 0.10.0. The CA's ML-DSA-87 key is a software key in the QAROS host's encrypted store until TPM 2.0 parts and the Microsoft Platform Crypto Provider support ML-DSA-87, then it moves into the TPM |
| 6 | ML-DSA-87 for release signing (updates, web apps, adaptations, publisher certificates) | Readers done in 0.10.0; signing starts when Azure Key Vault, which holds the release signing key, supports ML-DSA |

## Limitations

- **No FIPS 140-3 validated module** on any platform or build. If your deployment requires one, QAROS does not meet that requirement today.
- **Android** Rust parts (Zenoh QUIC) carry their own AWS-LC copy instead of sharing one library with the C++ code.
- **TPM certificates are the vendor's.** The FIPS status of a CA key in the TPM is that of the TPM part.
- **The CA's ML-DSA-87 key is a software key** sealed in the QAROS host's encrypted store until the TPM supports ML-DSA-87. Forging a session identity still needs the P-384 CA key in the TPM as well.
- **Device and app ML-DSA-87 keys** are software keys in the device's encrypted store, like their P-384 keys; Android Keystore support for ML-DSA-87 is not used yet.
- **Release signing** is ES384 alone until Azure Key Vault offers ML-DSA.
- **With the requirement lowered** a P-384-only peer is admitted; a forged P-384 certificate could then leave out its companion. Full protection against a broken P-384 needs the requirement on, which is the default.
- **A Hub on your organisation's CA (EST)** has no ML-DSA-87 half and opens its session only with the requirement lowered.
- **Link types:** the link proof runs on QUIC and TLS links; other link types are refused while a proof is required.
- **Several primary Hubs in one session** are not supported with the requirement on yet.
- **A TPM without P-384** keeps the Hub CA key on ECDSA P-256; certificates it signs carry ecdsa-with-SHA256. The Hub logs this at start-up.
- **The PAKE is not approved,** and its SPAKE2 step is classical: a recorded pairing stays confidential through ML-KEM-1024, but an attacker who could break Curve25519 *during* a pairing could test guesses of that one code. Codes are single-use, burned by one failure, and expire within minutes (most within 60 seconds).
- **EST links** reach CNSA 2.0 only if your EST server supports ML-KEM-1024 and AES-256.
- **The embedded browser and downloads** follow Chromium and Windows; QAROS does not change their cryptography.
- **Licences** use the licence service's RSA-2048-PSS scheme, which is not CNSA.
