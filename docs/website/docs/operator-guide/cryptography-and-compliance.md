---
sidebar_position: 7.75
title: Cryptography and Compliance
description: Which cryptography QAROS uses for each purpose, its FIPS 140-3 and CNSA status, how data at rest is protected, the post-quantum roadmap, and the limits of each claim.
---

# Cryptography and Compliance

This page is for security officers and auditors. It lists every cryptographic algorithm QAROS uses, what each one protects, which library or hardware does the work, and how that maps to FIPS 140-3 and the NSA's Commercial National Security Algorithm Suite (CNSA 1.0 and 2.0). The protocols themselves are in the [Security Deep Dive](./security-deep-dive.md).

:::info Version
This page describes **QAROS 0.10.0**. Every change to an algorithm, library or claim below updates this page in the same release.
:::

## Summary

| Topic | Status in 0.10.0 |
|---|---|
| Crypto library | **AWS-LC** is the only crypto library in QAROS's own code: C++ (the `qar::sec` layer every component goes through) and the Rust parts (Zenoh QUIC, the Hub storage database). Mbed TLS is gone. Keys that hardware holds stay in Windows CNG / the TPM, Linux TPM 2.0 and the Android Keystore. |
| FIPS 140-3 | Windows x64 and Linux **release builds** run QAROS's C++ cryptography on the **AWS-LC FIPS 140-3 validated module** and refuse every cryptographic operation if the loaded library is not that module. Android builds and Windows Debug builds cannot use the module. Pairing uses a password-authenticated key exchange (PAKE), and no PAKE is FIPS-approved. See [Limitations](#limitations) for the Rust parts. |
| CNSA 2.0 (key establishment, encryption) | Every link that can be recorded today and decrypted later by a quantum computer uses **ML-KEM-1024** and **AES-256**: session traffic, pairing, certificate renewal, member Hub join, crash dumps. |
| CNSA 1.0 (signatures) | Certificates, handshake signatures and signed content use **ECDSA P-384 / SHA-384**. The one exception is a Hub CA key in a TPM that cannot make P-384 keys (ECDSA P-256). |
| Post-quantum signatures | **ML-DSA-87** signatures are verified wherever signed content is checked; QAROS does not produce them yet. The CA moves to ML-DSA once TPMs support it. |

**What "compliant" means here.** It is a statement about algorithms, and about the validated module where this page says so. QAROS itself has no FIPS 140-3 certificate and no CNSA or Common Criteria certification. A FIPS claim for your deployment depends on the module's tested operating environments covering your OS (see [Limitations](#limitations)).

## Algorithms in use

FIPS column: **Module** = runs on the AWS-LC validated module in Windows x64 and Linux release builds (not on Android); **OS** = done by the operating system's own module (Windows CNG, TPM, Android Keystore); **Not approved** = no FIPS-approved algorithm exists for this purpose. CNSA column: **2.0**, **1.0**, or **-** (neither).

| Use | Algorithms | Implementation | FIPS | CNSA |
|---|---|---|---|---|
| Session traffic (Zenoh over QUIC, mutual TLS) | TLS 1.3; key exchange **ML-KEM-1024** only; cipher suite **TLS_AES_256_GCM_SHA384** only; no session resumption, no 0-RTT; peers authenticate with ECDSA P-384 certificates. A peer that offers anything else is refused | AWS-LC through aws-lc-rs (rustls) | AWS-LC library; validated-module build not yet the default ([Limitations](#limitations)) | **2.0** (key exchange, encryption); 1.0 (certificates) |
| Certificates and handshake signatures | ECDSA P-384 / SHA-384 for device, app and Hub certificates and the TLS CertificateVerify; certificates the CA signs carry ecdsa-with-SHA384 (ecdsa-with-SHA256 under a P-256 TPM CA key) | AWS-LC (X.509, signing) | Module | **1.0** (P-256 TPM fallback: -) |
| Hub CA keys (root, intermediate) | ECDSA P-384, non-exportable. Installed Hub on Windows: in the TPM through the Microsoft Platform Crypto Provider, or **ECDSA P-256** when the TPM cannot make P-384 keys (logged); the Microsoft Software Key Storage Provider (P-384) where no TPM is usable. Linux host: software P-384 in the encrypted store | Windows CNG / TPM; AWS-LC on Linux | OS (the TPM's certificate is its vendor's); Module on Linux | **1.0** (P-256 fallback: -) |
| Device and app keys | ECDSA P-384, generated on the device, never sent; local apps keep theirs in memory only | AWS-LC software keys | Module (Android: not validated) | **1.0** |
| Pairing with a code (PAKE) | **SPAKE2** (Curve25519) combined with a fresh **ML-KEM-1024** exchange in the same messages; SHA-384 transcript, HKDF-SHA384 key schedule, HMAC-SHA384 key confirmation. Suites are negotiated with a minimum (floor), and a weaker suite is never accepted | AWS-LC | **Not approved** (no approved PAKE); ML-KEM, HKDF and HMAC run on the module | ML-KEM-1024 part **2.0**; SPAKE2 is not a CNSA algorithm |
| Secure channel after pairing (enrolment) | AES-256-GCM, a key per direction, keys from HKDF-SHA384 over the pairing key and the transcript. A process the Hub launches with a provisioned key adds a fresh ML-KEM-1024 exchange (forward secrecy) | AWS-LC | Module | **2.0** |
| Certificate renewal channel | Ephemeral **ECDH P-384 + ML-KEM-1024** (hybrid), both in a transcript each side signs with its certificate key (ECDSA P-384); HKDF-SHA384 over both secrets; AES-256-GCM | AWS-LC | Module | **2.0** (key exchange, encryption); 1.0 (signatures) |
| Member Hub join | Request and reply signed with each Hub's key (ECDSA P-384); both encrypted with **ML-KEM-1024** to a key the other Hub signed, HKDF-SHA384, AES-256-GCM | AWS-LC | Module | **2.0** (encryption); 1.0 (signatures) |
| EST client to your organisation's CA | TLS 1.3 preferred (TLS 1.2 only with ECDHE and AES-GCM or ChaCha20-Poly1305); groups ML-KEM-1024, SecP384r1MLKEM1024, X25519MLKEM768, then P-384, X25519, P-256; AES-256-GCM-SHA384 first; no resumption. The server certificate and name are verified against the configured anchors only | AWS-LC (libssl) | Module | **2.0** when your EST server negotiates ML-KEM-1024 and AES-256; otherwise - |
| Secrets at rest (secure store) | AES-256-GCM per value, a key per scope, wrapped by a platform key (see [Data at rest](#data-at-rest)) | AWS-LC; key wrapping by CNG / TPM / DPAPI, TPM 2.0, Android Keystore | Module (values); OS (platform key) | AES-256: **2.0**; platform key: see below |
| Hub storage database (session data) | AES-256-GCM records; record names replaced by HMAC-SHA384 so a copy shows no app, peer or room name; keys from HKDF-SHA384 | AWS-LC through aws-lc-rs | AWS-LC library ([Limitations](#limitations)) | **2.0** |
| Signed content: trust bundles, session notices, discovery replies, Hub publications, audit checkpoints, member join, web-app adaptations, update manifests, the web-app index | ECDSA P-384 / SHA-384 (`ES384`) produced and verified; **ML-DSA-87** verified (named by the content's algorithm field); ECDSA P-256 refused | AWS-LC; release signing keys in Azure Key Vault | Module | **1.0** (2.0 once ML-DSA-87 is produced) |
| Licences | RSA-2048-PSS / SHA-256 verification (the licence service's scheme); the machine-bound licence file is AES-256-GCM | AWS-LC | Module | - (RSA-2048) |
| Crash dumps (release builds and the RelWithDebInfo development and C API packages) | Each dump sealed before it reaches the disk: one **ML-KEM-1024** encapsulation to a Quaternar key held outside the product, HKDF-SHA256, AES-256-GCM per chunk | AWS-LC | Module | ML-KEM-1024 and AES-256: **2.0** |
| Random numbers | AWS-LC DRBG (the FIPS DRBG on the module); a failing generator fails the operation, never falls back | AWS-LC | Module | - |
| STUN / TURN (NAT traversal) | MD5 and HMAC-SHA1, fixed by RFC 5389 / 8489 for message integrity and TURN credentials; they carry only the already encrypted QUIC packets | AWS-LC, outside approved use | **Not approved** (protocol) | - |
| Embedded browser (web apps) | Chromium's BoringSSL; X25519MLKEM768 by default for web pages | Chromium | Follows Chromium | Follows Chromium |
| Downloads (app installers) | Windows TLS (WinHTTP / Schannel) | Windows | OS | Follows Windows |

- **Hard cutover.** These algorithms leave no fallback to the earlier ones: every Hub, device and app must run 0.10.0 or later to talk to each other.
- **The pairing code never travels.** SPAKE2 proves knowledge of the code; the ML-KEM-1024 exchange makes a recorded pairing unreadable to a future quantum computer.

## FIPS 140-3

| Build | Module | Behaviour |
|---|---|---|
| Windows x64 release, Linux release | AWS-LC FIPS 140-3 validated module (FIPS 4.x line, CMVP certificates 5595 / 5596) | Every cryptographic call of QAROS's C++ code refuses to run if the loaded library is not the module, so a misconfigured install fails closed instead of running unvalidated |
| Windows Debug | AWS-LC, not the module | Upstream does not support the module in a Windows debug configuration |
| Android (Quest, METALENSE, Android XR) | AWS-LC, not the module | No validated module exists for Android |

- Keys in the TPM, CNG and the Android Keystore are protected by those modules; their FIPS certificates are their vendors'.
- The PAKE (SPAKE2) is never FIPS-approved: no approved PAKE exists. Its ML-KEM, HKDF and HMAC run on the module; the SPAKE2 step does not count as an approved key establishment.
- MD5 and HMAC-SHA1 run only for STUN/TURN, which fixes them, and are outside approved use.

## CNSA status by category

| Category | CNSA 2.0 requires | QAROS 0.10.0 | Status |
|---|---|---|---|
| Key establishment | ML-KEM-1024 | ML-KEM-1024 on every QAROS link (session, pairing, enrolment, renewal, member join) and for crash dumps | **2.0** |
| Symmetric encryption | AES-256 | AES-256-GCM everywhere (traffic, channels, store, database, dumps) | **2.0** |
| Hashing | SHA-384 or SHA-512 | SHA-384 for transcripts, key derivation, HMAC and signatures. SHA-256 remains where it identifies, not secures (fingerprints, file names), for HKDF in crash dumps, for the audit log's record chain (its checkpoints are signed with ES384), and in licence verification | **2.0** where it secures, with the listed exceptions |
| Signatures | ML-DSA-87 (LMS/XMSS for firmware) | ECDSA P-384 (CNSA 1.0); ML-DSA-87 verified, not produced | **1.0** |
| CA keys in hardware | ML-DSA-87 | ECDSA P-384 in the TPM (P-256 where the TPM lacks P-384) | **1.0**, waits for TPM support |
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
| Audit log | Hash-chained, checkpoints signed with the Hub key | Integrity is what matters; it holds no secrets |
| Web-app adaptation backups | SHA-256 manifest | They hold the operator's own adaptations, no secrets |
| Configuration files (`hub-state.json`, launcher configuration), CA certificates, the revoked-serials file | OS file permissions | Public or non-secret data |

## Post-quantum roadmap

Recorded traffic comes first: anything sent today can be stored and decrypted once a large quantum computer exists ("harvest now, decrypt later"). Signatures come later, because a forged signature needs a quantum computer at the time of the attack.

| Phase | Behaviour | Status |
|---|---|---|
| 1 | QUIC session traffic on ML-KEM-1024 and AES-256 only (CNSA 2.0) | Done in 0.10.0 |
| 2 | One crypto library, AWS-LC, with its validated module | Done in 0.10.0 for C++; validated-module build of the Rust parts follows ([Limitations](#limitations)) |
| 3 | ML-KEM-1024 for pairing (SPAKE2 + ML-KEM-1024), enrolment, certificate renewal, member join and crash dumps | Done in 0.10.0 |
| 4 | ECDSA P-384 / SHA-384 for every signature and CA key (CNSA 1.0) | Done in 0.10.0, except a TPM without P-384 |
| 5 | ML-DSA-87 for signatures not held in a TPM (updates, web apps, adaptations, the trust authority) | Verification done in 0.10.0; signing starts when Azure Key Vault, which holds the release signing keys, supports ML-DSA |
| 6 | ML-DSA-87 CA, certificates and TLS authentication | Waits for ML-DSA in TPM 2.0 parts and the Microsoft Platform Crypto Provider |

## Limitations

- **Android is not FIPS.** No validated module exists for Android; Android builds use the same algorithms on non-validated AWS-LC.
- **Windows Debug builds are not FIPS.** Only release builds use the module.
- **The Rust parts are not yet built on the validated module.** Session traffic (Zenoh QUIC) and the Hub storage database use AWS-LC with the algorithms above, but release builds do not yet link them against the validated module. Until they do, the FIPS claim covers QAROS's C++ cryptography (pairing, channels, certificates, signatures, the secure store, crash dumps), not session traffic.
- **Tested operating environments.** A FIPS claim holds for the operating systems the module's CMVP security policy lists. Check that it covers yours.
- **TPM certificates are the vendor's.** The FIPS status of a CA key in the TPM is that of the TPM part.
- **A TPM without P-384** keeps the Hub CA key on ECDSA P-256; certificates it signs carry ecdsa-with-SHA256. The Hub logs this at start-up.
- **The PAKE is not approved,** and its SPAKE2 step is classical: a recorded pairing stays confidential through ML-KEM-1024, but an attacker who could break Curve25519 *during* a pairing could test guesses of that one code. Codes are single-use, burned by one failure, and expire within minutes (most within 60 seconds).
- **EST links** reach CNSA 2.0 only if your EST server supports ML-KEM-1024 and AES-256.
- **The embedded browser and downloads** follow Chromium and Windows; QAROS does not change their cryptography.
- **Licences** use the licence service's RSA-2048-PSS scheme, which is not CNSA.
