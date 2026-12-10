---
title: "OnboardingInvite class"
sidebar_label: "OnboardingInvite"
description: "An onboarding invite: everything a companion process needs to onboard with OnboardOptions.UseInvite. The app requests it once per session (Session.RequestOnboardingInvite); on Windows it works for eve"
---

# OnboardingInvite class

An onboarding invite: everything a companion process needs to onboard with
[`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite). The app requests it once per session
([`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken));
on Windows it works for every start of the companion while the app's session lives.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingInvite.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingInvite.cs#L16)

```csharp
public sealed class OnboardingInvite : IDisposable
```

**Implements:** [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Remarks

The caller owns every instance and disposes it; an onboard only borrows it. Invites carry a
secret, so never log their bytes.

## Methods

| Member | Description |
|---|---|
| [IsValid()](#isvalid) |  |
| [Serialize()](#serialize) | The invite as bytes for your IPC boundary (pipe, shared memory, config field); the receiving instance turns them back with [`OnboardingInvite.Deserialize`](#deserialize). |
| [Deserialize(byte\[\])](#deserialize) | Parses invite bytes from [`OnboardingInvite.Serialize`](#serialize), unchanged. Bytes that are not an invite fail with [`StatusCode.PakeError`](Quaternar.Qaros.StatusCode.md#pakeerror). |
| [Dispose()](#dispose) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources. |

### IsValid {#isvalid}

```csharp
public bool IsValid()
```

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### Serialize {#serialize}

The invite as bytes for your IPC boundary (pipe, shared memory, config field); the
receiving instance turns them back with [`OnboardingInvite.Deserialize`](#deserialize).

```csharp
public Result<byte[]> Serialize()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]&gt;

### Deserialize {#deserialize}

Parses invite bytes from [`OnboardingInvite.Serialize`](#serialize), unchanged.
Bytes that are not an invite fail with [`StatusCode.PakeError`](Quaternar.Qaros.StatusCode.md#pakeerror).

```csharp
public static Result<OnboardingInvite> Deserialize(byte[] inviteData)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `inviteData` | [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\] |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)&gt;

### Dispose {#dispose}

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```
