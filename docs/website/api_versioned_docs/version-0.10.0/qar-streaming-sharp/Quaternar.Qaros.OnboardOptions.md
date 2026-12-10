---
title: "OnboardOptions class"
sidebar_label: "OnboardOptions"
description: "Options of Runtime.Onboard. Choose exactly one mode; the last call wins: OnboardOptions.UseLocalApp for an app on the hub's PC (also an app QAROS launched, and an app on a member hub's PC after Runtim"
---

# OnboardOptions class

Options of [`Runtime.Onboard`](Quaternar.Qaros.Runtime.md#onboard). Choose exactly one mode; the last call wins:
[`OnboardOptions.UseLocalApp`](#uselocalapp) for an app on the hub's PC (also an app QAROS launched, and an
app on a member hub's PC after [`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember)), or
[`OnboardOptions.UseInvite`](#useinvite) for a companion process of such an app.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L178)

```csharp
public sealed class OnboardOptions
```

## Properties

### OnboardingId {#onboardingid}

Deprecated: an id an earlier onboard returned re-enrolls that persisted slot. Leave it
unset.

```csharp
[Obsolete("Re-enrolling a persisted identity slot is deprecated: leave OnboardingId unset and onboard with OnboardOptions.UseLocalApp or OnboardOptions.UseInvite.")]
public OnboardingId? OnboardingId { get; set; }
```

**Value:** [OnboardingId](Quaternar.Qaros.OnboardingId.md)?

### Presentation {#presentation}

```csharp
public PeerPresentationOptions? Presentation { get; set; }
```

**Value:** [PeerPresentationOptions](Quaternar.Qaros.PeerPresentationOptions.md)

## Methods

| Member | Description |
|---|---|
| [WithPresentation(PeerPresentationOptions)](#withpresentation) |  |
| [UseCode(string)](#usecode) | Onboards with a pairing code: a short code minted for the hub's operators (the QAROS Visualizer shows none: its hub join code is for another hub only), or an addressed code (`qar-code:...`) given by hand. Without [`OnboardOptions.WithHost`](#withhost) it finds this user's hub on this PC by itself. |
| [UseInvite(OnboardingInvite)](#useinvite) | Onboards a companion process (co-process) of an app: the app calls [`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken) once per app session and hands the [`OnboardingInvite.Serialize`](Quaternar.Qaros.OnboardingInvite.md#serialize) bytes to the companion, which turns them back with [`OnboardingInvite.Deserialize`](Quaternar.Qaros.OnboardingInvite.md#deserialize) and onboards with them on a runtime created with [`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage). No discovery, no code. |
| [UseLocalApp(OnboardLocalApp?)](#uselocalapp) | Join the QAROS hub on this PC as a local source app: no code, nothing persisted. The default for a source app running next to the hub. Replaces an earlier mode. |
| [WithHost(string, ushort)](#withhost) | Code onboarding against the hub at `hostname`:`port`. The port is required: hubs claim their onboarding port from a range, so there is no default. Without WithHost, code onboarding finds this user's hub on its own. Deprecated with [`OnboardOptions.UseCode`](#usecode). |
| [WithPeerId(PeerId)](#withpeerid) | Deprecated: join the session under `peerId` instead of a fresh id; it is persisted with the slot and kept by every later rejoin. Not with [`OnboardOptions.UseLocalApp`](#uselocalapp): the hub picks a local app's peer id, and a companion joining with [`OnboardOptions.UseInvite`](#useinvite) keeps the peer id bound to its app tag. |
| [WithGraphicsDevice(GraphicsDeviceId)](#withgraphicsdevice) | Create the session's GPU devices on this adapter. |
| [WithoutGraphicsDevice()](#withoutgraphicsdevice) | Create the session without a graphics device, for an application that never streams media (a companion that only drives app volumes, GUI panels or peers): it starts faster, and its media streaming calls fail with [`StatusCode.GraphicsDeviceNotInitialized`](Quaternar.Qaros.StatusCode.md#graphicsdevicenotinitialized). See [`GraphicsDeviceDisabled`](Quaternar.Qaros.GraphicsDeviceDisabled.md). Not together with [`OnboardOptions.WithGraphicsDevice`](#withgraphicsdevice). |
| [WithExtension(Structure)](#withextension) |  |

### WithPresentation {#withpresentation}

```csharp
public OnboardOptions WithPresentation(PeerPresentationOptions presentation)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `presentation` | [PeerPresentationOptions](Quaternar.Qaros.PeerPresentationOptions.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

### UseCode {#usecode}

Onboards with a pairing code: a short code minted for the hub's operators (the QAROS
Visualizer shows none: its hub join code is for another hub only), or an
addressed code (`qar-code:...`) given by hand. Without
[`OnboardOptions.WithHost`](#withhost) it finds this user's hub on this PC by itself.

```csharp
[Obsolete("Code onboarding is deprecated: use OnboardOptions.UseLocalApp for an app on the hub's PC, or OnboardOptions.UseInvite with an invite from Session.RequestOnboardingInvite for a companion process.")]
public OnboardOptions UseCode(string code)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `code` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

**Remarks**

Deprecated: use [`OnboardOptions.UseLocalApp`](#uselocalapp), or [`OnboardOptions.UseInvite`](#useinvite) for a companion
process. The code is a secret: do not log it or pass it on a command line. Replaces an
earlier mode, including a [`OnboardOptions.WithHost`](#withhost) made before this call.

### UseInvite {#useinvite}

Onboards a companion process (co-process) of an app: the app calls
[`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken)
once per app session and hands the [`OnboardingInvite.Serialize`](Quaternar.Qaros.OnboardingInvite.md#serialize) bytes to
the companion, which turns them back with [`OnboardingInvite.Deserialize`](Quaternar.Qaros.OnboardingInvite.md#deserialize) and
onboards with them on a runtime created with [`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage).
No discovery, no code.

```csharp
public OnboardOptions UseInvite(OnboardingInvite invite)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `invite` | [OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

**Remarks**

The invite stays valid while the app's session lives, so a restarted companion
onboards with the same bytes. One onboard call retries by itself (250 ms doubling to 5 s) while
the app or the hub is away, until it joins, is cancelled, or fails for good (a forged
invite, a denied approval, the app's session gone): bound it with a cancellation token.

The invite is borrowed: the caller keeps ownership and must not dispose it before the
onboard call has completed. Replaces an earlier mode.

### UseLocalApp {#uselocalapp}

Join the QAROS hub on this PC as a local source app: no code, nothing
persisted. The default for a source app running next to the hub. Replaces an earlier
mode.

```csharp
public OnboardOptions UseLocalApp(OnboardLocalApp? localApp = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `localApp` | [OnboardLocalApp](Quaternar.Qaros.OnboardLocalApp.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

### WithHost {#withhost}

Code onboarding against the hub at `hostname`:`port`.
The port is required: hubs claim their onboarding port from a range, so there is no
default. Without WithHost, code onboarding finds this user's hub on its own.
Deprecated with [`OnboardOptions.UseCode`](#usecode).

```csharp
[Obsolete("Code onboarding is deprecated: use OnboardOptions.UseLocalApp for an app on the hub's PC, or OnboardOptions.UseInvite with an invite from Session.RequestOnboardingInvite for a companion process.")]
public OnboardOptions WithHost(string hostname, ushort port)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `hostname` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `port` | [ushort](https://learn.microsoft.com/dotnet/api/system.uint16) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | The mode is an invite ([`OnboardOptions.UseInvite`](#useinvite)). |

### WithPeerId {#withpeerid}

Deprecated: join the session under `peerId` instead of a fresh id;
it is persisted with the slot and kept by every later rejoin. Not with
[`OnboardOptions.UseLocalApp`](#uselocalapp): the hub picks a local app's peer id, and a companion
joining with [`OnboardOptions.UseInvite`](#useinvite) keeps the peer id bound to its app tag.

```csharp
[Obsolete("A planned peer id is deprecated: use OnboardOptions.UseLocalApp (the hub picks the peer id) or OnboardOptions.UseInvite (the invite's app tag keeps the peer id).")]
public OnboardOptions WithPeerId(PeerId peerId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `peerId` | [PeerId](Quaternar.Qaros.PeerId.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

### WithGraphicsDevice {#withgraphicsdevice}

Create the session's GPU devices on this adapter.

```csharp
public OnboardOptions WithGraphicsDevice(GraphicsDeviceId graphicsDevice)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `graphicsDevice` | [GraphicsDeviceId](Quaternar.Qaros.GraphicsDeviceId.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

### WithoutGraphicsDevice {#withoutgraphicsdevice}

Create the session without a graphics device, for an application that never streams
media (a companion that only drives app volumes, GUI panels or peers): it starts faster,
and its media streaming calls fail with
[`StatusCode.GraphicsDeviceNotInitialized`](Quaternar.Qaros.StatusCode.md#graphicsdevicenotinitialized). See
[`GraphicsDeviceDisabled`](Quaternar.Qaros.GraphicsDeviceDisabled.md). Not together with [`OnboardOptions.WithGraphicsDevice`](#withgraphicsdevice).

```csharp
public OnboardOptions WithoutGraphicsDevice()
```

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)

### WithExtension {#withextension}

```csharp
public OnboardOptions WithExtension(Structure extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [Structure](Quaternar.Qaros.Structure.md) |  |

**Returns:** [OnboardOptions](Quaternar.Qaros.OnboardOptions.md)
