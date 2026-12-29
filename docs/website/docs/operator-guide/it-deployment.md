---
sidebar_position: 3.5
title: IT Deployment
description: Deploy QAROS to many Windows PCs - silent setup switches and exit codes, licence options, the update policy, Microsoft Intune, Configuration Manager and a private winget source.
---

# IT Deployment

This page is for administrators who install QAROS on many Windows PCs with a deployment tool. For a single PC, see [Installation](./installation.md).

## The setups

| Setup | Licence | Where you get it |
|---|---|---|
| `QAROS-Setup-<version>.exe` (QAROS) | one licence per PC: an activation code, or a licence file | the QAROS customer portal |
| `QAROS-Demo-Setup-<version>.exe` (QAROS Demo) | none: the demo refuses every licence option | the demo download page |

- There is one signed setup per release and flavor. The same file installs QAROS, updates an existing installation, and serves as the offline package.
- The setup installs per machine into `C:\Program Files\Quaternar\QAROS`. The folder is fixed, and `/D=` is ignored.
- It needs an administrator or SYSTEM, 64-bit Windows 10 2004 (build 19041) or newer, and no restart.
- Deployment tools usually run it as SYSTEM, so add `/AutostartAllUsers`. Without it, only the account that runs the setup gets QAROS at sign-in.

## Silent install

```powershell
& ".\QAROS-Setup-<version>.exe" /S /AutostartAllUsers /ACTIVATIONCODEFILE="C:\Deploy\activation-code.txt"
```

### Switches

Switches are not case-sensitive.

| Switch | Effect |
|---|---|
| `/S` | Silent. Accepts the QAROS licence agreement |
| `/AutostartAllUsers` | QAROS starts at sign-in for every user of the PC; later upgrades keep this |
| `/NoAutostart` | QAROS starts at sign-in for nobody. Each user can turn it on in the tray menu |
| `/NoStart` | The Hub is not started when the setup ends |
| `/NoFirewall` | No firewall rules are added. Devices on the LAN cannot connect; local source apps still work |
| `/AllowDowngrade` | An older setup may replace a newer installation. Without it, a silent setup exits 6 |
| `/ResetData` | Resets the installing account's QAROS data first |
| `/ANARI`, `/NoANARI` | Adds or removes the optional ANARI device (on by default; an upgrade keeps the previous choice) |
| `/OSPRay`, `/NoOSPRay` | Adds or removes the Intel OSPRay backend of the ANARI device, where the setup includes it. A silent setup installs it only with `/AcceptIntelTerms` |
| `/VisRTX`, `/NoVisRTX` | Adds or removes the NVIDIA VisRTX backend, where the setup includes it. A silent setup installs it only with `/AcceptNvidiaTerms` |
| `/AcceptIntelTerms`, `/AcceptNvidiaTerms` | Accepts that vendor's licence terms on behalf of the PC's users |
| `/PlatformTools`, `/NoPlatformTools` | Adds or removes Android platform-tools (adb), used to install headset players, where the setup includes it (on by default; an upgrade keeps an earlier "off") |
| `/NoHandover` | Interactive runs only. The setup installs itself instead of offering the update to the installed QAROS service. Silent setups never hand over |
| `/ACTIVATIONCODEFILE=`, `/LICENSEFILE=` | Licence options; see [Licence options](#licence-options). QAROS only |

- The QAROS service's updater uses `/SideBySide` and `/RollbackTo=`. Do not pass them yourself.
- An upgrade is the newer setup run over the installed one with the same switches. Data and settings are kept.

### Exit codes

| Code | Meaning | QAROS changed |
|---|---|---|
| 0 | Installed | yes |
| 1 | Cancelled | no |
| 2 | Aborted by an error in a storage or service step | possibly; run the setup again |
| 3 | An older per-user QAROS installation exists; uninstall it first | no |
| 4 | Windows version not supported | no |
| 5 | No administrator rights (the prompt was declined) | no |
| 6 | A newer QAROS is installed (`/AllowDowngrade` to install anyway) | no |
| 8 | The demo setup ran over QAROS; uninstall QAROS first | no |
| 9 | A running program holds QAROS files open (for example, a source app using the runtime); retry once it has ended | no |
| 10 | The Microsoft Visual C++ Redistributable failed its signature check or its install | no |
| 11 | QAROS is installed, but a licence option failed: QAROS runs unlicensed | yes |
| 12 | The demo setup was given a licence option | no |
| 13 | `/RollbackTo=` names a version this PC does not keep (updater only) | no |

- A setup run with a licence option writes its outcome to `QAROS-Setup-licence.log`, replacing the previous one, also when the licence was applied: in `%ProgramData%\Quaternar\Qaros` when it runs as SYSTEM (Intune, Configuration Manager), else in the running account's `%TEMP%`. See [The licence log](#the-licence-log).
- On the PC, `"C:\Program Files\Quaternar\QAROS\bin\qaros-license.exe" --status --json` prints the licence `state` (`valid` on a licensed PC).
- Run by a user account, the setup writes the programs that held files open (exit 9) to `QAROS-file-holders.log` in that account's `%TEMP%`. Run as SYSTEM, it keeps that file only for the run.

### Uninstall

```powershell
& "C:\Program Files\Quaternar\QAROS\uninstall.exe" /S
```

- The uninstaller is registered as the `QuietUninstallString` of the Add/Remove Programs entry `QAROS`.
- Without options it keeps all QAROS data: the licence, approved apps and paired devices are there for a later install ([Installation: Uninstall](./installation.md#uninstall)).
- `/PurgeData` also deletes the QAROS data but keeps this PC's licence and the machine key that protects it, so a reinstall is licensed as before. From QAROS 0.11.0 on; earlier uninstallers delete the licence with it.
- `/PurgeData /PurgeLicence` deletes everything, the licence included: use it to decommission a PC or hand it on. Only an exit code of 0 confirms that everything, the storage keys included, is gone. It does not release the licence: release it first (tray or customer portal) to use it on another PC.
- Both are read as whole switches in any letter case, each once; a switch with a value or suffix (`/PurgeLicence=false`) is refused.
- Exit codes: 9 a program holds QAROS files open; 15 deleting the data did not finish (see below); 16 the purge options were refused (`/PurgeLicence` without `/PurgeData`, repeated, malformed, or a quote that is not closed), nothing changed.
- Exit code 15 has two cases, which the uninstall log tells apart. Either the QAROS service could not delete its data: QAROS stays installed (some data may already be gone; with `/PurgeData` alone the licence data is kept), so run the uninstall again. Or a data folder stayed at the very end, after QAROS was removed: delete the folder the log names as an administrator, or install QAROS again and uninstall it with the same options.

```powershell
& "C:\Program Files\Quaternar\QAROS\uninstall.exe" /S /PurgeData /PurgeLicence
```

## Licence options

QAROS (not the demo) applies these after the install. The QAROS service is running by then, so the Hub starts licensed.

| Option | What the setup does |
|---|---|
| `/ACTIVATIONCODEFILE=<file>` | Activates this PC online with the activation code in the file (its full path). `qaros-license` reads the code itself; the setup never reads it and deletes the file afterwards, also when it refuses to run or is cancelled. Without internet, it writes `activation-request.txt` next to the setup and exits 11 |
| `/LICENSEFILE=<file>` | Imports a `.qaros-licence` file: a grant licence file, or a licence file the customer portal made for this PC |

- **One code, one PC.** An activation code is single use: it activates one PC, and a second PC with the same code is refused (exit 11).
  - Give each PC its own code, or activate each PC from the tray (**Licence and updates...**, **Licence** tab) after a deployment without a licence option.
  - A grant licence file installs on any number of PCs with `/LICENSEFILE=`.
- **Keep the code off command lines.**
  - Every local user can read a process's command line, and deployment tools log it, so the setup takes the code only as a file.
  - Give a copy of the code file made for that run: the setup deletes it.
  - The code never reaches another program's command line.
- **Values.**
  - A value runs up to the next ` /` switch, so a value with `/`, `+` or `=` needs no quotes.
  - Quote a path with spaces: `/LICENSEFILE="C:\My files\site.qaros-licence"`.
- **Network.** Online activation and update checks use HTTPS to `portal.quaternar.com` through the Windows proxy settings, with TLS checked against the Windows certificate store.
- **Without internet.**
  - Give `activation-request.txt` to your licence custodian, who uploads it in the customer portal, and load the licence file you get back: double-click it, or run `qaros-license --import <file>`. The request holds no secret.
  - Under a deployment tool, the setup's folder is the tool's cache, so the request file may be gone. Activate such PCs from the tray instead.
- **A reinstalled PC.** If Windows was reinstalled on an activated PC, the PC has a new QAROS key and the activation is refused. Move the licence to it with **Move licence** in the customer portal.
- **A failed option leaves QAROS installed and unlicensed** (exit 11). Fix the cause, then activate from the tray, or run the setup again with the option.

### The licence log

A setup run with a licence option writes `QAROS-Setup-licence.log`. Each run replaces the file, and it is written whether the licence was applied or not.

| The setup runs as | The file |
|---|---|
| SYSTEM (Intune, Configuration Manager, most deployment tools) | `%ProgramData%\Quaternar\Qaros\QAROS-Setup-licence.log`, usually `C:\ProgramData\Quaternar\Qaros\QAROS-Setup-licence.log`. Only SYSTEM and administrators can write that folder; users can read it |
| An administrator | `%TEMP%\QAROS-Setup-licence.log` of that account |

```text
QAROS <version> setup, 2026-12-15 10:04:05: licence options
step: activate
outcome: failed
errorCode: LicensingServiceUnreachable
message: <the reason qaros-license gave>
step: request
outcome: request-written
message: C:\Deploy\activation-request.txt written for the customer portal
result: not licensed, exit code 11
```

- There is one `step` per action: `import` (`/LICENSEFILE=`), `code-file` (checking and deleting the `/ACTIVATIONCODEFILE=` file), `activate`, and `request` (the activation request written without internet).
- `outcome` is `imported`, `activated`, `request-written` or `failed`; `not-deleted` when the code file could not be deleted (delete it by hand).
- `errorCode` and `message` are what `qaros-license` answered, for example a refused activation on a second PC. A step that failed before `qaros-license` ran (an unreadable code file) has only the setup's own `message`.
- The last line is `result: licensed`, or `result: not licensed, exit code 11`.
- The activation code is never written to the file.

## Update policy

The QAROS service checks for updates when it starts and every 24 hours. Any signed-in user can install an update with one click and no administrator prompt. An administrator sets the policy with REG_SZ values under:

```
HKLM\SOFTWARE\Policies\Quaternar\QAROS
```

| Value | Data | Effect |
|---|---|---|
| `UpdateMode` | not set (or `Default`, `NotConfigured`) | Checks run. Users install from the tray. Nothing installs on its own |
| | `CheckOnly` (or `check-only`) | The same, shown in the tray as set by your administrator |
| | `Automatic` | A release installs on its own once no headset or other target app is connected to the Hub and the Visualizer is closed |
| | `Disabled` | No checks. **Check now**, **Install** and **Install update from file** are refused, for administrators too. A setup you run or deploy still installs |
| `UpdateChannel` | `stable` or `rc` | The channel checked. Not set: the installed build's channel |

- The data is not case-sensitive; spaces around it are ignored.
- A `UpdateMode` QAROS does not know, or a value that is not a string, counts as `CheckOnly`, and the problem goes to the service log. A `UpdateChannel` it does not know is ignored and logged.
- The service reads the policy at every check and install, so a change needs no restart.
- An automatic install never starts while a headset streams. A user's **Install** asks first, because it restarts QAROS and ends any running stream.
- Going back to the previous version (`qaros-license --update rollback --json`) needs an administrator.
- QAROS ships no ADMX template. Set the values with Group Policy Preferences (a Registry item), a script of your deployment tool, or:

```powershell
reg add "HKLM\SOFTWARE\Policies\Quaternar\QAROS" /v UpdateMode /t REG_SZ /d CheckOnly /f
```

- Linux has no update policy. Updates there install through apt or a `.deb` you install, which you already control.

## Microsoft Intune

Deploy the setup as a **Windows app (Win32)**:

1. Package the setup with Microsoft's Win32 Content Prep Tool. Add a code file only for a single PC: one activation code activates one PC.
2. **Install command:** `QAROS-Setup-<version>.exe /S /AutostartAllUsers`, plus a licence option if you use one.
3. **Uninstall command:** `"C:\Program Files\Quaternar\QAROS\uninstall.exe" /S`.
4. **Install behavior:** System. **Device restart behavior:** no specific action (the setup needs no restart).
5. **Return codes:** add `9` as **Retry**. Leave every other code but `0` as **Failed**: `11` then shows the PCs that are installed but unlicensed.
6. **Requirements:** 64-bit, Windows 10 2004 or newer.
7. **Detection rule:** registry, key `HKLM\SOFTWARE\Quaternar\QAROS`, value `Version4`, version comparison **greater than or equal to** the release you deploy (`X.Y.Z.0`).
   - Use "greater than or equal". The QAROS service updates the PC on its own, and an "equals" rule would then see the app as missing.
   - The deployed older setup would then exit 6.
   - The value `Flavor` (`release` or `demo`) tells QAROS and QAROS Demo apart.

Set the update policy with a platform script or remediation that writes the registry values above.

## Configuration Manager

Create an **Application** with a **Script Installer** deployment type:

| Setting | Value |
|---|---|
| Installation program | `QAROS-Setup-<version>.exe /S /AutostartAllUsers` (plus a licence option) |
| Uninstall program | `"C:\Program Files\Quaternar\QAROS\uninstall.exe" /S` |
| Detection method | Registry, `HKEY_LOCAL_MACHINE\SOFTWARE\Quaternar\QAROS`, value `Version4`, data type Version, **greater than or equal to** the deployed release |
| Installation behavior | Install for system, whether or not a user is logged on |
| Return codes | add `9` as **Fast retry**; `11` stays **Failure** |

Set the update policy with a Group Policy or a configuration item that writes the registry values above.

## Private winget source

- QAROS (licensed) is not published to the public winget repository, and QAROS provides no winget manifest for it.
- For a private source, write the manifest yourself:
  - `InstallerType: nullsoft`, `Scope: machine`, `ElevationRequirement: elevatesSelf`;
  - silent switch `/S`, plus `/AutostartAllUsers` if you want it;
  - the SHA-256 of the setup you host.
- Put no activation code into a manifest: everyone who can read the source can read the code. Activate each PC from the tray, or use a grant licence file.
- Add/Remove Programs shows the version that is installed, also after the QAROS service has updated the PC, so `winget upgrade` sees the real state.

## See also

- [Installation](./installation.md): what the setup installs, ports, data folders
- [Maintenance & Updates](./maintenance-and-updates.md)
