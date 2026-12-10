---
title: "OnboardLocalApp class"
sidebar_label: "OnboardLocalApp"
description: "Onboarding mode: join the QAROS hub installed on this PC as a local source app, with no code. Select with OnboardOptions.UseLocalApp. The hub asks the user once; later starts join silently while the a"
---

# OnboardLocalApp class

Onboarding mode: join the QAROS hub installed on this PC as a local source
app, with no code. Select with [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp).
The hub asks the user once; later starts join silently while the app still
matches. Stateless: the returned onboarding id is the zero id, so rejoin and
forget do not apply. Not combinable with a host or peer id extension.
Windows only.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L974)

```csharp
public sealed class OnboardLocalApp : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → OnboardLocalApp

## Constructors

### OnboardLocalApp() {#ctor}

```csharp
public OnboardLocalApp()
```

## Properties

| Member | Description |
|---|---|
| [ApprovalTimeout](#approvaltimeout) | Max wait for the user's first-time approval; zero takes the hub default (120 s). |
| [Tag](#tag) | The app tag telling several instances of one approved app apart (C `QarOnboardLocalAppTagExt`); null, the default, is the app's default tag. |
| [RemoteAppGrant](#remoteappgrant) | Optional remote-app grant to redeem while onboarding (C `QarOnboardRemoteAppGrantExt`): a [`MemberHubInvitation`](Quaternar.Qaros.MemberHubInvitation.md) the primary's app created with [`MemberHubInvitationOptions.AppTag`](Quaternar.Qaros.MemberHubInvitationOptions.md#apptag) set, as [`MemberHubInvitation.Deserialize`](Quaternar.Qaros.MemberHubInvitation.md#deserialize) returned it. Null, the default, redeems none. |

### ApprovalTimeout {#approvaltimeout}

Max wait for the user's first-time approval; zero takes the hub default (120 s).

```csharp
public TimeSpan ApprovalTimeout { get; set; }
```

**Value:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)

### Tag {#tag}

The app tag telling several instances of one approved app apart (C
`QarOnboardLocalAppTagExt`); null, the default, is the app's default tag.

```csharp
public string? Tag { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | The value breaks the rules above (checked as a courtesy; the runtime checks too). |

**Remarks**

The hub remembers a peer id per approval and tag: the next start with the same tag gets
the same peer id while no other live process holds it, and a one-off id otherwise. A
second onboard with the same tag in this process shares the first one's session (same
peer); different tags are different peers.

An identity key like an app volume's common name: non-empty printable ASCII, no space at
either end, at most 256 bytes, compared exactly, not starting with the reserved
`member/` prefix, kept constant across versions of the
app. Recommended: a DNS-style name scoped by the app, such as
`left.terraexplorer.skyline`. Put non-ASCII text in
[`PeerPresentationOptions.DisplayName`](Quaternar.Qaros.PeerPresentationOptions.md#displayname).

A runtime older than the tag ignores it and joins with the default tag.

### RemoteAppGrant {#remoteappgrant}

Optional remote-app grant to redeem while onboarding (C
`QarOnboardRemoteAppGrantExt`): a [`MemberHubInvitation`](Quaternar.Qaros.MemberHubInvitation.md) the primary's
app created with [`MemberHubInvitationOptions.AppTag`](Quaternar.Qaros.MemberHubInvitationOptions.md#apptag) set, as
[`MemberHubInvitation.Deserialize`](Quaternar.Qaros.MemberHubInvitation.md#deserialize) returned it. Null, the default, redeems
none.

```csharp
public MemberHubInvitation? RemoteAppGrant { get; set; }
```

**Value:** [MemberHubInvitation](Quaternar.Qaros.MemberHubInvitation.md)

**Remarks**

The hub on this PC must already be a member of the invitation's primary
([`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember)). When no approval admits this executable there
yet, the primary approves it as the app the grant admits, without a prompt, and later
starts onboard with no grant and no prompt. The first executable that redeems the grant
wins: once another one has, the onboarding fails with
[`StatusCode.OnboardingApprovalDenied`](Quaternar.Qaros.StatusCode.md#onboardingapprovaldenied). When an approval already admits this
executable, the invitation is not used.

The grant's app tag applies; [`OnboardLocalApp.Tag`](#tag) is not needed. Only the local-app mode
takes a grant.

The invitation is a secret bearer credential: receive it only over a private channel and
never log it. It is borrowed, not owned: the caller keeps ownership and disposes it, and
the binding holds a reference on it for the duration of the onboard call, so disposing
it meanwhile takes effect once the call is done.
