---
title: "MemberHubInvitationOptions class"
sidebar_label: "MemberHubInvitationOptions"
description: "What Runtime.CreateMemberHubInvitation asks the primary hub for."
---

# MemberHubInvitationOptions class

What [`Runtime.CreateMemberHubInvitation`](Quaternar.Qaros.Runtime.md#creatememberhubinvitation) asks the primary hub for.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [MemberHubInvitation.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/MemberHubInvitation.cs#L117)

```csharp
public sealed class MemberHubInvitationOptions
```

## Properties

| Member | Description |
|---|---|
| [Lifetime](#lifetime) | How long the invitation can be used. Unset: 24 h. At most 7 days. |
| [MaxUses](#maxuses) | How many hubs may join with it. 0: 1. At most 64, and never more than the app's quota left. |
| [Permissions](#permissions) | What it permits. [`MemberHubInvitationPermissions.None`](Quaternar.Qaros.MemberHubInvitationPermissions.md#none): the defaults. |
| [Label](#label) | Optional UTF-8 label of at most 64 bytes, shown in the primary's visualizer. |
| [AppTag](#apptag) | Optional remote-app grant (C `QarMemberHubInvitationAppGrantExt`): set, the invitation also admits one app on the joining PC, bound to this app's approval and this tag. Null, the default, makes a plain member-hub invitation. |

### Lifetime {#lifetime}

How long the invitation can be used. Unset: 24 h. At most 7 days.

```csharp
public TimeSpan? Lifetime { get; set; }
```

**Value:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

### MaxUses {#maxuses}

How many hubs may join with it. 0: 1. At most 64, and never more than the app's quota left.

```csharp
public uint MaxUses { get; set; }
```

**Value:** [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

### Permissions {#permissions}

What it permits. [`MemberHubInvitationPermissions.None`](Quaternar.Qaros.MemberHubInvitationPermissions.md#none): the defaults.

```csharp
public MemberHubInvitationPermissions Permissions { get; set; }
```

**Value:** [MemberHubInvitationPermissions](Quaternar.Qaros.MemberHubInvitationPermissions.md)

### Label {#label}

Optional UTF-8 label of at most 64 bytes, shown in the primary's visualizer.

```csharp
public string? Label { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### AppTag {#apptag}

Optional remote-app grant (C `QarMemberHubInvitationAppGrantExt`): set, the
invitation also admits one app on the joining PC, bound to this app's approval and this
tag. Null, the default, makes a plain member-hub invitation.

```csharp
public string? AppTag { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | The value breaks the rules above (checked as a courtesy; the runtime checks too). |

**Remarks**

On a member hub of this primary, the first executable that onboards as a local app with
the invitation as [`OnboardLocalApp.RemoteAppGrant`](Quaternar.Qaros.OnboardLocalApp.md#remoteappgrant) is approved without a
prompt, recorded by its publisher or image hash, and every later start of that executable
onboards with no invitation and no prompt under the same peer id while no other live
process holds it. The first executable that redeems the grant wins: any other one is
refused it afterwards, also with a later invitation of the same app and tag.

One grant admits one app on one member PC however many hubs [`MemberHubInvitationOptions.MaxUses`](#maxuses) lets
join: issue one tag per remote app. With a grant this app's own approval is not extended
to the member hub. Revoking this app's approval, or the granted one, on the primary
revokes the granted app and forgets its peer id.

The invitation then also is a bearer credential for that app slot: whoever redeems it
first owns it. Hand it over privately, to the app it is meant for only, and never log it.

Same rules as [`OnboardLocalApp.Tag`](Quaternar.Qaros.OnboardLocalApp.md#tag): non-empty printable ASCII, no space at
either end, at most 256 bytes, compared exactly, and not starting with the reserved
`member/` prefix.
