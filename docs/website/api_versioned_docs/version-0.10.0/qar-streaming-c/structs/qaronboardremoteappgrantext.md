---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qaronboardremoteappgrantext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarOnboardRemoteAppGrantExt` Struct

<p>Extension: redeem a remote-app grant while onboarding as a local app on another PC, chained into QarOnboardInit.header.next next to <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (with any other mode: QAR_STATUS_ARGUMENT_NOT_SUPPORTED). <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarOnboardRemoteAppGrantExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a92bf87ae14a3a2b8908d8f7639bf5a65">header</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae30aa6c3078a69a61503c13441a7f364">QarMemberHubInvitation</a> *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a0f2d0f889d4585d8826eccdc0918533e">invitation</a></td>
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

<p>Extension: redeem a remote-app grant while onboarding as a local app on another PC, chained into QarOnboardInit.header.next next to <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (with any other mode: QAR_STATUS_ARGUMENT_NOT_SUPPORTED).</p>


<p>Only a member hub redeems a grant: join the hub on this PC to the invitation's primary first (qar_runtime_join_hub_as_member). A hub that is not a member ignores the grant, with no error of its own, and asks its own operator as for any local app: the approval prompt, then QAR_STATUS_ONBOARDING_APPROVAL_DENIED or QAR_STATUS_ONBOARDING_APPROVAL_TIMEOUT when nobody allows it.</p>


<p>On a member hub, when no approval admits this executable there yet, the primary records it as the app the invitation's grant admits, without a prompt; once redeemed by another executable, or when the primary refuses the grant, the onboarding fails with QAR_STATUS_ONBOARDING_APPROVAL_DENIED. When an approval already admits it, the invitation is not used. The app tag of the grant applies; a <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a> is not needed.</p>


<p>Definition at line 2272 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### header {#a92bf87ae14a3a2b8908d8f7639bf5a65}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarOnboardRemoteAppGrantExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_ONBOARD_REMOTE_APP_GRANT_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02274">2274</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### invitation {#a0f2d0f889d4585d8826eccdc0918533e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const QarMemberHubInvitation* QarOnboardRemoteAppGrantExt::invitation</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>Required; the invitation the primary's app created with <a href="/api/qar-streaming-c/structs/qarmemberhubinvitationappgrantext">QarMemberHubInvitationAppGrantExt</a>, as qar_member_hub_invitation_deserialize returned it. Borrowed for the duration of the call.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02280">2280</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
