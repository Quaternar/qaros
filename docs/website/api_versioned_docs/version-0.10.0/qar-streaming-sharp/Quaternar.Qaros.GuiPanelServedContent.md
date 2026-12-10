---
title: "GuiPanelServedContent class"
sidebar_label: "GuiPanelServedContent"
description: "What a served GUI panel shows: one entry page of a content bundle."
---

# GuiPanelServedContent class

What a served GUI panel shows: one entry page of a content bundle.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PanelContentControl.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/PanelContentControl.cs#L64)

```csharp
public sealed class GuiPanelServedContent
```

## Constructors

### GuiPanelServedContent(PanelContentBundleId, string) {#ctor}

```csharp
public GuiPanelServedContent(PanelContentBundleId bundle, string entry)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bundle` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |
| `entry` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Properties

### Bundle {#bundle}

The bundle; its publisher owns the content.

```csharp
public PanelContentBundleId Bundle { get; }
```

**Value:** [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md)

### Entry {#entry}

Path of the page inside the bundle, for example `inspector/index.html`.

```csharp
public string Entry { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
