---
title: "ColorAlphaMode enum"
sidebar_label: "ColorAlphaMode"
description: "What a render sender's colour alpha means. Published with the stream, so a receiver composites by it instead of guessing."
---

# ColorAlphaMode enum

What a render sender's colour alpha means. Published with the stream, so a receiver
composites by it instead of guessing.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L291)

```csharp
public enum ColorAlphaMode
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unspecified"></a>`Unspecified` | `0` | Not declared: a receiver keeps its own default. |
| <a id="opaque"></a>`Opaque` | `1` | The alpha channel means nothing; every pixel is fully covered. |
| <a id="premultiplied"></a>`Premultiplied` | `2` | The colour is premultiplied by the alpha, and the alpha is the pixel's coverage: what a renderer produces drawing over a transparent-black clear. |
| <a id="straight"></a>`Straight` | `3` | The colour is not multiplied by the alpha, and the alpha is the pixel's coverage. The sender premultiplies the colour before the frame leaves the application, so the stream publishes Premultiplied. Costs one shader pass per frame. |
