---
title: "Handedness enum"
sidebar_label: "Handedness"
description: "Left or right: which hand made a gesture, and the handedness of the axes of a GeoAnchorFrame."
---

# Handedness enum

Left or right: which hand made a gesture, and the handedness of the axes of a
[`GeoAnchorFrame`](Quaternar.Qaros.GeoAnchorFrame.md).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L196)

```csharp
public enum Handedness
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unspecified"></a>`Unspecified` | `0` | None given: a gesture no single hand made (two-hand gestures), or a default-initialized value. A [`GeoAnchorFrame`](Quaternar.Qaros.GeoAnchorFrame.md) with it is rejected with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported). |
| <a id="left"></a>`Left` | `1` |  |
| <a id="right"></a>`Right` | `2` |  |
