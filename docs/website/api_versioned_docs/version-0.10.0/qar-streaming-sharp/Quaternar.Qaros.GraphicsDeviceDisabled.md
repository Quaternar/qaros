---
title: "GraphicsDeviceDisabled class"
sidebar_label: "GraphicsDeviceDisabled"
description: "Extension: creates the session without a graphics device, for an application that never streams media (a companion that only drives app volumes, GUI panels or peers). The session starts faster: no Vul"
---

# GraphicsDeviceDisabled class

Extension: creates the session without a graphics device, for an application that never
streams media (a companion that only drives app volumes, GUI panels or peers). The session
starts faster: no Vulkan or D3D11 device, no adapter enumeration, no transfer plugins.
Chain it with [`OnboardOptions.WithoutGraphicsDevice`](Quaternar.Qaros.OnboardOptions.md#withoutgraphicsdevice). On such a session every
media streaming call and [`Session.GetGraphicsDeviceId`](Quaternar.Qaros.Session.md#getgraphicsdeviceid) fail with
[`StatusCode.GraphicsDeviceNotInitialized`](Quaternar.Qaros.StatusCode.md#graphicsdevicenotinitialized). Chaining it together with a
[`GraphicsDeviceId`](Quaternar.Qaros.GraphicsDeviceId.md) fails with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L1154)

```csharp
public sealed class GraphicsDeviceDisabled : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → GraphicsDeviceDisabled

## Constructors

### GraphicsDeviceDisabled() {#ctor}

```csharp
public GraphicsDeviceDisabled()
```
