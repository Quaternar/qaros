---
title: "SessionLifecycleChangedEventArgs class"
sidebar_label: "SessionLifecycleChangedEventArgs"
description: "One state of a session's lifecycle (C QarSessionLifecycleInfo): a snapshot, safe to keep. Delivered by Session.SubscribeLifecycle and returned by Session.GetLifecycleState."
---

# SessionLifecycleChangedEventArgs class

One state of a session's lifecycle (C `QarSessionLifecycleInfo`): a snapshot, safe to
keep. Delivered by [`Session.SubscribeLifecycle`](Quaternar.Qaros.Session.md#subscribelifecycle-eventhandler-sessionlifecyclechangedeventargs)
and returned by [`Session.GetLifecycleState`](Quaternar.Qaros.Session.md#getlifecyclestate).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [SessionLifecycleChangedEventArgs.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/Events/SessionLifecycleChangedEventArgs.cs#L12)

```csharp
public sealed class SessionLifecycleChangedEventArgs : EventArgs
```

**Inherits:** [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → SessionLifecycleChangedEventArgs

## Constructors

### SessionLifecycleChangedEventArgs(SessionLifecycleState, SessionChangeCause, SessionId, SessionId?, string) {#ctor}

```csharp
public SessionLifecycleChangedEventArgs(SessionLifecycleState state, SessionChangeCause cause, SessionId sessionId, SessionId? previousSessionId, string reason)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `state` | [SessionLifecycleState](Quaternar.Qaros.SessionLifecycleState.md) |  |
| `cause` | [SessionChangeCause](Quaternar.Qaros.SessionChangeCause.md) |  |
| `sessionId` | [SessionId](Quaternar.Qaros.SessionId.md) |  |
| `previousSessionId` | [SessionId](Quaternar.Qaros.SessionId.md)? |  |
| `reason` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Properties

| Member | Description |
|---|---|
| [State](#state) | Where the session stands now. |
| [Cause](#cause) | Why the latest move happened; [`SessionChangeCause.None`](Quaternar.Qaros.SessionChangeCause.md#none) on a state that is not part of a move. |
| [SessionId](#sessionid) | The session the app is in now: during [`SessionLifecycleState.Migrating`](Quaternar.Qaros.SessionLifecycleState.md#migrating) still the old one, the new one once the move completed. [`Session.GetId`](Quaternar.Qaros.Session.md#getid) returns the same. |
| [PreviousSessionId](#previoussessionid) | The session it moved from, on the state that ends a move; null otherwise. |
| [Reason](#reason) | Text for logs and the operator, never a secret; empty from [`Session.GetLifecycleState`](Quaternar.Qaros.Session.md#getlifecyclestate). |

### State {#state}

Where the session stands now.

```csharp
public SessionLifecycleState State { get; }
```

**Value:** [SessionLifecycleState](Quaternar.Qaros.SessionLifecycleState.md)

### Cause {#cause}

Why the latest move happened; [`SessionChangeCause.None`](Quaternar.Qaros.SessionChangeCause.md#none) on a state that is not
part of a move.

```csharp
public SessionChangeCause Cause { get; }
```

**Value:** [SessionChangeCause](Quaternar.Qaros.SessionChangeCause.md)

### SessionId {#sessionid}

The session the app is in now: during [`SessionLifecycleState.Migrating`](Quaternar.Qaros.SessionLifecycleState.md#migrating) still
the old one, the new one once the move completed. [`Session.GetId`](Quaternar.Qaros.Session.md#getid) returns the
same.

```csharp
public SessionId SessionId { get; }
```

**Value:** [SessionId](Quaternar.Qaros.SessionId.md)

### PreviousSessionId {#previoussessionid}

The session it moved from, on the state that ends a move; null otherwise.

```csharp
public SessionId? PreviousSessionId { get; }
```

**Value:** [SessionId](Quaternar.Qaros.SessionId.md)?

### Reason {#reason}

Text for logs and the operator, never a secret; empty from [`Session.GetLifecycleState`](Quaternar.Qaros.Session.md#getlifecyclestate).

```csharp
public string Reason { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
