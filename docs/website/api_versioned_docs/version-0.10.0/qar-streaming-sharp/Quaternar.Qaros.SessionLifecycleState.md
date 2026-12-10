---
title: "SessionLifecycleState enum"
sidebar_label: "SessionLifecycleState"
description: "Where a session stands in its hub's session lifecycle (C QarSessionLifecycleState); see Session.SubscribeLifecycle. Treat a value not named here as SessionLifecycleState.HubUnreachable."
---

# SessionLifecycleState enum

Where a session stands in its hub's session lifecycle (C `QarSessionLifecycleState`);
see [`Session.SubscribeLifecycle`](Quaternar.Qaros.Session.md#subscribelifecycle-eventhandler-sessionlifecyclechangedeventargs).
Treat a value not named here as [`SessionLifecycleState.HubUnreachable`](#hubunreachable).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L60)

```csharp
public enum SessionLifecycleState
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="connected"></a>`Connected` | `0` | In the hub's current session; traffic flows. |
| <a id="migrating"></a>`Migrating` | `1` | Moving into another session in place; traffic resumes once [`SessionLifecycleState.Connected`](#connected). |
| <a id="hubunreachable"></a>`HubUnreachable` | `2` | The hub has not answered for a while; the session keeps trying by itself. |
| <a id="repairrequired"></a>`RePairRequired` | `3` | The hub no longer admits this app (its approval was revoked, it missed too many rotations, or the hub was reset to a new install). Terminal: dispose the session, onboard again and recreate what the app owns. |
