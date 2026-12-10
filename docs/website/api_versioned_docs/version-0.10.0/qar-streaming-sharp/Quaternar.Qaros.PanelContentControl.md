---
title: "PanelContentControl class"
sidebar_label: "PanelContentControl"
description: "Serves web pages to GUI panels from this session and exchanges JSON messages with them. Reached through Session.PanelContent."
---

# PanelContentControl class

Serves web pages to GUI panels from this session and exchanges JSON messages with them.
Reached through [`Session.PanelContent`](Quaternar.Qaros.Session.md#panelcontent).

**Namespace:** [Quaternar.Qaros](index.md) · **Assembly:** Quaternar.Qaros.dll · **Source:** [PanelContentControl.cs](https://github.com/Quaternar/qaros/blob/00ab511011236f5c99d5e826823ee91218895b15/qar-streaming-sharp/src/QarStreaming/PanelContentControl.cs#L159)

```csharp
public sealed class PanelContentControl
```

## Remarks

A served GUI panel shows a page of a content bundle: a named, versioned set of files this
session publishes once. Every user's mixer loads the page in its own browser, fetching the
files over the session, so each user has their own page state. The page sends with
`qaros.panel.send(msg)` and receives with `qaros.panel.onMessage(cb)`.

Publishing copies every byte: nothing on disk is read while serving, and an edit needs
another publication, which reloads every panel showing the bundle. Only the publisher may
put its bundle on a panel, receives the panels' messages and posts to them. Limits: 16 MiB
per file, 64 MiB and 1024 files per bundle, 64 KiB per message.

## Methods

| Member | Description |
|---|---|
| [PublishDirectory(string, string)](#publishdirectory) | Publishes every regular file under `root` as bundle `name`, replacing an earlier publication of that name. A link inside the folder is refused, as is every file [`PanelContentControl.PublishFiles`](#publishfiles) refuses. |
| [PublishFiles(string, IReadOnlyList&lt;PanelContentFile&gt;)](#publishfiles) | Publishes `files` as bundle `name`, replacing an earlier publication of that name. Nothing is published when it fails: a bad name ([`StatusCode.PanelContentBundleRefused`](Quaternar.Qaros.StatusCode.md#panelcontentbundlerefused)), a bad or duplicate path ([`StatusCode.PanelContentPathRefused`](Quaternar.Qaros.StatusCode.md#panelcontentpathrefused)), a type that is not served ([`StatusCode.PanelContentMimeRefused`](Quaternar.Qaros.StatusCode.md#panelcontentmimerefused)) or a limit exceeded ([`StatusCode.PanelContentSizeRefused`](Quaternar.Qaros.StatusCode.md#panelcontentsizerefused)). |
| [Remove(PanelContentBundleId)](#remove) | Stops serving a bundle this session published. Panels showing it stay and show nothing. |
| [SubscribeMessages(PanelContentBundleId, EventHandler&lt;PanelContentMessageEventArgs&gt;, CancellationToken)](#subscribemessages) | Receives the messages of every panel showing a bundle this session published, each stamped with its panel and user. Disposing the result, cancelling the token, removing the bundle or closing the session stops delivery. |
| [PostMessage(PanelContentBundleId, string, GuiPanelId?, PeerId?)](#postmessage) | Posts one JSON value to the panels showing a bundle this session published: to one panel or all (`panel` null), for one user or all (`user` null). |

### PublishDirectory {#publishdirectory}

Publishes every regular file under `root` as bundle
`name`, replacing an earlier publication of that name. A link inside
the folder is refused, as is every file [`PanelContentControl.PublishFiles`](#publishfiles) refuses.

```csharp
public Result<PanelContentBundleId> PublishDirectory(string name, string root)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `root` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md)&gt;

### PublishFiles {#publishfiles}

Publishes `files` as bundle `name`, replacing an
earlier publication of that name. Nothing is published when it fails: a bad name
([`StatusCode.PanelContentBundleRefused`](Quaternar.Qaros.StatusCode.md#panelcontentbundlerefused)), a bad or duplicate path
([`StatusCode.PanelContentPathRefused`](Quaternar.Qaros.StatusCode.md#panelcontentpathrefused)), a type that is not served
([`StatusCode.PanelContentMimeRefused`](Quaternar.Qaros.StatusCode.md#panelcontentmimerefused)) or a limit exceeded
([`StatusCode.PanelContentSizeRefused`](Quaternar.Qaros.StatusCode.md#panelcontentsizerefused)).

```csharp
public Result<PanelContentBundleId> PublishFiles(string name, IReadOnlyList<PanelContentFile> files)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `files` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)&lt;[PanelContentFile](Quaternar.Qaros.PanelContentFile.md)&gt; |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md)&gt;

### Remove {#remove}

Stops serving a bundle this session published. Panels showing it stay and show nothing.

```csharp
public Result<Unit> Remove(PanelContentBundleId bundle)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bundle` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;

### SubscribeMessages {#subscribemessages}

Receives the messages of every panel showing a bundle this session published, each
stamped with its panel and user. Disposing the result, cancelling the token, removing
the bundle or closing the session stops delivery.

```csharp
public Result<IDisposable> SubscribeMessages(PanelContentBundleId bundle, EventHandler<PanelContentMessageEventArgs> handler, CancellationToken cancellationToken = default)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bundle` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |
| `handler` | [EventHandler](https://learn.microsoft.com/dotnet/api/system.eventhandler-1)&lt;[PanelContentMessageEventArgs](Quaternar.Qaros.PanelContentMessageEventArgs.md)&gt; |  |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)&gt;

**Remarks**

The handler runs on a library thread and an exception it throws is dropped. Validate
each message before acting on it, and authorise per [`PanelContentMessage.User`](Quaternar.Qaros.PanelContentMessage.md#user).

### PostMessage {#postmessage}

Posts one JSON value to the panels showing a bundle this session published: to one
panel or all (`panel` null), for one user or all
(`user` null).

```csharp
public Result<Unit> PostMessage(PanelContentBundleId bundle, string json, GuiPanelId? panel = null, PeerId? user = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bundle` | [PanelContentBundleId](Quaternar.Qaros.PanelContentBundleId.md) |  |
| `json` | [string](https://learn.microsoft.com/dotnet/api/system.string) |  |
| `panel` | [GuiPanelId](Quaternar.Qaros.GuiPanelId.md)? |  |
| `user` | [PeerId](Quaternar.Qaros.PeerId.md)? |  |

**Returns:** [Result](Quaternar.Qaros.Result-1.md)&lt;[Unit](Quaternar.Qaros.Unit.md)&gt;
