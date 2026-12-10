---
title: "OnboardCode class"
sidebar_label: "OnboardCode"
description: "Onboarding mode extension behind the deprecated OnboardOptions.UseCode."
---

# OnboardCode class

Onboarding mode extension behind the deprecated [`OnboardOptions.UseCode`](Quaternar.Qaros.OnboardOptions.md#usecode).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L311)

```csharp
[Obsolete("Code onboarding is deprecated: use OnboardOptions.UseLocalApp for an app on the hub's PC, or OnboardOptions.UseInvite with an invite from Session.RequestOnboardingInvite for a companion process.")]
public sealed class OnboardCode : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → OnboardCode

## Constructors

### OnboardCode(string) {#ctor}

```csharp
public OnboardCode(string code)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `code` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Properties

### Code {#code}

```csharp
public string Code { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
