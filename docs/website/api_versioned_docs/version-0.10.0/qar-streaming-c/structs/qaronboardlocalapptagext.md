---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qaronboardlocalapptagext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarOnboardLocalAppTagExt` Struct

<p>Extension: the app tag of a local source app, telling several instances of one approved app apart. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarOnboardLocalAppTagExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">const char *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a237f4c3a29fd75f4bca595521b7040b1">app_tag</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Required; the app tag (rules above). Copied before the call returns. <a href="#a237f4c3a29fd75f4bca595521b7040b1">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a7c6721fc3e8343c8cd2093c1fafd35b0">header</a></td>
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

<p>Extension: the app tag of a local source app, telling several instances of one approved app apart.</p>


<p>Chain into QarOnboardInit.header.next next to <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a>; it is refused with any other mode (QAR_STATUS_ARGUMENT_NOT_SUPPORTED).</p>


<p>The hub remembers a peer id per approval and tag: the next start of the app with the same tag gets the same peer id while no other live process holds it, and a one-off id otherwise. Absent, the app has the default tag, which is remembered the same way. The hub keeps at most 64 tags per approval, dropping the least recently used, forgets a tag unused for 30 days, and forgets all of them when the approval is revoked or narrowed.</p>


<p>An app tag is an identity key, treated like the common name of an app volume or GUI panel:</p>


<ul class="doxyList ">
<li>non-empty printable ASCII (0x20-0x7E, no control characters), no space at either end, at most QAR_MAX_APP_TAG_LENGTH bytes; anything else is refused with QAR_STATUS_ARGUMENT_NOT_SUPPORTED. Put non-ASCII text in <a href="/api/qar-streaming-c/structs/qarpeerpresentation/#a7b78144161e112a93b4f624721eb5a14">QarPeerPresentation::display_name</a>.</li>
<li>never starting with <span class="doxyComputerOutput">member/</span>, which the hub keeps for the apps of its member hubs (QAR_STATUS_ARGUMENT_NOT_SUPPORTED).</li>
<li>compared exactly (case-sensitive) and kept constant across versions of the app.</li>
<li>a DNS-style name scoped by the app is recommended, e.g. <span class="doxyComputerOutput">left.terraexplorer.skyline</span>.</li>
</ul>

<p>Definition at line 2018 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### app\_tag {#a237f4c3a29fd75f4bca595521b7040b1}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const char* QarOnboardLocalAppTagExt::app_tag</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Required; the app tag (rules above). Copied before the call returns.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02023">2023</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a7c6721fc3e8343c8cd2093c1fafd35b0}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarOnboardLocalAppTagExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_ONBOARD_LOCAL_APP_TAG_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02021">2021</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
