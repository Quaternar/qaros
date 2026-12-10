---
title: "QarosDeviceKind enum"
sidebar_label: "QarosDeviceKind"
description: "The device type a QarosView.DeviceSetup view shows the setup of (C QarQarosDeviceKind)."
---

# QarosDeviceKind enum

The device type a [`QarosView.DeviceSetup`](Quaternar.Qaros.QarosView.md#devicesetup) view shows the setup of
(C `QarQarosDeviceKind`).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L95)

```csharp
public enum QarosDeviceKind
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | No device type: every view but [`QarosView.DeviceSetup`](Quaternar.Qaros.QarosView.md#devicesetup). |
| <a id="metaquest"></a>`MetaQuest` | `1` | Meta Quest. |
| <a id="metalens"></a>`Metalens` | `2` | Metalens. |
| <a id="androidxr"></a>`AndroidXr` | `3` | Android XR headsets. |
| <a id="hololens"></a>`HoloLens` | `4` | HoloLens 2. |
