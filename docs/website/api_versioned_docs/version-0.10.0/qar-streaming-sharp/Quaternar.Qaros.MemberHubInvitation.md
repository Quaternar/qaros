---
title: "MemberHubInvitation class"
sidebar_label: "MemberHubInvitation"
description: "A member-hub invitation: a primary hub's signed invitation that joins the QAROS hub on another PC to its session as a member. Created on the primary's PC with Runtime.CreateMemberHubInvitation, carrie"
---

# MemberHubInvitation class

A member-hub invitation: a primary hub's signed invitation that joins the QAROS hub on
another PC to its session as a member. Created on the primary's PC with
[`Runtime.CreateMemberHubInvitation`](Quaternar.Qaros.Runtime.md#creatememberhubinvitation), carried by your own channel as
[`MemberHubInvitation.Serialize`](#serialize) bytes, and used on the joining PC with
[`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [MemberHubInvitation.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/MemberHubInvitation.cs#L18)

```csharp
public sealed class MemberHubInvitation : IDisposable
```

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Remarks

The invitation is a secret bearer credential: whoever holds it can join a hub to the primary
until it expires or is used up. Send it only over a trusted channel and never log it. The
caller owns every instance and disposes it; the calls that take one only borrow it.

## Methods

| Member | Description |
|---|---|
| [Serialize()](#serialize) | The invitation as bytes for your channel (UTF-8 JSON, at most 16 KiB); the other PC turns them back with [`MemberHubInvitation.Deserialize`](#deserialize). The bytes carry the secret: never log them. |
| [Deserialize(byte\[\])](#deserialize) | Parses an invitation from [`MemberHubInvitation.Serialize`](#serialize) bytes. Lenient: a field a newer QAROS version added is ignored and kept, so [`MemberHubInvitation.Serialize`](#serialize) writes it again under the signature. Bytes that are no JSON, with a missing or mistyped field, of another kind, out of bounds or over 16 KiB fail with [`StatusCode.MemberInvitationInvalid`](Quaternar.Qaros.StatusCode.md#memberinvitationinvalid). The signature is checked by [`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember), not here. |
| [Dispose()](#dispose) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. |

### Serialize {#serialize}

The invitation as bytes for your channel (UTF-8 JSON, at most 16 KiB); the other PC turns
them back with [`MemberHubInvitation.Deserialize`](#deserialize). The bytes carry the secret: never log them.

```csharp
public Result<byte[]> Serialize()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]&gt;

### Deserialize {#deserialize}

Parses an invitation from [`MemberHubInvitation.Serialize`](#serialize) bytes. Lenient: a field a newer QAROS
version added is ignored and kept, so [`MemberHubInvitation.Serialize`](#serialize) writes it again under the
signature. Bytes that are no JSON, with a missing or mistyped field, of another kind, out of
bounds or over 16 KiB fail with [`StatusCode.MemberInvitationInvalid`](Quaternar.Qaros.StatusCode.md#memberinvitationinvalid). The
signature is checked by [`Runtime.JoinHubAsMember`](Quaternar.Qaros.Runtime.md#joinhubasmember), not here.

```csharp
public static Result<MemberHubInvitation> Deserialize(byte[] data)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `data` | [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\] |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[MemberHubInvitation](Quaternar.Qaros.MemberHubInvitation.md)&gt;

### Dispose {#dispose}

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```
