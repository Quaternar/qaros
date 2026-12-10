---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qaronboardcodeext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarOnboardCodeExt` Struct

<p>Extension: onboard with a short pairing code minted for the hub's operators. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarOnboardCodeExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">const char *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa3f8fbccf2157ee4af5b3ccd3d277896">code</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a2db9b1cba35d872b566c9d38e1dffab7">header</a></td>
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

<p>Extension: onboard with a short pairing code minted for the hub's operators.</p>


<div class="doxyXrefSect">
<dl class="doxyXrefSectList">
<dt class="doxyXrefSectTitle"><a href=/api/qar-streaming-c/pages/deprecated/#_deprecated000003>Deprecated</a></dt>
<dd class="doxyXrefSectDescription">
<p>Join with <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (a source app on the QAROS PC), as a co-process with <a href="/api/qar-streaming-c/structs/qaronboardinviteext">QarOnboardInviteExt</a> and the invite of qar_session_request_onboarding_invite, or through a member hub. Kept working for applications that already use it.</p>
</dd>
</dl>
</div>

<p>Without <a href="/api/qar-streaming-c/structs/qaronboardhostext">QarOnboardHostExt</a> it finds this user's hub: first through the hub-endpoint.json file the hub writes to the QAROS data root, then through a discovery beacon whose owner is this user, listening up to 6 s. When neither answers, onboarding fails with QAR_STATUS_ONBOARDING_HUB_UNREACHABLE asking for the hub's host:port. To reach a specific hub, chain <a href="/api/qar-streaming-c/structs/qaronboardhostext">QarOnboardHostExt</a>.</p>


<p>Definition at line 1878 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### code {#aa3f8fbccf2157ee4af5b3ccd3d277896}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const char* QarOnboardCodeExt::code</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>Required; short pairing code minted for the hub's operators (the QAROS Visualizer shows none: its hub join code is for another hub only), or an addressed code (qar-code:...) an app is given by hand. Copied before the call returns. QAROS hands an app it launches a full invite instead: use qar_onboarding_invite_deserialize and <a href="/api/qar-streaming-c/structs/qaronboardinviteext">QarOnboardInviteExt</a> for that.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l01888">1888</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a2db9b1cba35d872b566c9d38e1dffab7}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarOnboardCodeExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_ONBOARD_CODE_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l01881">1881</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
