---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/groups/qar-c-library
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - group

---

<div class="doxyPage">

# Library Initialization



## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a> (void)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Deinitialize global library state and free process-wide resources. <a href="#gae9bfab210d6bac6953d61b4b93ceee68">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a> (const QarLibraryInit *init)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Initialize global library state. <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga1bfce1425e5df3bd6add3a59837ed57b">qar_platform_set_android_java_vm</a> (void *java_vm)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Give the library the process's Java VM (Android). <a href="#ga1bfce1425e5df3bd6add3a59837ed57b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga81119075d5b3b9d5f9208f0dcec48941">qar_runtime_info</a> (QarRuntimeInfo *out_info)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Version, flavor and C API generation of the loaded qar-streaming-c. <a href="#ga81119075d5b3b9d5f9208f0dcec48941">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>


<div class="doxySectionDef">

## Functions

### qar\_library\_destroy() {#gae9bfab210d6bac6953d61b4b93ceee68}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_library_destroy (void)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Deinitialize global library state and free process-wide resources.</p>


<p>After this call, no other API should be used until the next <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init()</a>. It also removes the crash hooks <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init()</a> installed in the process, so the library can then be unloaded with <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload()</a> while the application keeps running. A crash handler the application installed after <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init()</a> is left in place.</p>


<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p><a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> Success or error code.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03112">3112</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_library\_init() {#ga7cc03dea04e7fd44d19fe459363d1df0}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_library_init (const <a href="/api/qar-streaming-c/structs/qarlibraryinit">QarLibraryInit</a> * init)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Initialize global library state.</p>


<p>Must be called once before using any other API. Safe to call from a single thread. Repeated calls without a matching destroy may return an error.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">init</td>
<td class="doxyParamItemDescription"><p>Pointer to initialization parameters; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p><a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> Success or error code with optional diagnostic handle.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03099">3099</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_platform\_set\_android\_java\_vm() {#ga1bfce1425e5df3bd6add3a59837ed57b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_platform_set_android_java_vm (void * java_vm)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Give the library the process's Java VM (Android).</p>


<p>The secure store protects its keys with the Android Keystore, which native code reaches through the Java VM. Pass <span class="doxyComputerOutput">ANativeActivity::vm</span>, the <span class="doxyComputerOutput">JavaVM*</span> of <span class="doxyComputerOutput">JNI_OnLoad</span>, or the one Unity or your engine exposes, before the first runtime or session is created. Without it the library asks <span class="doxyComputerOutput">libnativehelper.so</span> for the created VM (Android 12, API 31, and newer), and otherwise protects stored secrets with a file key instead of the Android Keystore. Android has one VM per process; calling again replaces the earlier pointer. Works before <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init()</a>. The library never destroys the VM, and only attaches threads it calls from that are not yet attached, detaching them again afterwards.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">java_vm</td>
<td class="doxyParamItemDescription"><p>The process's <span class="doxyComputerOutput">JavaVM*</span>, passed as <span class="doxyComputerOutput">void*</span> so this header needs no <span class="doxyComputerOutput">jni.h</span>; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p><a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> Success; QAR_STATUS_LOGIC_ERROR for a NULL java_vm; QAR_STATUS_ARGUMENT_NOT_SUPPORTED on every platform other than Android.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03152">3152</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_runtime\_info() {#ga81119075d5b3b9d5f9208f0dcec48941}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_runtime_info (<a href="/api/qar-streaming-c/structs/qarruntimeinfo">QarRuntimeInfo</a> * out_info)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel inline">inline</span>
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Version, flavor and C API generation of the loaded qar-streaming-c.</p>


<p>Works before <a href="#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init()</a>. With one QAROS installation per PC, this is the installed runtime's identity. The strings are static and stay valid until the library is unloaded.</p>


<p>For logs and messages to the user only. Never compare the version for equality and never decide from it which functions to call: any header works with any runtime, older or newer. A function appended after a release returns QAR_STATUS_NOT_IMPLEMENTED on a runtime that lacks it; call it and handle that status instead.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_info</td>
<td class="doxyParamItemDescription"><p>Receives the info; must not be NULL.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p><a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> Success, or QAR_STATUS_LOGIC_ERROR for a NULL out_info.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03130">3130</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
