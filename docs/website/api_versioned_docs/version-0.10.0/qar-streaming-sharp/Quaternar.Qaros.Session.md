---
title: "Session class"
sidebar_label: "Session"
description: "An active session, the entry point to peers, GUI panels, app volumes and senders. Only Runtime.Onboard (and the deprecated Runtime.Rejoin) produce one, and there is no getter for a \"current\" session: "
---

# Session class

An active session, the entry point to peers, GUI panels, app volumes and senders. Only
[`Runtime.Onboard`](Quaternar.Qaros.Runtime.md#onboard) (and the deprecated [`Runtime.Rejoin`](Quaternar.Qaros.Runtime.md#rejoin)) produce one,
and there is no getter for a "current" session: keep the instance.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [Session.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/Session.cs#L21)

```csharp
public sealed class Session : IDisposable
```

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Remarks

The caller owns the session. [`Session.Dispose`](#dispose) tears the session down; the next start
onboards again. Disposing ends every subscription of the session
and waits for a handler running on another thread, and for the session calls other threads
are making (see [`Session.Dispose`](#dispose)): never dispose it from a QAROS callback or event
handler, nor while holding a lock a handler or such a call takes.

## Properties

| Member | Description |
|---|---|
| [Peers](#peers) |  |
| [GuiPanels](#guipanels) |  |
| [PanelContent](#panelcontent) | Web pages this session serves to served GUI panels, and their messages. |
| [AppVolumes](#appvolumes) |  |
| [RenderSenders](#rendersenders) |  |
| [PrimarylessVideoSenders](#primarylessvideosenders) |  |

### Peers {#peers}

```csharp
public PeerControl Peers { get; }
```

**Value:** [PeerControl](Quaternar.Qaros.PeerControl.md)

### GuiPanels {#guipanels}

```csharp
public GuiPanelControl GuiPanels { get; }
```

**Value:** [GuiPanelControl](Quaternar.Qaros.GuiPanelControl.md)

### PanelContent {#panelcontent}

Web pages this session serves to served GUI panels, and their messages.

```csharp
public PanelContentControl PanelContent { get; }
```

**Value:** [PanelContentControl](Quaternar.Qaros.PanelContentControl.md)

### AppVolumes {#appvolumes}

```csharp
public AppVolumeControl AppVolumes { get; }
```

**Value:** [AppVolumeControl](Quaternar.Qaros.AppVolumeControl.md)

### RenderSenders {#rendersenders}

```csharp
public RenderSenderControl RenderSenders { get; }
```

**Value:** [RenderSenderControl](Quaternar.Qaros.RenderSenderControl.md)

### PrimarylessVideoSenders {#primarylessvideosenders}

```csharp
public PrimarylessVideoSenderControl PrimarylessVideoSenders { get; }
```

**Value:** [PrimarylessVideoSenderControl](Quaternar.Qaros.PrimarylessVideoSenderControl.md)

## Methods

| Member | Description |
|---|---|
| [GetId()](#getid) |  |
| [GetGraphicsDeviceId()](#getgraphicsdeviceid) | The GPU adapter the session's graphics devices were created on, or null when it is not known. It is the one [`OnboardOptions.WithGraphicsDevice`](Quaternar.Qaros.OnboardOptions.md#withgraphicsdevice) named, else the one QAROS selected for an app it launched, else the one the library picked. Create your own graphics device on it so the frames you render need no cross-GPU copy. |
| [GetLifecycleState()](#getlifecyclestate) | The session's current lifecycle state: [`SessionLifecycleState.Connected`](Quaternar.Qaros.SessionLifecycleState.md#connected) in the session [`Session.GetId`](#getid) names, unless it is moving, cannot reach its hub, or has been refused for good. Its [`SessionLifecycleChangedEventArgs.Reason`](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md#reason) is empty. |
| [OpenQarosView(QarosView, QarosDeviceKind)](#openqarosview) | Opens a predefined view of the QAROS Visualizer in this session's QAROS: the Pair Headset QR code, the Room Origin marker or the setup of one device type. The app needs neither a qaros:// link nor a registered qaros:// handler, and never looks for QAROS itself. |
| [SubscribeLifecycle()](#subscribelifecycle) | Starts delivering lifecycle states to [`Session.LifecycleChanged`](#lifecyclechanged) until the returned subscription is disposed. |
| [SubscribeLifecycle(EventHandler&lt;SessionLifecycleChangedEventArgs&gt;)](#subscribelifecycle-eventhandler-sessionlifecyclechangedeventargs) | Calls `handler` with the session's lifecycle state, the current one first, then every change, until the returned subscription is disposed: how an app learns that its hub started a new session, joined another hub, or no longer admits it. |
| [RequestOnboardingInvite(string, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken) | Asks the hub for a co-process invite: one companion process on this PC (a C# helper of a native app, a plugin sandbox) joins with it, without a code, as the peer the hub remembers for this app's approval and `appTag`. Blocks until the hub answers. |
| [RequestOnboardingInvite(RequestOnboardingInviteOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#requestonboardinginvite-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken) | [`Session.RequestOnboardingInvite`](#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken) with the full request options. |
| [RequestOnboardingInviteAsync(string, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#requestonboardinginviteasync-string-iprogress-actionprogress-cancellationtoken) | Async [`Session.RequestOnboardingInvite`](#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken). Canceling `cancellationToken` cancels the task. |
| [RequestOnboardingInviteAsync(RequestOnboardingInviteOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#requestonboardinginviteasync-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken) | Async [`Session.RequestOnboardingInvite`](#requestonboardinginvite-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken). Canceling `cancellationToken` cancels the task. |
| [FindRenderTarget(string)](#findrendertarget) | Finds an already-connected render target from its connection string. |
| [InviteTargetApp(string, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#invitetargetapp) | Asks this machine's hub to start the target app for one AR device and returns the target app's peer id once its peer joined the session - the id a render sender renders for. Build `connectionString` with [`TargetAppConnectionString.HoloLens`](Quaternar.Qaros.TargetAppConnectionString.md#hololens); a malformed one fails with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported). An Android headset (a [`TargetAppConnectionString.Quest`](Quaternar.Qaros.TargetAppConnectionString.md#quest) or [`TargetAppConnectionString.Android`](Quaternar.Qaros.TargetAppConnectionString.md#android) string) is never invited and fails with [`StatusCode.HubTargetAppDeviceNotInvitable`](Quaternar.Qaros.StatusCode.md#hubtargetappdevicenotinvitable): it is paired by the operator, joins the session by itself, and [`Session.FindRenderTarget`](#findrendertarget) finds it. |
| [InviteTargetAppAsync(string, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#invitetargetappasync) | Async [`Session.InviteTargetApp`](#invitetargetapp). |
| [KillTargetApp(PeerId, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#killtargetapp) | Asks this machine's hub to stop a target app, whatever kind it is. |
| [KillTargetAppAsync(PeerId, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#killtargetappasync) | Async [`Session.KillTargetApp`](#killtargetapp). |
| [Dispose()](#dispose) | Tears the session down (a persisted slot of the deprecated slot paths stays for a later [`Runtime.Rejoin`](Quaternar.Qaros.Runtime.md#rejoin)). Waits for the calls and subscription handlers running on other threads; do not call it from a callback of the session. |

### GetId {#getid}

```csharp
public Result<SessionId> GetId()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[SessionId](Quaternar.Qaros.SessionId.md)&gt;

### GetGraphicsDeviceId {#getgraphicsdeviceid}

The GPU adapter the session's graphics devices were created on, or null when it is not
known. It is the one [`OnboardOptions.WithGraphicsDevice`](Quaternar.Qaros.OnboardOptions.md#withgraphicsdevice) named, else the one
QAROS selected for an app it launched, else the one the library picked. Create your own
graphics device on it so the frames you render need no cross-GPU copy.

```csharp
public Result<GraphicsDeviceId?> GetGraphicsDeviceId()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[GraphicsDeviceId](Quaternar.Qaros.GraphicsDeviceId.md)&gt;

### GetLifecycleState {#getlifecyclestate}

The session's current lifecycle state: [`SessionLifecycleState.Connected`](Quaternar.Qaros.SessionLifecycleState.md#connected) in the
session [`Session.GetId`](#getid) names, unless it is moving, cannot reach its hub, or has been
refused for good. Its [`SessionLifecycleChangedEventArgs.Reason`](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md#reason) is empty.

```csharp
public Result<SessionLifecycleChangedEventArgs> GetLifecycleState()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[SessionLifecycleChangedEventArgs](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md)&gt;

### OpenQarosView {#openqarosview}

Opens a predefined view of the QAROS Visualizer in this session's QAROS: the Pair Headset
QR code, the Room Origin marker or the setup of one device type. The app needs neither a
qaros:// link nor a registered qaros:// handler, and never looks for QAROS itself.

```csharp
public Result<Unit> OpenQarosView(QarosView view, QarosDeviceKind deviceKind = QarosDeviceKind.None)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `view` | [QarosView](Quaternar.Qaros.QarosView.md) | The view to open. |
| `deviceKind` | [QarosDeviceKind](Quaternar.Qaros.QarosDeviceKind.md) | The device type for [`QarosView.DeviceSetup`](Quaternar.Qaros.QarosView.md#devicesetup); [`QarosDeviceKind.None`](Quaternar.Qaros.QarosDeviceKind.md#none) for every other view. |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

**Remarks**

An installed QAROS opens the view through its own qaros.exe. In a developer setup (a
QAROS run from a build folder, the app started with its `QAR_INSTANCE`) the
qaros.exe of the instance's runtime folder does, else the one beside the loaded runtime;
the registered qaros:// handler, which may belong to another build, is never used.
That qaros.exe hands the view to its running QAROS, or starts it.

Only a session onboarded as a local app can open a view. Returns once the view was
handed over, not when it shows. Windows only.

Failures: [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) for an unknown view or kind, a
`deviceKind` missing for [`QarosView.DeviceSetup`](Quaternar.Qaros.QarosView.md#devicesetup) or given for
another view, or a session not onboarded as a local app;
[`StatusCode.OnboardingHubUnreachable`](Quaternar.Qaros.StatusCode.md#onboardinghubunreachable) when this session's QAROS has no
qaros.exe where it should be or it could not be started;
[`StatusCode.NotImplemented`](Quaternar.Qaros.StatusCode.md#notimplemented) off Windows or with a runtime older than this call.

### SubscribeLifecycle() {#subscribelifecycle}

Starts delivering lifecycle states to [`Session.LifecycleChanged`](#lifecyclechanged) until the returned
subscription is disposed.

```csharp
public Result<IDisposable> SubscribeLifecycle()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)&gt;

### SubscribeLifecycle(EventHandler&lt;SessionLifecycleChangedEventArgs&gt;) {#subscribelifecycle-eventhandler-sessionlifecyclechangedeventargs}

Calls `handler` with the session's lifecycle state, the current one first,
then every change, until the returned subscription is disposed: how an app learns that
its hub started a new session, joined another hub, or no longer admits it.

```csharp
public Result<IDisposable> SubscribeLifecycle(EventHandler<SessionLifecycleChangedEventArgs> handler)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `handler` | [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler-1)&lt;[SessionLifecycleChangedEventArgs](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md)&gt; |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)&gt;

**Remarks**

The session follows its hub by itself, in place: when the hub starts a new session or
joins another hub as its member, this [`Session`](Quaternar.Qaros.Session.md), every object obtained from
it, the app volumes, GUI panels and rooms the app created or took over with
`GetOrCreate`, its subscriptions and its peer id stay; senders created with reconnects renegotiate (frames stop for a few seconds), and
objects of other peers come back once their owners have moved too. A move reports
[`SessionLifecycleState.Migrating`](Quaternar.Qaros.SessionLifecycleState.md#migrating), then [`SessionLifecycleState.Connected`](Quaternar.Qaros.SessionLifecycleState.md#connected)
with the new [`SessionLifecycleChangedEventArgs.SessionId`](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md#sessionid), the previous one
and the [`SessionLifecycleChangedEventArgs.Cause`](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md#cause). A move whose new session
answers late reports [`SessionLifecycleState.HubUnreachable`](Quaternar.Qaros.SessionLifecycleState.md#hubunreachable) first, so react to a
change of the session id rather than to one state: re-read whatever the app keyed by it.

[`SessionLifecycleState.RePairRequired`](Quaternar.Qaros.SessionLifecycleState.md#repairrequired) is terminal: nothing is retried. Dispose
the session (not from the handler), onboard again and recreate what the app owns.

Recommended: on a new session id, and after onboarding again, call
[`AppVolumeControl.GetOrCreate`](Quaternar.Qaros.AppVolumeControl.md#getorcreate) and [`GuiPanelControl.GetOrCreate`](Quaternar.Qaros.GuiPanelControl.md#getorcreate)
again for every common name the app owns. Each call returns the same id, takes the
object over when it is there and re-creates it when it is missing; after a re-pair it is
the only way back.

The handler runs on a library thread: keep it short and do the reinitialization on a
thread of your own. An exception it throws is swallowed. When `Dispose` of the
subscription returns, a handler call running on another thread has finished and no
further one starts; never dispose while holding a lock the handler takes.

### RequestOnboardingInvite(string, IProgress&lt;ActionProgress&gt;?, CancellationToken) {#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken}

Asks the hub for a co-process invite: one companion process on this PC (a C# helper of a
native app, a plugin sandbox) joins with it, without a code, as the peer the hub
remembers for this app's approval and `appTag`. Blocks until the hub
answers.

```csharp
public Result<OnboardingInvite> RequestOnboardingInvite(string appTag, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `appTag` | [string](https://learn.microsoft.com/dotnet/api/system.string) | The co-process's app tag; rules in [`RequestOnboardingInviteOptions.AppTag`](Quaternar.Qaros.RequestOnboardingInviteOptions.md#apptag). |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; | Optional progress reports. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancels the request; the call then returns a failure. |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `appTag` is null. |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | `appTag` is not a valid app tag. |

**Remarks**

Only a session that joined by [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp), or a process the
QAROS launcher started, may ask; the hub refuses any other. The invite works for every
start of the co-process while this session lives and only for this user on this PC (a
named pipe on Windows, a Unix socket on Linux): onboarding with it asks this app for a
fresh one-time hub invite on each attempt and keeps trying while this app or the hub is
away (bound it with a cancellation token). The co-process gets the short local
certificate under this app's approval; its certificate renews only while this app's peer is
still in the session, and revoking the approval revokes both.

The caller owns and disposes the invite. Hand it to the co-process over a private
channel (for example its stdin, never a command line) with
[`OnboardingInvite.Serialize`](Quaternar.Qaros.OnboardingInvite.md#serialize); the co-process creates its runtime with
[`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage), so it writes nothing to disk, and onboards
with [`OnboardingInvite.Deserialize`](Quaternar.Qaros.OnboardingInvite.md#deserialize) and [`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite).
Request it once per app session and hand the same bytes to every start of the
co-process.

There is no invite for another PC or for a new device: pairing codes and unbound
invites are minted by the hub's operators. Fails with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) for a tag the runtime refuses, or when the
hub cannot be resolved from this session, for example while it is not connected. A
runtime without app tags refuses the request; check [`RuntimeInfo.Version`](Quaternar.Qaros.RuntimeInfo.md#version)
when you may load one.

### RequestOnboardingInvite(RequestOnboardingInviteOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken) {#requestonboardinginvite-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken}

[`Session.RequestOnboardingInvite`](#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken)
with the full request options.

```csharp
public Result<OnboardingInvite> RequestOnboardingInvite(RequestOnboardingInviteOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [RequestOnboardingInviteOptions](Quaternar.Qaros.RequestOnboardingInviteOptions.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `options` is null. |

### RequestOnboardingInviteAsync(string, IProgress&lt;ActionProgress&gt;?, CancellationToken) {#requestonboardinginviteasync-string-iprogress-actionprogress-cancellationtoken}

Async [`Session.RequestOnboardingInvite`](#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken).
Canceling `cancellationToken` cancels the task.

```csharp
public Task<Result<OnboardingInvite>> RequestOnboardingInviteAsync(string appTag, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `appTag` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)&gt;&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `appTag` is null. |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | `appTag` is not a valid app tag. |

### RequestOnboardingInviteAsync(RequestOnboardingInviteOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken) {#requestonboardinginviteasync-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken}

Async [`Session.RequestOnboardingInvite`](#requestonboardinginvite-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken).
Canceling `cancellationToken` cancels the task.

```csharp
public Task<Result<OnboardingInvite>> RequestOnboardingInviteAsync(RequestOnboardingInviteOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [RequestOnboardingInviteOptions](Quaternar.Qaros.RequestOnboardingInviteOptions.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)&gt;&gt;

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `options` is null. |

### FindRenderTarget {#findrendertarget}

Finds an already-connected render target from its connection string.

```csharp
public Result<PeerId> FindRenderTarget(string connection)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[PeerId](Quaternar.Qaros.PeerId.md)&gt;

**Remarks**

Takes the strings [`TargetAppConnectionString`](Quaternar.Qaros.TargetAppConnectionString.md) builds. It only looks at the
peers this session knows now: it neither invites nor waits, and fails with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) when no peer matches. To start a target
app, use [`Session.InviteTargetApp`](#invitetargetapp).

### InviteTargetApp {#invitetargetapp}

Asks this machine's hub to start the target app for one AR device and
returns the target app's peer id once its peer joined the session - the
id a render sender renders for. Build `connectionString`
with [`TargetAppConnectionString.HoloLens`](Quaternar.Qaros.TargetAppConnectionString.md#hololens); a malformed one fails with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported). An Android headset (a
[`TargetAppConnectionString.Quest`](Quaternar.Qaros.TargetAppConnectionString.md#quest) or
[`TargetAppConnectionString.Android`](Quaternar.Qaros.TargetAppConnectionString.md#android) string) is never invited and fails with
[`StatusCode.HubTargetAppDeviceNotInvitable`](Quaternar.Qaros.StatusCode.md#hubtargetappdevicenotinvitable): it is paired by the operator,
joins the session by itself, and [`Session.FindRenderTarget`](#findrendertarget) finds it.

```csharp
public Result<PeerId> InviteTargetApp(string connectionString, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connectionString` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[PeerId](Quaternar.Qaros.PeerId.md)&gt;

### InviteTargetAppAsync {#invitetargetappasync}

Async [`Session.InviteTargetApp`](#invitetargetapp).

```csharp
public Task<Result<PeerId>> InviteTargetAppAsync(string connectionString, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connectionString` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[PeerId](Quaternar.Qaros.PeerId.md)&gt;&gt;

### KillTargetApp {#killtargetapp}

Asks this machine's hub to stop a target app, whatever kind it is.

- A target app the hub started (an invited HoloLens, remoted through the HoloLens OpenXR
desktop app on the PC): the desktop app and the whole pipeline feeding it are stopped.
- A headset that joined the session itself (Meta Quest, other Android headsets): the
player application on the headset is asked to quit, and the Android streamer the hub runs
on this PC to relay video to it is stopped. A headset player of an older release cannot be
asked to quit: its relay still stops, and the player keeps running without a stream.
- A receiver of the QAROS Visualizer on this machine: the Visualizer stops the receiver
so nothing streams into it. The receiver stays in the Visualizer and starts again from
there.

A stop is not remembered: nothing is revoked, forgotten or hidden, and a target app that
comes back (the receiver started again, the headset app relaunched, the HoloLens app
restarted) is listed again. To forget or unpair a device use the Visualizer's Forget, or
pair the device again with a new QR code.
The call returns once the target app has stopped. A target app that is none of the above
(another hub's, one started outside QAROS that is neither a headset player nor a Visualizer
receiver, or one already gone) fails with [`StatusCode.HubTargetAppNotHosted`](Quaternar.Qaros.StatusCode.md#hubtargetappnothosted) and
nothing is stopped. A Visualizer that refuses to stop its receiver fails with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported), and one that does not answer in time with
[`StatusCode.Timeout`](Quaternar.Qaros.StatusCode.md#timeout); nothing changes then.

```csharp
public Result<Unit> KillTargetApp(PeerId targetApp, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `targetApp` | [PeerId](Quaternar.Qaros.PeerId.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

### KillTargetAppAsync {#killtargetappasync}

Async [`Session.KillTargetApp`](#killtargetapp).

```csharp
public Task<Result<Unit>> KillTargetAppAsync(PeerId targetApp, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `targetApp` | [PeerId](Quaternar.Qaros.PeerId.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;&gt;

### Dispose {#dispose}

Tears the session down (a persisted slot of the deprecated slot paths stays for a later
[`Runtime.Rejoin`](Quaternar.Qaros.Runtime.md#rejoin)). Waits for the calls and subscription handlers running on
other threads; do not call it from a callback of the session.

```csharp
public void Dispose()
```

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | Called from a QAROS callback where it would have to wait (see remarks). |

**Remarks**

Safe while another thread is inside a call on the session or one of its controls: the
session refuses new calls at once ([`ObjectDisposedException`](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception)), cancels the
calls that wait (render-sender creation, target-app invite and kill, invite request,
sync and async alike; they fail), waits until every running call returned and every
async call's completion fired, and then tears the session down on the calling thread.
When Dispose returns the session is gone and its subscriptions have ended: no handler
runs and none starts, so a [`Runtime.Dispose`](Quaternar.Qaros.Runtime.md#dispose) or
[`Library.Destroy`](Quaternar.Qaros.Library.md#destroy) may follow at once.

The wait is not bounded: a call that does not wait on the hub returns on its own, and the
waiting ones are cancelled first. Never dispose while holding a lock a call or a handler
on another thread needs. Called from inside one of the session's own callbacks (a
subscription handler, a progress report of a session call) it would wait for itself, so
it throws [`InvalidOperationException`](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) and changes nothing (uncaught in a
handler, the exception is swallowed like any other); dispose from a thread of your own.
From another QAROS callback it throws too while another thread is in a session call.

## Events

### LifecycleChanged {#lifecyclechanged}

Raised for every lifecycle state, but only while a subscription from
[`Session.SubscribeLifecycle`](#subscribelifecycle) is alive: attaching a handler alone delivers nothing.

```csharp
public event EventHandler<SessionLifecycleChangedEventArgs>? LifecycleChanged
```

**Event type:** [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler-1)&lt;[SessionLifecycleChangedEventArgs](Quaternar.Qaros.SessionLifecycleChangedEventArgs.md)&gt;

**Remarks**

Raised on a library thread, like every subscription handler.
