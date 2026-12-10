# QAROS Changelog

Everything that changes what QAROS users build against or see: the C API and C# API (SDK), the
Unity packages, the visualizer, what the mixer renders, the device apps, and changed assumptions
such as coordinate systems, units, colours and defaults. Each entry names the surface it
applies to. **Breaking** lists what needs action on your side when updating.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). In 0.x a minor version is a feature
upgrade that tries hard not to break you; when it must, the change is under **Breaking** with the
step to take. Only the latest version is supported.

This file is the short version, for reading: per release its highlights, what needs action when
you update (**Breaking**), **Security**, then what was added, changed and fixed, grouped by area.
The same text is the release's tag, its GitHub release, the release notes page of the
documentation and the `CHANGELOG.md` in every package. Every change in full, with its migration
steps, is in the version's file under [`changelog/`](changelog/), linked from each section.

The files under `changelog/` are generated for every release candidate and release. Only `Docs`
entries (changes to this repository's documentation) are written by hand, under `Unreleased` in
`changelog/unreleased.md`. The short text of a release is written by hand when it is released.

## [Unreleased]

Every change in full: [changelog/unreleased.md](changelog/unreleased.md)

## [0.10.0] - 2026-12-10

Every change in full: [changelog/0.10.0.md](changelog/0.10.0.md)

### Highlights

- **Stream to more headsets:** Samsung Galaxy XR gets its own player, and SteamVR, Meta Link and PICO headsets work straight from the PC with no headset app.
- **Grow beyond one PC:** member hubs join several PCs into one session, and headsets keep streaming when a hub goes down.
- **Set up faster:** pair a headset over USB or a QR code, with Wi-Fi and anchoring in the same flow; apps on the hub's PC join with one approval.
- **Any 3D website in AR:** stream three.js scenes and Foxglove views from the browser, through adaptations that keep themselves up to date.
- **Your tools, one click away:** Blender, ParaView, ROS 2 RViz and Rerun install and launch from the Visualizer and stream right away.
- **Better in the headset:** move app volumes by their name tag, type on a virtual keyboard, and open the hand menu from either hand.
- **Secure by default:** keys stay encrypted under the PC's TPM, certificates renew themselves, and operator actions are signed and logged.
- **Build on more platforms:** the C API runs on Linux, QAROS installs on Ubuntu, and a Rust binding joins C, C# and Unity.

### Breaking

[Breaking in full](changelog/0.10.0.md#breaking)

#### Upgrading

- 0.10 does not mix with earlier versions: update every PC, app and headset of a session together, and keep PC clocks in sync (NTP).
- An upgrade from 0.9 starts clean: pair devices, approve apps, activate the licence and join member hubs again.
- QAROS installs only with the Windows setup, for all users, with the QAROS System Service; the ZIPs and the msixbundle are gone.
- The program is `qaros.exe` (was `qaros-hub-service.exe`), and it starts at sign-in only for the user who installed it.
- One hub per PC, and the licence covers every user of the PC.

#### Headsets

- Every player is **QAROS Player** under a new package ID: update headsets from the Devices tab, uninstall the old HoloLens player.
- Android headsets pair themselves (**Pair headset**, QR code or typed code) and are no longer invited by IP address.
- Android headsets stream with a per-model preset and depth (Quests: alpha band); change it in **Tools > Streamer**.
- Head pose is the centre between the eyes, and QR-anchored scenes are always level: rescan HoloLens anchors.

#### Hub and launcher

- Pairing codes appear only while the Visualizer shows one.
- *Connect to other hub* is now *Join hub*, which makes this hub a member hub.
- Source apps no longer restart after a hub restart or when they exit, unless **Restart when it exits** is on.
- Launcher config: `targetApps` takes device-catalog ids, `runtimeStorageRoot` must be absolute, API apps join by local enrollment.
- The MCP endpoint is on by default; turn it off in **Settings > General**.

#### Apps and SDK

- Apps join as a local app, a co-process or a member-hub grant; pairing codes and invite details for apps are gone.
- An API app QAROS starts no longer reads an invite from stdin, and `QAROS_RUNTIME_DIR` is no longer read.
- `qar_library_load` finds the installed QAROS itself: do not ship the runtime beside your app.
- Only operators and apps on the hub's PC can invite or stop target apps; Android headsets cannot be invited.
- Peers: new `Observer` category, identity fields on `PeerSpec`, a stable peer id per local app, 3 s before a lost peer is `Disconnected`.
- Streams: colour is sRGB and premultiplied, the depth near plane defaults to 10 cm, transfer plugins need ABI 9.
- Names: panel and app volume names are checked, media stream keys must be ASCII.
- Removed: `qar_runtime_destroy`, the C++ wrapper's rejoin and forget, and several C++ interfaces (see details).

#### Unity

- `QarMultiUserStreamingBehaviour` joins only as a local app; call `Join()` where you called `InitAndConnectAll()`.
- One binding-only Unity ZIP for both flavors; it loads the installed QAROS, so install QAROS first.
- `QarStreamTarget.DeviceType` is replaced by `Category`, `DeviceId`, `DeviceFamily` and `DeviceName`.

#### Blender, ANARI and web apps

- The Blender add-on needs Blender 4.5 or newer; lights stream as bright as Cycles renders them.
- ANARI renders at half resolution on OSPRay and Helide and tries VisGL first.
- Web app sources run at 30 fps unless the adaptation sets `RenderRate`; adaptations need `"_sv": 3`.
- Website panels get touch events from the hand; pages that drag on mouse events need Pointer events.

#### Deprecated, removal in 0.11.0

- Code onboarding, rejoin, forget and planned peer ids: join as a local app, co-process or member-hub grant.
- `AppState` in C, C#, Rust and Unity: use presence.

### Security

[Security in full](changelog/0.10.0.md#security)

- Keys, approvals, revocations and the licence are encrypted under a TPM-backed key and refused when edited or rolled back.
- Local apps enrol through the QAROS System Service, so no other program can pose as the hub or as an app.
- Only the session's primary hub holds the hub certificate and authors shared state; member hubs and devices only propose.
- Operator actions need a signed operator role, and only an administrator can control the System Service.
- Certificate lifetimes are capped, pairing is rate-limited, and secrets are wiped from memory after use.
- Source apps cannot launch scripts or command interpreters, and the MCP server refuses requests from web pages.

### Added

[Added in full](changelog/0.10.0.md#added)

#### Headsets and devices

- QAROS Player for Android XR (Samsung Galaxy XR), with passthrough.
- PC headsets on SteamVR, Meta Link or PICO, through `qar-openxr-generic`, without a player.
- The Visualizer installs and pairs players over USB (Quest, METALENSE, Android XR) and HoloLens 2 by an install QR code.
- Device setup includes Wi-Fi and ends with anchoring at the room's QR code.
- Headsets keep streaming through another hub when theirs goes down, and report their exact model.

#### Hubs and sessions

- Member hubs: join a hub on another PC, confirmed by a matching 6-digit code.
- Apps on the hub's PC join after a one-time approval; certificates renew online.
- Rooms: create rooms, set their offset and assign devices.
- An audit log of enrolments, certificates and operator actions.
- **New session...** and **Reset to a new install...** in the Visualizer and the tray.
- The organisation's own CA can sign the hub's certificates (EST).

#### Visualizer

- MCP endpoint for driving receivers, streams, panels and screenshots from agents and tools.
- Mouse navigation schemes (Quaternar, Blender, Fusion, Unity, VBS4) and direct manipulation in the Texture Grid.
- Stream Graph shows link RTT, loss and path; the top bar shows NVIDIA GPU health.
- Camera paths, receiver recordings to MP4, and in-place renaming of receivers.
- `qaros://` links open Pair Headset, Room Origin or device setup from any app or page.

#### Web apps

- Websites as sources in Source Applications, with Foxglove and three.js examples ready to use.
- Adaptations are signed, update themselves, move between PCs as `.qarapp` packages and can serve AR panels.

#### Source apps

- Sources tiles that install and launch Blender, ParaView, ROS 2 RViz and Rerun.
- Blender add-on: GUI panel, selection, fit to volume, materials, textures and USD shapes.
- ANARI device: placement, render rate, selection outlines and target choice.

#### In the headset

- Website panels: virtual keyboard and app-served pages.
- App volumes: move by the name tag, resize each side, status label while there is no picture.
- The hand menu opens from either hand, and other users' hand rays are visible.

#### SDK and bindings

- Local-app onboarding, member hubs, session lifecycle events and online certificate renewal.
- Peer identity and presence, served GUI panels, and panel renaming.
- Free-running render senders, alpha mode, more depth formats and sessions without a graphics device.
- `qar_runtime_info`, and functions a runtime lacks return `NOT_IMPLEMENTED` instead of failing the load.
- The C API on Linux, and a Rust binding.

#### Unity

- Target picker in the game view, and target presence.
- `QarSession.Current` to create GUI panels and serve panel pages.

#### Packaging

- Ubuntu 24.04 and 26.04 packages from the Quaternar APT repository.
- In-place upgrades, a licence for the release flavor, optional OSPRay and VisRTX backends.
- Every shipped binary is signed; the setup includes the web app adaptations and the adaptation kit.

#### Documentation

- Supported Apps guides (Blender, Rerun, TerraExplorer, RViz2), Web App Adaptations, Unity, Compatibility and Rust.
- Pair a Headset, onboarding modes, render loops, `qaros://` links and served GUI panels.

### Changed

[Changed in full](changelog/0.10.0.md#changed)

#### Visualizer

- Renamed **Hub Display**, with a sidebar of groups and tabs; Session opens on Devices.
- Devices, App Volumes, GUI Panels and Cameras are lists with actions; Source Applications has search, filter and sort.
- Pairing codes live 60 s and renew while shown; HoloLens is invited under **HoloLens (legacy)**.
- **Frame rate** setting; much less CPU while idle or minimized, and a covered window redraws once a second.

#### In the headset

- Website panels are rendered by Chromium (CEF).
- Edges the mixer draws are anti-aliased (2x MSAA), and small stream panels no longer shimmer.
- Gestures move content only on purpose, two-hand scale has no limit, the box outline shows only near the hand.

#### Headsets

- Android player: Android 12 or newer, poses sent straight to each PC, one UDP port for video, anchoring only to the scene origin code.
- Paired headsets get 30-day certificates and rejoin after up to 37 days off.

#### SDK

- `qar_session_kill_target_app` stops any target app and returns 3103 when this hub cannot.
- Sessions follow their hub's rotations in place, and links use BBR on lossy Wi-Fi.
- Apps stream their Info logs to listening peers (`QAR_NETWORK_LOGS=0` turns it off).

#### Runtime and packaging

- The Blender add-on is released separately in `qaros-blender`; VisRTX and OSPRay stream matte materials, VisGL physically based ones.
- Players have their own versions, so a new QAROS no longer offers every headset an update.
- Builds between releases are versioned `X.Y.Z-<commits>+<sha>`.
- Website panels update certificate data from Google: allow `update.googleapis.com` and `*.gvt1.com`.

### Fixed

[Fixed in full](changelog/0.10.0.md#fixed)

- **Streaming:** streams recover from reconnects, hub restarts and sleep; senders and receivers no longer stall or wait forever.
- **Stability:** fewer crashes at exit, on cancel, on GPU loss and in the mixer with several sources; GPU loss is reported with a dump.
- **Shared state:** panels, volumes and rooms survive hub restarts, each app volume gets its source back after a mixer restart, and changes land at once.
- **Headsets:** correct passthrough colours on Quest, steadier thin objects, no Wi-Fi power-save stutter, faster reconnects.
- **Visualizer:** receivers no longer hang when starting, stereo windows keep their display, settings saves retry.
- **Web apps:** thin lines, `<select>` lists, dialogs and click positions work.
- **Runtime:** the idle launcher uses no CPU, hub storage no longer grows by the minute, OpenXR apps stream at their own rate.
- **Unity:** no access violation when leaving play mode.

## [0.9.0] - 2026-10-12

Every change in full: [changelog/0.9.0.md](changelog/0.9.0.md)

[Unreleased]: https://github.com/Quaternar/qaros/compare/v0.10.0...HEAD
[0.10.0]: https://github.com/Quaternar/qaros/compare/v0.9.0...v0.10.0
[0.9.0]: https://github.com/Quaternar/qaros/releases/tag/v0.9.0
