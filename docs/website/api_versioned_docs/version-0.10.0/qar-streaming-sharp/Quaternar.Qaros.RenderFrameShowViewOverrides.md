---
title: "RenderFrameShowViewOverrides class"
sidebar_label: "RenderFrameShowViewOverrides"
description: "Extension of RenderFrameShow: the pose or field of view a view was really rendered with, when it differs from what RenderSender.BeginFrame handed out. RenderFrameShow.WithViewOverrides chains one."
---

# RenderFrameShowViewOverrides class

Extension of [`RenderFrameShow`](Quaternar.Qaros.RenderFrameShow.md): the pose or field of view a view was really
rendered with, when it differs from what [`RenderSender.BeginFrame`](Quaternar.Qaros.RenderSender.md#beginframe) handed out.
[`RenderFrameShow.WithViewOverrides`](Quaternar.Qaros.RenderFrameShow.md#withviewoverrides) chains one.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L1326)

```csharp
public sealed class RenderFrameShowViewOverrides : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → RenderFrameShowViewOverrides

## Constructors

### RenderFrameShowViewOverrides() {#ctor}

```csharp
public RenderFrameShowViewOverrides()
```

## Properties

### ViewOverrides {#viewoverrides}

At most 8 are sent; the rest are silently dropped.

```csharp
public RenderFrameViewOverride[] ViewOverrides { get; set; }
```

**Value:** [RenderFrameViewOverride](Quaternar.Qaros.RenderFrameViewOverride.md)\[\]
