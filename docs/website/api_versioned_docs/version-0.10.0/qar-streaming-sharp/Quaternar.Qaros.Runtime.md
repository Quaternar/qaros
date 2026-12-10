---
title: "Runtime class"
sidebar_label: "Runtime"
description: "Produces a process's sessions. Create it after Library.Init; every Session comes from Runtime.Onboard on it."
---

# Runtime class

Produces a process's sessions. Create it after [`Library.Init`](Quaternar.Qaros.Library.md#init); every
[`Session`](Quaternar.Qaros.Session.md) comes from [`Runtime.Onboard`](#onboard) on it.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [Runtime.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/Runtime.cs#L25)

```csharp
public sealed class Runtime : IDisposable
```

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Remarks

The canonical startup: [`Runtime.Onboard`](#onboard) on every start, nothing persisted. An app on
the hub's PC (also one QAROS launched) uses [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp); its
companion process uses [`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite) on a runtime created with
[`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage); on a member hub's PC an app first runs
[`Runtime.JoinHubAsMember`](#joinhubasmember), then onboards as a local app redeeming
[`OnboardLocalApp.RemoteAppGrant`](Quaternar.Qaros.OnboardLocalApp.md#remoteappgrant).

Dispose sessions before the runtime, and the runtime before [`Library.Destroy`](Quaternar.Qaros.Library.md#destroy).

## Methods

| Member | Description |
|---|---|
| [Create(RuntimeOptions?)](#create) | Creates the runtime. Set [`RuntimeOptions.RuntimeBinariesFolderPath`](Quaternar.Qaros.RuntimeOptions.md#runtimebinariesfolderpath) to the SDK `bin` folder the native library was loaded from: left empty, sessions still work but [`Session.InviteTargetApp`](Quaternar.Qaros.Session.md#invitetargetapp) never completes. |
| [Rejoin(RejoinOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#rejoin) | Deprecated: restores the session last persisted for [`RejoinOptions.OnboardingId`](Quaternar.Qaros.RejoinOptions.md#onboardingid). Blocks until the restore validated or failed. Onboard with [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp) or [`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite) on every start instead. |
| [RejoinAsync(RejoinOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#rejoinasync) | Deprecated async [`Runtime.Rejoin`](#rejoin): returns at once, and the task completes on a library thread with the same results. |
| [Onboard(OnboardOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#onboard) | Joins the session with the mode chosen by [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp) or [`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite), and blocks until it succeeded or failed. Call it on every start: neither mode persists anything to come back to. |
| [OnboardAsync(OnboardOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#onboardasync) | Async [`Runtime.Onboard`](#onboard): returns at once and keeps the UI responsive; the task completes with the same results. Canceling `cancellationToken` cancels the task. |
| [Forget(ForgetOptions)](#forget) | Deprecated: erases everything stored for an identity slot: certificate, persisted peer id and session state. A local-app or invite onboarding persists nothing to forget; revoke a local app's approval in the QAROS hub instead. |
| [CreateMemberHubInvitation(MemberHubInvitationOptions, CancellationToken)](#creatememberhubinvitation) | Member-hub invitation, on the primary hub's PC: asks the QAROS hub on this PC, the session's primary, for an invitation that joins the hub on another PC as its member. Carry its [`MemberHubInvitation.Serialize`](Quaternar.Qaros.MemberHubInvitation.md#serialize) bytes to your app on that PC, which calls [`Runtime.JoinHubAsMember`](#joinhubasmember). Blocks until the hub answers. Needs no session. |
| [JoinHubAsMember(JoinHubAsMemberOptions, IProgress&lt;ActionProgress&gt;?, CancellationToken)](#joinhubasmember) | Member-hub invitation, on the joining PC: joins the QAROS hub on this PC to the invitation's primary hub as a member. It does not onboard this app: call [`Runtime.Onboard`](#onboard) with a local-app onboarding afterwards, which then needs no prompt. |
| [Dispose()](#dispose) | Releases this process's runtime handle. Dispose its sessions first. Does not shut down the shared Hub or other applications using it. |

### Create {#create}

Creates the runtime. Set [`RuntimeOptions.RuntimeBinariesFolderPath`](Quaternar.Qaros.RuntimeOptions.md#runtimebinariesfolderpath) to the
SDK `bin` folder the native library was loaded from: left empty, sessions still
work but [`Session.InviteTargetApp`](Quaternar.Qaros.Session.md#invitetargetapp) never completes.

```csharp
public static Result<Runtime> Create(RuntimeOptions? options = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [RuntimeOptions](Quaternar.Qaros.RuntimeOptions.md) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Runtime](Quaternar.Qaros.Runtime.md)&gt;

### Rejoin {#rejoin}

Deprecated: restores the session last persisted for
[`RejoinOptions.OnboardingId`](Quaternar.Qaros.RejoinOptions.md#onboardingid). Blocks until the restore validated or failed.
Onboard with [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp) or
[`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite) on every start instead.

```csharp
[Obsolete("Persisted identity slots are deprecated: onboard on every start with OnboardOptions.UseLocalApp, or OnboardOptions.UseInvite for a companion process.")]
public Result<Session> Rejoin(RejoinOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [RejoinOptions](Quaternar.Qaros.RejoinOptions.md) | The onboarding id to restore, and optional presentation and GPU. |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; | Optional progress reports. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancels the restore; the call then returns a failure. |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Session](Quaternar.Qaros.Session.md)&gt;

**Remarks**

The session keeps the peer id the onboard persisted. Presentation fields left null keep
their persisted values.

Expected failures: [`StatusCode.OnboardingSessionNotFound`](Quaternar.Qaros.StatusCode.md#onboardingsessionnotfound) means this slot has
nothing persisted here, fall back to [`Runtime.Onboard`](#onboard).
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) means the onboarding id is
[`OnboardingId.Default`](Quaternar.Qaros.OnboardingId.md#default), or the runtime was created with
[`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage), which persists no slot.

`progress` is reported from a library thread while this call blocks.
A [`Progress<T>`](https://learn.microsoft.com/dotnet/api/system.progress-1) created on a UI thread posts there, so do not block that
thread on this call if you want to see the reports.

### RejoinAsync {#rejoinasync}

Deprecated async [`Runtime.Rejoin`](#rejoin): returns at once, and the task completes on a
library thread with the same results.

```csharp
[Obsolete("Persisted identity slots are deprecated: onboard on every start with OnboardOptions.UseLocalApp, or OnboardOptions.UseInvite for a companion process.")]
public Task<Result<Session>> RejoinAsync(RejoinOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [RejoinOptions](Quaternar.Qaros.RejoinOptions.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[Session](Quaternar.Qaros.Session.md)&gt;&gt;

### Onboard {#onboard}

Joins the session with the mode chosen by [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp) or
[`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite), and blocks until it succeeded or failed. Call it
on every start: neither mode persists anything to come back to.

```csharp
public Result<OnboardSession> Onboard(OnboardOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [OnboardOptions](Quaternar.Qaros.OnboardOptions.md) | The onboarding mode and its optional extensions. |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; | Optional progress reports, for an onboarding UI. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) | Cancels the onboarding; the call then returns a failure. |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardSession](Quaternar.Qaros.OnboardSession.md)&gt;

**Remarks**

Expected failures: [`StatusCode.OnboardingApprovalDenied`](Quaternar.Qaros.StatusCode.md#onboardingapprovaldenied) means the user
denied the app in the QAROS hub, or another executable already redeemed the
[`OnboardLocalApp.RemoteAppGrant`](Quaternar.Qaros.OnboardLocalApp.md#remoteappgrant); [`StatusCode.OnboardingApprovalTimeout`](Quaternar.Qaros.StatusCode.md#onboardingapprovaltimeout)
means nobody answered the approval prompt. [`StatusCode.OnboardingHubUnreachable`](Quaternar.Qaros.StatusCode.md#onboardinghubunreachable)
means no hub answered: check that it runs. An invite onboarding retries by itself and
fails only for what no retry changes: a forged invite, the approval denied, or the app
session that minted the invite gone. [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) means an
[`OnboardLocalApp.Tag`](Quaternar.Qaros.OnboardLocalApp.md#tag) the runtime refuses, an invalid
[`OnboardLocalApp.RemoteAppGrant`](Quaternar.Qaros.OnboardLocalApp.md#remoteappgrant), or a GPU the session cannot create its
devices on.

The returned [`OnboardSession.OnboardingId`](Quaternar.Qaros.OnboardSession.md#onboardingid) serves only the deprecated slot
paths; with [`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage) it is
[`OnboardingId.Default`](Quaternar.Qaros.OnboardingId.md#default).

`progress` is reported from a library thread while this call blocks.

### OnboardAsync {#onboardasync}

Async [`Runtime.Onboard`](#onboard): returns at once and keeps the UI responsive; the task
completes with the same results. Canceling `cancellationToken` cancels
the task.

```csharp
public Task<Result<OnboardSession>> OnboardAsync(OnboardOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [OnboardOptions](Quaternar.Qaros.OnboardOptions.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1)&lt;[Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardSession](Quaternar.Qaros.OnboardSession.md)&gt;&gt;

### Forget {#forget}

Deprecated: erases everything stored for an identity slot: certificate, persisted peer id
and session state. A local-app or invite onboarding persists nothing to forget; revoke a
local app's approval in the QAROS hub instead.

```csharp
[Obsolete("Persisted identity slots are deprecated: OnboardOptions.UseLocalApp and OnboardOptions.UseInvite persist nothing to forget; revoke a local app's approval in the QAROS hub.")]
public Result<Unit> Forget(ForgetOptions options)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [ForgetOptions](Quaternar.Qaros.ForgetOptions.md) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

**Remarks**

Fails with [`StatusCode.OnboardingSessionStillActive`](Quaternar.Qaros.StatusCode.md#onboardingsessionstillactive) while a session of the
slot is alive: dispose it first. A slot with nothing persisted fails with
[`StatusCode.OnboardingSessionNotFound`](Quaternar.Qaros.StatusCode.md#onboardingsessionnotfound). A runtime created with
[`RuntimeOptions.EphemeralStorage`](Quaternar.Qaros.RuntimeOptions.md#ephemeralstorage) has no slots and fails with
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported).

### CreateMemberHubInvitation {#creatememberhubinvitation}

Member-hub invitation, on the primary hub's PC: asks the QAROS hub on this PC, the
session's primary, for an invitation that joins the hub on another PC as its member. Carry
its [`MemberHubInvitation.Serialize`](Quaternar.Qaros.MemberHubInvitation.md#serialize) bytes to your app on that PC, which calls
[`Runtime.JoinHubAsMember`](#joinhubasmember). Blocks until the hub answers. Needs no session.

```csharp
public Result<MemberHubInvitation> CreateMemberHubInvitation(MemberHubInvitationOptions options, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [MemberHubInvitationOptions](Quaternar.Qaros.MemberHubInvitationOptions.md) |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[MemberHubInvitation](Quaternar.Qaros.MemberHubInvitation.md)&gt;

**Remarks**

The hub identifies this process from Windows and answers only an app it approved with
"May bring in member hubs" and quota left; the quota is spent per hub admitted. It never
prompts. The invitation is a secret bearer credential: send it only over a trusted channel
and never log it. Expected failures: [`StatusCode.OnboardingHubUnreachable`](Quaternar.Qaros.StatusCode.md#onboardinghubunreachable),
[`StatusCode.OnboardingApprovalDenied`](Quaternar.Qaros.StatusCode.md#onboardingapprovaldenied),
[`StatusCode.MemberSponsorNotAllowed`](Quaternar.Qaros.StatusCode.md#membersponsornotallowed),
[`StatusCode.MemberSponsorQuotaExceeded`](Quaternar.Qaros.StatusCode.md#membersponsorquotaexceeded),
[`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported) (an option out of range, or a
[`MemberHubInvitationOptions.AppTag`](Quaternar.Qaros.MemberHubInvitationOptions.md#apptag) the runtime refuses). The caller owns
and disposes the invitation. Windows only.

### JoinHubAsMember {#joinhubasmember}

Member-hub invitation, on the joining PC: joins the QAROS hub on this PC to the
invitation's primary hub as a member. It does not onboard this app: call
[`Runtime.Onboard`](#onboard) with a local-app onboarding afterwards, which then needs no prompt.

```csharp
public Result<Unit> JoinHubAsMember(JoinHubAsMemberOptions options, IProgress<ActionProgress>? progress = null, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [JoinHubAsMemberOptions](Quaternar.Qaros.JoinHubAsMemberOptions.md) |  |
| `progress` | [IProgress](https://learn.microsoft.com/dotnet/api/system.iprogress-1)&lt;[ActionProgress](Quaternar.Qaros.ActionProgress.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

**Remarks**

Starts the installed hub when none runs, checks the invitation (signature, expiry, then
the administrator's allow-list or the primary this PC's hub joined first), joins, rejoins
or readmits the hub, and blocks through its restart into the primary's session. Called
again on a hub that already is a member of that primary, it succeeds at once. Any process
of this PC's user may call it: the signed invitation authorizes the join. Expected
failures: [`StatusCode.MemberInvitationInvalid`](Quaternar.Qaros.StatusCode.md#memberinvitationinvalid),
[`StatusCode.MemberInvitationExpired`](Quaternar.Qaros.StatusCode.md#memberinvitationexpired),
[`StatusCode.MemberInvitationUsedUp`](Quaternar.Qaros.StatusCode.md#memberinvitationusedup),
[`StatusCode.MemberInvitationRevoked`](Quaternar.Qaros.StatusCode.md#memberinvitationrevoked),
[`StatusCode.MemberInvitationPrimaryNotAllowed`](Quaternar.Qaros.StatusCode.md#memberinvitationprimarynotallowed),
[`StatusCode.MemberInvitationPolicyNotProtected`](Quaternar.Qaros.StatusCode.md#memberinvitationpolicynotprotected),
[`StatusCode.MemberJoinRefused`](Quaternar.Qaros.StatusCode.md#memberjoinrefused), [`StatusCode.MemberRemoved`](Quaternar.Qaros.StatusCode.md#memberremoved),
[`StatusCode.PrimaryUnreachable`](Quaternar.Qaros.StatusCode.md#primaryunreachable),
[`StatusCode.HubLifecycleOperationRunning`](Quaternar.Qaros.StatusCode.md#hublifecycleoperationrunning),
[`StatusCode.OnboardingHubUnreachable`](Quaternar.Qaros.StatusCode.md#onboardinghubunreachable) and [`StatusCode.Timeout`](Quaternar.Qaros.StatusCode.md#timeout)
(the join stays committed; calling again succeeds once the hub is back). Windows only.

### Dispose {#dispose}

Releases this process's runtime handle. Dispose its sessions first.
Does not shut down the shared Hub or other applications using it.

```csharp
public void Dispose()
```

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) | Called from a QAROS callback where it would have to wait (see remarks). |

**Remarks**

Safe while another thread is inside a call on the runtime: new calls are refused at once
([`ObjectDisposedException`](https://learn.microsoft.com/dotnet/api/system.objectdisposedexception)), the calls that wait on the hub
([`Runtime.Onboard`](#onboard), the deprecated [`Runtime.Rejoin`](#rejoin), their async forms,
[`Runtime.JoinHubAsMember`](#joinhubasmember), [`Runtime.CreateMemberHubInvitation`](#creatememberhubinvitation)) are cancelled and
fail, and Dispose waits until every running call returned and every async call's
completion fired. Only then is the runtime released, on the calling thread, so a
[`Library.Destroy`](Quaternar.Qaros.Library.md#destroy) may follow at once. The wait is not bounded: do not call it
from a QAROS callback or event handler, whose library thread a completion it waits for
may need. From a progress report of a runtime call, or from another callback while a
runtime call runs, it throws [`InvalidOperationException`](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception) instead of waiting.
