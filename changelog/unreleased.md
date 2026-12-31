# QAROS Unreleased: every change

Every change of this version in full. The summary, its highlights and one line per change, is in
[CHANGELOG.md](../CHANGELOG.md). Generated for every release candidate and release; only `Docs`
entries are written by hand, under `Unreleased` in `unreleased.md`.

## [Unreleased]

### Added

- **Docs:** the *Unity* guide's Installation section starts with the packages the QAROS setup
  installs in `C:\Program Files\Quaternar\QAROS\unity`: how to add them and that QAROS updates
  replace them. The Unity ZIP is the second way.
- **Docs:** a new *Move the Camera and Read the Scene* Visualizer tutorial
  (https://docs.quaternar.com/docs/dev/operator-guide/visualizer-tutorials/navigate-and-read-the-scene)
  covers Settings › Keybindings › **Mouse Navigation**: the schemes (Quaternar, Blender, Autodesk
  Fusion, Unity, VBS4 editor), orbiting and zooming around the point under the cursor and what
  happens without depth. It also covers the cursor readout strip under a receiver's view: colour,
  depth and world point under the cursor, and its copy menu.

### Changed

- **Docs:** the *Unity* guide's *The sample scene* section imports the sample from the Package
  Manager's **Samples** tab instead of opening it inside the package.
- **Docs:** the *Launcher configuration reference* no longer lists `Ogre` as a source app `type`:
  an entry of that retired kind is skipped with a warning, and Ogre applications stream through
  the Ogre library.
- **Docs:** the *Rendering streams* guide says CPU frame rows are tightly packed (a D16 row is
  2 bytes a pixel) instead of padded to at least 4 bytes a pixel.
- **Docs:** the web app adaptations *Library reference* says that `render-frame-core` 1.2
  acknowledges a tagged frame as tagged, so QAROS waits for the paint carrying the tag from the
  first request and a page that paints its own content is never streamed in place of the frame.
- **Docs:** the web app adaptations *Library reference* says which context `webgl-capture-context`
  1.1 takes as the page's own (the first on a canvas in the document; later contexts never replace
  it) and how a script names it with `state.canvas`.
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
- **Docs:** *Authoring a binding* describes the signer check of a runtime found through a named
  instance's record or `PATH` (intact Authenticode signature, signer key of the installed runtime
  or built in), how a Rust binding builds keys in, why Linux is not checked, and *Troubleshooting*
  lists the refusal message and what to do.

[Unreleased]: https://github.com/Quaternar/qaros/compare/v0.10.0...HEAD
