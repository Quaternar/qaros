---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

title: Files & Folders
slug: /qar-streaming-c/files
description: The files and folders that contributed content to this site
custom_edit_url: null
keywords:
  - doxygen
  - files
  - folders
  - reference

---

<div class="doxyPage">

The files & folders that contributed content to this site are:

<table class="doxyTreeTable">
<colgroup><col style="width:40%"><col></colgroup>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 0px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/folders/qar-streaming-c"><span class="doxyIconFolder">qar-streaming-c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">

</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 12px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/folders/qar-streaming-c/examples"><span class="doxyIconFolder">examples</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">

</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/folders/qar-streaming-c/examples/vulkan-cube"><span class="doxyIconFolder">vulkan_cube</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">

</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 36px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/vulkan-cube/main-cpp"><span class="doxyIconFile">main.cpp</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
The Vulkan cube: a source app that joins the Hub on this machine as a local app and renders a cube with Vulkan for every target app
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c"><span class="doxyIconFile">api_instances_in_one_process.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Two users of the QAROS API in one process (for example native code and a C# plug-in) onboard as a local app with the same tag and share one session; a third with another tag is a peer of its own
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c"><span class="doxyIconFile">app_volume_management.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Gets or creates an app volume, moves and resizes it while following its updates, reads its latest values, maps a room point into it, sets its gestures and world anchor, and lists the session's volumes
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/co-process-onboarding-c"><span class="doxyIconFile">co_process_onboarding.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
A local app requests one invite for its companion process, then starts the companion twice and hands both starts the same invite over stdin; the companion joins with nothing on disk
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h"><span class="doxyIconFile">common.h</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Common export/import and extern "C" macros for the C API
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c"><span class="doxyIconFile">cpu_rendering_visualizer.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Finds the target apps in the peer list, gives each one a CPU render sender, and renders a lit sphere with depth from each frame's own eye poses
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/d3d11-render-sender-c"><span class="doxyIconFile">d3d11_render_sender.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Creates a D3D11.1 device on the session's adapter, chains it into a render sender for the first running target app, and clears each color view of the shared textures on the GPU
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/dynamic-loading-c"><span class="doxyIconFile">dynamic_loading.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Finds and loads the QAROS runtime, prints which one loaded, and runs the library lifecycle
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c"><span class="doxyIconFile">gui_panel_operations.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Creates a GUI panel, follows its updates while moving, resizing, minimizing and navigating it, lists the session's panels and closes it
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/local-app-onboarding-c"><span class="doxyIconFile">local_app_onboarding.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
Smallest source app that joins the QAROS installed on this machine as a local app: no code, the user approves it once in QAROS, and an app tag keeps its peer id across restarts
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c"><span class="doxyIconFile">remote_app_onboarding.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
An app on the primary hub's PC grants one app on another PC: the invitation joins that PC's hub as a member and admits the app there with no prompt, under a peer id the primary remembers
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c"><span class="doxyIconFile">session_lifecycle.c</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">
A local app that follows its session through a hub's new session, a join to another hub, and a reset that requires onboarding again
</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 12px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/folders/qar-streaming-c/include"><span class="doxyIconFolder">include</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">

</td>
</tr>

<tr class="doxyTreeItem">
<td class="doxyTreeItemLeft" align="left" valign="top">
<span style="width: 24px; display: inline-block;"></span>
<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h"><span class="doxyIconFile">qar_streaming.h</span></a>
</td>
<td class="doxyTreeItemRight" align="left" valign="top">

</td>
</tr>

</table>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
