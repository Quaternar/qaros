---
title: "QarosView enum"
sidebar_label: "QarosView"
description: "A predefined view of the QAROS Visualizer (C QarQarosView), opened with Session.OpenQarosView. Each is the dialog the qaros://visualizer link of the same name opens."
---

# QarosView enum

A predefined view of the QAROS Visualizer (C `QarQarosView`), opened with
[`Session.OpenQarosView`](Quaternar.Qaros.Session.md#openqarosview). Each is the dialog the qaros://visualizer link of the
same name opens.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L81)

```csharp
public enum QarosView
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="pairheadsetqr"></a>`PairHeadsetQr` | `1` | The Pair Headset QR code of the Devices tab. |
| <a id="roomoriginqr"></a>`RoomOriginQr` | `2` | The Room Origin marker: the QR code headsets anchor the room to. |
| <a id="devicesetup"></a>`DeviceSetup` | `3` | The setup steps of one device type, named by a [`QarosDeviceKind`](Quaternar.Qaros.QarosDeviceKind.md). |
