---
title: "RenderStreamRequestEventArgs class"
sidebar_label: "RenderStreamRequestEventArgs"
---

# RenderStreamRequestEventArgs class

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [RenderStreamRequestEventArgs.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/Events/RenderStreamRequestEventArgs.cs#L5)

```csharp
public sealed class RenderStreamRequestEventArgs : EventArgs
```

**Inherits:** [EventArgs](https://learn.microsoft.com/dotnet/api/system.eventargs) → RenderStreamRequestEventArgs

## Constructors

### RenderStreamRequestEventArgs(RenderStreamRequest) {#ctor}

```csharp
public RenderStreamRequestEventArgs(RenderStreamRequest request)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `request` | [RenderStreamRequest](Quaternar.Qaros.RenderStreamRequest.md) |  |

## Properties

### Request {#request}

```csharp
public RenderStreamRequest Request { get; }
```

**Value:** [RenderStreamRequest](Quaternar.Qaros.RenderStreamRequest.md)
