---
title: "JoinHubAsMemberOptions class"
sidebar_label: "JoinHubAsMemberOptions"
description: "What Runtime.JoinHubAsMember hands to the hub on this PC."
---

# JoinHubAsMemberOptions class

What [`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember) hands to the hub on this PC.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [MemberHubInvitation.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/MemberHubInvitation.cs#L172)

```csharp
public sealed class JoinHubAsMemberOptions
```

## Constructors

### JoinHubAsMemberOptions(MemberHubInvitation) {#ctor}

```csharp
public JoinHubAsMemberOptions(MemberHubInvitation invitation)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `invitation` | [MemberHubInvitation](Quaternar.Qaros.MemberHubInvitation.md) |  |

## Properties

| Member | Description |
|---|---|
| [Invitation](#invitation) | The invitation, as [`MemberHubInvitation.Deserialize`](Quaternar.Qaros.MemberHubInvitation.md#deserialize) returned it. Borrowed for the call. |
| [HubStartTimeout](#hubstarttimeout) | How long to wait for a hub this call started. Unset: 60 s. |
| [RestartTimeout](#restarttimeout) | How long to wait for the hub to come back as a member after its restart. Unset: 120 s. On a timeout the join stays committed; calling again succeeds once the hub is back. |

### Invitation {#invitation}

The invitation, as [`MemberHubInvitation.Deserialize`](Quaternar.Qaros.MemberHubInvitation.md#deserialize) returned it. Borrowed for the call.

```csharp
public MemberHubInvitation Invitation { get; set; }
```

**Value:** [MemberHubInvitation](Quaternar.Qaros.MemberHubInvitation.md)

### HubStartTimeout {#hubstarttimeout}

How long to wait for a hub this call started. Unset: 60 s.

```csharp
public TimeSpan? HubStartTimeout { get; set; }
```

**Value:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?

### RestartTimeout {#restarttimeout}

How long to wait for the hub to come back as a member after its restart. Unset: 120 s. On
a timeout the join stays committed; calling again succeeds once the hub is back.

```csharp
public TimeSpan? RestartTimeout { get; set; }
```

**Value:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan)?
