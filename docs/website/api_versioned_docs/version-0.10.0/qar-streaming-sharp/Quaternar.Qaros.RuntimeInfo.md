---
title: "RuntimeInfo class"
sidebar_label: "RuntimeInfo"
description: "What the loaded runtime reports about itself (Library.GetRuntimeInfo)."
---

# RuntimeInfo class

What the loaded runtime reports about itself ([`Library.GetRuntimeInfo`](Quaternar.Qaros.Library.md#getruntimeinfo)).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [InstalledRuntime.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/InstalledRuntime.cs#L419)

```csharp
public sealed class RuntimeInfo
```

## Properties

| Member | Description |
|---|---|
| [Version](#version) | Product version, e.g. "0.9.0" or "0.9.0-rc.2". |
| [Flavor](#flavor) | "release" or "demo". |
| [CApi](#capi) | C API generation, "v0". |

### Version {#version}

Product version, e.g. "0.9.0" or "0.9.0-rc.2".

```csharp
public string Version { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### Flavor {#flavor}

"release" or "demo".

```csharp
public string Flavor { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### CApi {#capi}

C API generation, "v0".

```csharp
public string CApi { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)
