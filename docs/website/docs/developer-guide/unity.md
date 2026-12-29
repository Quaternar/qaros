---
sidebar_position: 11
title: Unity
description: Install the QAROS Unity packages, onboard a Unity app with the Hub, stream a scene to one or more end users, and use MRTK 3 with QAROS hands.
---

# Unity

QAROS ships two Unity packages that stream a Unity scene to AR/VR devices. They carry the
[C# binding](/docs/developer-guide/language-bindings), not the native runtime: the Editor and every
player load the runtime of the QAROS installed on the PC, like any other source app.

| Package | Folder | Install when | Depends on |
|---|---|---|---|
| `com.quaternar.streaming` | `QarStreaming` | Always | Unity Input System `1.7.0`, Unity UI `1.0.0` |
| `com.quaternar.streaming.mrtk` | `QarStreamingMRTK` | Only in MRTK 3 projects | `com.quaternar.streaming`, Unity Input System `1.7.0`, XR Core Utils `2.2.3`, MRTK Core `4.0.0-pre.1`, MRTK Input `4.0.0-pre.1`, MRTK UX Core `4.0.0-pre.1`, MRTK Standard Assets `3.1.0` |

- **`QarStreaming`** is the integration: the `QarStreaming` and `QarDevice` prefabs, stereo
  camera capture for the built-in render pipeline and URP, a sample scene to import and the C# binding in
  `lib/windows-x64`.
- **`QarStreamingMRTK`** extends it, never replaces it: an MRTK XR rig prefab, MRTK
  profile and configuration assets, QAROS hands as an MRTK hand subsystem, the QAROS head pose
  driving the `XROrigin`, and an MRTK sample scene.

## Requirements

- Unity **2022.3** or newer. Tested with 2022.3 and 6000.4.
- **Windows x64.** The QAROS runtime is built for Windows x64 only.
- **Direct3D 11 or Vulkan.** In *Project Settings > Player > Other Settings*, turn off **Auto
  Graphics API for Windows** and put Direct3D11 or Vulkan first in the list. Direct3D 12 and
  OpenGL are not supported. See [Graphics APIs](#graphics-apis) for how the two differ.
- The built-in render pipeline or URP.
- **QAROS installed** on the PC, release or demo (see [Installation](/docs/operator-guide/installation)).
  The app loads its runtime, joins its Hub and streams to the target apps in its session. Without
  it, joining fails with "QAROS Hub is not installed on this PC", in the Inspector and the in-game
  target list; in the Editor a dialog also offers to open the installation guide.

## Installation

### From the QAROS installation

The QAROS setup installs both packages with QAROS (section *Unity packages*, on by default), in
`C:\Program Files\Quaternar\QAROS\unity`:

- `com.quaternar.streaming`
- `com.quaternar.streaming.mrtk`

Add them from there, as below (*Add package from disk...* or the manifest file), base package
first. Every QAROS update replaces them, so the project always uses the packages of the QAROS
installed on the PC; Unity recompiles the project after the update. The folder is read-only:
Unity reads the packages there and writes nothing into it. Close the Unity Editor before you
update or uninstall QAROS; the setup lists it among the programs that hold QAROS files.

```json
{
  "dependencies": {
    "com.quaternar.streaming": "file:C:/Program Files/Quaternar/QAROS/unity/com.quaternar.streaming",
    "com.quaternar.streaming.mrtk": "file:C:/Program Files/Quaternar/QAROS/unity/com.quaternar.streaming.mrtk"
  }
}
```

### From the Unity ZIP

The Unity ZIP (`QAROS Unity <version>.zip`, see [Installation](/docs/operator-guide/installation))
holds both packages, ready to install, plus a short `INSTALL.md` and the `CHANGELOG.md`. Use it to
keep a project on packages of its own, apart from QAROS updates.

1. Unzip it to a location you keep. A package added from disk is referenced, not copied:
   moving or deleting the folder breaks the project.
2. MRTK 3 projects only: install the MRTK packages first (see [MRTK 3](#mrtk-3)).
3. Add the packages in this order. Unity cannot resolve `QarStreamingMRTK`'s dependency on a
   local package by itself, so the base package must already be there.
   1. `QarStreaming/package.json`
   2. `QarStreamingMRTK/package.json`, only if the project uses MRTK 3

#### With the Package Manager

1. Open your Unity project.
2. Open *Window > Package Manager*.
3. Press **+** and choose **Add package from disk...**.
4. Select the package's `package.json`.

#### With the manifest file

Alternatively, add the packages to the project's `Packages/manifest.json`. The paths are relative
to that file. With the unzipped folder next to the Unity project:

```json
{
  "dependencies": {
    "com.quaternar.streaming": "file:../../QAROS-Unity-<version>/QarStreaming",
    "com.quaternar.streaming.mrtk": "file:../../QAROS-Unity-<version>/QarStreamingMRTK"
  }
}
```

### Release and demo

One `QAROS Unity <version>.zip` serves both flavors: the packages load whichever QAROS is installed
on the PC, release or demo. Switching flavors means installing the other QAROS, not changing the
packages.

## The sample scene

In **Window > Package Manager** select **QAROS Streaming**, open its **Samples** tab and click
**Import** next to **Sample Scene**. Unity copies it into `Assets/Samples/QAROS Streaming/<version>/Sample Scene`;
open `QarSampleScene` from there. It is a copy: a later package update does not change it, so
import it again for the new version's sample. It has one `QarStreaming`
prefab and a **Connect** button that calls `QarMultiUserStreamingBehaviour.Join`.

1. Start QAROS on this machine, and a target: a headset player, or a Visualizer receiver.
2. Enter Play mode. The app joins the Hub on this PC as a local app; the first time, click
   **Allow** in the QAROS approval prompt.
3. The scene streams to every reachable target. The target list shows in the game view and in the
   `QarStreaming` Inspector.

## Prefabs

| Prefab | Role | Contains |
|---|---|---|
| `QarStreaming` | The streaming coordinator, one per scene | `QarMultiUserStreamingBehaviour` (onboarding, which targets to stream to, render and gesture settings, the device prefab, and runtime settings such as `EnableMixer`) and `QarTargetPickerOverlay` (the in-game target list) |
| `QarDevice` | One target's view | `QarDeviceBehaviour`, a left-eye and a right-eye camera, and optional hand and head visualizers |

`QarMultiUserStreamingBehaviour` creates a child `QarDevice` for each target it streams to, named
after the target, and destroys it when streaming to that target stops.

## Onboarding

The app joins the Hub's session once; every target is streamed to through that session. The
general flow is in [Onboarding and Sessions](/docs/developer-guide/onboarding-and-sessions); in
Unity it is driven by **Onboarding** on `QarMultiUserStreamingBehaviour`.

The app joins the Hub on this PC as a local app, with no code. The first time, QAROS asks the
user to allow the app (the Unity Editor once for every project opened in it); later starts join
silently. Nothing is saved, so every start joins the same way.

- An app QAROS launched joins the same way.
- On a PC whose Hub joined another PC's Hub as a member, the app joins its own PC's Hub the same
  way and lands in the primary's session.
- To shut the app out, revoke its approval in QAROS.

| Setting | Use |
|---|---|
| **Approval Timeout Seconds** | How long to wait for the user to allow the app. 0 uses the Hub's default (120 s). |
| **Use Unity Graphics Adapter** | Creates the session's GPU devices on the adapter Unity renders with (NVIDIA only), so frames need no copy between GPUs. `QAR_GPU_ADAPTER_ID` in the environment overrides it (see [Choosing the GPU](/docs/developer-guide/onboarding-and-sessions#choosing-the-gpu)). |
| **Timeout Seconds** | How long to wait for the session after the approval. |

`Join()` blocks until the Hub answers. When it fails, `LastJoinError` says why and the target list
offers to join again.

## Targets

A target is a target app already in the Hub's session: a HoloLens 2, Meta Quest or Metalens player,
the Android streamer, or a Visualizer receiver. **The app never invites or starts a device.** A
target appears in the list once it joined the Hub on its own (see
[Player Installation to Device](/docs/operator-guide/player-installation-to-device)), and leaves it
when it is gone.

- **Stream To All Targets** (on by default) streams to every reachable target, including ones that
  join later.
- Turn it off to pick: only the targets checked in the list are streamed to.
- Each row shows the target's display name, its device type and its state; hover it for the peer
  ID.
- The list is in the game view (`QarTargetPickerOverlay`, immediate-mode GUI, no Canvas needed) and
  in the `QarStreaming` Inspector in Play mode. Turn the overlay's **Visible** off, or remove it, to
  build your own UI on the API below.
- A target that fails to connect is tried again every few seconds while it stays picked.

| Member | Does |
|---|---|
| `Join()`, `IsJoined`, `LastJoinError` | Joins the Hub and starts listing targets; whether it did; why not |
| `Targets` | The target list (`QarStreamTarget`: `Id`, `DisplayName`, `Category`, `DeviceId`, `DeviceFamily`, `DeviceName`, `DeviceLabel`, `Presence`, `IsOnline`, `IsReachable`, `Selected`, `Device`, `ConnectionState`, `LastError`) |
| `TargetsChanged` | Raised on the main thread when a target joins, leaves, changes or is picked |
| `StreamToAllTargets` | Stream to every reachable target, or only the picked ones |
| `SetTargetSelected(PeerId, bool)`, `IsStreamedTo(target)` | Picks a target; whether it is streamed to |
| `Leave()` | Stops streaming to every target and stops listing them |

### App volume

Every target shows the scene in one [app volume](/docs/developer-guide/app-volumes), identified by
**App Volume Common Name** (the product name when empty), so all users see the same scene placed
once. Joining again gets the same volume back with its placement.

### Gestures

**Enable Gestures** turns QAROS [app volume gestures](/docs/developer-guide/app-volumes#gestures) on
or off for the targets' hands. Keep it on for normal QAROS gesture handling. Turn it off when
another input stack consumes the hands.

## GUI panels and served panels

The components wrap streaming only. For [GUI panels](/docs/developer-guide/gui-panels), including
pages your app serves itself, use the C# API on the session the components joined:

```csharp
using Quaternar.Qaros;
using QuaternarStreaming;

Session session = QarSession.Current; // null until a QAROS component has joined the hub
var bundle = session.PanelContent.PublishDirectory("ui", Application.streamingAssetsPath + "/panels");
```

- `QarSession.Current` is the one session of the process; never dispose it, the components own it.
- `session.GuiPanels` creates and changes panels (`GuiPanelOptions.ServedContent` for a served
  page), `session.PanelContent` publishes the files and carries the page's messages. Both work as
  described in [Custom GUI Panels](/docs/developer-guide/gui-panels#serving-panel-content-from-your-app).
- Put panel pages under `StreamingAssets` so a player build ships them as plain files.

### Naming a panel

There is no panel component, so a panel's name is set in code, not in the Inspector. The display
name is the label the mixer shows above the panel; the common name is its stable identity.

```csharp
var options = new GuiPanelOptions("inspector.myapp.example.com") // stable identity, ASCII
{
    DisplayName = "🎬 Inspector", // label shown above the panel, emoji allowed
};
GuiPanelId panelId = session.GuiPanels.GetOrCreate(options).ValueOrThrow();

Result<Unit> renamed = session.GuiPanels.ChangeDisplayName(panelId, "Settings");
if (renamed.Info.StatusCode == StatusCode.GuiPanelDisplayNameInvalid)
    Debug.LogWarning("Panel name refused: " + renamed.Info.Message);
```

- The name follows the [display name rules](/docs/developer-guide/gui-panels#creating-a-panel-idempotent):
  one line of at most 64 characters, counted as Unicode code points, not C# `char`s (one emoji is
  two `char`s but one character).
- Line breaks, other control characters and bidirectional formatting characters are refused with
  `StatusCode.GuiPanelDisplayNameInvalid`, both on create and on rename. A refused name is never
  shortened, and a refused rename keeps the previous name.
- A C# string can hold a lone surrogate (half of an emoji), which has no UTF-8 form. It reaches
  QAROS as U+FFFD (�) and is accepted, so cut a name only at whole characters, for example with
  `StringInfo`.
- Show the name in your own Unity UI from `GuiPanel.DisplayName` in the panel updates, never from
  the common name.

## Coordinate spaces

The views and hands a target's device receives are in its app volume's
[app content space](/docs/developer-guide/coordinate-systems#app-content-space--your-applications-world-inside-the-box),
in OpenXR convention: right-handed, +Y up, -Z forward, in app units. The Unity world is the app
content root.

- `QarDeviceBehaviour.ToUnityPosition`, `ToUnityRotation`, `ToUnityLinearVelocity` and
  `ToUnityAngularVelocity` convert to Unity's left-handed space. They only flip handedness.
- `LeftHandJoints` and `RightHandJoints` stay in app content space: convert them with those methods.
- Never apply the app volume's pose or scale on top: the Unity world already is the app content
  space.

## Transparency

`QarDeviceBehaviour` declares what its color's alpha means with the stream, through **Alpha Mode**
in the Inspector. The mixer composites the stream by it
([Transparency](/docs/developer-guide/rendering-streams#transparency)).

| Alpha Mode | Use when |
|---|---|
| `Premultiplied` (default) | The cameras clear to transparent black, so translucent materials, soft edges and glow are composited over what is behind the app volume |
| `Straight` | Your color is not multiplied by its alpha (for example a custom pass writes straight alpha). QAROS premultiplies it before sending |
| `Opaque` | Post-processing or a custom pass overwrites the alpha channel. With `Premultiplied` such content would turn transparent |
| `Unspecified` | Declares nothing: the mixer draws the stream opaque unless the operator enables alpha for undeclared streams |

- Unity's transparent materials write no depth. They show at the middle of the app volume along
  each view ray, so they occlude there and move without parallax.
- Opaque materials must leave alpha at 1. A shader that writes a lower alpha on an opaque surface
  makes it translucent in the mixer.

## MRTK 3

`QarStreamingMRTK` puts QAROS behind MRTK 3: the QAROS head pose drives the MRTK rig and the QAROS
hands become MRTK hands.

- **Install MRTK first** with the [Mixed Reality Feature Tool](https://learn.microsoft.com/en-us/windows/mixed-reality/develop/unity/welcome-to-mr-feature-tool).
  The Unity Package Manager may not offer the MRTK versions the package needs.
- **It uses the first streamed target only.** To keep a hand from being handled twice, by MRTK and
  by QAROS app volume gestures, it turns gestures off for that target's device at runtime. The
  **Enable Gestures** value in the Inspector does not change. Further targets stream as usual.
- **The MRTK sample scene** `QarSampleSceneMrtk` needs no MRTK package beyond the four the
  package depends on: its **Connect** button is Unity UI, and its pressable cylinder is built from
  MRTK UX Core and MRTK Standard Assets.

## Player builds

A player build carries no native runtime: like the Editor, it loads the runtime of the QAROS
installed on the PC where it runs. Install QAROS there; do not copy a `qar-streaming-c.dll` next to
the player, since a copy beside the binding would be loaded instead of the installed one. A
player or Editor started with `QAR_INSTANCE` set (a QAROS development hub sets it for the apps it
starts) loads the runtime of that instance instead, and fails to load when that instance has none;
the lookup is the one in [Authoring a Language Binding](/docs/developer-guide/authoring-a-binding#the-default-lookup).

## Graphics APIs

The package streams under Direct3D 11 and under Vulkan, in the Editor and in player builds.

- **Any other graphics API is refused.** Under Direct3D 12 or OpenGL the runtime does not start:
  it throws a `NotSupportedException` that names the API, and nothing streams.
- **Vulkan needs `QarUnityGraphics.dll`**, which the package ships in `lib/windows-x64`. It is the
  one native plugin Unity loads itself, at startup, so that it can prepare Unity's Vulkan device
  for sharing frames. Keep **Load on startup** set in its import settings. Without it a Vulkan
  player cannot stream, and the runtime refuses to start with a `NotSupportedException` that says
  why.
- **Vulkan streams fastest with a frame-rate cap; VSync costs about a tenth.** A Vulkan frame is
  shown only after Unity's render thread has handed it over. **Show Vulkan Frames On Worker**, on
  `QarDevice` and on by default, waits for that hand-off on a worker thread instead of the next
  frame.
  - In our measurements a Vulkan player capped with `Application.targetFrameRate` streamed at the
    Direct3D 11 rate, with frames as fresh.
  - Under VSync, Unity's queued frames wait for the display and hold each streamed frame back. While
    an endpoint streams under Vulkan with VSync, the package therefore sets
    `QualitySettings.maxQueuedFrames` to 1 and restores your value when streaming stops; that
    reached 90% of the Direct3D 11 rate, against about 60% without it.
  - **Limit Vulkan Queued Frames Under Vsync**, on `QarDevice` and on by default, controls this.
    Turn it off to keep your project's value, for example in a GPU-bound application that needs
    more frames queued.
  - Turning the option off shows every frame from the main thread, which streams about half as many
    frames at a cap. Leave it on unless you need that fallback.
  - With the option on, the package can move the eye cameras, hands and headset model just before
    the first eye camera renders. A script reading them in `LateUpdate` may see the previous frame's
    pose.
