---
title: "GesturePhase enum"
sidebar_label: "GesturePhase"
---

# GesturePhase enum

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L426)

```csharp
public enum GesturePhase
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="started"></a>`Started` | `0` |  |
| <a id="updated"></a>`Updated` | `1` |  |
| <a id="ended"></a>`Ended` | `2` |  |
| <a id="instant"></a>`Instant` | `3` | A single event with no lifecycle: no started, updated or ended phase follows. |
| <a id="canceled"></a>`Canceled` | `4` |  |
