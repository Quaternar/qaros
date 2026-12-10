---
title: "PanelContentFile class"
sidebar_label: "PanelContentFile"
description: "One file handed to PanelContentControl.PublishFiles."
---

# PanelContentFile class

One file handed to [`PanelContentControl.PublishFiles`](Quaternar.Qaros.PanelContentControl.md#publishfiles).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PanelContentControl.cs](https://github.com/Quaternar/qaros/blob/d027e4b2a5effd6ab663b7d0c3f22733f99cf88f/qar-streaming-sharp/src/QarStreaming/PanelContentControl.cs#L80)

```csharp
public sealed class PanelContentFile
```

## Constructors

### PanelContentFile(string, byte\[\], string?) {#ctor}

```csharp
public PanelContentFile(string path, byte[] data, string? mimeType = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `path` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `data` | [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\] |  |
| `mimeType` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

## Properties

| Member | Description |
|---|---|
| [Path](#path) | Relative, '/'-separated path inside the bundle. |
| [MimeType](#mimetype) | Null: taken from the path's extension. Otherwise it must be the type that extension is served as. |
| [Data](#data) | The file's bytes, copied when published. |

### Path {#path}

Relative, '/'-separated path inside the bundle.

```csharp
public string Path { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### MimeType {#mimetype}

Null: taken from the path's extension. Otherwise it must be the type that extension is served as.

```csharp
public string? MimeType { get; }
```

**Value:** [string](https://learn.microsoft.com/dotnet/api/system.string)

### Data {#data}

The file's bytes, copied when published.

```csharp
public byte[] Data { get; }
```

**Value:** [byte](https://learn.microsoft.com/dotnet/api/system.byte)\[\]
