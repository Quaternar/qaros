---
title: "AppVolumeLifetimeStatus enum"
sidebar_label: "AppVolumeLifetimeStatus"
---

# AppVolumeLifetimeStatus enum

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L389)

```csharp
public enum AppVolumeLifetimeStatus
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="active"></a>`Active` | `0` |  |
| <a id="closed"></a>`Closed` | `1` | Retired with [`AppVolumeControl.Close`](Quaternar.Qaros.AppVolumeControl.md#close). A render sender bound to it hands out no more frames; recreate the volume to stream into it again. |
