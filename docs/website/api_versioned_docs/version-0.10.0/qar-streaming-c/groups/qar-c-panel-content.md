---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/groups/qar-c-panel-content
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - group

---

<div class="doxyPage">

# Panel Content

<p>Serve web pages to GUI panels from this session, and exchange JSON messages with them. <a href="#details">More...</a></p>

## Typedefs Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">void(* <a href="#gad820fb55c57ece8d879b4bc80c5ec441">qar_panel_content_message_callback_t</a>)(const QarPanelContentMessage *message, void *user_state)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Called once per message a panel showing the bundle sent. <a href="#gad820fb55c57ece8d879b4bc80c5ec441">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga73a827a318c730917832e467774ae1c9">qar_panel_content_post_message</a> (QarSession *session, const QarPanelContentBundleId *bundle, const QarGuiPanelId *panel, const QarPeerId *user, const char *json)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Post one JSON value to the panels showing a bundle this session published. <a href="#ga73a827a318c730917832e467774ae1c9">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gaa91da6c4324af24c71f4a97c0718d7c7">qar_panel_content_publish_directory</a> (QarSession *session, const char *name, const char *root_utf8, QarPanelContentBundleId *out_bundle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Publish every regular file under a folder as bundle <span class="doxyComputerOutput">name</span>. <a href="#gaa91da6c4324af24c71f4a97c0718d7c7">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gafa194706cb0726c2993d2bb7b7057cc9">qar_panel_content_publish_files</a> (QarSession *session, const char *name, const QarPanelContentFile *files, size_t count, QarPanelContentBundleId *out_bundle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Publish <span class="doxyComputerOutput">count</span> files as bundle <span class="doxyComputerOutput">name</span>. <a href="#gafa194706cb0726c2993d2bb7b7057cc9">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga602651c87f94b3ee8c5fbfd926ec285b">qar_panel_content_remove</a> (QarSession *session, const QarPanelContentBundleId *bundle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Stop serving a bundle. Panels showing it stay and show nothing. <a href="#ga602651c87f94b3ee8c5fbfd926ec285b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga47971151015a3d5f00ceb53c5666b559">qar_panel_content_subscribe_messages</a> (QarSession *session, const QarPanelContentBundleId *bundle, qar_panel_content_message_callback_t callback, void *user_state, QarCancelToken *token)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Receive the messages of every panel showing a bundle this session published, each stamped with its panel and user. <a href="#ga47971151015a3d5f00ceb53c5666b559">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Description {#details}

<p>Serve web pages to GUI panels from this session, and exchange JSON messages with them.</p>


<p>A served GUI panel shows a page of a content bundle: a named, versioned set of files this session publishes once. Every user's mixer loads the page in its own browser, fetching the files over the session from this session, so each user has their own page state, scroll and focus. The page and this session exchange JSON messages: <span class="doxyComputerOutput">qaros.panel.send(msg)</span> and <span class="doxyComputerOutput">qaros.panel.onMessage(cb)</span> in the page, <a href="#ga47971151015a3d5f00ceb53c5666b559">qar_panel_content_subscribe_messages()</a> and <a href="#ga73a827a318c730917832e467774ae1c9">qar_panel_content_post_message()</a> here.</p>


<ul class="doxyList ">
<li>Publishing copies every byte at publish time. Nothing on disk is read while serving, so a request can only reach a file the bundle lists; an edit needs another publication, which bumps the bundle's version and makes every mixer reload the panels showing it.</li>
<li>The publisher owns the content: only it may put the bundle on a panel (<a href="/api/qar-streaming-c/structs/qarguipanelservedcontentext">QarGuiPanelServedContentExt</a>, <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga4dfd8afdc1e8b8e7d1f386fe43236f8f">qar_gui_panels_set_served_content()</a>), receives the panels' messages and posts to them. Anyone allowed may still move, resize, hide or close the panel.</li>
<li>The pages are served under their own web origin per publishing session, with a strict content security policy: scripts and styles from the bundle only, no network access.</li>
<li>Limits: 16 MiB per file, 64 MiB and 1024 files per bundle, 64 KiB per message.</li>
</ul>

<div class="doxySectionDef">

## Typedefs

### qar\_panel\_content\_message\_callback\_t {#gad820fb55c57ece8d879b4bc80c5ec441}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef void(* qar_panel_content_message_callback_t)(const QarPanelContentMessage *message, void *user_state)</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Called once per message a panel showing the bundle sent.</p>


<p>Documented on the public declaration in &lt;qar_streaming_c/v0/api.h&gt;.</p>


<p>Runs on a library thread; <span class="doxyComputerOutput">message</span> is valid only during the call.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05533">5533</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Functions

### qar\_panel\_content\_post\_message() {#ga73a827a318c730917832e467774ae1c9}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_panel_content_post_message (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid">QarPanelContentBundleId</a> * bundle, const <a href="/api/qar-streaming-c/structs/qarguipanelid">QarGuiPanelId</a> * panel, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * user, const char * json)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Post one JSON value to the panels showing a bundle this session published.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Session that published <span class="doxyComputerOutput">bundle</span>; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">bundle</td>
<td class="doxyParamItemDescription"><p>Bundle whose panels receive it; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">panel</td>
<td class="doxyParamItemDescription"><p>One panel, or NULL for every panel showing the bundle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user</td>
<td class="doxyParamItemDescription"><p>One user, or NULL for every user.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">json</td>
<td class="doxyParamItemDescription"><p>One JSON value, at most 64 KiB, copied; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, QAR_STATUS_PANEL_CONTENT_MESSAGE_REFUSED, QAR_STATUS_PANEL_CONTENT_NOT_PUBLISHER, or QAR_STATUS_PANEL_CONTENT_NOT_FOUND.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05633">5633</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_panel\_content\_publish\_directory() {#gaa91da6c4324af24c71f4a97c0718d7c7}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_panel_content_publish_directory (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const char * name, const char * root_utf8, <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid">QarPanelContentBundleId</a> * out_bundle)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Publish every regular file under a folder as bundle <span class="doxyComputerOutput">name</span>.</p>


<p>Replaces an earlier publication of the same name and bumps its version. A link inside the folder is refused, as is every file <a href="#gafa194706cb0726c2993d2bb7b7057cc9">qar_panel_content_publish_files()</a> would refuse. File types come from their extensions (html, js, mjs, css, json, svg, png, jpg, gif, webp, ico, woff, woff2, ttf, otf, txt, wasm, glb, gltf, bin, mp3, ogg, wav, mp4, webm, xml, map).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Session that serves the bundle; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">name</td>
<td class="doxyParamItemDescription"><p>Bundle name (see <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid/#afaa4f43d80d40a669bc9a58554d22122">QarPanelContentBundleId::name</a>); must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">root_utf8</td>
<td class="doxyParamItemDescription"><p>Folder to publish, UTF-8; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_bundle</td>
<td class="doxyParamItemDescription"><p>Receives the bundle id; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or one of the QAR_STATUS_PANEL_CONTENT_* refusals; nothing is published when the call fails.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05555">5555</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_panel\_content\_publish\_files() {#gafa194706cb0726c2993d2bb7b7057cc9}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_panel_content_publish_files (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const char * name, const <a href="/api/qar-streaming-c/structs/qarpanelcontentfile">QarPanelContentFile</a> * files, size_t count, <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid">QarPanelContentBundleId</a> * out_bundle)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Publish <span class="doxyComputerOutput">count</span> files as bundle <span class="doxyComputerOutput">name</span>.</p>


<p>Replaces an earlier publication of the same name and bumps its version.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Session that serves the bundle; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">name</td>
<td class="doxyParamItemDescription"><p>Bundle name (see <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid/#afaa4f43d80d40a669bc9a58554d22122">QarPanelContentBundleId::name</a>); must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">files</td>
<td class="doxyParamItemDescription"><p>Files to publish, copied during the call; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">count</td>
<td class="doxyParamItemDescription"><p>Number of files, 1 to 1024.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_bundle</td>
<td class="doxyParamItemDescription"><p>Receives the bundle id; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success; QAR_STATUS_PANEL_CONTENT_BUNDLE_REFUSED for a bad name; QAR_STATUS_PANEL_CONTENT_PATH_REFUSED for a bad or duplicate path; QAR_STATUS_PANEL_CONTENT_MIME_REFUSED for a type that is not served; QAR_STATUS_PANEL_CONTENT_SIZE_REFUSED for a limit exceeded. Nothing is published when the call fails.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05579">5579</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_panel\_content\_remove() {#ga602651c87f94b3ee8c5fbfd926ec285b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_panel_content_remove (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid">QarPanelContentBundleId</a> * bundle)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Stop serving a bundle. Panels showing it stay and show nothing.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Session that published <span class="doxyComputerOutput">bundle</span>; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">bundle</td>
<td class="doxyParamItemDescription"><p>Bundle to remove; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, QAR_STATUS_PANEL_CONTENT_NOT_PUBLISHER, or QAR_STATUS_PANEL_CONTENT_NOT_FOUND.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05595">5595</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_panel\_content\_subscribe\_messages() {#ga47971151015a3d5f00ceb53c5666b559}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_panel_content_subscribe_messages (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpanelcontentbundleid">QarPanelContentBundleId</a> * bundle, <a href="#gad820fb55c57ece8d879b4bc80c5ec441">qar_panel_content_message_callback_t</a> callback, void * user_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * token)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Receive the messages of every panel showing a bundle this session published, each stamped with its panel and user.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Session that published <span class="doxyComputerOutput">bundle</span>; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">bundle</td>
<td class="doxyParamItemDescription"><p>Bundle whose messages to receive; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">callback</td>
<td class="doxyParamItemDescription"><p>Called once per message; must not be NULL.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user_state</td>
<td class="doxyParamItemDescription"><p>Passed to <span class="doxyComputerOutput">callback</span>.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">token</td>
<td class="doxyParamItemDescription"><p>Required. Cancel it to stop the subscription; it also ends when the bundle is removed or the session closes.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, QAR_STATUS_PANEL_CONTENT_NOT_PUBLISHER, or QAR_STATUS_PANEL_CONTENT_NOT_FOUND.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l05612">5612</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
