---
title: "NearFar struct"
sidebar_label: "NearFar"
description: "Near and far clip distances along a view's -Z, in the units of the poses the view was rendered with: app units for a render sender. A near plane greater than the far plane declares reverse-Z."
---

# NearFar struct

Near and far clip distances along a view's -Z, in the units of the poses the view was
rendered with: app units for a render sender. A near plane greater than the far plane
declares reverse-Z.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L633)

```csharp
public readonly struct NearFar
```

## Constructors

### NearFar(float, float) {#ctor}

```csharp
public NearFar(float nearPlane, float farPlane)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `nearPlane` | [float](https://learn.microsoft.com/dotnet/api/system.single) |  |
| `farPlane` | [float](https://learn.microsoft.com/dotnet/api/system.single) |  |

## Properties

### NearPlane {#nearplane}

```csharp
public float NearPlane { get; }
```

**Value:** [float](https://learn.microsoft.com/dotnet/api/system.single)

### FarPlane {#farplane}

```csharp
public float FarPlane { get; }
```

**Value:** [float](https://learn.microsoft.com/dotnet/api/system.single)
