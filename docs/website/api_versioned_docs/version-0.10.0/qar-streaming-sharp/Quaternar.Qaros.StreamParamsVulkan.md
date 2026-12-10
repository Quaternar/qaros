---
title: "StreamParamsVulkan class"
sidebar_label: "StreamParamsVulkan"
description: "Extension: adopt an existing Vulkan device. Requires a library built with QAR_ENABLE_VULKAN."
---

# StreamParamsVulkan class

Extension: adopt an existing Vulkan device. Requires a library built with QAR_ENABLE_VULKAN.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L1279)

```csharp
public sealed class StreamParamsVulkan : Structure
```

**Inherits:** [Structure](Quaternar.Qaros.Structure.md) → StreamParamsVulkan

## Constructors

### StreamParamsVulkan() {#ctor}

```csharp
public StreamParamsVulkan()
```

## Properties

### PhysicalDevice {#physicaldevice}

VkPhysicalDevice.

```csharp
public nint PhysicalDevice { get; set; }
```

**Value:** [nint](https://learn.microsoft.com/dotnet/api/system.intptr)

### Device {#device}

VkDevice.

```csharp
public nint Device { get; set; }
```

**Value:** [nint](https://learn.microsoft.com/dotnet/api/system.intptr)
