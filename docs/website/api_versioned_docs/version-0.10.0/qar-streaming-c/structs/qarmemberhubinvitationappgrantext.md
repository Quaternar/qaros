---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarmemberhubinvitationappgrantext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarMemberHubInvitationAppGrantExt` Struct

<p>Extension: the invitation also grants one remote app on the joining PC, chained into QarMemberHubInvitationInit.header.next. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarMemberHubInvitationAppGrantExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">const char *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#af9b727ed534ac4ef09d5cb421c33ceaf">app_tag</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Required; the grant's app tag. Copied before the call returns. <a href="#af9b727ed534ac4ef09d5cb421c33ceaf">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a77145836672c252b90d18c50da390ff7">header</a></td>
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

<p>Extension: the invitation also grants one remote app on the joining PC, chained into QarMemberHubInvitationInit.header.next.</p>


<p>The grant is bound to the calling app's approval and <span class="doxyComputerOutput">app_tag</span>. On a member hub of this primary, the first executable that onboards as a local app with the invitation chained (<a href="/api/qar-streaming-c/structs/qaronboardremoteappgrantext">QarOnboardRemoteAppGrantExt</a>) is approved there without a prompt, recorded by its publisher or image hash. Later starts of that executable onboard with no invitation and no prompt, and the primary gives them the same peer id while no other live process holds it (the peer is remembered under the grant's tag). A different executable is refused the grant once it is redeemed, also with a later invitation of the same app and tag.</p>


<ul class="doxyList ">
<li>One grant admits one app on one member PC, however many hubs the invitation's max_uses lets join; issue one tag per remote app.</li>
<li>With a grant the calling app's own approval is not extended to the member hub (it is without one).</li>
<li>Revoking the calling app's approval, or the granted one, on the primary revokes the granted app and forgets its peer id.</li>
<li><span class="doxyComputerOutput">app_tag</span> follows the app tag rules of <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>; QAR_STATUS_ARGUMENT_NOT_SUPPORTED otherwise.</li>
</ul>

<p>Definition at line 2244 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### app\_tag {#af9b727ed534ac4ef09d5cb421c33ceaf}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const char* QarMemberHubInvitationAppGrantExt::app_tag</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Required; the grant's app tag. Copied before the call returns.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02249">2249</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a77145836672c252b90d18c50da390ff7}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarMemberHubInvitationAppGrantExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_MEMBER_HUB_INVITATION_APP_GRANT_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02246">2246</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
