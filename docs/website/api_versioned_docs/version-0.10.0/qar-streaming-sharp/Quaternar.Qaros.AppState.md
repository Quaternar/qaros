---
title: "AppState enum"
sidebar_label: "AppState"
description: "The state a peer last claimed about itself. Deprecated: read PeerSpec.Presence. Every peer claims AppState.Running as soon as it joins, so the value says nothing beyond \"joined\", never \"finished confi"
---

# AppState enum

The state a peer last claimed about itself. Deprecated: read [`PeerSpec.Presence`](Quaternar.Qaros.PeerSpec.md#presence).
Every peer claims [`AppState.Running`](#running) as soon as it joins, so the value says nothing beyond
"joined", never "finished configuring".

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L17)

```csharp
[Obsolete("Read PeerSpec.Presence (PeerPresence) instead. AppState.Running only means the peer joined.")]
public enum AppState
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unknown"></a>`Unknown` | `0` |  |
| <a id="initializing"></a>`Initializing` | `1` |  |
| <a id="running"></a>`Running` | `10` |  |
| <a id="shuttingdown"></a>`ShuttingDown` | `100` |  |
| <a id="retired"></a>`Retired` | `200` | The peer left for good and never comes back under its id. |
