---
title: "PanelContentMessage class"
sidebar_label: "PanelContentMessage"
description: "A message a served panel sent to its content owner, stamped by the mixer that shows it."
---

# PanelContentMessage class

A message a served panel sent to its content owner, stamped by the mixer that shows it.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PanelContentControl.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/PanelContentControl.cs#L100)

```csharp
public sealed class PanelContentMessage
```

## Properties

| Member | Description |
|---|---|
| [Panel](#panel) | The panel that sent it. |
| [User](#user) | The user (the mixer's target peer) whose panel sent it. |
| [Sequence](#sequence) | Counts up per sending mixer and panel, from 1. |
| [Json](#json) | One JSON value, as the page passed it to `qaros.panel.send`. |

### Panel {#panel}

The panel that sent it.

```csharp
public GuiPanelId Panel { get; }
```

**Value:** [GuiPanelId](Quaternar.Qaros.GuiPanelId.md)

### User {#user}

The user (the mixer's target peer) whose panel sent it.

```csharp
public PeerId User { get; }
```

**Value:** [PeerId](Quaternar.Qaros.PeerId.md)

### Sequence {#sequence}

Counts up per sending mixer and panel, from 1.

```csharp
public ulong Sequence { get; }
```

**Value:** [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### Json {#json}

One JSON value, as the page passed it to `qaros.panel.send`.

```csharp
public string Json { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
