---
title: "RenderViewPose struct"
sidebar_label: "RenderViewPose"
description: "The pose and field of view to render one view with, from RenderSender.NextRenderPose."
---

# RenderViewPose struct

The pose and field of view to render one view with, from
[`RenderSender.NextRenderPose`](Quaternar.Qaros.RenderSender.md#nextrenderpose).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L606)

```csharp
public readonly struct RenderViewPose
```

## Constructors

### RenderViewPose(Pose, Fov) {#ctor}

```csharp
public RenderViewPose(Pose pose, Fov fov)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `pose` | [Pose](Quaternar.Qaros.Mathematics.Pose.md) |  |
| `fov` | [Fov](Quaternar.Qaros.Fov.md) |  |

## Properties

### Pose {#pose}

In the bound app volume's app content space, as [`RenderFrameInfo.GetViewPose`](Quaternar.Qaros.RenderFrameInfo.md#getviewpose) hands it out.

```csharp
public Pose Pose { get; }
```

**Value:** [Pose](Quaternar.Qaros.Mathematics.Pose.md)

### Fov {#fov}

In view space, radians.

```csharp
public Fov Fov { get; }
```

**Value:** [Fov](Quaternar.Qaros.Fov.md)
