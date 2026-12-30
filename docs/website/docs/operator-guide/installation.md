---
sidebar_position: 3
title: Installation
description: Install QAROS on a Windows PC with the per-machine installer - what it installs, firewall, upgrade, uninstall - and where its data lives.
---

# Installation

QAROS is installed on Windows by one signed installer, **per machine**: it needs an administrator once and serves every user of the PC. Every source app on the PC loads the QAROS runtime from this installation; none ships its own copy.

## What ships

| Artifact | For whom | Contents |
|---|---|---|
| **Installer** (`QAROS-Setup-<version>.exe`, demo: `QAROS-Demo-Setup-<version>.exe`) | every QAROS PC | the Hub (tray, launcher, Visualizer), the runtime and C API library, the `qar-vulkan-source` example app, the C API header, the device player apps |
| **Unity ZIP** (`QAROS Unity <version>.zip`) | Unity developers | the [Unity packages](/docs/developer-guide/unity) and `devices/` |
| **C# NuGet** (`Quaternar.Qaros`) | .NET developers | the C# binding; it loads the installed runtime, release or demo |

Each release comes in two flavors, release and demo. One PC holds one QAROS installation in one flavor.

## Install

1. Run `QAROS-Setup-<version>.exe` (demo: `QAROS-Demo-Setup-<version>.exe`) and accept the Windows administrator (UAC) prompt.
   :::note Preview builds
   Preview builds are signed with a temporary Quaternar certificate that Windows does not know yet. SmartScreen shows "Windows protected your PC": choose **More info**, then **Run anyway**. The UAC prompt shows an unverified publisher. Releases signed with the final certificate show neither.
   :::
2. When the setup finishes, QAROS is running for every signed-in user: its icon is in the notification area. If it is not, start **QAROS** from the Start menu.
3. Left-click the tray icon to open the Visualizer. Continue with [Running the Hub](/docs/operator-guide/running-the-hub).

Silent install, from an elevated PowerShell:

```powershell
& ".\QAROS-Setup-<version>.exe" /S
```

| Option | Effect |
|---|---|
| `/S` | silent; accepts the QAROS licence |
| `/NoFirewall` | adds no firewall rules: devices on the LAN cannot connect, local source apps still work |
| `/NoAutostart` | QAROS does not start at sign-in for anyone (it still starts once when the setup finishes); each user can still turn it on in the tray menu |
| `/AutostartAllUsers` | QAROS starts at sign-in for every user of the PC, not only for the account that runs the setup; later upgrades keep it. Use it for a silent install run as SYSTEM or by another account |
| `/AllowDowngrade` | lets an older setup replace a newer installation (silent setups refuse otherwise) |
| `/ANARI`, `/NoANARI` | adds or removes the optional ANARI device; without either an upgrade keeps the previous choice |

These are the common options. Every switch, the exit codes, the licence options (`/ACTIVATIONCODEFILE=`, `/LICENSEFILE=`), the update policy and deployment with Intune, Configuration Manager or winget are in [IT Deployment](./it-deployment.md).

## Demo and licensed QAROS

| | QAROS Demo (`QAROS-Demo-Setup-<version>.exe`) | QAROS (`QAROS-Setup-<version>.exe`) |
|---|---|---|
| Licence | none | one licence per PC; unlicensed, the Hub renders but takes no invites and onboards no device |
| Viewers | at most 2 at a time: two Visualizer receivers, or one receiver and one headset | no demo limit |
| Observer (the Camera Sources panel) and camera sources (ZED camera, test camera) | not included: no panel, no camera apps | included |
| Multi-GPU transfer (CUDA) | not included | included |

- A third viewer, or a second headset, is refused with "The demo runs 2 targets at a time. Disconnect one to connect another." Source apps, Hubs and web app sources do not count.
- The parts the demo leaves out are not in its files at all, not switched off. Files copied from a QAROS installation into a demo are refused: a demo program does not load them, and a QAROS program among demo files does not start.
- The demo setup refuses licence options (exit code 12). To move from the demo to QAROS, run the QAROS setup (or use **Enter activation code** in the demo's tray) and activate.

## What the installer does

| What | Where |
|---|---|
| Program files: `bin\` (Hub processes, runtime, C API library, `qar-vulkan-source.exe`), `include\` (C API header), `devices\` (player apps) | `C:\Program Files\Quaternar\QAROS` (read-only for users) |
| Windows service `QAROS.SystemService` (`qaros-system-service.exe`) | runs as a service |
| Firewall rules for every QAROS executable, TCP and UDP, in and out, on the QAROS ports below (`/NoFirewall` skips them) | Windows Defender Firewall, all network profiles |
| Runtime location for apps: value `InstallFolder` | `HKLM\SOFTWARE\Quaternar\QAROS` |
| QAROS tray (`qaros.exe`) starting at sign-in, for the user who runs the setup (finish page: **Start QAROS when I sign in**). Each user turns it on or off for themselves with **Start QAROS at login** in the tray menu; an "off" stays off across sign-ins, upgrades and reinstalls | `HKCU\...\Run\QAROS` of that user |
| Optionally, the tray starting at sign-in for every user (finish page: **Start QAROS when anyone signs in to this PC**, or `/AutostartAllUsers`); a user who turned it off in the tray stays off | `HKLM\...\Run\QAROS` |
| Start menu shortcut, Add/Remove Programs entry, signed uninstaller | |

The Hub processes (tray, launcher, Visualizer) run in the signed-in user's session, not as the service.

### Ports

| Ports | Use |
|---|---|
| UDP multicast `239.77.77.77:7445` | discovery beacon |
| one TCP port from 19120-19199 | discovery requests and code pairing: the Hub claims its onboarding port from this range, so a rule for TCP 7445 alone does not let a device pair |
| TCP 19120-19200 | session traffic, mutual TLS (router and peer links) |
| one TCP port from 7448-7460 | the Visualizer's HoloLens install page, plain HTTP, only while its install code is shown ([HoloLens 2](/docs/operator-guide/player-installation-to-device/hololens-2#install-from-the-visualizer)) |
| one UDP and one TCP port from 7461-7499 per streaming Android headset (Quest, MetaLens) | head poses and WebRTC signalling, sent by the headset to this PC |
| 7440-7499, 19120-19199 TCP + UDP | what the firewall rules open for each QAROS executable |

Details: [Networking and Federation](/docs/operator-guide/networking-and-federation). If the firewall step fails, the setup warns that LAN devices cannot connect; local source apps still work.

## Where data and logs live

Program files and data are kept apart. Data survives upgrades and uninstall.

| Folder | Holds |
|---|---|
| `%LOCALAPPDATA%\Quaternar\Qaros` | per user: the Hub's CA certificates, Hub and session state, the identities of apps the user runs, logs, settings, the editable launcher configuration `qar-runtime-launcher.jsonc` |
| `%ProgramData%\Quaternar\Qaros` | per machine: service state, and in `secure\` the Hub's secrets (CA keys, Hub identity, approved local apps), one partition per Windows user, and the licence once for the whole PC, encrypted under a machine key only the QAROS service can use ([Security Deep Dive](./security-deep-dive.md#what-is-stored-where)) |
| `QAR_APP_DATA_ROOT` environment variable | overrides the per-user folder |

Logs are kept apart from the data, under the **log root** `%TEMP%\quaternar\logs` (with `QAR_APP_DATA_ROOT` set: that folder). On Linux the log root is `~/.local/state/quaternar/logs` (`$XDG_STATE_HOME/quaternar/logs` when that variable is set), private to the user, so every user of the PC has their own; a log folder that is a link or belongs to another user is refused, and the tray says why.

| Logs of | Folder |
|---|---|
| Tray (`qaros`), including the launcher's console output | `<log root>\qaros-hub-service`; launcher crash dumps in its `crashes` subfolder |
| Launcher and every process it starts (Visualizer, source apps, mixer) | `<log root>\qar-launcher-default\<session-id>`, emptied when the Hub starts |

- Deleting the per-user data folder resets the Hub: devices must onboard again and local apps must be approved again.
- The Visualizer keeps its settings and window layout (`imgui.ini`) under `<data folder>\streaming-viz`.
- Copy the log folder **before** restarting the Hub if you need it.
- `logFolder` in the [launcher configuration](/docs/operator-guide/launcher-config-reference#paths) moves the launcher logs.

## Upgrade

Run the newer `QAROS-Setup-<version>.exe`. It asks the running Hub to exit and replaces the program files. Start QAROS from the Start menu if it is not running afterwards.

- Approved local apps, the session and paired devices are kept: approved apps join without a new prompt. Exception: the first update to encrypted storage starts the Hub with a new CA, so devices pair again, apps are approved again and the licence is activated again once ([Maintenance & Updates](./maintenance-and-updates.md#updating-to-encrypted-storage)).
- Installing the **demo** over a **release** installation deletes the QAROS data first (a demo never runs on release data). Demo to release keeps it.
- Source apps need no change: they load the runtime from the installation. A running one holds the runtime open: the setup lists such programs and waits until you close them (**Retry**), or leaves QAROS as it is (**Cancel**). The same applies to uninstalling.

## Uninstall

**Settings > Apps > Installed apps > QAROS > Uninstall**, or silently from an elevated PowerShell:

```powershell
& "C:\Program Files\Quaternar\QAROS\uninstall.exe" /S
```

It removes the program files, the service, the firewall rules, the registry key, the autostart entry and the shortcuts. First it asks what else to delete, with two boxes: **Also delete the QAROS data** and, only together with it, **Also remove this PC's QAROS licence** (off by default; it asks once more before it removes the licence). Silently, `/PurgeData` ticks the first box and `/PurgeData /PurgeLicence` both:

| Choice | What happens |
|---|---|
| Keep (default) | Both data folders stay, including the Hub's protected secrets and the machine key that encrypts them. Installing QAROS again finds approved apps, paired devices and the licence as before. |
| Delete the data (`/PurgeData`) | The QAROS service deletes approved apps, paired devices, the Hub's certificates and keys and sessions, the uninstaller deletes logs, settings and your `%LOCALAPPDATA%\Quaternar\Qaros`. This PC's licence (with its activation and release history), the update records and the machine key stay in `%ProgramData%\Quaternar\Qaros\secure`, so QAROS installed again is licensed as before. Because the machine key stays, a copy of the old secrets made before the uninstall could still be decrypted on this PC. On a PC that never had a licence or update records, nothing needs keeping and the protected data and its keys are erased in full; the uninstall log says which happened. |
| Delete the data and the licence (`/PurgeData /PurgeLicence`) | Everything above, the licence and every machine key included: the QAROS service deletes the machine keys first, and the uninstaller removes `%ProgramData%\Quaternar\Qaros`. Once the uninstall has finished with exit code 0, a copy of the old secrets can no longer be decrypted. Use this before a PC is handed on or retired. |

- Other Windows users' `%LOCALAPPDATA%` folders stay in every case.
- The uninstaller does not release the licence. To use it on another PC, release it first (in the tray, or in the customer portal), then uninstall.
- `/PurgeData` and `/PurgeLicence` are read as whole switches, in any letter case, each once. `/PurgeLicence` without `/PurgeData`, a repeated one, or any other switch that starts with `/Purge` (such as `/PurgeLicence=false`) is refused with exit code 16, and nothing is changed.
- If the QAROS service cannot delete its part of the data (for example, it does not respond, or a storage key cannot be deleted), the uninstall stops before the service and the program are removed (exit code 15): QAROS stays installed. Some data may already be gone. With `/PurgeData` alone, the licence data is kept; with `/PurgeLicence`, the log names what may remain (protected data, storage keys). Run the uninstall again.
- If a data folder cannot be deleted at the very end, QAROS itself is already removed: the uninstall names the folder in its log and ends with exit code 15, and running it again is not possible. Delete the named folder as an administrator; for `%ProgramData%\Quaternar\Qaros` after `/PurgeLicence`, install QAROS again and uninstall it with `/PurgeData /PurgeLicence`.
- Uninstallers of QAROS before 0.11.0 delete the licence with `/PurgeData` and ignore `/PurgeLicence`.
- On Linux, `sudo apt purge qaros` deletes the QAROS data and keeps this PC's licence the same way. To remove the licence too, answer the purge's question with Yes, or set the answer first: `echo "qaros qaros/purge-licence boolean true" | sudo debconf-set-selections`.

```powershell
& "C:\Program Files\Quaternar\QAROS\uninstall.exe" /S /PurgeData                # keeps the licence
& "C:\Program Files\Quaternar\QAROS\uninstall.exe" /S /PurgeData /PurgeLicence  # removes everything
```

## Player apps on devices

The device player apps are in `C:\Program Files\Quaternar\QAROS\devices\`:

| File | Device |
|---|---|
| `android/QAROS Player Quest <version>.apk` | Meta Quest |
| `android/QAROS Player MetaLens <version>.apk` | P&C Solutions METALENSE 2 |
| `hololens/QAROS Player HoloLens <version>.msix` (+ `.cer`, `Dependencies/`) | HoloLens 2 |

Install them with [Player Installation to Device](/docs/operator-guide/player-installation-to-device).

## For developers: the SDK repository

This repository (`qaros`) holds the C API header (`qar-streaming-c/include/qar_streaming.h`), compiled examples and this documentation. It needs no runtime download: examples load the installed QAROS with `qar_library_load(NULL)`. Start with [Developer Guide: Getting Started](/docs/developer-guide/getting-started).

## See also

- [System Requirements](/docs/operator-guide/system-requirements)
- [Maintenance and Updates](/docs/operator-guide/maintenance-and-updates): C API compatibility, backups
