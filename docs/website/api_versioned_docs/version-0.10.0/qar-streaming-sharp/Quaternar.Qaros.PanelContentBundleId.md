---
title: "PanelContentBundleId struct"
sidebar_label: "PanelContentBundleId"
description: "Names one content bundle: the session that published it and serves its files, and its name, unique per publisher."
---

# PanelContentBundleId struct

Names one content bundle: the session that published it and serves its files, and its
name, unique per publisher.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PanelContentControl.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/PanelContentControl.cs#L14)

```csharp
public readonly struct PanelContentBundleId : IEquatable<PanelContentBundleId>
```

**Implements:** [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1)&lt;[PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md)&gt;

## Constructors

### PanelContentBundleId(PeerId, string) {#ctor}

```csharp
public PanelContentBundleId(PeerId publisher, string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `publisher` | [PeerId](Quaternar.Qaros.PeerId.md) |  |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Fields

### MaxNameLength {#maxnamelength}

Longest bundle name, in bytes.

```csharp
public const int MaxNameLength = 64
```

**Value:** [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### Publisher {#publisher}

The peer that published the bundle: the panel content's owner.

```csharp
public PeerId Publisher { get; }
```

**Value:** [PeerId](Quaternar.Qaros.PeerId.md)

### Name {#name}

ASCII: A-Z, a-z, 0-9, '.', '_' and '-', not starting with '.', at most 64 characters.

```csharp
public string Name { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

| Member | Description |
|---|---|
| [Equals(PanelContentBundleId)](#equals-panelcontentbundleid) | Indicates whether the current object is equal to another object of the same type. |
| [Equals(object?)](#equals-object) | Indicates whether this instance and a specified object are equal. |
| [GetHashCode()](#gethashcode) | Returns the hash code for this instance. |
| [ToString()](#tostring) | Returns the fully qualified type name of this instance. |

### Equals(PanelContentBundleId) {#equals-panelcontentbundleid}

Indicates whether the current object is equal to another object of the same type.

```csharp
public bool Equals(PanelContentBundleId other)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `other` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) | An object to compare with this object. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — `true` if the current object is equal to the `other` parameter; otherwise, `false`.

### Equals(object?) {#equals-object}

Indicates whether this instance and a specified object are equal.

```csharp
public override bool Equals(object? obj)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `obj` | [object](https://learn.microsoft.com/dotnet/api/system.object) | The object to compare with the current instance. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean) — `true` if `obj` and this instance are the same type and represent the same value; otherwise, `false`.

### GetHashCode {#gethashcode}

Returns the hash code for this instance.

```csharp
public override int GetHashCode()
```

**Returns:** [int](https://learn.microsoft.com/dotnet/api/system.int32) — A 32-bit signed integer that is the hash code for this instance.

### ToString {#tostring}

Returns the fully qualified type name of this instance.

```csharp
public override string ToString()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string) — The fully qualified type name.

## Operators

### operator == {#op-equality}

```csharp
public static bool operator ==(PanelContentBundleId left, PanelContentBundleId right)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `left` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |
| `right` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### operator != {#op-inequality}

```csharp
public static bool operator !=(PanelContentBundleId left, PanelContentBundleId right)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `left` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |
| `right` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
