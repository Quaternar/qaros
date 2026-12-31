---
sidebar_position: 2
title: Quick Start
description: Create a web app adaptation from a template, check it, test it, package it as a .qarapp and verify the running source with the qaros-adaptation command line tool.
---

# Quick Start

`qaros-adaptation` is a Python 3 tool (standard library only) in the kit's `tools/` folder. Node.js
is needed only for `test`.

| From | Run |
|---|---|
| An install | `python -I "<install>/share/qaros/adaptation-kit/tools/qaros-adaptation.py" <command> ...` |
| The `qaros` repository | `python -I adaptation-kit/tools/qaros-adaptation.py <command> ...` |

- The kit is the folder the tool is in. `--kit <dir>` (before or after the command) or the
  `QAROS_ADAPTATION_KIT` environment variable picks another, for instance the kit of the oldest
  QAROS you support.
- Below, `qaros-adaptation` stands for the full command.
- A coding agent can do the authoring in the Visualizer for you:
  [Develop with AI agents](develop-with-ai-agents.md).

```mermaid
flowchart LR
    I["1 init"] --> E["edit scripts<br/>and profile.json"]
    E --> C["2 check"]
    C -- "errors" --> E
    C --> T["3 test"]
    T -- "fails" --> E
    T --> P["4 package"]
    P --> M["import in the Visualizer"]
    M --> V["5 verify"]
    V -- "coverage too low" --> E
    V --> D["share the .qarapp"]
```

## 1. Create

```
qaros-adaptation init threejs my-viewer --address "https://example.com/viewer/*"
```

| Template | For | Yours to write |
|---|---|---|
| `threejs` | a three.js page, `WebGLRenderer` or `WebGPURenderer` | `scripts/scene-selection.js`, only when the default scene or renderer choice is wrong |
| `webgl` | a raw WebGL2 page (no engine) | `scripts/render-frame.js`: draw the page's scene with a given camera |
| `webgpu` | a raw WebGPU page that exposes its device and draw function | `scripts/app-bridge.js`: the page's device, camera and draw entry point |
| `webgpu-redirect` | a WebGPU page with its own render loop that exposes nothing | `scripts/site-camera.js`: the page's camera buffer and its layout |

- `init` asks in a terminal for what is missing: `--name`, `--address`, `--engine`,
  `--display-name`, `--id`. Give the adaptation a reverse-DNS `--id` you own.
- The new folder holds `profile.json`, `scripts/`, `test/` and a README naming each script.

## 2. Check

```
qaros-adaptation check my-viewer
```

- **Errors:** `profile.json` against the schema, every `Library` present in the kit, each library
  after the libraries it needs, every script file present; a source folder carrying `Files` or `Signature` that no longer match is refused (`package` writes them).
- **Warnings:** the known pitfalls listed in [common mistakes](recipes.md#8-common-mistakes).
  `--ignore <code>` skips one; `--strict` fails on warnings too.

Example output:

```
my-viewer: warning: [iframe] AddressPattern 'https://example.com/gallery/*' matches index or gallery pages; ...
my-viewer: 0 errors, 1 warnings
```

## 3. Test

```
qaros-adaptation test my-viewer
```

Runs the adaptation's `test/*.test.mjs` and the kit's own tests of every library it uses, with
`node --test`. `--no-kit-tests` runs only yours.

## 4. Package

```
qaros-adaptation package my-viewer --out dist
qaros-adaptation package my-viewer --out dist --sign key.pem --signer "Example Ltd"
```

- Writes `<id>-<version>.qarapp`: the folder, a manifest of every file's SHA-256, and with
  `--sign` an ES384 signature (ECDSA P-384 over SHA-384). The package is verified the way QAROS
  imports it. Signing modes and keys: [Sign a package](#sign-a-package).
- `Library` references stay references. `__PAGE_REGION_WIDTH__` / `__PAGE_REGION_HEIGHT__` in your
  own scripts are replaced from `PageRegion`.
- `--unpacked` writes the folder instead; `--version` sets `Version`.
- Import it in the Visualizer: Source Applications, **+**, **Import app package**
  ([Importing a web app package](../../operator-guide/source-applications.md#importing-a-web-app-package)).
  An unsigned package or one from a publisher the hub does not trust asks first.

![The Add source app dialog with the Import app package card](../../img/web-app-adaptations/import-app-package.png)

### Sign a package

QAROS accepts `ES384` (ECDSA P-384 / SHA-384) and `ML-DSA-87` signatures. ECDSA P-256 keys and
signatures are refused. Signing needs the Python package `cryptography`, 47 or newer:

```
python -m pip install "cryptography>=47"
```

**With a key file** (your own key; keep it out of the repository):

```
python <kit>/tools/qaros_adaptation/qarapp.py keygen key.pem key.pub.pem
qaros-adaptation package my-viewer --out dist --sign key.pem --signer "Example Ltd"
```

- `keygen` writes a P-384 key (PKCS #8) and its public half, and prints the key id.
  `keygen key.pem key.pub.pem --alg ml-dsa-87` writes an ML-DSA-87 key instead.
- Give the public half (`key.pub.pem`) to the hub operators who should trust you, or to Quaternar
  for a publisher certificate.

**With a key in Azure Key Vault** (the key never leaves the vault):

```
az keyvault key create --vault-name <vault> --name <key> --kty EC-HSM --curve P-384 --ops sign verify
az keyvault key download --vault-name <vault> --name <key> --encoding PEM --file key.pub.pem
qaros-adaptation package my-viewer --out dist --key-vault <vault> --key-name <key> --public-key key.pub.pem --signer "Example Ltd"
```

- The kit hands the vault only the SHA-384 digest (`az keyvault key sign --algorithm ES384`) and
  stores its answer in the package. Sign in first with `az login`.
- Azure Key Vault has no ML-DSA keys yet: ML-DSA-87 signatures come from key files only.

## 5. Verify

With the adaptation running as a web app source, in a Visualizer in Developer mode with its MCP
endpoint enabled:

```
qaros-adaptation verify my-viewer --address "https://example.com/viewer/"
```

- Reads the streamed atlas and reports depth coverage of the coloured pixels, the thin-line check,
  alpha coverage and the depth pack. It exits non-zero when a coverage is too low.

Example output (one user, two eyes):

```
depth pack readback OK: ...
target 1 left: 1840 coloured blocks, depth 100.00%, thin 100.00% of 212
target 1 right: 1838 coloured blocks, depth 100.00%, thin 100.00% of 210
```

- `--instance <id>` picks a source; `--host` / `--port` the Visualizer's MCP endpoint.

## Pin a library

```
qaros-adaptation pin my-viewer threejs-render-frame@1
```

- Replaces the `Library` reference with a copy at `scripts/threejs-render-frame@1.js`, named as the
  script's `File`. Its header shows the exact version.
- A pinned copy gets no fixes from QAROS updates: pin only a version you verified, and re-pin after
  testing a newer one.

## Before you share it

To offer it to every QAROS user, see [Contribute an adaptation](contribute-an-adaptation.md).


- `AddressPattern` matches the site's pages and nothing more.
- `check` and `test` pass against the kit of the oldest QAROS you support (`--kit`).
- `RenderRate`, `RenderScale` and `AppScale` are set on purpose ([recipes](recipes.md)).
- Tested with one, two and four users, and the page still works in the preview while streaming.
- `Version` raised for every change you hand out: importing the same version changes nothing, and an
  older one asks first.
