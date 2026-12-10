---
title: "OnboardPeerId class"
sidebar_label: "OnboardPeerId"
description: "Deprecated extension: join the session under a caller-chosen peer id instead of a freshly minted one, behind the deprecated OnboardOptions.WithPeerId. The id is persisted with the slot, so a later rej"
---

# OnboardPeerId class

Deprecated extension: join the session under a caller-chosen peer id
instead of a freshly minted one, behind the deprecated
[`OnboardOptions.WithPeerId`](Quaternar.Qaros.OnboardOptions.md#withpeerid). The id is persisted with
the slot, so a later rejoin keeps it. A zero id is rejected with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L954)

```csharp
[Obsolete("A planned peer id is deprecated: use OnboardOptions.UseLocalApp (the hub picks the peer id) or OnboardOptions.UseInvite (the invite's app tag keeps the peer id).")]
public sealed class OnboardPeerId : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → OnboardPeerId

## Constructors

### OnboardPeerId(PeerId) {#ctor}

```csharp
public OnboardPeerId(PeerId peerId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `peerId` | [PeerId](Quaternar.Qaros.PeerId.md) |  |

## Properties

### PeerId {#peerid}

```csharp
public PeerId PeerId { get; set; }
```

**Value:** [PeerId](Quaternar.Qaros.PeerId.md)
