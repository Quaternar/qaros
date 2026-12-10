---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarrendersendercolorencodingext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarRenderSenderColorEncodingExt` Struct

<p>Declares what the numbers in a render sender's colour texture mean. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarRenderSenderColorEncodingExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#abcf49ffb4070ff089722915aec3879e2">QarColorEncoding</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aec910382a99b9febe006b3059ae622a2">color_encoding</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a8178221adca232a4ec79b4b4c0ba3e84">header</a></td>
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

<p>Declares what the numbers in a render sender's colour texture mean.</p>


<p>Chain it on QarRenderSenderInit::header.next, in any position beside the graphics extension and <a href="/api/qar-streaming-c/structs/qarrendersenderalphamodeext">QarRenderSenderAlphaModeExt</a>. Without it the colour is read as QAR_COLOR_ENCODING_SRGB. Declare QAR_COLOR_ENCODING_LINEAR when the application renders linear light into the sender's texture without encoding it: every QAROS device shows the stream as sRGB-encoded, so linear values would look too dark.</p>


<p>Definition at line 2772 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### color\_encoding {#aec910382a99b9febe006b3059ae622a2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarColorEncoding QarRenderSenderColorEncodingExt::color_encoding</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>The declared encoding. A value this library does not know is rejected with QAR_STATUS_ARGUMENT_NOT_SUPPORTED.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02779">2779</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a8178221adca232a4ec79b4b4c0ba3e84}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarRenderSenderColorEncodingExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RENDER_SENDER_COLOR_ENCODING_EXT. Set with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa189f728cba9c4556216b53809991b77">qar_render_sender_color_encoding_ext_default()</a>.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02776">2776</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
