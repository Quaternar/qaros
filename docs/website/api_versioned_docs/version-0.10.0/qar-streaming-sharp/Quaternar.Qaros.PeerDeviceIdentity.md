---
title: "PeerDeviceIdentity class"
sidebar_label: "PeerDeviceIdentity"
description: "The device an application describes itself as (C QarPeerDeviceIdentity). Pass it at onboard with PeerPresentationOptions.WithDeviceIdentity, or later with PeerControl.UpdateDeviceIdentity."
---

# PeerDeviceIdentity class

The device an application describes itself as (C `QarPeerDeviceIdentity`). Pass it at
onboard with [`PeerPresentationOptions.WithDeviceIdentity`](Quaternar.Qaros.PeerPresentationOptions.md#withdeviceidentity), or later
with [`PeerControl.UpdateDeviceIdentity`](Quaternar.Qaros.PeerControl.md#updatedeviceidentity).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [OnboardingTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/OnboardingTypes.cs#L109)

```csharp
public sealed class PeerDeviceIdentity : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → PeerDeviceIdentity

## Remarks

An application is always a [`PeerRole.Source`](Quaternar.Qaros.PeerRole.md#source): it describes its device, never its
role. [`PeerDeviceIdentity.Category`](#category) must be [`DeviceCategory.DesktopPC`](Quaternar.Qaros.DeviceCategory.md#desktoppc),
[`DeviceCategory.Server`](Quaternar.Qaros.DeviceCategory.md#server) or [`DeviceCategory.Camera`](Quaternar.Qaros.DeviceCategory.md#camera); any other is
refused with [`StatusCode.PeerDeviceCategoryNotAllowed`](Quaternar.Qaros.StatusCode.md#peerdevicecategorynotallowed). Ids and families are open
strings ("LuxonisOakD", "Luxonis"); one the hub's device catalog does not know is fine.

## Constructors

### PeerDeviceIdentity(DeviceCategory, string) {#ctor}

```csharp
public PeerDeviceIdentity(DeviceCategory category, string deviceId)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `category` | [DeviceCategory](Quaternar.Qaros.DeviceCategory.md) |  |
| `deviceId` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Properties

| Member | Description |
|---|---|
| [Category](#category) |  |
| [DeviceId](#deviceid) | Required, non-empty; empty is refused with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported). |
| [DeviceFamily](#devicefamily) | Optional; the rendering fallback for an id a viewer does not know. |
| [DeviceName](#devicename) | Optional human name of the device; any UTF-8. |

### Category {#category}

```csharp
public DeviceCategory Category { get; set; }
```

**Value:** [DeviceCategory](Quaternar.Qaros.DeviceCategory.md)

### DeviceId {#deviceid}

Required, non-empty; empty is refused with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported).

```csharp
public string DeviceId { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### DeviceFamily {#devicefamily}

Optional; the rendering fallback for an id a viewer does not know.

```csharp
public string? DeviceFamily { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### DeviceName {#devicename}

Optional human name of the device; any UTF-8.

```csharp
public string? DeviceName { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
