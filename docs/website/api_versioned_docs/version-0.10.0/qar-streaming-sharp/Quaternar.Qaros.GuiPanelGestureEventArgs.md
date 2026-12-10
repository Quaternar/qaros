---
title: "GuiPanelGestureEventArgs class"
sidebar_label: "GuiPanelGestureEventArgs"
---

# GuiPanelGestureEventArgs class

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarGuiPanelUpdatedEventArgs.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/Events/QarGuiPanelUpdatedEventArgs.cs#L19)

```csharp
public sealed class GuiPanelGestureEventArgs : EventArgs
```

**Inherits:** [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → GuiPanelGestureEventArgs

## Constructors

### GuiPanelGestureEventArgs(GuiPanelGestureEvent) {#ctor}

```csharp
public GuiPanelGestureEventArgs(GuiPanelGestureEvent gestureEvent)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `gestureEvent` | [GuiPanelGestureEvent](Quaternar.Qaros.GuiPanelGestureEvent.md) |  |

## Properties

### GestureEvent {#gestureevent}

```csharp
public GuiPanelGestureEvent GestureEvent { get; }
```

**Value:** [GuiPanelGestureEvent](Quaternar.Qaros.GuiPanelGestureEvent.md)
