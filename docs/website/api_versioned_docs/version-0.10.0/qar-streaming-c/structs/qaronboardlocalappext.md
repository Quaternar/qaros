---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/qaronboardlocalappext
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `QarOnboardLocalAppExt` Struct

<p>Extension: join the QAROS hub installed on this PC as a local source app, with no code. <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct QarOnboardLocalAppExt { ... }
</div>

## Included Headers

<div class="doxyIncludesList">#include &lt;<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar-streaming-c/include/qar_streaming.h</a>&gt;
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">uint32_t</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a05ade65f64eeb306f2bc6bf99150aa42">approval_timeout_ms</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Max wait for the user's first-time approval; 0 -&gt; hub default (120 s). <a href="#a05ade65f64eeb306f2bc6bf99150aa42">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarstructureheader">QarStructureHeader</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a55d76a35fbec53bf387b62df8506c7e4">header</a></td>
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

<p>Extension: join the QAROS hub installed on this PC as a local source app, with no code.</p>


<p>Chain into QarOnboardInit.header.next as the only mode extension. The hub identifies the calling process from Windows (its executable, signature and user), asks the user once ("Allow &lt;app&gt; to join QAROS?"), and signs a 30-minute certificate for a key that exists only in this process's memory. Later starts of the same app join silently while it still matches what the user approved. The runtime renews the certificate before it expires.</p>


<ul class="doxyList ">
<li>Joins the hub of the QAROS installation this runtime belongs to: the QAR_INSTANCE environment variable when set, else the installation holding the loaded qar-streaming-c, else the installed (HKLM) one. The hub's qar-runtime-launcher must run as this user in this Windows session, from that installation's bin/, signed with the QAROS key pinned in the runtime; otherwise QAR_STATUS_ONBOARDING_HUB_NOT_AUTHENTIC.</li>
<li>Stateless: writes nothing to disk; out_onboarding_id is the zero id. qar_runtime_rejoin and qar_runtime_forget do not apply.</li>
<li>Not combinable with <a href="/api/qar-streaming-c/structs/qaronboardhostext">QarOnboardHostExt</a> (local only) or <a href="/api/qar-streaming-c/structs/qaronboardpeeridext">QarOnboardPeerIdExt</a> (the hub assigns the peer id): QAR_STATUS_ARGUMENT_NOT_SUPPORTED.</li>
<li>The progress callback reports "Waiting for approval in QAROS hub" while the prompt is open.</li>
<li>Starts the QAROS hub when it does not run: qaros.exe from the installation's bin/, else from <a href="/api/qar-streaming-c/structs/qarruntimeinit/#aa3da4381535f98bb43257058308d9f86">QarRuntimeInit::runtime_binaries_folder_path</a>. A running hub is left as it is, and the hub outlives the app.</li>
<li>Windows only; QAR_STATUS_NOT_IMPLEMENTED elsewhere.</li>
</ul>

<p>Definition at line 1979 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### approval\_timeout\_ms {#a05ade65f64eeb306f2bc6bf99150aa42}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint32_t QarOnboardLocalAppExt::approval_timeout_ms</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Max wait for the user's first-time approval; 0 -&gt; hub default (120 s).</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l01984">1984</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### header {#a55d76a35fbec53bf387b62df8506c7e4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarStructureHeader QarOnboardLocalAppExt::header</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>QAR_STRUCTURE_TYPE_RUNTIME_ONBOARD_LOCAL_APP_EXT</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l01982">1982</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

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
