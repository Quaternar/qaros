# QAROS Unreleased: every change

Every change of this version in full. The summary, its highlights and one line per change, is in
[CHANGELOG.md](../CHANGELOG.md). Generated for every release candidate and release; only `Docs`
entries are written by hand, under `Unreleased` in `unreleased.md`.

## [Unreleased]

### Changed

- **Docs:** *Getting Started* step 6 says that the cube renders only for a viewer and that a fresh
  QAROS has none: add a Display Receiver in the Visualizer (**+ Add receiver** in the Stream
  Graph's Receivers strip) or start a paired headset; until then the cube waits at
  `Connected. Waiting for rendering targets.`

- **Docs:** *Installation* (Where data and logs live) and *Running the Hub* (Logs, Crash dumps) name
  the Linux log root `~/.local/state/quaternar/logs` and crash folder
  `~/.local/state/quaternar/crashes` (`$XDG_STATE_HOME` when set), private to each user, and say
  that a log folder that is a link or another user's is refused.

- **Docs:** *Installation* (Uninstall) and *IT Deployment* (Uninstall) say that deleting the QAROS
  data with `/PurgeData` keeps this PC's licence and its machine key, that `/PurgeData
  /PurgeLicence` (or the uninstaller's off-by-default licence box) removes everything, that the
  uninstaller does not release the licence, that only exit code 0 confirms a full erase, how the
  two switches are read, the uninstaller's exit codes 15 and 16, and how
  `sudo apt purge qaros` keeps or (with the debconf answer `qaros/purge-licence`) removes the
  licence on Linux.

- **Docs:** *Compatibility* says that a QAROS release may stop supporting member hubs and devices
  older than a release it states, refusing them with `QAR_STATUS_PEER_RELEASE_UNSUPPORTED` (the
  release needed and the one seen), and that such a floor is raised only with a changelog line.

- **Docs:** a new *IT Deployment* page in the operator guide
  (https://docs.quaternar.com/docs/dev/operator-guide/it-deployment) is for administrators who
  deploy QAROS to many PCs. It covers:
  - every setup switch and exit code, including 10 to 13;
  - the licence options `/ACTIVATIONCODEFILE=` and `/LICENSEFILE=`: one activation code activates
    one PC, keep the code off command lines, what happens without internet;
  - the update policy under `HKLM\SOFTWARE\Policies\Quaternar\QAROS` (`UpdateMode`,
    `UpdateChannel`);
  - Microsoft Intune and Configuration Manager: commands, a detection rule, return codes;
  - a private winget source.

  *Installation* links to it for the full lists, and gains a *Demo and licensed QAROS* section:
  the demo runs at most 2 viewers (at most 1 headset), has no observer (Camera Sources panel), no
  camera sources and no multi-GPU (CUDA) transfer, and refuses licence options.
- **Docs:** the *Unity* guide's *Graphics APIs* section no longer tells Vulkan users to avoid VSync:
  it describes **Limit Vulkan Queued Frames Under Vsync**, which brings Vulkan under VSync to 90% of
  the Direct3D 11 rate.
- **Docs:** a new *Cryptography and Compliance* page in the operator guide
  (https://docs.quaternar.com/docs/dev/operator-guide/cryptography-and-compliance) lists, for QAROS
  0.11.0, the algorithms each part of QAROS uses: session traffic, certificates, Hub CA keys,
  device and app keys, pairing, the secure channel, certificate renewal, member Hub join, the EST
  client, secrets at rest, the Hub storage database, signed content, licences, crash dumps,
  STUN/TURN, the embedded browser and downloads. For each it names the library or hardware that
  does the work and the FIPS 140-3 and CNSA status. It also says how data at rest is protected and
  what is not encrypted, gives the post-quantum roadmap, and states the limits of each claim. It
  states that QAROS claims no FIPS 140-3 validation: one AWS-LC library is shared by the C++ code
  and the Rust parts (Zenoh QUIC, the Hub storage database), and the validated AWS-LC line is too
  old for that. The PAKE is not FIPS-approved. *Security Deep Dive*, *Security Model* and
  *Networking & Federation*
  link to it and now describe pairing as SPAKE2 combined with ML-KEM-1024 (was EC-JPAKE), ECDSA
  P-384 device keys and CA keys (P-256 only for a TPM without P-384), HKDF-SHA384 key schedules,
  and the ML-KEM-1024 exchange on the provisioned-key channel and the renewal channel.
- **Docs:** the operator guide's *Cryptography and Compliance* page
  (https://docs.quaternar.com/docs/dev/operator-guide/cryptography-and-compliance) describes
  session authentication as P-384 AND ML-DSA-87: companion ML-DSA-87 certificates, the link proof
  on every link, the ML-DSA-87 half of every Hub CA and where its key lives, and signed session
  content with both signatures. A new section says the requirement is on by default on Hubs,
  devices and apps, how an administrator lowers it for diagnosis (registry value or policy file,
  not on Android), and that every device and app onboards again after the update. Release signing
  stays ES384 until Azure Key Vault offers ML-DSA; the CNSA table, the roadmap and the limitations
  follow. FIPS 140-3 is still not claimed.
- **Docs:** the operator guide's *Security deep dive* now says how a primary Hub connects to your
  own certificate authority's EST server: TLS 1.3 (preferred, with AES-256-GCM), or TLS 1.2 with
  ECDHE key exchange and AEAD ciphers, offering ML-KEM-1024 and the hybrid ML-KEM groups first,
  then P-384, X25519 or P-256, with the server's certificate and host name verified. CBC,
  static-RSA and finite-field DHE suites are not offered, so the EST server must support one of
  these.

[Unreleased]: https://github.com/Quaternar/qaros/compare/v0.10.0...HEAD
