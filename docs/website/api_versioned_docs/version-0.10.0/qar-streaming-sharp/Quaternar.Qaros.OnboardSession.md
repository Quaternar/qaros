---
title: "OnboardSession struct"
sidebar_label: "OnboardSession"
description: "What Runtime.Onboard produces. The caller owns and disposes OnboardSession.Session. OnboardSession.OnboardingId matters only to the deprecated slot paths: a local-app or invite onboarding persists not"
---

# OnboardSession struct

What [`Runtime.Onboard`](Quaternar.Qaros.Runtime.md#onboard) produces. The caller owns and disposes
[`OnboardSession.Session`](#session). [`OnboardSession.OnboardingId`](#onboardingid) matters only to the deprecated slot paths:
a local-app or invite onboarding persists nothing.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L439)

```csharp
public readonly struct OnboardSession
```

## Constructors

### OnboardSession(OnboardingId, Session) {#ctor}

```csharp
public OnboardSession(OnboardingId onboardingId, Session session)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `onboardingId` | [OnboardingId](Quaternar.Qaros.OnboardingId.md) |  |
| `session` | [Session](Quaternar.Qaros.Session.md) |  |

## Properties

### OnboardingId {#onboardingid}

```csharp
public OnboardingId OnboardingId { get; }
```

**Value:** [OnboardingId](Quaternar.Qaros.OnboardingId.md)

### Session {#session}

```csharp
public Session Session { get; }
```

**Value:** [Session](Quaternar.Qaros.Session.md)
