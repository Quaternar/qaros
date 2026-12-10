---
title: "ColorEncoding enum"
sidebar_label: "ColorEncoding"
description: "What the numbers in a render sender's colour texture mean. Whatever is declared, the stream carries sRGB-encoded colour: a linear colour is encoded by the sender."
---

# ColorEncoding enum

What the numbers in a render sender's colour texture mean. Whatever is declared, the stream
carries sRGB-encoded colour: a linear colour is encoded by the sender.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L314)

```csharp
public enum ColorEncoding
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="srgb"></a>`Srgb` | `0` | sRGB-encoded, as a display shows it: what a renderer stores in an sRGB render target. The default; nothing is converted. |
| <a id="linear"></a>`Linear` | `1` | Linear light, as a renderer stores it in a plain UNORM render target without encoding. The sender encodes it, at one GPU pass per frame. 8-bit linear values have already lost precision in the darks; R16G16B16A16 keeps them. |
