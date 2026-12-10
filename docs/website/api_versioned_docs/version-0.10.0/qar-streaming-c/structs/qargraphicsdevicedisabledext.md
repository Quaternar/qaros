---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qargraphicsdevicedisabledext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarGraphicsDeviceDisabledExt` Struct

<p>Creates the session without a graphics device. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarGraphicsDeviceDisabledExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aeb4c482aed1b12cf5e88ffda008188e4">header</a></td>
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

<p>Creates the session without a graphics device.</p>


<p>Chain this extension from <a href="/api/qar-streaming-c/structs/qaronboardinit">QarOnboardInit</a> or <a href="/api/qar-streaming-c/structs/qarrejoininit">QarRejoinInit</a> for an application that never streams media, such as a companion process that only drives app volumes, GUI panels or peers. The session then starts faster: it creates no Vulkan or D3D11 device, enumerates no graphics adapter and loads no transfer plugin. Onboarding, joining, peers, app volumes, GUI panels and storage work as usual.</p>


<p>On such a session every media streaming call (<a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga7516be21e690ce67b9b10ef8dd897dde">qar_render_sender_create()</a>, <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga0b6267c098c68c87f47d2900c3ca0280">qar_render_sender_create_async()</a>, <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga513dbf8f726f67bdf24eb0879b12adeb">qar_render_sender_subscribe_requests()</a>, <a href="/api/qar-streaming-c/groups/qar-c-video-sender/#ga8b6ebd5659542d641c593be8c81745a6">qar_video_sender_create()</a>) and <a href="/api/qar-streaming-c/groups/qar-c-session/#ga31f27a3aa22e5cdacc5a008a4a02a586">qar_session_get_graphics_device_id()</a> return QAR_STATUS_GRAPHICS_DEVICE_NOT_INITIALIZED.</p>


<p>Chaining it together with <a href="/api/qar-streaming-c/structs/qargraphicsdeviceid">QarGraphicsDeviceId</a> is refused with QAR_STATUS_ARGUMENT_NOT_SUPPORTED. A local-app session shared by several onboards of one process keeps the choice of the onboard that created it. Initialize with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gab6ebff0e13a4a236e8abc7a3c403ce6b">qar_graphics_device_disabled_ext_default()</a>.</p>


<p>Definition at line 2357 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### header {#aeb4c482aed1b12cf5e88ffda008188e4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarGraphicsDeviceDisabledExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02359">2359</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
