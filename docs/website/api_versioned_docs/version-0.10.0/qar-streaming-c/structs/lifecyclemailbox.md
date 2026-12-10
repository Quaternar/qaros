---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/lifecyclemailbox
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `LifecycleMailbox` Struct

<p>[lifecycle_callback] <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct LifecycleMailbox { ... }
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a939462a058adcb4ddc114c907b29827e">has_news</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo">QarSessionLifecycleInfo</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#af92d80f91acc623af6c7f4d9d79473fd">latest</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">CRITICAL_SECTION</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab1a74da0d677f808348d02c935754465">lock</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">char</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ade19bcbbfea711ea3fd8df87173fa550">reason</a>[256]</td>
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

<p>[lifecycle_callback]</p>


<p>The newest lifecycle state, handed from the library thread to main.</p>


<p>Definition at line 88 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### has\_news {#a939462a058adcb4ddc114c907b29827e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool LifecycleMailbox::has_news</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#l00091">91</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a>.</p>

</div>
</div>

### latest {#af92d80f91acc623af6c7f4d9d79473fd}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarSessionLifecycleInfo LifecycleMailbox::latest</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#l00092">92</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a>.</p>

</div>
</div>

### lock {#ab1a74da0d677f808348d02c935754465}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">CRITICAL_SECTION LifecycleMailbox::lock</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#l00090">90</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a>.</p>

</div>
</div>

### reason {#ade19bcbbfea711ea3fd8df87173fa550}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">char LifecycleMailbox::reason[256]</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#l00093">93</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a>.</p>

</div>
</div>

</div>

<hr/>

The documentation for this struct was generated from the following file:

<ul>
<li><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c">session_lifecycle.c</a></li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
