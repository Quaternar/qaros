---
title: "PeerSpec class"
sidebar_label: "PeerSpec"
description: "An immutable snapshot of one peer, taken when it was read or delivered; safe to keep. It does not change: read a new one, or watch PeerControl.SubscribeUpdates."
---

# PeerSpec class

An immutable snapshot of one peer, taken when it was read or delivered; safe to keep. It does
not change: read a new one, or watch [`PeerControl.SubscribeUpdates`](Quaternar.Qaros.PeerControl.md#subscribeupdates).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PeerSpec.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/PeerSpec.cs#L15)

```csharp
public sealed class PeerSpec
```

## Properties

| Member | Description |
|---|---|
| [Id](#id) |  |
| [DisplayName](#displayname) |  |
| [AppVersion](#appversion) |  |
| [AppCustomPeerInfo](#appcustompeerinfo) | Application-defined metadata the peer presented itself with. |
| [AppState](#appstate) | Deprecated: read [`PeerSpec.Presence`](#presence). Computed from it: [`PeerPresence.Offline`](Quaternar.Qaros.PeerPresence.md#offline) and [`PeerPresence.Leaving`](Quaternar.Qaros.PeerPresence.md#leaving) read [`AppState.ShuttingDown`](Quaternar.Qaros.AppState.md#shuttingdown), [`PeerPresence.Retired`](Quaternar.Qaros.PeerPresence.md#retired) reads [`AppState.Retired`](Quaternar.Qaros.AppState.md#retired), and any other peer reads what it claimed, which is [`AppState.Running`](Quaternar.Qaros.AppState.md#running) from the moment it joins. |
| [Presence](#presence) | Whether the peer is here. A target app is rendered for while it [`PeerSpec.IsReachable`](#isreachable); whether it is ready for a stream is negotiated by the render sender, not announced here. |
| [IsReachable](#isreachable) | Whether the peer can be rendered for, waited for or counted: its [`PeerSpec.Presence`](#presence) is [`PeerPresence.Online`](Quaternar.Qaros.PeerPresence.md#online), or [`PeerPresence.Unknown`](Quaternar.Qaros.PeerPresence.md#unknown) on a hub that has not reconciled it. False once it is offline, leaving or retired. |
| [VersionId](#versionid) |  |
| [RoomTag](#roomtag) | The physical room the peer is in, to group peers in multi-room deployments. |
| [Role](#role) | What the peer is in the streaming graph. A source application renders for the peers whose role is [`PeerRole.Target`](Quaternar.Qaros.PeerRole.md#target); this process is always [`PeerRole.Source`](Quaternar.Qaros.PeerRole.md#source). |
| [IsTargetApp](#istargetapp) | Whether this peer shows rendered content (a headset's serving app, a Visualizer receiver, a camera's receiver slot): [`PeerSpec.Role`](#role) is [`PeerRole.Target`](Quaternar.Qaros.PeerRole.md#target). A source application decides itself which target apps it renders for. |
| [Category](#category) | What kind of device the peer is; the fallback for a [`PeerSpec.DeviceId`](#deviceid) and [`PeerSpec.DeviceFamily`](#devicefamily) the application does not know. |
| [DeviceId](#deviceid) | Open string naming the exact device or app ("MetaQuest3", "HoloLens2", "Visualizer"). It can change while the peer runs, once its serving app knows the model. |
| [DeviceFamily](#devicefamily) | Open string naming the device family ("MetaQuest"); empty when there is none. |
| [DeviceName](#devicename) | Human name of the device ("Meta Quest 3"); empty when nothing better than the id is known. |

### Id {#id}

```csharp
public PeerId Id { get; }
```

**Value:** [PeerId](Quaternar.Qaros.PeerId.md)

### DisplayName {#displayname}

```csharp
public string DisplayName { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### AppVersion {#appversion}

```csharp
public string AppVersion { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### AppCustomPeerInfo {#appcustompeerinfo}

Application-defined metadata the peer presented itself with.

```csharp
public string AppCustomPeerInfo { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### AppState {#appstate}

Deprecated: read [`PeerSpec.Presence`](#presence). Computed from it: [`PeerPresence.Offline`](Quaternar.Qaros.PeerPresence.md#offline)
and [`PeerPresence.Leaving`](Quaternar.Qaros.PeerPresence.md#leaving) read [`AppState.ShuttingDown`](Quaternar.Qaros.AppState.md#shuttingdown),
[`PeerPresence.Retired`](Quaternar.Qaros.PeerPresence.md#retired) reads [`AppState.Retired`](Quaternar.Qaros.AppState.md#retired), and any other peer
reads what it claimed, which is [`AppState.Running`](Quaternar.Qaros.AppState.md#running) from the moment it joins.

```csharp
[Obsolete("Read Presence instead. AppState.Running only means the peer joined.")]
public AppState AppState { get; }
```

**Value:** [AppState](Quaternar.Qaros.AppState.md)

### Presence {#presence}

Whether the peer is here. A target app is rendered for while it [`PeerSpec.IsReachable`](#isreachable);
whether it is ready for a stream is negotiated by the render sender, not announced here.

```csharp
public PeerPresence Presence { get; }
```

**Value:** [PeerPresence](Quaternar.Qaros.PeerPresence.md)

### IsReachable {#isreachable}

Whether the peer can be rendered for, waited for or counted: its [`PeerSpec.Presence`](#presence) is
[`PeerPresence.Online`](Quaternar.Qaros.PeerPresence.md#online), or [`PeerPresence.Unknown`](Quaternar.Qaros.PeerPresence.md#unknown) on a hub that has
not reconciled it. False once it is offline, leaving or retired.

```csharp
public bool IsReachable { get; }
```

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### VersionId {#versionid}

```csharp
public string VersionId { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### RoomTag {#roomtag}

The physical room the peer is in, to group peers in multi-room deployments.

```csharp
public string RoomTag { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### Role {#role}

What the peer is in the streaming graph. A source application renders for the peers
whose role is [`PeerRole.Target`](Quaternar.Qaros.PeerRole.md#target); this process is always
[`PeerRole.Source`](Quaternar.Qaros.PeerRole.md#source).

```csharp
public PeerRole Role { get; }
```

**Value:** [PeerRole](Quaternar.Qaros.PeerRole.md)

### IsTargetApp {#istargetapp}

Whether this peer shows rendered content (a headset's serving app, a Visualizer
receiver, a camera's receiver slot): [`PeerSpec.Role`](#role) is [`PeerRole.Target`](Quaternar.Qaros.PeerRole.md#target).
A source application decides itself which target apps it renders for.

```csharp
public bool IsTargetApp { get; }
```

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### Category {#category}

What kind of device the peer is; the fallback for a [`PeerSpec.DeviceId`](#deviceid) and
[`PeerSpec.DeviceFamily`](#devicefamily) the application does not know.

```csharp
public DeviceCategory Category { get; }
```

**Value:** [DeviceCategory](Quaternar.Qaros.DeviceCategory.md)

### DeviceId {#deviceid}

Open string naming the exact device or app ("MetaQuest3", "HoloLens2", "Visualizer").
It can change while the peer runs, once its serving app knows the model.

```csharp
public string DeviceId { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### DeviceFamily {#devicefamily}

Open string naming the device family ("MetaQuest"); empty when there is none.

```csharp
public string DeviceFamily { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### DeviceName {#devicename}

Human name of the device ("Meta Quest 3"); empty when nothing better than the id is known.

```csharp
public string DeviceName { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
