---
title: "PeerPresence enum"
sidebar_label: "PeerPresence"
description: "Whether a peer is here, as an application should act on it (C QarPeerPresence). Render for, wait for and count PeerPresence.Online and PeerPresence.Unknown peers (PeerSpec.IsReachable). The hub's own "
---

# PeerPresence enum

Whether a peer is here, as an application should act on it (C `QarPeerPresence`).
Render for, wait for and count [`PeerPresence.Online`](#online) and [`PeerPresence.Unknown`](#unknown) peers
([`PeerSpec.IsReachable`](Quaternar.Qaros.PeerSpec.md#isreachable)). The hub's own view of the session decides
[`PeerPresence.Online`](#online) and [`PeerPresence.Offline`](#offline); a leave the peer announced decides
[`PeerPresence.Leaving`](#leaving) and [`PeerPresence.Retired`](#retired).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L35)

```csharp
public enum PeerPresence
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unknown"></a>`Unknown` | `0` | The hub has not reconciled the peer yet (an older hub that never does, or one that just started). Nothing says it is gone: treat it like [`PeerPresence.Online`](#online). |
| <a id="online"></a>`Online` | `1` | The hub sees the peer in the session. |
| <a id="offline"></a>`Offline` | `2` | The hub no longer sees the peer: a crash, a kill, a network loss or a short drop. It reads [`PeerPresence.Online`](#online) again once it is back, without doing anything. |
| <a id="leaving"></a>`Leaving` | `3` | The peer announced it is leaving (a clean exit); it may come back under its id. |
| <a id="retired"></a>`Retired` | `4` | The peer left for good and never comes back under its id. |
