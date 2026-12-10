---
title: "RejoinOptions class"
sidebar_label: "RejoinOptions"
description: "Options of the deprecated Runtime.Rejoin."
---

# RejoinOptions class

Options of the deprecated [`Runtime.Rejoin`](Quaternar.Qaros.Runtime.md#rejoin).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L128)

```csharp
[Obsolete("Persisted identity slots are deprecated: onboard on every start with OnboardOptions.UseLocalApp, or OnboardOptions.UseInvite for a companion process.")]
public sealed class RejoinOptions
```

## Constructors

### RejoinOptions(OnboardingId) {#ctor}

```csharp
public RejoinOptions(OnboardingId onboardingId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `onboardingId` | [OnboardingId](Quaternar.Qaros.OnboardingId.md) |  |

## Properties

### OnboardingId {#onboardingid}

The id a previous onboard returned. [`OnboardingId.Default`](Quaternar.Qaros.OnboardingId.md#default) is rejected.

```csharp
public OnboardingId OnboardingId { get; set; }
```

**Value:** [OnboardingId](Quaternar.Qaros.OnboardingId.md)

### Presentation {#presentation}

Presentation updates; null fields keep the persisted values.

```csharp
public PeerPresentationOptions? Presentation { get; set; }
```

**Value:** [PeerPresentationOptions](Quaternar.Qaros.PeerPresentationOptions.md)

## Methods

| Member | Description |
|---|---|
| [WithPresentation(PeerPresentationOptions)](#withpresentation) |  |
| [WithGraphicsDevice(GraphicsDeviceId)](#withgraphicsdevice) | Create the session's GPU devices on this adapter. |
| [WithoutGraphicsDevice()](#withoutgraphicsdevice) | Create the session without a graphics device; see [`GraphicsDeviceDisabled`](Quaternar.Qaros.GraphicsDeviceDisabled.md). Not together with [`RejoinOptions.WithGraphicsDevice`](#withgraphicsdevice). |
| [WithExtension(Structure)](#withextension) |  |

### WithPresentation {#withpresentation}

```csharp
public RejoinOptions WithPresentation(PeerPresentationOptions presentation)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `presentation` | [PeerPresentationOptions](Quaternar.Qaros.PeerPresentationOptions.md) |  |

**Returns:** [RejoinOptions](Quaternar.Qaros.RejoinOptions.md)

### WithGraphicsDevice {#withgraphicsdevice}

Create the session's GPU devices on this adapter.

```csharp
public RejoinOptions WithGraphicsDevice(GraphicsDeviceId graphicsDevice)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `graphicsDevice` | [GraphicsDeviceId](Quaternar.Qaros.GraphicsDeviceId.md) |  |

**Returns:** [RejoinOptions](Quaternar.Qaros.RejoinOptions.md)

### WithoutGraphicsDevice {#withoutgraphicsdevice}

Create the session without a graphics device; see [`GraphicsDeviceDisabled`](Quaternar.Qaros.GraphicsDeviceDisabled.md).
Not together with [`RejoinOptions.WithGraphicsDevice`](#withgraphicsdevice).

```csharp
public RejoinOptions WithoutGraphicsDevice()
```

**Returns:** [RejoinOptions](Quaternar.Qaros.RejoinOptions.md)

### WithExtension {#withextension}

```csharp
public RejoinOptions WithExtension(Structure extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [Structure](Quaternar.Qaros.Structure.md) |  |

**Returns:** [RejoinOptions](Quaternar.Qaros.RejoinOptions.md)
