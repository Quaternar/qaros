---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/volumeupdatelog
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `VolumeUpdateLog` Struct

<p>[app_same_snapshot] <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct VolumeUpdateLog { ... }
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#afd29b0b71eff11c559a9c894a1b5f896">received_count</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a></td>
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

<p>[app_same_snapshot]</p>


<p>[app_update_callback] What the update callback shares with the main thread.</p>


<p>Definition at line 547 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### has\_last\_printed {#ad0114181d83ed2d9693ab6311ae8c244}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool VolumeUpdateLog::has_last_printed</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00554">554</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### last\_printed {#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">VolumeSnapshot VolumeUpdateLog::last_printed</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00555">555</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### lock {#aa73ba7f2867a7c5e8677c18c6fb9591b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">ExampleLock VolumeUpdateLog::lock</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00551">551</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### printed\_count {#ac76dc785109b82b4a3f1e0be6ccd7fa5}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">unsigned VolumeUpdateLog::printed_count</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00553">553</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### received\_count {#afd29b0b71eff11c559a9c894a1b5f896}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">unsigned VolumeUpdateLog::received_count</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00552">552</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### watched\_volume\_id {#ac7e94b7b3c6d08d707abafe4743dcc64}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarAppVolumeId VolumeUpdateLog::watched_volume_id</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#l00550">550</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

</div>

<hr/>

The documentation for this struct was generated from the following file:

<ul>
<li><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a></li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
