---
title: "SyncFrameD3D11 struct"
sidebar_label: "SyncFrameD3D11"
---

# SyncFrameD3D11 struct

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L2550)

```csharp
public readonly struct SyncFrameD3D11
```

## Constructors

### SyncFrameD3D11(DXGIKeyedMutexSync\[\]) {#ctor}

```csharp
public SyncFrameD3D11(DXGIKeyedMutexSync[] textureSync)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `textureSync` | [DXGIKeyedMutexSync](Quaternar.Qaros.DXGIKeyedMutexSync.md)\[\] |  |

## Properties

### TextureSync {#texturesync}

One entry per frame texture; empty when no external synchronization is needed.

```csharp
public DXGIKeyedMutexSync[] TextureSync { get; }
```

**Value:** [DXGIKeyedMutexSync](Quaternar.Qaros.DXGIKeyedMutexSync.md)\[\]
