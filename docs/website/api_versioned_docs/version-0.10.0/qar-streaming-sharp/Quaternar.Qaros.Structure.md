---
title: "Structure class"
sidebar_label: "Structure"
description: "Base of the extension structures chained onto an options object with its WithExtension method. The options are copied into native memory for the duration of the call that takes them."
---

# Structure class

Base of the extension structures chained onto an options object with its
`WithExtension` method. The options are copied into native memory for the duration
of the call that takes them.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L919)

```csharp
public abstract class Structure
```

**Derived:** [GraphicsDeviceDisabled](Quaternar.Qaros.GraphicsDeviceDisabled.md), [GraphicsDeviceId](Quaternar.Qaros.GraphicsDeviceId.md), [OnboardCode](Quaternar.Qaros.OnboardCode.md), [OnboardHost](Quaternar.Qaros.OnboardHost.md), [OnboardInvite](Quaternar.Qaros.OnboardInvite.md), [OnboardLocalApp](Quaternar.Qaros.OnboardLocalApp.md), [OnboardPeerId](Quaternar.Qaros.OnboardPeerId.md), [PeerDeviceIdentity](Quaternar.Qaros.PeerDeviceIdentity.md), [RenderFrameShowViewOverrides](Quaternar.Qaros.RenderFrameShowViewOverrides.md), [StreamParamsD3D11](Quaternar.Qaros.StreamParamsD3D11.md), [StreamParamsOpenGl](Quaternar.Qaros.StreamParamsOpenGl.md), [StreamParamsVulkan](Quaternar.Qaros.StreamParamsVulkan.md)

## Remarks

An instance belongs to one chain at a time: appending it to a second options object cuts
off whatever followed it in the first, so create a new instance per options object.

## Constructors

### Structure(StructureType) {#ctor}

```csharp
protected Structure(StructureType type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [StructureType](Quaternar.Qaros.StructureType.md) |  |

## Properties

### Type {#type}

```csharp
public StructureType Type { get; }
```

**Value:** [StructureType](Quaternar.Qaros.StructureType.md)
