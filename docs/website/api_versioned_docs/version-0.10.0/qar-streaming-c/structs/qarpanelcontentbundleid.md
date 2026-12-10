---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarpanelcontentbundleid
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarPanelContentBundleId` Struct

<p>Names one content bundle: the peer that published it and serves its files, and its name, unique per publisher. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarPanelContentBundleId { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">char</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#afaa4f43d80d40a669bc9a58554d22122">name</a>[QAR_PANEL_CONTENT_BUNDLE_NAME_MAX+1]</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aedcb1a07d707a3f01ee8a4dea434ebe4">publisher</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Description {#details}

<p>Names one content bundle: the peer that published it and serves its files, and its name, unique per publisher.</p>


<p>A bundle is a named, versioned set of files a session publishes once with <a href="/api/qar-streaming-c/groups/qar-c-panel-content/#gafa194706cb0726c2993d2bb7b7057cc9">qar_panel_content_publish_files()</a> or <a href="/api/qar-streaming-c/groups/qar-c-panel-content/#gaa91da6c4324af24c71f4a97c0718d7c7">qar_panel_content_publish_directory()</a> and serves to every mixer showing it on a served GUI panel. The publisher is the content's owner: it alone may put the bundle on a panel, receives the panels' messages and posts to them.</p>


<p>Definition at line 2563 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### name {#afaa4f43d80d40a669bc9a58554d22122}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">char QarPanelContentBundleId::name[QAR_PANEL_CONTENT_BUNDLE_NAME_MAX+1]</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>NUL-terminated ASCII: A-Z, a-z, 0-9, '.', '_' and '-', not starting with '.', at most QAR_PANEL_CONTENT_BUNDLE_NAME_MAX bytes.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02568">2568</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### publisher {#aedcb1a07d707a3f01ee8a4dea434ebe4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarPeerId QarPanelContentBundleId::publisher</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02565">2565</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

The documentation for this struct was generated from the following file:

<ul>
<li><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a></li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
