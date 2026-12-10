---
title: "ForgetOptions class"
sidebar_label: "ForgetOptions"
description: "Options of the deprecated Runtime.Forget."
---

# ForgetOptions class

Options of the deprecated [`Runtime.Forget`](Quaternar.Qaros.Runtime.md#forget).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L402)

```csharp
[Obsolete("Persisted identity slots are deprecated: OnboardOptions.UseLocalApp and OnboardOptions.UseInvite persist nothing to forget; revoke a local app's approval in the QAROS hub.")]
public sealed class ForgetOptions
```

## Constructors

### ForgetOptions(OnboardingId) {#ctor}

```csharp
public ForgetOptions(OnboardingId onboardingId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `onboardingId` | [OnboardingId](Quaternar.Qaros.OnboardingId.md) |  |

## Properties

### OnboardingId {#onboardingid}

```csharp
public OnboardingId OnboardingId { get; set; }
```

**Value:** [OnboardingId](Quaternar.Qaros.OnboardingId.md)

## Methods

### WithExtension {#withextension}

```csharp
public ForgetOptions WithExtension(Structure extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [Structure](Quaternar.Qaros.Structure.md) |  |

**Returns:** [ForgetOptions](Quaternar.Qaros.ForgetOptions.md)
