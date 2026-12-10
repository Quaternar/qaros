---
title: "GuiPanelContentType enum"
sidebar_label: "GuiPanelContentType"
description: "What a GUI panel shows. Fixed at creation: GuiPanelControl.NavigateToUri on a stream panel fails with StatusCode.GuiPanelChangeNotPermitted."
---

# GuiPanelContentType enum

What a GUI panel shows. Fixed at creation: [`GuiPanelControl.NavigateToUri`](Quaternar.Qaros.GuiPanelControl.md#navigatetouri) on a
stream panel fails with [`StatusCode.GuiPanelChangeNotPermitted`](Quaternar.Qaros.StatusCode.md#guipanelchangenotpermitted).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L563)

```csharp
public enum GuiPanelContentType
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="websiteuri"></a>`WebsiteUri` | `0` |  |
| <a id="streamid"></a>`StreamId` | `1` | The video of a [`PrimarylessVideoSender`](Quaternar.Qaros.PrimarylessVideoSender.md) owned by the same session. |
| <a id="served"></a>`Served` | `2` | A page of a content bundle its owner serves over the session; see [`PanelContentControl`](Quaternar.Qaros.PanelContentControl.md). |
