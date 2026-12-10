---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarrequestinviteinit
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarRequestInviteInit` Struct

<p>Mint a co-process invite: an invite for a process this app starts on the same PC (a companion in another language, a helper process), good for every start of that process while this session lives. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarRequestInviteInit { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">const char *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a5735a35ad787d0546ee43801f97dfd86">app_tag</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a8f885289460b9236b61ef14b92e69167">header</a></td>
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

<p>Mint a co-process invite: an invite for a process this app starts on the same PC (a companion in another language, a helper process), good for every start of that process while this session lives.</p>


<p>The hub binds the invite to the peer id it remembers for this session's approval and app_tag (see <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>), so the co-process joins as the same peer on every start while no other live process holds that id.</p>


<ul class="doxyList ">
<li>Only a session joined by local enrollment (<a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a>), or a process the QAROS launcher started, may request one.</li>
<li>The invite works for every start of the co-process while this session lives: it names this app on this PC, not the hub, and onboarding with it asks this app for a fresh one-time hub invite on each attempt. It reaches nobody beyond this user on this PC and does not expire on its own. The co-process's onboarding tries again (250 ms doubling to 5 s) while this app or the hub is away, and fails at once only for what no retry changes (a forged invite, the approval denied, this session gone): bound it with a cancel token. A platform without a local endpoint for this app gets the hub's invite instead: single use, valid for 60 s.</li>
<li>The co-process gets the short local certificate profile under this app's approval; its certificate renews only while the requesting session is still in the session, and revoking the approval revokes both.</li>
<li>The co-process should chain <a href="/api/qar-streaming-c/structs/qarruntimeephemeralstorageext">QarRuntimeEphemeralStorageExt</a> so it writes nothing to disk.</li>
</ul>

<p>An invite for another PC, or for a new device, is not available to apps: pairing codes and unbound invites are minted by the hub's operators.</p>


<p>A struct whose header carries any other structure type, including a retired one (see QarStructureType), is refused with QAR_STATUS_ARGUMENT_NOT_SUPPORTED.</p>


<p>Definition at line 2073 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### app\_tag {#a5735a35ad787d0546ee43801f97dfd86}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const char* QarRequestInviteInit::app_tag</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>Required; the co-process's app tag. Same rules as <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext/#a237f4c3a29fd75f4bca595521b7040b1">QarOnboardLocalAppTagExt::app_tag</a>. Copied before the call returns.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02079">2079</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a8f885289460b9236b61ef14b92e69167}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarRequestInviteInit::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_SESSION_REQUEST_INVITE_INIT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l02076">2076</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
