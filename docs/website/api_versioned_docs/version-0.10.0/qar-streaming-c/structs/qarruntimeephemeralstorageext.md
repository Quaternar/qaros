---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qarruntimeephemeralstorageext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarRuntimeEphemeralStorageExt` Struct

<p>Extension: keep this runtime's identities in memory only. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarRuntimeEphemeralStorageExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ade33bb55ab932a25dc68197222862727">header</a></td>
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

<p>Extension: keep this runtime's identities in memory only.</p>


<p>Chain into QarRuntimeInit.header.next. For a process that must leave nothing on disk, typically a co-process joining with a co-process invite (see <a href="/api/qar-streaming-c/structs/qarrequestinviteinit">QarRequestInviteInit</a>): the identity it onboards with lives in an in-memory secure store and is gone when the runtime is.</p>


<ul class="doxyList ">
<li>qar_runtime_onboard writes nothing under the storage root, and out_onboarding_id is the zero id. A non-zero <a href="/api/qar-streaming-c/structs/qaronboardinit/#a70cfe279c5e45670c33956ad9cca3792">QarOnboardInit.onboarding_id</a> is refused with QAR_STATUS_ARGUMENT_NOT_SUPPORTED. Certificate renewal works as usual.</li>
<li>The identity is forgotten when its session handle is destroyed.</li>
<li>qar_runtime_rejoin and qar_runtime_forget return QAR_STATUS_ARGUMENT_NOT_SUPPORTED: there is no persisted slot. A restarted process onboards again (a fresh co-process invite from its parent).</li>
<li>Only identities are kept off disk. Logs still go to <a href="/api/qar-streaming-c/structs/qarlibraryinit/#aa18f2b91dad7039446034cdd2b78ba6b">QarLibraryInit.log_folder_path</a> and carry no key or invite secret. A crash dump (its <span class="doxyComputerOutput">crashes</span> subfolder, or QAR_CRASH_DUMP_DIR) holds process memory and may hold the in-memory key, which is good until its certificate expires (30 minutes for a co-process).</li>
<li><a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> is stateless already and is unaffected.</li>
<li>A runtime older than this extension skips it like any unknown chained struct and stores the identity on disk. A chained struct cannot report QAR_STATUS_NOT_IMPLEMENTED, so this is the one case for a version check: before relying on it, check that <a href="/api/qar-streaming-c/structs/qarruntimeinfo/#ac0511248215c1ea772cd94f0622a4dd0">QarRuntimeInfo::version</a> (qar_runtime_info) is at least the release whose changelog introduces it, comparing the numeric major.minor.patch only. Never compare for equality or by the pre-release suffix. The same holds for <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>.</li>
</ul>

<p>Definition at line 1736 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### header {#ade33bb55ab932a25dc68197222862727}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarRuntimeEphemeralStorageExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_EPHEMERAL_STORAGE_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l01739">1739</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
