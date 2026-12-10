---
title: "VideoFrameLayout class"
sidebar_label: "VideoFrameLayout"
description: "The views of a video frame and the textures backing them."
---

# VideoFrameLayout class

The views of a video frame and the textures backing them.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L1857)

```csharp
public sealed class VideoFrameLayout
```

## Constructors

### VideoFrameLayout() {#ctor}

```csharp
public VideoFrameLayout()
```

## Properties

### Views {#views}

At most 8 are sent; the rest are silently dropped.

```csharp
public VideoFrameView[] Views { get; set; }
```

**Value:** [VideoFrameView](Quaternar.Qaros.VideoFrameView.md)\[\]

### Textures {#textures}

At most 4 are sent; the rest are silently dropped.

```csharp
public TextureSize[] Textures { get; set; }
```

**Value:** [TextureSize](Quaternar.Qaros.TextureSize.md)\[\]
