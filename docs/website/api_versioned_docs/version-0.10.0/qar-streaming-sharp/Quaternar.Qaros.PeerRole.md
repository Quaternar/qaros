---
title: "PeerRole enum"
sidebar_label: "PeerRole"
description: "What a peer is in the streaming graph (C QarPeerRole). An application using this API is always PeerRole.Source; it renders for peers whose role is PeerRole.Target."
---

# PeerRole enum

What a peer is in the streaming graph (C `QarPeerRole`). An application using this
API is always [`PeerRole.Source`](#source); it renders for peers whose role is [`PeerRole.Target`](#target).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L133)

```csharp
public enum PeerRole
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="internal"></a>`Internal` | `0` | QAROS pipeline infrastructure the hub launched itself. |
| <a id="source"></a>`Source` | `1` | Provides content: a source application or a camera capture process. |
| <a id="target"></a>`Target` | `2` | Shows content: a headset's serving app, a Visualizer receiver, a camera's receiver slot. |
| <a id="runtime"></a>`Runtime` | `3` | A QAROS runtime (hub) process. |
| <a id="control"></a>`Control` | `4` | The operator's Visualizer control session. |
