---
title: "PixelFormat enum"
sidebar_label: "PixelFormat"
---

# PixelFormat enum

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L270)

```csharp
public enum PixelFormat
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="r32float"></a>`R32Float` | `2` |  |
| <a id="r8g8b8a8"></a>`R8G8B8A8` | `51` |  |
| <a id="b8g8r8a8"></a>`B8G8R8A8` | `53` |  |
| <a id="b8g8r8x8"></a>`B8G8R8X8` | `56` | Four-byte BGR colour with an unused X byte. X is not alpha. |
| <a id="r16g16b16a16"></a>`R16G16B16A16` | `55` |  |
| <a id="d16unorm"></a>`D16Unorm` | `100` | 16-bit normalized depth; render sender depth only, widened to 32-bit float before it is sent. |
| <a id="d32float"></a>`D32Float` | `101` |  |
| <a id="d24unorms8uint"></a>`D24UnormS8Uint` | `102` | Depth-stencil; OpenGL or Vulkan render sender depth only. The stencil is dropped, the depth widened to 32-bit float. |
| <a id="d32floats8x24uint"></a>`D32FloatS8X24Uint` | `103` | Depth-stencil; OpenGL or Vulkan render sender depth only. The stencil is dropped, the depth sent as 32-bit float. |
