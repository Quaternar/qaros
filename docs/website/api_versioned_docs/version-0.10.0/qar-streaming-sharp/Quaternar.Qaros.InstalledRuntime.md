---
title: "InstalledRuntime class"
sidebar_label: "InstalledRuntime"
description: "Finds and loads the QAROS runtime, qar-streaming-c.dll, the same way as the C header's qar_library_load(NULL) and every other QAROS binding. The first match wins:"
---

# InstalledRuntime class

Finds and loads the QAROS runtime, `qar-streaming-c.dll`, the same way as the C
header's `qar_library_load(NULL)` and every other QAROS binding. The first
match wins:

- (step 0) a `qar-streaming-c.dll` already loaded in the process: nothing is
loaded;
- beside this binding: the folder of the `Quaternar.Qaros` assembly, then the
application's base directory (a test project's output folder, a development ZIP);
- when the `QAR_INSTANCE` environment variable names a QAROS instance, that
instance's runtime folder ([`InstalledRuntime.TryGetInstanceRuntimeFolder`](#trygetinstanceruntimefolder)): `default` is
the installed QAROS, any other name the folder recorded as `RuntimeFolder` under
`HKCU\SOFTWARE\Quaternar\QAROS\Instances\<name>`, which a QAROS development hub
writes for the apps it starts (else a registered instance's `<InstallFolder>\bin`).
When the variable is set, an invalid or unknown instance or
a runtime missing there is an error, never a reason to load another instance's
runtime;
- the installed QAROS: `<InstallFolder>\bin`, read from `HKLM`
`SOFTWARE\Quaternar\QAROS`, value `InstallFolder`; an installed copy that fails
to load is an error;
- every folder on `PATH`, in order. The current directory is never searched.

Each loads from its absolute path, its dependencies from its own folder and System32 only.
[`Library.Init`](Quaternar.Qaros.Library.md#init) loads it on first use, so calling [`InstalledRuntime.Load`](#load) yourself
is only needed to learn about a missing runtime early. Windows only; elsewhere the
binding's `DllImport` probing finds the library.

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [InstalledRuntime.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/InstalledRuntime.cs#L36)

```csharp
public static class InstalledRuntime
```

## Fields

| Member | Description |
|---|---|
| [LibraryFileName](#libraryfilename) | File name of the C runtime library inside the installed `bin` folder. |
| [InstanceEnvironmentVariable](#instanceenvironmentvariable) | Environment variable naming the QAROS instance the application belongs to (step 2): the runtime is loaded from that instance's folder, and enrols with its hub. |
| [DefaultInstanceName](#defaultinstancename) | Name of the installed (HKLM) instance. |

### LibraryFileName {#libraryfilename}

File name of the C runtime library inside the installed `bin` folder.

```csharp
public const string LibraryFileName = "qar-streaming-c.dll"
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### InstanceEnvironmentVariable {#instanceenvironmentvariable}

Environment variable naming the QAROS instance the application belongs to (step 2):
the runtime is loaded from that instance's folder, and enrols with its hub.

```csharp
public const string InstanceEnvironmentVariable = "QAR_INSTANCE"
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### DefaultInstanceName {#defaultinstancename}

Name of the installed (HKLM) instance.

```csharp
public const string DefaultInstanceName = "default"
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### LoadedLibraryPath {#loadedlibrarypath}

Full path of the loaded `qar-streaming-c.dll`, or null before a successful
[`InstalledRuntime.Load`](#load).

```csharp
public static string? LoadedLibraryPath { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

| Member | Description |
|---|---|
| [TryGetBinFolder()](#trygetbinfolder) | `<InstallFolder>\bin` of the installed QAROS, read from HKLM (never HKCU, which every process of the user can write). Null when QAROS is not installed or the platform is not Windows. |
| [Load()](#load) | Loads the runtime by the lookup described on [`InstalledRuntime`](Quaternar.Qaros.InstalledRuntime.md): already loaded, else beside the binding, else the instance `QAR_INSTANCE` names, else the installed QAROS, else on `PATH`. Returns the loaded file's path. Fails with [`StatusCode.LogicError`](Quaternar.Qaros.StatusCode.md#logicerror) when nothing is found, when `QAR_INSTANCE` names an invalid or unknown instance, or when the copy that instance or the installation names is missing or does not load. |
| [Load(string)](#load-string) | Loads `qar-streaming-c.dll` from `libraryPath` instead of the lookup [`InstalledRuntime.Load`](#load) runs. For development builds; a distributed application uses [`InstalledRuntime.Load`](#load). Must run before the first QAR call. |
| [TryGetRequestedInstance()](#trygetrequestedinstance) | The instance `QAR_INSTANCE` names, exactly as set, or null when it is unset or empty. |
| [IsValidInstanceName(string?)](#isvalidinstancename) | Whether `name` is a QAROS instance name: 1-64 of A-Z a-z 0-9 . _ -. |
| [TryGetInstanceRuntimeFolder(string)](#trygetinstanceruntimefolder) | The folder holding the runtime of instance `instance`: for `default` the installed QAROS's `bin` ([`InstalledRuntime.TryGetBinFolder`](#trygetbinfolder)), for any other name the value `RuntimeFolder` of `HKCU\SOFTWARE\Quaternar\QAROS\Instances\<name>`, else that record's `<InstallFolder>\bin` (a registered named instance). Null when the name is not valid, no fully qualified folder is recorded, or the platform is not Windows. HKCU is writable by every process of the user, like the environment `QAR_INSTANCE` comes from: the record carries the same trust as an environment variable naming a folder, and is read only when `QAR_INSTANCE` names that instance. |

### TryGetBinFolder {#trygetbinfolder}

`<InstallFolder>\bin` of the installed QAROS, read from HKLM (never
HKCU, which every process of the user can write). Null when QAROS is not installed
or the platform is not Windows.

```csharp
public static string? TryGetBinFolder()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### Load() {#load}

Loads the runtime by the lookup described on [`InstalledRuntime`](Quaternar.Qaros.InstalledRuntime.md): already
loaded, else beside the binding, else the instance `QAR_INSTANCE` names, else the
installed QAROS, else on `PATH`. Returns the loaded file's path. Fails with
[`StatusCode.LogicError`](Quaternar.Qaros.StatusCode.md#logicerror) when nothing is found, when `QAR_INSTANCE`
names an invalid or unknown instance, or when the copy that instance or the
installation names is missing or does not load.

```csharp
public static Result<string> Load()
```

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[string](https://learn.microsoft.com/dotnet/api/system.string)&gt;

### Load(string) {#load-string}

Loads `qar-streaming-c.dll` from `libraryPath` instead of the
lookup [`InstalledRuntime.Load`](#load) runs. For development builds; a distributed application uses
[`InstalledRuntime.Load`](#load). Must run before the first QAR call.

```csharp
public static Result<string> Load(string libraryPath)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `libraryPath` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[string](https://learn.microsoft.com/dotnet/api/system.string)&gt;

### TryGetRequestedInstance {#trygetrequestedinstance}

The instance `QAR_INSTANCE` names, exactly as set, or null when it is unset or
empty.

```csharp
public static string? TryGetRequestedInstance()
```

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### IsValidInstanceName {#isvalidinstancename}

Whether `name` is a QAROS instance name: 1-64 of A-Z a-z 0-9 . _ -.

```csharp
public static bool IsValidInstanceName(string? name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### TryGetInstanceRuntimeFolder {#trygetinstanceruntimefolder}

The folder holding the runtime of instance `instance`: for
`default` the installed QAROS's `bin` ([`InstalledRuntime.TryGetBinFolder`](#trygetbinfolder)), for any
other name the value `RuntimeFolder` of
`HKCU\SOFTWARE\Quaternar\QAROS\Instances\<name>`, else that record's
`<InstallFolder>\bin` (a registered named instance). Null when the name is not
valid, no fully qualified folder is recorded, or the platform is not Windows. HKCU is writable by every
process of the user, like the environment `QAR_INSTANCE` comes from: the record
carries the same trust as an environment variable naming a folder, and is read only
when `QAR_INSTANCE` names that instance.

```csharp
public static string? TryGetInstanceRuntimeFolder(string instance)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `instance` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string)
