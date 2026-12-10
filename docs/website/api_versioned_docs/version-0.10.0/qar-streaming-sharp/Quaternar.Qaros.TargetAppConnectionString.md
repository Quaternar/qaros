---
title: "TargetAppConnectionString class"
sidebar_label: "TargetAppConnectionString"
description: "Builds target app connection strings: Session.InviteTargetApp invites only a TargetAppConnectionString.HoloLens one; Session.FindRenderTarget takes all of them. A host is a hostname or an IP address; "
---

# TargetAppConnectionString class

Builds target app connection strings: [`Session.InviteTargetApp`](Quaternar.Qaros.Session.md#invitetargetapp) invites only a
[`TargetAppConnectionString.HoloLens`](#hololens) one; [`Session.FindRenderTarget`](Quaternar.Qaros.Session.md#findrendertarget) takes all of them.
A host is a hostname or an IP address; it must not be empty.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [Session.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/Session.cs#L535)

```csharp
public static class TargetAppConnectionString
```

## Methods

| Member | Description |
|---|---|
| [HoloLens(string)](#hololens) |  |
| [Quest(string)](#quest) |  |
| [Android(string)](#android) |  |

### HoloLens {#hololens}

```csharp
public static Result<string> HoloLens(string host)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `host` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[string](https://learn.microsoft.com/dotnet/api/system.string)&gt;

### Quest {#quest}

```csharp
public static Result<string> Quest(string host)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `host` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[string](https://learn.microsoft.com/dotnet/api/system.string)&gt;

### Android {#android}

```csharp
public static Result<string> Android(string host)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `host` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[string](https://learn.microsoft.com/dotnet/api/system.string)&gt;
