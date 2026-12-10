---
title: "DeviceCategory enum"
sidebar_label: "DeviceCategory"
description: "What kind of device a peer is (C QarDeviceCategory): the rendering fallback when the peer's PeerSpec.DeviceId and PeerSpec.DeviceFamily are unknown to the application. A new device model never adds a "
---

# DeviceCategory enum

What kind of device a peer is (C `QarDeviceCategory`): the rendering fallback when the
peer's [`PeerSpec.DeviceId`](Quaternar.Qaros.PeerSpec.md#deviceid) and [`PeerSpec.DeviceFamily`](Quaternar.Qaros.PeerSpec.md#devicefamily) are unknown
to the application. A new device model never adds a value; treat an unnamed value as
[`DeviceCategory.Unknown`](#unknown).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L155)

```csharp
public enum DeviceCategory
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unknown"></a>`Unknown` | `0` | Infrastructure, runtime, control, test targets and unrecognised devices. |
| <a id="desktoppc"></a>`DesktopPC` | `1` | A desktop or laptop PC (every source application by default). |
| <a id="server"></a>`Server` | `2` | A server machine. |
| <a id="headset"></a>`Headset` | `3` | A headset or glasses of any model. |
| <a id="visualizer"></a>`Visualizer` | `4` | A Visualizer receiver showing streams on the PC. |
| <a id="camera"></a>`Camera` | `5` | A camera of any model: its capture process. (A build before [`DeviceCategory.Observer`](#observer) also used it for a camera's receiver.) |
| <a id="observer"></a>`Observer` | `6` | A target app that sees the scene through a camera: it blends a camera's RGB-D frames and pose with the mixer's stream. Its device id and name are the camera's. |
