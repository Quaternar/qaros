---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/target
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `Target` Struct

<p>[cpu_frame_views] <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct Target { ... }
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac657a371c9d3ac1920e390da581d2192">name</a>[TARGET_NAME_SIZE]</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa8004085242de32407617537839cd4d4">peer</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a> *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a8b4fda08c283fc164298ef1e91c4ed64">sender</a></td>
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

<p>[cpu_frame_views]</p>


<p>One target app and, once it is served, the sender rendering for it.</p>


<p>Definition at line 358 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### head\_ray\_failure\_logged {#a33eb87075d479477d455c224e0d697f0}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool Target::head_ray_failure_logged</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#l00363">363</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### name {#ac657a371c9d3ac1920e390da581d2192}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">char Target::name[TARGET_NAME_SIZE]</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#l00361">361</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### peer {#aa8004085242de32407617537839cd4d4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarPeerId Target::peer</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#l00360">360</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### sender {#a8b4fda08c283fc164298ef1e91c4ed64}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarRenderSender* Target::sender</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#l00362">362</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

<hr/>

The documentation for this struct was generated from the following file:

<ul>
<li><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a></li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
