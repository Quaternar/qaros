---
title: "VideoTextureOpenGl struct"
sidebar_label: "VideoTextureOpenGl"
---

# VideoTextureOpenGl struct

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L2591)

```csharp
public readonly struct VideoTextureOpenGl
```

## Constructors

### VideoTextureOpenGl(TextureSize, uint) {#ctor}

```csharp
public VideoTextureOpenGl(TextureSize size, uint texture)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `size` | [TextureSize](Quaternar.Qaros.TextureSize.md) |  |
| `texture` | [uint](https://learn.microsoft.com/dotnet/api/system.uint32) |  |

## Properties

### Size {#size}

```csharp
public TextureSize Size { get; }
```

**Value:** [TextureSize](Quaternar.Qaros.TextureSize.md)

### Texture {#texture}

The GL texture name.

```csharp
public uint Texture { get; }
```

**Value:** [uint](https://learn.microsoft.com/dotnet/api/system.uint32)
