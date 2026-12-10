---
title: "Library class"
sidebar_label: "Library"
description: "Process-wide library state. Library.Init comes first, before any other call of this API; then Runtime.Create, then Runtime.Onboard for a Session."
---

# Library class

Process-wide library state. [`Library.Init`](#init) comes first, before any other call of this
API; then [`Runtime.Create`](Quaternar.Qaros.Runtime.md#create), then [`Runtime.Onboard`](Quaternar.Qaros.Runtime.md#onboard) for a
[`Session`](Quaternar.Qaros.Session.md).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarLibrary.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/QarLibrary.cs#L16)

```csharp
public static class Library
```

## Methods

| Member | Description |
|---|---|
| [Init(LibraryOptions?)](#init) | Loads the QAROS runtime ([`InstalledRuntime`](Quaternar.Qaros.InstalledRuntime.md): beside the binding, else the runtime of the instance `QAR_INSTANCE` names, else the installed QAROS, else on `PATH`) and initializes the library once per process, from a single thread. Calling it again without a [`Library.Destroy`](#destroy) in between may fail. Fails with a "QAROS is not installed" result when no runtime is found, instead of a [`DllNotFoundException`](https://learn.microsoft.com/dotnet/api/system.dllnotfoundexception). |
| [Destroy()](#destroy) | Frees process-wide state. No other call of this API is allowed afterwards until the next [`Library.Init`](#init). |
| [GetRuntimeInfo()](#getruntimeinfo) | Version, flavor and C API generation of the loaded runtime. Loads the installed runtime first if needed; works before [`Library.Init`](#init). |

### Init {#init}

Loads the QAROS runtime ([`InstalledRuntime`](Quaternar.Qaros.InstalledRuntime.md): beside the binding, else the
runtime of the instance `QAR_INSTANCE` names, else the installed QAROS, else on
`PATH`) and
initializes the library once per process, from a
single thread. Calling it again without a [`Library.Destroy`](#destroy) in between may fail. Fails
with a "QAROS is not installed" result when no runtime is found, instead of a
[`DllNotFoundException`](https://learn.microsoft.com/dotnet/api/system.dllnotfoundexception).

```csharp
public static Result<Unit> Init(LibraryOptions? options = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [LibraryOptions](Quaternar.Qaros.LibraryOptions.md) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

### Destroy {#destroy}

Frees process-wide state. No other call of this API is allowed afterwards until the next
[`Library.Init`](#init).

```csharp
public static Result<Unit> Destroy()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

**Remarks**

It ends every session and subscription still alive, waiting for a subscription handler
running on another thread. Dispose your sessions and the runtime first, and never call it
from a QAROS callback, event handler or progress report.

### GetRuntimeInfo {#getruntimeinfo}

Version, flavor and C API generation of the loaded runtime. Loads the installed
runtime first if needed; works before [`Library.Init`](#init).

```csharp
public static Result<RuntimeInfo> GetRuntimeInfo()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[RuntimeInfo](Quaternar.Qaros.RuntimeInfo.md)&gt;
