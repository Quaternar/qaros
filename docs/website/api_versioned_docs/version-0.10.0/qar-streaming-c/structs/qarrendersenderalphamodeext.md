---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarrendersenderalphamodeext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarRenderSenderAlphaModeExt` Struct

<p>Declares what a render sender's colour alpha means. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarRenderSenderAlphaModeExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afa0985a90b171a17d5b048e9aa2fd002">QarColorAlphaMode</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab2ecd896f1ece841f77ceab4c5c303ec">alpha_mode</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#acd8542d157fdaca438640d516e5b438c">header</a></td>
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

<p>Declares what a render sender's colour alpha means.</p>


<p>Chain it on QarRenderSenderInit::header.next, in any position beside the graphics extension. The stream publishes the mode, and a receiver composites by it: the QAROS mixer draws a QAR_COLOR_ALPHA_MODE_PREMULTIPLIED stream with its alpha as coverage, and a QAR_COLOR_ALPHA_MODE_OPAQUE one fully covered, whatever its alpha channel holds. A QAR_COLOR_ALPHA_MODE_STRAIGHT colour is premultiplied by the sender and published as PREMULTIPLIED. Without this extension the stream declares QAR_COLOR_ALPHA_MODE_UNSPECIFIED and the receiver keeps its own default.</p>


<p>A B8G8R8X8 colour has no alpha; declare nothing, or OPAQUE.</p>


<p>Definition at line 2752 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### alpha\_mode {#ab2ecd896f1ece841f77ceab4c5c303ec}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarColorAlphaMode QarRenderSenderAlphaModeExt::alpha_mode</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>The declared mode. A value this library does not know is rejected with QAR_STATUS_ARGUMENT_NOT_SUPPORTED.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02759">2759</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#acd8542d157fdaca438640d516e5b438c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarRenderSenderAlphaModeExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RENDER_SENDER_ALPHA_MODE_EXT. Set with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga09af3aa2c062958069b0f37f5dedc72d">qar_render_sender_alpha_mode_ext_default()</a>.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02756">2756</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
