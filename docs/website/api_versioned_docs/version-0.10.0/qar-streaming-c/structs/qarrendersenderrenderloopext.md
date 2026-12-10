---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarrendersenderrenderloopext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarRenderSenderRenderLoopExt` Struct

<p>Declares when a render sender's application renders. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarRenderSenderRenderLoopExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a10990fe2b466671054590f4d4bf99828">header</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aa94c8b2379e16f34e405798e2f356fb8">QarRenderLoop</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a0994a214f3942b844b1e0122ffa08a9b">render_loop</a></td>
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

<p>Declares when a render sender's application renders.</p>


<p>Chain it on QarRenderSenderInit::header.next, in any position beside the graphics extension and the other render sender extensions. Without it the sender is QAR_RENDER_LOOP_REQUEST_DRIVEN. Declare QAR_RENDER_LOOP_FREE_RUNNING when the application renders from a loop of its own and polls <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga041ffabfe8961d8bda55f489b48ced97">qar_render_sender_try_begin_frame()</a>: begin-frame then never waits for a render request, and each frame's pose is predicted from the newest head pose for when the frame will be shown.</p>


<p>Definition at line 2793 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### header {#a10990fe2b466671054590f4d4bf99828}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarRenderSenderRenderLoopExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RENDER_SENDER_RENDER_LOOP_EXT. Set with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga7b3c80e29c0779547d6f58741bd162fd">qar_render_sender_render_loop_ext_default()</a>.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02797">2797</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### render\_loop {#a0994a214f3942b844b1e0122ffa08a9b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarRenderLoop QarRenderSenderRenderLoopExt::render_loop</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>The declared loop. A value this library does not know is rejected with QAR_STATUS_ARGUMENT_NOT_SUPPORTED.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02800">2800</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
