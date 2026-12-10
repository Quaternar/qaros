---
title: "RenderLoop enum"
sidebar_label: "RenderLoop"
description: "When a render sender's application renders its frames."
---

# RenderLoop enum

When a render sender's application renders its frames.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L330)

```csharp
public enum RenderLoop
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="requestdriven"></a>`RequestDriven` | `0` | The application renders a frame when the receiver asks: begin-frame waits for the receiver's render request and renders for the display time it names. The default. |
| <a id="freerunning"></a>`FreeRunning` | `1` | The application renders from a loop of its own, at its own rate, and polls [`RenderSender.TryBeginFrame`](Quaternar.Qaros.RenderSender.md#trybeginframe): begin-frame waits only for the receiver to have a destination ready, and the view poses are predicted from the newest head pose for when the frame will be shown. |
