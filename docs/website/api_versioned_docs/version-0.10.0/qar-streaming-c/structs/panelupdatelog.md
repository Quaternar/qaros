---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/panelupdatelog
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `PanelUpdateLog` Struct

<p>[gui_update_callback] <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct PanelUpdateLog { ... }
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac8987817b7ff17861ef04592c30bb02f">has_last_printed</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a98e023386e9aeb29a020b3c5b0ae196f">last_printed</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#adfec57552f67d590901a32b41f57a930">lock</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">unsigned</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac4e0e6a138150f53a2b774e6e81c9abd">printed_count</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">unsigned</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a></td>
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

<p>[gui_update_callback]</p>


<p>What the update callback shares with the main thread.</p>


<p>Definition at line 393 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### has\_last\_printed {#ac8987817b7ff17861ef04592c30bb02f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool PanelUpdateLog::has_last_printed</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#l00398">398</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>

</div>
</div>

### last\_printed {#a98e023386e9aeb29a020b3c5b0ae196f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">PanelSnapshot PanelUpdateLog::last_printed</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#l00399">399</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>

</div>
</div>

### lock {#adfec57552f67d590901a32b41f57a930}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">ExampleLock PanelUpdateLog::lock</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#l00395">395</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>

</div>
</div>

### printed\_count {#ac4e0e6a138150f53a2b774e6e81c9abd}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">unsigned PanelUpdateLog::printed_count</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#l00397">397</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>

</div>
</div>

### received\_count {#a50b564d671b0cb7e93a2bcd6ac7a7e72}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">unsigned PanelUpdateLog::received_count</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#l00396">396</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a>.</p>

</div>
</div>

</div>

<hr/>

The documentation for this struct was generated from the following file:

<ul>
<li><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c">gui_panel_operations.c</a></li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
