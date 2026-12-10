---
title: "OnboardInvite class"
sidebar_label: "OnboardInvite"
description: "Onboarding mode extension behind OnboardOptions.UseInvite; prefer that method. The invite is borrowed, not owned."
---

# OnboardInvite class

Onboarding mode extension behind [`OnboardOptions.UseInvite`](Quaternar.Qaros.OnboardOptions.md#useinvite); prefer that method.
The invite is borrowed, not owned.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L346)

```csharp
public sealed class OnboardInvite : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → OnboardInvite

## Constructors

### OnboardInvite(OnboardingInvite) {#ctor}

```csharp
public OnboardInvite(OnboardingInvite invite)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `invite` | [OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md) |  |

## Properties

### Invite {#invite}

```csharp
public OnboardingInvite Invite { get; }
```

**Value:** [OnboardingInvite](Quaternar.Qaros.OnboardingInvite.md)
