---
title: "SessionChangeCause enum"
sidebar_label: "SessionChangeCause"
description: "Why a session moved into another session id (C QarSessionChangeCause). Informational: the move is the same. Treat a value not named here as SessionChangeCause.Rotated."
---

# SessionChangeCause enum

Why a session moved into another session id (C `QarSessionChangeCause`).
Informational: the move is the same. Treat a value not named here as [`SessionChangeCause.Rotated`](#rotated).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L113)

```csharp
public enum SessionChangeCause
```

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | No move: a state change within the same session. |
| <a id="rotated"></a>`Rotated` | `1` | The hub serves a new session of its own: its operator started a new session, a member hub left its primary, or this app missed the announcement of a join. |
| <a id="joinedprimary"></a>`JoinedPrimary` | `2` | The hub this app paired with joined another hub as its member; the session moved into that primary hub's session. |
