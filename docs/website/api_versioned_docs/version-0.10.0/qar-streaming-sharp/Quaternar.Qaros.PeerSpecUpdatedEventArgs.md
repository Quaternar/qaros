---
title: "PeerSpecUpdatedEventArgs class"
sidebar_label: "PeerSpecUpdatedEventArgs"
description: "One peer update; PeerSpecUpdatedEventArgs.Peer is a snapshot, safe to keep."
---

# PeerSpecUpdatedEventArgs class

One peer update; [`PeerSpecUpdatedEventArgs.Peer`](#peer) is a snapshot, safe to keep.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PeerSpecUpdatedEventArgs.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/Events/PeerSpecUpdatedEventArgs.cs#L12)

```csharp
public sealed class PeerSpecUpdatedEventArgs : EventArgs
```

**Inherits:** [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → PeerSpecUpdatedEventArgs

## Constructors

### PeerSpecUpdatedEventArgs(PeerSpec) {#ctor}

```csharp
public PeerSpecUpdatedEventArgs(PeerSpec peer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `peer` | [PeerSpec](Quaternar.Qaros.PeerSpec.md) |  |

## Properties

### Peer {#peer}

```csharp
public PeerSpec Peer { get; }
```

**Value:** [PeerSpec](Quaternar.Qaros.PeerSpec.md)
