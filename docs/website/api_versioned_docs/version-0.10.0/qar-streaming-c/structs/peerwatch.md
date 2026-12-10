---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/structs/peerwatch
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - struct

---

<div class="doxyPage">

# `PeerWatch` Struct

<p>[cpu_peer_updates] <a href="#details">More...</a></p>

## Declaration

<div class="doxyDeclaration">
struct PeerWatch { ... }
</div>

## Public Member Attributes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">volatile LONG</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a47f439af0c9a50ffd960e2013861c15c">changed</a></td>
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

<p>[cpu_peer_updates]</p>


<p>Raised by the peer callback on a library thread, read and cleared by the render loop: two threads, so only Interlocked calls touch it.</p>


<p>Definition at line 404 of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>


<div class="doxySectionDef">

## Public Member Attributes

### changed {#a47f439af0c9a50ffd960e2013861c15c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">volatile LONG PeerWatch::changed</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#l00406">406</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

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
