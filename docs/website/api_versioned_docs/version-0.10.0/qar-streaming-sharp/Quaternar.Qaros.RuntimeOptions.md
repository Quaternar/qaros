---
title: "RuntimeOptions class"
sidebar_label: "RuntimeOptions"
description: "Arguments of Runtime.Create."
---

# RuntimeOptions class

Arguments of [`Runtime.Create`](Quaternar.Qaros.Runtime.md#create).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [QarTypes.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/QarTypes.cs#L1370)

```csharp
public sealed class RuntimeOptions
```

## Properties

| Member | Description |
|---|---|
| [RuntimeBinariesFolderPath](#runtimebinariesfolderpath) | Runtime `bin` folder holding `qar-runtime-launcher`. Leave null: the runtime uses the folder its loaded `qar-streaming-c.dll` came from, wherever the lookup of [`InstalledRuntime.Load`](Quaternar.Qaros.InstalledRuntime.md#load) found it (normally the installed QAROS `bin`, [`InstalledRuntime.TryGetBinFolder`](Quaternar.Qaros.InstalledRuntime.md#trygetbinfolder)). Set it only for development builds. A relative path resolves against the current working directory. |
| [StorageFolderPath](#storagefolderpath) | Root of the device certificates and session state. Null or empty uses the platform's application data folder, on Windows `%LOCALAPPDATA%\Quaternar\QarOS`. |
| [EphemeralStorage](#ephemeralstorage) | Keep the identity this runtime onboards with in memory only (C `QarRuntimeEphemeralStorageExt`), for a process that must leave nothing on disk: a companion process joining with an invite from [`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken) sets it. Defaults to false. |

### RuntimeBinariesFolderPath {#runtimebinariesfolderpath}

Runtime `bin` folder holding `qar-runtime-launcher`. Leave null: the runtime
uses the folder its loaded `qar-streaming-c.dll` came from, wherever the lookup of
[`InstalledRuntime.Load`](Quaternar.Qaros.InstalledRuntime.md#load) found it (normally the installed QAROS `bin`,
[`InstalledRuntime.TryGetBinFolder`](Quaternar.Qaros.InstalledRuntime.md#trygetbinfolder)). Set it only for development builds. A relative path resolves against the current working directory.

```csharp
public string? RuntimeBinariesFolderPath { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### StorageFolderPath {#storagefolderpath}

Root of the device certificates and session state. Null or empty uses the platform's
application data folder, on Windows `%LOCALAPPDATA%\Quaternar\QarOS`.

```csharp
public string? StorageFolderPath { get; set; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### EphemeralStorage {#ephemeralstorage}

Keep the identity this runtime onboards with in memory only (C
`QarRuntimeEphemeralStorageExt`), for a process that must leave nothing on disk:
a companion process joining with an invite from
[`Session.RequestOnboardingInvite`](Quaternar.Qaros.Session.md#requestonboardinginvite-string-iprogress-actionprogress-cancellationtoken)
sets it. Defaults to false.

```csharp
public bool EphemeralStorage { get; set; }
```

**Value:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

**Remarks**

[`Runtime.Onboard`](Quaternar.Qaros.Runtime.md#onboard) writes nothing under the storage folder and returns
[`OnboardingId.Default`](Quaternar.Qaros.OnboardingId.md#default); certificate renewal works as usual. The identity is
gone with the runtime, so a restarted companion onboards again, with the same invite
while the app's session lives. The deprecated [`Runtime.Rejoin`](Quaternar.Qaros.Runtime.md#rejoin) and
[`Runtime.Forget`](Quaternar.Qaros.Runtime.md#forget) fail with [`StatusCode.ArgumentNotSupported`](Quaternar.Qaros.StatusCode.md#argumentnotsupported):
there is no persisted slot. [`OnboardOptions.UseLocalApp`](Quaternar.Qaros.OnboardOptions.md#uselocalapp) is stateless
already and unaffected.

A runtime older than this option ignores it and stores the identity on disk; check
[`RuntimeInfo.Version`](Quaternar.Qaros.RuntimeInfo.md#version) before relying on it.

## Methods

### WithExtension {#withextension}

```csharp
public RuntimeOptions WithExtension(Structure extension)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `extension` | [Structure](Quaternar.Qaros.Structure.md) |  |

**Returns:** [RuntimeOptions](Quaternar.Qaros.RuntimeOptions.md)
