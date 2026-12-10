---
title: "RequestOnboardingInviteOptions class"
sidebar_label: "RequestOnboardingInviteOptions"
description: "Arguments of Session.RequestOnboardingInvite (C QarRequestInviteInit): a co-process invite for one app tag."
---

# RequestOnboardingInviteOptions class

Arguments of [`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-requestonboardinginviteoptions-iprogress-actionprogress-cancellationtoken)
(C `QarRequestInviteInit`): a co-process invite for one app tag.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L361)

```csharp
public sealed class RequestOnboardingInviteOptions
```

## Constructors

### RequestOnboardingInviteOptions(string) {#ctor}

Creates the options for the co-process tagged `appTag`.

```csharp
public RequestOnboardingInviteOptions(string appTag)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `appTag` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | `appTag` is null. |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | `appTag` breaks the rules of [`RequestOnboardingInviteOptions.AppTag`](#apptag). |

## Properties

### AppTag {#apptag}

Required: the app tag of the co-process the invite is for. The hub binds the invite to
the peer id it remembers for this session's approval and this tag, so the co-process
joins as the same peer on every start while no other live process holds that id.

```csharp
public string AppTag { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception) | The value is null. |
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception) | The value breaks the rules above (checked as a courtesy; the runtime checks too). |

**Remarks**

Same rules as [`OnboardLocalApp.Tag`](Quaternar.Qaros.OnboardLocalApp.md#tag): non-empty printable ASCII, no space at
either end, at most 256 bytes, compared exactly; an identity key like an app volume's
common name, for example `companion.terraexplorer.skyline`.

## Methods

### WithExtension {#withextension}

Chains an extension structure onto the request.

```csharp
public RequestOnboardingInviteOptions WithExtension(Structure extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [Structure](Quaternar.Qaros.Structure.md) |  |

**Returns:** [RequestOnboardingInviteOptions](Quaternar.Qaros.RequestOnboardingInviteOptions.md)
