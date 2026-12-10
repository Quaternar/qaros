---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - file

---

<div class="doxyPage">

# `cpu_rendering_visualizer.c` File

<p>Finds the target apps in the peer list, gives each one a CPU render sender, and renders a lit sphere with depth from each frame's own eye poses. <a href="#details">More...</a></p>

## Included Headers

<div class="doxyIncludesList">#include "<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a>"
#include &lt;math.h&gt;
#include &lt;windows.h&gt;
</div>

## Classes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_eye_ray] <a href="/api/qar-streaming-c/structs/eyeray/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/framerays">FrameRays</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_peer_updates] <a href="/api/qar-streaming-c/structs/peerwatch/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_write_pixel] <a href="/api/qar-streaming-c/structs/pixelrect/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/scene">Scene</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_eye_ray] <a href="/api/qar-streaming-c/structs/scene/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/target">Target</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_frame_views] <a href="/api/qar-streaming-c/structs/target/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/targetlist">TargetList</a></td>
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

## Typedefs Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="#a22783647f7caecb377ce7f89b72b5ced">EyeRay</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_eye_ray] <a href="#a22783647f7caecb377ce7f89b72b5ced">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">enum <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a> <a href="#a85ba079a651d8e9f1d847deb8fe9ccfa">FrameOutcome</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a> <a href="#a1481162b81c6f89899eb557868702246">FrameRays</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a> <a href="#ad6e102b9f3b9e07c78d508f90df7306a">PeerWatch</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_peer_updates] <a href="#ad6e102b9f3b9e07c78d508f90df7306a">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> <a href="#a9ade8cd2fcb63d7d2253bbd473f3e60c">PixelRect</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_write_pixel] <a href="#a9ade8cd2fcb63d7d2253bbd473f3e60c">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a> <a href="#a3452cc497a3efca70c8f5156995d8c2b">RetryTime</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/scene">Scene</a> <a href="#a477dcbf84f4eeee3a958429f06c6f622">Scene</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_eye_ray] <a href="#a477dcbf84f4eeee3a958429f06c6f622">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> <a href="#a0fb55d5952a1b178b497f56ec2157edf">SphereHit</a></td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/target">Target</a> <a href="#abb17c70bc2dd3df5c72896ca12f1cee2">Target</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_frame_views] <a href="#abb17c70bc2dd3df5c72896ca12f1cee2">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> <a href="#aaa86ea6c8e3b1c145532fbb11f2fa9f9">TargetList</a></td>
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

## Enumerations Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">enum</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">FrameOutcome { <a href="#a78f03392ac620f6840b1a4a6f394a695">...</a> }</td>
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

## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ad4ea7e4beb44a5b44bc5f846cf84541a">collect_running_target</a> (QarPeerSpec *peer, Target *listed, size_t capacity, size_t *count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_peer_updates] <a href="#ad4ea7e4beb44a5b44bc5f846cf84541a">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static uint8_t</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab7991328f7c3e4c1aeefea77a55cd51a">color_channel</a> (float value)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aacc77e0a91f55b2e57df775b49f59201">create_sender</a> (QarSession *session, const QarAppVolumeId *volume_id, QarPeerId target_peer, QarRenderSender **out_sender)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_list_targets] <a href="#aacc77e0a91f55b2e57df775b49f59201">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#adafead2041f305763da3ecbe81d76d18">delay_retry</a> (TargetList *targets, const QarPeerId *peer, ULONGLONG now_ms)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a> (const EyeRay *eye, float u, float v, float width, float height)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The direction through view-local pixel (u, v) of a width x height view, scaled so that its view-space Z is -1: the ray parameter at a hit is then the hit's depth along the optical axis. <a href="#ab01fdea49ce90a56d8f820f7b1c1750d">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a7735c888e64bcfc3721c8de664f98c52">eye_ray_from</a> (QarPose pose, QarFov fov)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#af1c1ce7bcff01be7bb390dd362269ce2">fill_background</a> (const QarVideoFrameCpu *frame, const QarVideoFrameView *view)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Write the background into every pixel of a view: into its first row, then copy that row to the others. Copying a row costs far less than writing its pixels one by one. <a href="#af1c1ce7bcff01be7bb390dd362269ce2">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a> *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a1e4f42c1d9229362527af0070dcde75f">find_retry</a> (TargetList *targets, const QarPeerId *peer)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/target">Target</a> *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a858989c0ac1be2fd9270de653167b22f">find_target</a> (Target *targets, size_t count, const QarPeerId *peer)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_create_sender] <a href="#a858989c0ac1be2fd9270de653167b22f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a41bd082501fb9a6ca6c931f500e6d01e">follow_targets</a> (QarSession *session, const QarAppVolumeId *volume_id, TargetList *targets)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_follow_targets] <a href="#a41bd082501fb9a6ca6c931f500e6d01e">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aaab544dfe7d7c618b674a6827c3d2d17">forget_unlisted_retries</a> (TargetList *targets, Target *listed, size_t listed_count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Drop the retry times of targets the list no longer shows. <a href="#aaab544dfe7d7c618b674a6827c3d2d17">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static float</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a71d0c8b1097cbf7aff07de3543bbe1b6">forward_depth</a> (float distance)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_forward_depth] <a href="#a71d0c8b1097cbf7aff07de3543bbe1b6">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a71cf5b2733b6dc1fd084215360b3b610">is_known_format</a> (QarPixelFormat format)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_forward_depth] <a href="#a71cf5b2733b6dc1fd084215360b3b610">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ad0da798c3ac150a294fcb05fecfb6923">is_waiting_to_retry</a> (TargetList *targets, const QarPeerId *peer, ULONGLONG now_ms)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab631877f1c00a69d9b1d23c0663bdf5a">is_writable_view</a> (const QarVideoFrameCpu *frame, const QarVideoFrameView *view)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>A view in a format write_pixel knows, inside a texture it fits. <a href="#ab631877f1c00a69d9b1d23c0663bdf5a">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aaa9cb9cc78c0c088068db82e86f0a9df">list_running_targets</a> (QarSession *session, Target *listed, size_t capacity, size_t *out_count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The running target apps the session lists. Returns false after printing why when the list cannot be read. <a href="#aaa9cb9cc78c0c088068db82e86f0a9df">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">int</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a3c04138a5bfe5d72780bb7e82a18e627">main</a> (int argc, char **argv)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ac984edf78c2c16f543a672200736eaed">on_peer_update</a> (QarPeerSpec *peer, void *user_state)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static float</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a> (float tangent, float first_edge, float last_edge, float size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Where the ray with view-space tangent <span class="doxyComputerOutput">tangent</span> crosses a view <span class="doxyComputerOutput">size</span> pixels long whose edges have the tangents <span class="doxyComputerOutput">first_edge</span> and <span class="doxyComputerOutput">last_edge</span>, clamped to the view: eye_ray_direction's mapping in reverse. <a href="#a249c2bb211712c837a60cac716a0a441">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a> (const Target *target)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#afd49e8d7c8d5bc96c832416564ffbbbd">read_frame_rays</a> (Target *target, const QarVideoFrameCpu *frame, QarRenderFrameInfo *frame_info, FrameRays *out_rays)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The rays of views 0 and 1, the left and the right eye as declared in FRAME_VIEWS, and of the first view of no eye when the frame has one. Only the eyes are required: a view of no eye falls back to the left eye's ray, and the first such fallback on a sender is logged. <a href="#afd49e8d7c8d5bc96c832416564ffbbbd">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a> (QarRenderFrameInfo *frame_info, size_t view_index, bool log_failure, EyeRay *out_ray)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The rays of one view, from its pose and field of view. Logs a failed read when log_failure is true. <a href="#a6cda926f9860a26d69b3c7479732075b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a03fdb827f659c78166e6dc33bc52054f">remove_target</a> (TargetList *targets, size_t index)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a> (const QarVideoFrameCpu *frame, QarVideoFrameViewEye which_eye, const EyeRay *eye, const Scene *scene)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_render_eye] <a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ad9ec91aa88c52b9a78614f077dd061a0">render_frame</a> (const QarVideoFrameCpu *frame, const FrameRays *rays, float seconds)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_render_eye] <a href="#ad9ec91aa88c52b9a78614f077dd061a0">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae59b46384009eed95d72d904c77ea9b7">render_next_frame</a> (Target *target, float seconds)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_render_next_frame] <a href="#ae59b46384009eed95d72d904c77ea9b7">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/scene">Scene</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a55537d2c4d6154d6b69261cfc5cf022c">scene_at</a> (float seconds)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The scene at <span class="doxyComputerOutput">seconds</span> after the start. Computed once per frame, not per pixel. <a href="#a55537d2c4d6154d6b69261cfc5cf022c">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a844d3f26cbc1669805e057714b475b22">sphere_pixels</a> (const EyeRay *eye, QarVector3 sphere_center, uint32_t width, uint32_t height)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The pixels of a width x height view whose rays can hit the sphere. <a href="#a844d3f26cbc1669805e057714b475b22">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a34368e4bbc54ef97844e3fc7f62a49e2">start_target</a> (QarSession *session, const QarAppVolumeId *volume_id, const Target *listed, TargetList *targets)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a01b82e5cfb326afe60340dc4b4ff143e">take_peer_update</a> (PeerWatch *watch)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a> (QarRuntime *runtime, QarSession *session)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_render_next_frame] <a href="#a42996b4bc244553bd3fb38cd960879e1">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static uint32_t</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a6fedd217251cea3b42590c0cf0b644a0">texture_coordinate</a> (uint32_t local, uint32_t start, uint32_t end)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_sphere_pixels] <a href="#a6fedd217251cea3b42590c0cf0b644a0">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a> (float across, float ahead, float *out_lowest, float *out_highest)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The view-space tangents, lowest first, of the two rays from the eye that touch the sphere, looking along one view axis. <a href="#abd2326cb7a94c4e597448e876f8d081a">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a6f91d91cba360d7e17ee56bf04bae1c7">trace_sphere</a> (QarVector3 origin, QarVector3 direction, const Scene *scene, SphereHit *out_hit)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Lambert-shaded sphere color and its depth, or false on a miss. <a href="#a6f91d91cba360d7e17ee56bf04bae1c7">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a> (QarVector3 left, QarVector3 right)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_follow_targets] <a href="#ade16a501ceffa62158ec41d41c2669a3">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a2e0bb5ea08a9ce40d23f27852e60876d">vector_cross</a> (QarVector3 left, QarVector3 right)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static float</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a> (QarVector3 left, QarVector3 right)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a8bcaefc02f1eb74d96357da9c841f719">vector_normalize</a> (QarVector3 vector)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a> (QarQuaternion rotation, QarVector3 vector)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p><span class="doxyComputerOutput">vector</span> rotated by the unit quaternion <span class="doxyComputerOutput">rotation</span>. <a href="#a9aef4e3534df2cdbb967269648a282e2">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a> (QarVector3 vector, float factor)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a> (QarVector3 left, QarVector3 right)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static uint32_t</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa88825518accb1f29ccceb25e284402f">view_height</a> (const QarVideoFrameView *view)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static uint8_t *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab2146d04740ca29816a32d5f6dded709">view_pixel</a> (const QarVideoFrameCpu *frame, const QarVideoFrameView *view, uint32_t column, uint32_t row)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The bytes of view-local pixel (column, row). <a href="#ab2146d04740ca29816a32d5f6dded709">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static uint32_t</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a54776676f2b746936cc27efc635d9c14">view_width</a> (const QarVideoFrameView *view)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab06e244d7b647e5eb761e4291db84ec2">write_hit</a> (const QarVideoFrameCpu *frame, const QarVideoFrameView *const *views, size_t view_count, uint32_t column, uint32_t row, const SphereHit *hit)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Write a hit into the same pixel of each view. <a href="#ab06e244d7b647e5eb761e4291db84ec2">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">write_pixel</a> (uint8_t *pixel, QarPixelFormat format, const SphereHit *hit)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Color views get the sphere on transparent black, depth views its depth on the far plane. <span class="doxyComputerOutput">hit</span> is NULL on a miss. <a href="#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Variables Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static const <a href="/api/qar-streaming-c/structs/qarrenderframeview">QarRenderFrameView</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>[] = ...</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[cpu_frame_views] <a href="#a6bbc0fae1bb166b238e9148f48f04631">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Macro Definitions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>&nbsp;&nbsp;&nbsp;"main.cpu-rendering-visualizer.examples.quaternar"</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae82f76cb6fbe73037da335256450876c">DEFAULT_FRAME_COUNT</a>&nbsp;&nbsp;&nbsp;300u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a>&nbsp;&nbsp;&nbsp;10.0f</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a19a47c65f2c63ddba6c3642eac1689c4">IDLE_WAIT_MS</a>&nbsp;&nbsp;&nbsp;2u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>&nbsp;&nbsp;&nbsp;64u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a4b6e9e23e8da7e1ad619b5bd0b1dd9db">MAX_SERVED_TARGETS</a>&nbsp;&nbsp;&nbsp;8u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>&nbsp;&nbsp;&nbsp;0.1f</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a0c99f0f6853cbcbcd36c34bf33385896">PEER_LIST_INTERVAL_MS</a>&nbsp;&nbsp;&nbsp;2000u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a60b107570434411363f467d32708de22">SENDER_CREATION_TIMEOUT_MS</a>&nbsp;&nbsp;&nbsp;10000u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a60a8f40338d1e89296840d67bb1301d2">SENDER_RETRY_DELAY_MS</a>&nbsp;&nbsp;&nbsp;30000u</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a>&nbsp;&nbsp;&nbsp;0.25f</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">#define</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ade0c88eeacfe0744b65f7cc4618302b4">TARGET_NAME_SIZE</a>&nbsp;&nbsp;&nbsp;128u</td>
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

<p>Finds the target apps in the peer list, gives each one a CPU render sender, and renders a lit sphere with depth from each frame's own eye poses.</p>

<div class="doxySectionDef">

## Typedefs

### EyeRay {#a22783647f7caecb377ce7f89b72b5ced}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct EyeRay EyeRay</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_eye_ray]</p>


<p>Rays through an eye's pixels, in app content space.</p>


<p>Definition at line <a href="#l00738">738</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### FrameOutcome {#a85ba079a651d8e9f1d847deb8fe9ccfa}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef enum FrameOutcome FrameOutcome</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00386">386</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### FrameRays {#a1481162b81c6f89899eb557868702246}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct FrameRays FrameRays</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>The rays to render a frame's views with.</p>


<p>Definition at line <a href="#l00798">798</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### PeerWatch {#ad6e102b9f3b9e07c78d508f90df7306a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct PeerWatch PeerWatch</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_peer_updates]</p>


<p>Raised by the peer callback on a library thread, read and cleared by the render loop: two threads, so only Interlocked calls touch it.</p>


<p>Definition at line <a href="#l00407">407</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### PixelRect {#a9ade8cd2fcb63d7d2253bbd473f3e60c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct PixelRect PixelRect</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_write_pixel]</p>


<p>[cpu_sphere_pixels] View-local pixels: columns from left and rows from top, up to but not including right and bottom.</p>


<p>Definition at line <a href="#l00964">964</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### RetryTime {#a3452cc497a3efca70c8f5156995d8c2b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct RetryTime RetryTime</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>A target whose sender creation failed, and when to try it again.</p>


<p>Definition at line <a href="#l00371">371</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### Scene {#a477dcbf84f4eeee3a958429f06c6f622}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct Scene Scene</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_eye_ray]</p>


<p>What one frame shows: the sphere bobs and changes color with the time.</p>


<p>Definition at line <a href="#l00846">846</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### SphereHit {#a0fb55d5952a1b178b497f56ec2157edf}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct SphereHit SphereHit</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00871">871</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### Target {#abb17c70bc2dd3df5c72896ca12f1cee2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct Target Target</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_frame_views]</p>


<p>One target app and, once it is served, the sender rendering for it.</p>


<p>Definition at line <a href="#l00364">364</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### TargetList {#aaa86ea6c8e3b1c145532fbb11f2fa9f9}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct TargetList TargetList</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00379">379</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Enumerations

### FrameOutcome {#a78f03392ac620f6840b1a4a6f394a695}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">enum FrameOutcome </td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">


<dl class="doxyEnumList">
<dt class="doxyEnumTableTitle">Enumeration values</dt>
<dd>
<table class="doxyEnumTable">

<tr class="doxyEnumItem">
<td class="doxyEnumItemName">FRAME_SHOWN<a id="a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82"></a></td>
<td class="doxyEnumItemDescription"></td>
</tr>

<tr class="doxyEnumItem">
<td class="doxyEnumItemName">FRAME_NOT_SHOWN<a id="a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840"></a></td>
<td class="doxyEnumItemDescription"></td>
</tr>

<tr class="doxyEnumItem">
<td class="doxyEnumItemName">FRAME_FAILED<a id="a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5"></a></td>
<td class="doxyEnumItemDescription"></td>
</tr>

</table>
</dd>
</dl>

<p>Definition at line <a href="#l00381">381</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Functions

### collect\_running\_target() {#ad4ea7e4beb44a5b44bc5f846cf84541a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void collect_running_target (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * peer, <a href="/api/qar-streaming-c/structs/target">Target</a> * listed, size_t capacity, size_t * count)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_peer_updates]</p>


<p>[cpu_list_targets]</p>


<p>Definition at line <a href="#l00426">426</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### color\_channel() {#ab7991328f7c3e4c1aeefea77a55cd51a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint8_t color_channel (float value)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00874">874</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### create\_sender() {#aacc77e0a91f55b2e57df775b49f59201}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult create_sender (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id, <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> target_peer, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a> ** out_sender)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_list_targets]</p>


<p>[cpu_create_sender]</p>


<p>Definition at line <a href="#l00493">493</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### delay\_retry() {#adafead2041f305763da3ecbe81d76d18}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void delay_retry (<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * peer, ULONGLONG now_ms)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00567">567</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### eye\_ray\_direction() {#ab01fdea49ce90a56d8f820f7b1c1750d}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 eye_ray_direction (const <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> * eye, float u, float v, float width, float height)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The direction through view-local pixel (u, v) of a width x height view, scaled so that its view-space Z is -1: the ray parameter at a hit is then the hit's depth along the optical axis.</p>

<p>Definition at line <a href="#l00757">757</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### eye\_ray\_from() {#a7735c888e64bcfc3721c8de664f98c52}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">EyeRay eye_ray_from (<a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose, <a href="/api/qar-streaming-c/structs/qarfov">QarFov</a> fov)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00741">741</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### fill\_background() {#af1c1ce7bcff01be7bb390dd362269ce2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void fill_background (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> * view)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Write the background into every pixel of a view: into its first row, then copy that row to the others. Copying a row costs far less than writing its pixels one by one.</p>

<p>Definition at line <a href="#l01117">1117</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### find\_retry() {#a1e4f42c1d9229362527af0070dcde75f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">RetryTime * find_retry (<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * peer)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00547">547</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### find\_target() {#a858989c0ac1be2fd9270de653167b22f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">Target * find_target (<a href="/api/qar-streaming-c/structs/target">Target</a> * targets, size_t count, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * peer)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_create_sender]</p>

<p>Definition at line <a href="#l00526">526</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### follow\_targets() {#a41bd082501fb9a6ca6c931f500e6d01e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool follow_targets (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id, <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_follow_targets]</p>


<p>Create a sender for every running target app the list shows, and destroy the senders of targets it no longer shows running. A target whose sender creation failed is tried again only after SENDER_RETRY_DELAY_MS. Returns false when the list cannot be read.</p>


<p>Definition at line <a href="#l00637">637</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### forget\_unlisted\_retries() {#aaab544dfe7d7c618b674a6827c3d2d17}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void forget_unlisted_retries (<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets, <a href="/api/qar-streaming-c/structs/target">Target</a> * listed, size_t listed_count)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Drop the retry times of targets the list no longer shows.</p>

<p>Definition at line <a href="#l00584">584</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### forward\_depth() {#a71d0c8b1097cbf7aff07de3543bbe1b6}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">float forward_depth (float distance)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_forward_depth]</p>


<p>D3D/OpenXR-style forward depth: 0 at near, 1 at far.</p>


<p>Definition at line <a href="#l00914">914</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### is\_known\_format() {#a71cf5b2733b6dc1fd084215360b3b610}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool is_known_format (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_forward_depth]</p>


<p>[cpu_write_pixel]</p>


<p>Formats with four bytes a pixel that write_pixel knows.</p>


<p>Definition at line <a href="#l00923">923</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### is\_waiting\_to\_retry() {#ad0da798c3ac150a294fcb05fecfb6923}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool is_waiting_to_retry (<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * peer, ULONGLONG now_ms)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00560">560</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### is\_writable\_view() {#ab631877f1c00a69d9b1d23c0663bdf5a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool is_writable_view (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> * view)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>A view in a format write_pixel knows, inside a texture it fits.</p>

<p>Definition at line <a href="#l01094">1094</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### list\_running\_targets() {#aaa9cb9cc78c0c088068db82e86f0a9df}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool list_running_targets (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/structs/target">Target</a> * listed, size_t capacity, size_t * out_count)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The running target apps the session lists. Returns false after printing why when the list cannot be read.</p>

<p>Definition at line <a href="#l00444">444</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### main() {#a3c04138a5bfe5d72780bb7e82a18e627}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">int main (int argc, char ** argv)</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l01315">1315</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### on\_peer\_update() {#ac984edf78c2c16f543a672200736eaed}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void on_peer_update (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * peer, void * user_state)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00410">410</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### pixel\_edge() {#a249c2bb211712c837a60cac716a0a441}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">float pixel_edge (float tangent, float first_edge, float last_edge, float size)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Where the ray with view-space tangent <span class="doxyComputerOutput">tangent</span> crosses a view <span class="doxyComputerOutput">size</span> pixels long whose edges have the tangents <span class="doxyComputerOutput">first_edge</span> and <span class="doxyComputerOutput">last_edge</span>, clamped to the view: eye_ray_direction's mapping in reverse.</p>

<p>Definition at line <a href="#l00970">970</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### print\_target\_name() {#ae726de5b09771e43a40ca4e9499d7d00}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void print_target_name (const <a href="/api/qar-streaming-c/structs/target">Target</a> * target)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00389">389</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### read\_frame\_rays() {#afd49e8d7c8d5bc96c832416564ffbbbd}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool read_frame_rays (<a href="/api/qar-streaming-c/structs/target">Target</a> * target, const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a> * frame_info, <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a> * out_rays)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The rays of views 0 and 1, the left and the right eye as declared in FRAME_VIEWS, and of the first view of no eye when the frame has one. Only the eyes are required: a view of no eye falls back to the left eye's ray, and the first such fallback on a sender is logged.</p>

<p>Definition at line <a href="#l00805">805</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### read\_view\_ray() {#a6cda926f9860a26d69b3c7479732075b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool read_view_ray (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a> * frame_info, size_t view_index, bool log_failure, <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> * out_ray)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The rays of one view, from its pose and field of view. Logs a failed read when log_failure is true.</p>

<p>Definition at line <a href="#l00770">770</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### remove\_target() {#a03fdb827f659c78166e6dc33bc52054f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void remove_target (<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets, size_t index)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00539">539</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### render\_eye() {#a375a83d7ae60e6bca68e8ee4d6ebae41}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void render_eye (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048">QarVideoFrameViewEye</a> which_eye, const <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> * eye, const <a href="/api/qar-streaming-c/structs/scene">Scene</a> * scene)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_render_eye]</p>


<p>Render one eye into its views: the background everywhere, then the sphere where a ray can hit it. The eye's color view and depth view show the same pixels, so each ray is traced once and its hit written into both.</p>


<p>Definition at line <a href="#l01163">1163</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### render\_frame() {#ad9ec91aa88c52b9a78614f077dd061a0}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void render_frame (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, const <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a> * rays, float seconds)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_render_eye]</p>

<p>Definition at line <a href="#l01232">1232</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### render\_next\_frame() {#ae59b46384009eed95d72d904c77ea9b7}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">FrameOutcome render_next_frame (<a href="/api/qar-streaming-c/structs/target">Target</a> * target, float seconds)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_render_next_frame]</p>


<p>Render and show the target's next frame when its sender has one. FRAME_NOT_SHOWN while none is ready or the stream is waiting; FRAME_FAILED when this sender is finished.</p>


<p>Definition at line <a href="#l01245">1245</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### scene\_at() {#a55537d2c4d6154d6b69261cfc5cf022c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">Scene scene_at (float seconds)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The scene at <span class="doxyComputerOutput">seconds</span> after the start. Computed once per frame, not per pixel.</p>

<p>Definition at line <a href="#l00851">851</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### sphere\_pixels() {#a844d3f26cbc1669805e057714b475b22}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">PixelRect sphere_pixels (const <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> * eye, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> sphere_center, uint32_t width, uint32_t height)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The pixels of a width x height view whose rays can hit the sphere.</p>


<p>The columns lie between the two rays that touch the sphere seen from above, and the rows between the two that touch it seen from the side. Rays through the other pixels miss the sphere. When the touching rays do not bound the view, the whole view is traced.</p>


<p>Definition at line <a href="#l01016">1016</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### start\_target() {#a34368e4bbc54ef97844e3fc7f62a49e2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void start_target (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id, const <a href="/api/qar-streaming-c/structs/target">Target</a> * listed, <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> * targets)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00599">599</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### take\_peer\_update() {#a01b82e5cfb326afe60340dc4b4ff143e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool take_peer_update (<a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a> * watch)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00418">418</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### teardown() {#a42996b4bc244553bd3fb38cd960879e1}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void teardown (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a> * runtime, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_render_next_frame]</p>

<p>Definition at line <a href="#l01303">1303</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### texture\_coordinate() {#a6fedd217251cea3b42590c0cf0b644a0}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint32_t texture_coordinate (uint32_t local, uint32_t start, uint32_t end)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_sphere_pixels]</p>


<p>The texture column or row of view-local column or row <span class="doxyComputerOutput">local</span>. A view whose start lies past its end is mirrored: its first pixel is the one just before start.</p>


<p>Definition at line <a href="#l01063">1063</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### touching\_tangents() {#abd2326cb7a94c4e597448e876f8d081a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool touching_tangents (float across, float ahead, float * out_lowest, float * out_highest)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The view-space tangents, lowest first, of the two rays from the eye that touch the sphere, looking along one view axis.</p>


<p>Along that axis the sphere is a circle, <span class="doxyComputerOutput">across</span> to the side of the eye's optical axis and <span class="doxyComputerOutput">ahead</span> in front of the eye. Each touching ray is the direction to the center turned by the angle whose sine is radius over distance. Returns false when there is no such pair: the eye is inside the circle, or a touching ray points sideways or behind the eye.</p>


<p>Definition at line <a href="#l00990">990</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### trace\_sphere() {#a6f91d91cba360d7e17ee56bf04bae1c7}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool trace_sphere (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> origin, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> direction, const <a href="/api/qar-streaming-c/structs/scene">Scene</a> * scene, <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> * out_hit)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Lambert-shaded sphere color and its depth, or false on a miss.</p>

<p>Definition at line <a href="#l00882">882</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_add() {#ade16a501ceffa62158ec41d41c2669a3}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_add (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_follow_targets]</p>

<p>Definition at line <a href="#l00674">674</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_cross() {#a2e0bb5ea08a9ce40d23f27852e60876d}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_cross (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00701">701</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_dot() {#a31f01e4fb2c5dd750722cabed1ce50fd}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">float vector_dot (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00695">695</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_normalize() {#a8bcaefc02f1eb74d96357da9c841f719}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_normalize (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00712">712</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_rotate() {#a9aef4e3534df2cdbb967269648a282e2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_rotate (<a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> rotation, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p><span class="doxyComputerOutput">vector</span> rotated by the unit quaternion <span class="doxyComputerOutput">rotation</span>.</p>

<p>Definition at line <a href="#l00719">719</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_scale() {#ae9880379e40ebdee904d53914cce5da9}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_scale (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector, float factor)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00688">688</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### vector\_subtract() {#a3b5dd28299b78d470f51b6b3c0a00bc6}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 vector_subtract (<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00681">681</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### view\_height() {#aa88825518accb1f29ccceb25e284402f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint32_t view_height (const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> * view)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l01087">1087</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### view\_pixel() {#ab2146d04740ca29816a32d5f6dded709}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint8_t * view_pixel (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> * view, uint32_t column, uint32_t row)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>The bytes of view-local pixel (column, row).</p>

<p>Definition at line <a href="#l01070">1070</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### view\_width() {#a54776676f2b746936cc27efc635d9c14}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">uint32_t view_width (const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> * view)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l01081">1081</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### write\_hit() {#ab06e244d7b647e5eb761e4291db84ec2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void write_hit (const <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> * frame, const <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a> *const * views, size_t view_count, uint32_t column, uint32_t row, const <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> * hit)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Write a hit into the same pixel of each view.</p>

<p>Definition at line <a href="#l01142">1142</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### write\_pixel() {#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void write_pixel (uint8_t * pixel, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format, const <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> * hit)</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Color views get the sphere on transparent black, depth views its depth on the far plane. <span class="doxyComputerOutput">hit</span> is NULL on a miss.</p>

<p>Definition at line <a href="#l00932">932</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Variables

### FRAME\_VIEWS {#a6bbc0fae1bb166b238e9148f48f04631}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const QarRenderFrameView FRAME_VIEWS[]</td>
</tr>
</table>
</td>
<td class="doxyMemberLabelsRight">
<span class="doxyMemberLabels">
<span class="doxyMemberLabel static">static</span>
</span>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[cpu_frame_views]</p>

<dl class="doxySectionUser">
<dt>Initialiser</dt>
<dd>
<div class="doxyVerbatim">= {
	{ <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 0 },
	{ <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 0 },
	{ <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 1 },
	{ <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 1 },
}
</div>
</dd>
</dl>

<p>Definition at line <a href="#l00349">349</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Macro Definitions

### APP\_TAG {#acffb27537ffa4419754e12f2a5110d67}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define APP_TAG&nbsp;&nbsp;&nbsp;"main.cpu-rendering-visualizer.examples.quaternar"</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00325">325</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### DEFAULT\_FRAME\_COUNT {#ae82f76cb6fbe73037da335256450876c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define DEFAULT_FRAME_COUNT&nbsp;&nbsp;&nbsp;300u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00327">327</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### FAR\_PLANE {#ae69d04c4d256d9db0ff98b5c97646a80}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define FAR_PLANE&nbsp;&nbsp;&nbsp;10.0f</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00331">331</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### IDLE\_WAIT\_MS {#a19a47c65f2c63ddba6c3642eac1689c4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define IDLE_WAIT_MS&nbsp;&nbsp;&nbsp;2u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00340">340</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### MAX\_LISTED\_TARGETS {#ad81d74d808810f912ea30160c4ceb054}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define MAX_LISTED_TARGETS&nbsp;&nbsp;&nbsp;64u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00342">342</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### MAX\_SERVED\_TARGETS {#a4b6e9e23e8da7e1ad619b5bd0b1dd9db}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define MAX_SERVED_TARGETS&nbsp;&nbsp;&nbsp;8u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00341">341</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### NEAR\_PLANE {#a2a63d0f9e8c8889d4fdd2b668c23c289}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define NEAR_PLANE&nbsp;&nbsp;&nbsp;0.1f</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00330">330</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### PEER\_LIST\_INTERVAL\_MS {#a0c99f0f6853cbcbcd36c34bf33385896}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define PEER_LIST_INTERVAL_MS&nbsp;&nbsp;&nbsp;2000u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00334">334</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### SENDER\_CREATION\_TIMEOUT\_MS {#a60b107570434411363f467d32708de22}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define SENDER_CREATION_TIMEOUT_MS&nbsp;&nbsp;&nbsp;10000u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00336">336</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### SENDER\_RETRY\_DELAY\_MS {#a60a8f40338d1e89296840d67bb1301d2}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define SENDER_RETRY_DELAY_MS&nbsp;&nbsp;&nbsp;30000u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00339">339</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### SPHERE\_RADIUS {#a06cbc978d899ab7e6f6dfc6c6b54da2e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define SPHERE_RADIUS&nbsp;&nbsp;&nbsp;0.25f</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00332">332</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

### TARGET\_NAME\_SIZE {#ade0c88eeacfe0744b65f7cc4618302b4}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">#define TARGET_NAME_SIZE&nbsp;&nbsp;&nbsp;128u</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00343">343</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c">cpu_rendering_visualizer.c</a>.</p>

</div>
</div>

</div>

## File Listing

The file content with the documentation metadata removed is:

<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00001"></a>1</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \file cpu_rendering_visualizer.c</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00002"></a>2</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  \brief Finds the target apps in the peer list, gives each one a CPU render</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00003"></a>3</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sender, and renders a lit sphere with depth from each frame's own eye poses.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00004"></a>4</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  \example cpu_rendering_visualizer.c</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00005"></a>5</span><span class="doxyLineContent"><span class="doxyHighlightComment"> */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00006"></a>6</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00007"></a>7</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The page holds tables and command lines wider than the column limit. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00008"></a>8</span><span class="doxyLineContent"><span class="doxyHighlightComment">// clang-format off</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00009"></a>9</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \page qar_c_tutorial_cpu_rendering CPU Rendering with a Visualizer</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00010"></a>10</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \tableofcontents</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00011"></a>11</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00012"></a>12</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_build What you build</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00013"></a>13</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A source application that floats a lit sphere, 25 cm in radius, in the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00014"></a>14</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * middle of its own app volume. It finds every target app in the session (a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00015"></a>15</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Visualizer, a headset), gives each one a render sender, and renders every</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00016"></a>16</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * frame on the CPU from that target's eye poses and fields of view, with color</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00017"></a>17</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * and depth for both eyes.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00018"></a>18</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00019"></a>19</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What you will learn:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00020"></a>20</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - why a source app finds its targets in the peer list instead of waiting</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00021"></a>21</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   for render requests</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00022"></a>22</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - how to declare the frame views of a stereo color-and-depth stream</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00023"></a>23</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - the frame cycle: begin a frame, read the pose and field of view of each</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00024"></a>24</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   view, write pixels, show</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00025"></a>25</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - which status codes mean "keep the sender and try again" and which mean</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00026"></a>26</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   "this sender is finished"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00027"></a>27</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - which handles you destroy, and in which order</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00028"></a>28</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00029"></a>29</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_prereq Before you start</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00030"></a>30</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Windows**, with QAROS installed on the Hub machine. The program runs on</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00031"></a>31</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   the Hub machine. Read \ref qar_c_tutorial_dynamic_loading "Dynamic Loading"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00032"></a>32</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   first: this program loads the runtime the same way.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00033"></a>33</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **A target.** At least one target app in the session: open the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00034"></a>34</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   Visualizer, or start a headset.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00035"></a>35</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Joining.** The program joins the Hub on this machine as a local app.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00036"></a>36</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   The first run of the executable opens the QAROS approval prompt; click</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00037"></a>37</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   **Allow** once. Later runs of the same executable join without a prompt.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00038"></a>38</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   Nothing is stored. Joining as a local app starts the Hub when it is not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00039"></a>39</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   running.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00040"></a>40</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **This repository built** with CMake: `cmake --preset x64-windows`, then</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00041"></a>41</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   `cmake --build --preset x64-windows-debug --target cpu_rendering_visualizer`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00042"></a>42</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00043"></a>43</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_run Run it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00044"></a>44</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \code{.bash}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00045"></a>45</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * .\build\x64-windows\qar-streaming-c\examples\Debug\cpu_rendering_visualizer.exe --frames=300</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00046"></a>46</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \endcode</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00047"></a>47</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00048"></a>48</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `--frames=N` stops the program after N shown frames, counted over all</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00049"></a>49</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * targets; without it, the program stops after 300 `--qaros-library=PATH`</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00050"></a>50</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * loads one library file instead of the installed runtime. Flags take their</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00051"></a>51</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * value after `=`: `--frames 300` is refused. Any other argument prints the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00052"></a>52</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * usage and exits with 1 An executable that changes after a rebuild asks for</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00053"></a>53</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * **Allow** again.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00054"></a>54</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00055"></a>55</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Expected output, without the library's own log lines and the approval</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00056"></a>56</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * progress messages:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00057"></a>57</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \code{.txt}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00058"></a>58</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Loading the QAROS runtime (default lookup)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00059"></a>59</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Loaded &lt;path&gt;\qar-streaming-c.dll (the installed QAROS)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00060"></a>60</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Runtime &lt;version&gt; (&lt;flavor&gt;, C API &lt;version&gt;)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00061"></a>61</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_runtime_create: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00062"></a>62</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Joining the QAROS Hub on this machine as a local app. On the first run of this executable, click Allow in the QAROS approval prompt (waiting up to 120 s).</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00063"></a>63</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_runtime_onboard: SUCCESS (local app). Nothing is stored: the next run joins the same way, without a prompt while this executable is unchanged.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00064"></a>64</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Looking for target apps in the peer list (open a visualizer or start a headset) ...</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00065"></a>65</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Rendering for &lt;target name&gt; (peer &lt;peer id&gt;)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00066"></a>66</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Submitted 300 frames.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00067"></a>67</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_library_destroy: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00068"></a>68</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \endcode</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00069"></a>69</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00070"></a>70</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * On each target, the "CPU Tutorial Volume" app volume shows the sphere.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00071"></a>71</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00072"></a>72</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Exit codes:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00073"></a>73</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Code | Meaning |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00074"></a>74</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * |---|---|</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00075"></a>75</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 0 | the frames were shown |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00076"></a>76</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 1 | an unknown argument, a bad `--frames` value, `qar_library_init` or `qar_runtime_create` failed, or a failure after joining |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00077"></a>77</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 2 | no runtime loaded |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00078"></a>78</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 3 | the local-app join could not start or reach the Hub |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00079"></a>79</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 4 | the approval was denied |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00080"></a>80</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 5 | nobody answered the approval prompt in time |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00081"></a>81</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 6 | the program answering on this machine is not the installed QAROS |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00082"></a>82</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | 7 | this executable no longer matches what QAROS approved |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00083"></a>83</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00084"></a>84</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_walkthrough Walkthrough</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00085"></a>85</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00086"></a>86</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_views 1 Declare the frame views</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00087"></a>87</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A render sender streams one video frame per display frame. The frame views</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00088"></a>88</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * say what is in it and where: which eye, color or depth, and in which</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00089"></a>89</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * texture. This program declares four views: both eyes' color side by side in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00090"></a>90</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * texture 0, both eyes' depth side by side in texture 1</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00091"></a>91</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_frame_views</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00092"></a>92</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00093"></a>93</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The order matters. Every frame lists its views in the order you declared</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00094"></a>94</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * them, and the view index you pass to</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00095"></a>95</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_frame_info_get_view_pose is that position: view 0 is the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00096"></a>96</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * left eye, view 1 the right eye. A sender created with no views hands out</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00097"></a>97</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * frames without poses: reading the pose of view 0 then fails with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00098"></a>98</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QAR_STATUS_LOGIC_ERROR`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00099"></a>99</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00100"></a>100</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Send depth whenever you can. QAROS uses it for occlusion between app</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00101"></a>101</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * volumes and to warp your frame to the viewer's latest head pose.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00102"></a>102</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00103"></a>103</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_session 2 Load the runtime and join</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00104"></a>104</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Every session comes from onboarding: there is no "connect" call. The</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00105"></a>105</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * program reads its arguments, loads the runtime, creates a runtime, and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00106"></a>106</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * joins with the helpers in `common.h`:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00107"></a>107</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_startup</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00108"></a>108</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00109"></a>109</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `example_join_session` joins the Hub on this machine as a local app with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00110"></a>110</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the program's app tag:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00111"></a>111</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet common.h example_join_session</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00112"></a>112</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00113"></a>113</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The join itself, an onboard with \ref QarOnboardLocalAppExt and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00114"></a>114</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref QarOnboardLocalAppTagExt:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00115"></a>115</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet common.h example_join_local_app</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00116"></a>116</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00117"></a>117</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_local_app_onboarding "Local App Onboarding"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00118"></a>118</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * explains the local-app join, its app tag and its exit codes, 3 to 7</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00119"></a>119</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00120"></a>120</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_volume 3 Create the app volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00121"></a>121</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A render sender needs an app volume. The mixer composites the stream inside</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00122"></a>122</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * that box, and a sender for a target is what attaches the target to it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00123"></a>123</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00124"></a>124</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00125"></a>125</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_app_volumes_get_or_create is idempotent: the common name</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00126"></a>126</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * identifies the volume, so a second run gets the same one back. The pose</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00127"></a>127</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * puts its center 1 m in front of the room origin, in room space. The default</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00128"></a>128</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * size is 1 m along each axis.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00129"></a>129</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00130"></a>130</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_targets 4 Follow the target apps in the peer list</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00131"></a>131</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Your application decides which targets it renders for; QAROS does not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00132"></a>132</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * choose for it. This program serves every running target app.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00133"></a>133</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00134"></a>134</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Do not wait for render requests to find targets. A target requests your</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00135"></a>135</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * content only once it is attached to your app volume, and a sender is what</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00136"></a>136</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * attaches it. Nothing is attached to a new application's own volume, so an</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00137"></a>137</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * application that waits for requests waits forever.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00138"></a>138</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00139"></a>139</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A peer is a target to render for when its role is `QAR_PEER_ROLE_TARGET`</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00140"></a>140</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * and its presence is `QAR_PEER_PRESENCE_ONLINE`, or</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00141"></a>141</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QAR_PEER_PRESENCE_UNKNOWN` on a Hub that has not reconciled it yet. The</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00142"></a>142</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * check is in `common.h`, shared with the D3D11 program:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00143"></a>143</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet common.h example_is_running_target</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00144"></a>144</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00145"></a>145</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The program collects those peers from the list:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00146"></a>146</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_list_targets</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00147"></a>147</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00148"></a>148</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_query_peer_specs takes an array you size with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00149"></a>149</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_query_peer_specs_count. Each spec it writes is a handle: destroy it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00150"></a>150</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * with \ref qar_peer_spec_handle_destroy once you have read it. A call that</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00151"></a>151</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * returns an error may still have written some specs: destroy those too. The</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00152"></a>152</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * list also holds this program's own peer, a source, which the role check</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00153"></a>153</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * skips.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00154"></a>154</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00155"></a>155</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * On every listing, the program drops the senders of targets that left or</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00156"></a>156</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * stopped running, and creates a sender for every new one:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00157"></a>157</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_follow_targets</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00158"></a>158</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00159"></a>159</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The main loop subscribes to peer updates before it lists the peers, so a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00160"></a>160</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * target that joins in between is not missed. The callback runs on a library</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00161"></a>161</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * thread. It does nothing but raise a flag, with an Interlocked call because</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00162"></a>162</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * two threads touch it. The loop reads the list again after any update, and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00163"></a>163</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * at least every 2 s:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00164"></a>164</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_peer_updates</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00165"></a>165</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_render_loop</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00166"></a>166</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00167"></a>167</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * One thread does all the QAROS work. The loop serves the targets in turn</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00168"></a>168</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * with the non-blocking begin (step 6), and sleeps 2 ms only when no target</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00169"></a>169</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * had a frame ready.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00170"></a>170</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00171"></a>171</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_sender 5 Create a render sender per target</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00172"></a>172</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_create_sender</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00173"></a>173</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00174"></a>174</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_init_default starts with auto-reconnect on, the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00175"></a>175</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * side-by-side layout, BGRA8 color and D32 depth. The program sets the CPU</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00176"></a>176</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * graphics API, the target, the app volume, RGBA8 color and its views.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00177"></a>177</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QAR_GRAPHICS_API_CPU` takes no extension in `header.next`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00178"></a>178</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00179"></a>179</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_create blocks until the target answers. A cancel</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00180"></a>180</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * token with a 10 s timeout bounds that wait. A target that does not answer</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00181"></a>181</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * gets no sender; the program prints `No sender for ... yet` and tries that</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00182"></a>182</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * target again 30 s later at the earliest.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00183"></a>183</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00184"></a>184</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * This program creates senders on the thread that renders, to keep the code</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00185"></a>185</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * short. While a creation waits, no other target gets a frame: up to 10 s for</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00186"></a>186</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * each attempt. A target that keeps not answering therefore blocks the loop</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00187"></a>187</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * for up to 10 s, then leaves it alone for at least 30 s. A real application</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00188"></a>188</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * creates senders off its render thread, with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00189"></a>189</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_create_async or with a thread per target, as the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00190"></a>190</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_vulkan_rendering "Vulkan cube" does.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00191"></a>191</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00192"></a>192</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_frames 6 Begin, render, show</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00193"></a>193</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_render_next_frame</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00194"></a>194</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00195"></a>195</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_try_begin_frame starts the begin-frame wait on its</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00196"></a>196</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * first call and polls it on later calls. `ready` false means no frame yet:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00197"></a>197</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the target does not want one, or the receiver paused the stream. Poll again</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00198"></a>198</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * later.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00199"></a>199</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00200"></a>200</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A frame you get carries the pose and field of view to render each view</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00201"></a>201</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * with. They are in your app volume's app content space, the space you render</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00202"></a>202</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * in. \ref qar_render_frame_info_get_view_pose and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00203"></a>203</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_frame_info_get_view_fov return them for views 0 and 1, the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00204"></a>204</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * two eyes, as declared in step 1 A view of no eye, which the layout may add</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00205"></a>205</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * after the declared ones, gets the head pose and the left eye's field of</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00206"></a>206</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * view; the program renders such views from the head, or from the left eye</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00207"></a>207</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * when their pose or field of view cannot be read. The program turns each</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00208"></a>208</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * pose into rays through the pixels:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00209"></a>209</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_eye_ray</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00210"></a>210</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00211"></a>211</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_frame_cpu hands out the frame's textures as bytes</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00212"></a>212</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * with their pitch, and the views with their pixel rectangles. A view whose</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00213"></a>213</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * start lies past its end is mirrored. The program writes color views as RGBA</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00214"></a>214</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * or BGRA bytes and depth views as 32-bit floats:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00215"></a>215</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_write_pixel</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00216"></a>216</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00217"></a>217</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The header does not specify the depth encoding. The program writes forward</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00218"></a>218</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * depth, 0 at the near plane and 1 at the far plane, as the Vulkan cube does:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00219"></a>219</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_forward_depth</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00220"></a>220</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00221"></a>221</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_render_sender_show_frame presents the frame with the near and far</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00222"></a>222</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * planes the frame was rendered with, in app units. QAROS reprojects with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00223"></a>223</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * exactly this metadata and your depth. Wrong values show up as swimming or</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00224"></a>224</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * misplaced content, never as an error code. Destroy the frame info after</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00225"></a>225</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the show, not before.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00226"></a>226</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00227"></a>227</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A frame that began is always shown, because the show closes the frame</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00228"></a>228</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * cycle that begin opened. When the frame record or the view poses cannot be</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00229"></a>229</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * read, the program renders nothing into the frame, shows it anyway, and then</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00230"></a>230</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * treats the sender as finished: it destroys it and prints</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00231"></a>231</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `Stopped streaming to ...`. The D3D11 and Vulkan programs follow the same</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00232"></a>232</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * rule.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00233"></a>233</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00234"></a>234</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Tracing rays is what costs time: a frame has a ray for each of millions of</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00235"></a>235</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * pixels. So the program traces only where the sphere can be. Seen from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00236"></a>236</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * above, the sphere is a circle, and the two rays from the eye that touch it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00237"></a>237</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * bound the columns it can cover; seen from the side, two more rays bound the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00238"></a>238</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * rows. Every other pixel keeps the background, which the program writes into</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00239"></a>239</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * a view's first row and copies to the others:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00240"></a>240</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_sphere_pixels</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00241"></a>241</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00242"></a>242</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The color view and the depth view of an eye show the same pixels, so each</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00243"></a>243</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * ray is traced once and its hit written into both. The direction of a pixel's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00244"></a>244</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * ray is the previous pixel's plus a fixed step, not rotated anew:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00245"></a>245</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_render_eye</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00246"></a>246</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00247"></a>247</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The frame rate follows how much of the view the sphere covers: up</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00248"></a>248</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * close, most pixels need a ray. The program renders on one thread to keep</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00249"></a>249</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the code short. A Debug build calls each small vector function for every</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00250"></a>250</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * pixel; a Release build inlines them and runs several times faster. A real</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00251"></a>251</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * renderer splits the rows across threads, or renders on the GPU (see</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00252"></a>252</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_d3d11_rendering "D3D11 Rendering").</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00253"></a>253</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00254"></a>254</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection cpu_rendering_status 7 Keep the sender, or end it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00255"></a>255</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Some failures are part of the normal flow. The stream may be reconnecting,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00256"></a>256</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * may have no transfer yet, or your app volume may not resolve yet where the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00257"></a>257</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * receiver runs. For these, keep the sender and try the next frame. The check</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00258"></a>258</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * is in `common.h`:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00259"></a>259</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet common.h example_is_waiting</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00260"></a>260</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00261"></a>261</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Status | What the program does |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00262"></a>262</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * |---|---|</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00263"></a>263</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QAR_STATUS_MEDIA_STREAMING_STREAM_IS_PAUSED` | keeps the sender; begin-frame waits through a pause, so it mostly shows up as `ready` false |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00264"></a>264</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QAR_STATUS_MEDIA_STREAMING_STREAM_IS_RECONNECTING` | keeps the sender, tries the next frame |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00265"></a>265</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QAR_STATUS_MEDIA_STREAMING_NO_ACTIVE_TRANSFERS` | keeps the sender, tries the next frame |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00266"></a>266</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QAR_STATUS_RENDERING_PRODUCER_APP_VOLUME_UNRESOLVED` | keeps the sender, tries the next frame |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00267"></a>267</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QAR_STATUS_RENDERING_PRODUCER_STREAM_IS_CLOSED` | destroys the sender; the next listing creates a new one if the target still runs |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00268"></a>268</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | anything else | destroys the sender and prints `Stopped streaming to ...` |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00269"></a>269</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00270"></a>270</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Begin-frame reports the waiting codes wrapped inside</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00271"></a>271</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QAR_STATUS_RENDERING_PRODUCER_UNABLE_TO_DO_BEGIN_FRAME`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00272"></a>272</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_result_has_code matches a wrapped code too, so check with it, not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00273"></a>273</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * by comparing `QarResult::code`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00274"></a>274</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00275"></a>275</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_ownership Ownership and teardown in C</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00276"></a>276</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet cpu_rendering_visualizer.c cpu_teardown</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00277"></a>277</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00278"></a>278</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Senders first.** Destroy each sender with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00279"></a>279</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   \ref qar_render_stream_handle_destroy before its session.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00280"></a>280</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **The subscription before its state.** The peer callback writes to</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00281"></a>281</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   `peer_watch`, which lives on `main`'s stack.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00282"></a>282</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   \ref qar_cancel_token_handle_destroy ends the subscription and waits for a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00283"></a>283</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   running callback, so after it returns nothing writes to `peer_watch`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00284"></a>284</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Then the session, the runtime and the library**, in that order.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00285"></a>285</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   \ref qar_session_handle_destroy leaves the session.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00286"></a>286</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **One frame info per cycle.** Destroy it with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00287"></a>287</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   \ref qar_render_frame_info_handle_destroy after the show. The texture</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00288"></a>288</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   bytes of \ref qar_render_sender_frame_cpu belong to the sender: write</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00289"></a>289</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   them only between begin and show, and never free them.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00290"></a>290</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Peer specs are yours.** Destroy every spec</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00291"></a>291</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   \ref qar_query_peer_specs wrote, also when it returned an error.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00292"></a>292</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Callbacks run on library threads.** Keep them short, and never call</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00293"></a>293</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   blocking QAROS functions or destroy the session from one.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00294"></a>294</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00295"></a>295</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_troubleshooting Troubleshooting</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00296"></a>296</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | What you see | Cause | What to do |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00297"></a>297</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * |---|---|---|</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00298"></a>298</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | exit 4 or 5 after `Joining the QAROS Hub on this machine as a local app` | the approval prompt was denied, closed or not answered within 120 s | run again and click **Allow** |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00299"></a>299</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `Could not start or reach QAROS on this machine. Start QAROS from the Start menu, then start this app again.`, exit 3 | the local-app join could neither start the Hub nor reach it | start QAROS from the Start menu and run again |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00300"></a>300</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `No QAROS runtime loaded.`, exit 2 | no runtime found | install QAROS, fix or unset `QAR_INSTANCE`, or pass `--qaros-library=PATH` |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00301"></a>301</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | stays at `Looking for target apps ...` | no running target app in the session | open the Visualizer or start a headset |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00302"></a>302</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `No sender for &lt;target&gt; yet; trying again in 30 s`, repeated | the target does not answer the sender creation within 10 s | check that the target is running; each attempt blocks the loop for up to 10 s |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00303"></a>303</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `Stopped streaming to &lt;target&gt;` | a failure that is not part of the normal flow, `QAR_STATUS_RENDERING_PRODUCER_STREAM_IS_CLOSED` included | the next listing creates a new sender while the target still runs |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00304"></a>304</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | content swims or sits at the wrong depth | the near and far planes of the show do not match the frame, or poses not taken from this frame | render with this frame's poses and report the planes you used |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00305"></a>305</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00306"></a>306</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section cpu_rendering_next Next</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00307"></a>307</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - \ref qar_c_tutorial_d3d11_rendering "D3D11 Rendering": the same frame</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00308"></a>308</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   cycle with shared GPU textures, on a D3D11 device of your own.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00309"></a>309</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - &lt;a href="/docs/developer-guide/rendering-streams"&gt;Rendering Streams&lt;/a&gt;:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00310"></a>310</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   layouts, layout changes, hand tracking.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00311"></a>311</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - &lt;a href="/docs/developer-guide/tutorials/rust/cpu-rendering"&gt;CPU Rendering in Rust&lt;/a&gt;:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00312"></a>312</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   the same program on the Rust binding.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00313"></a>313</span><span class="doxyLineContent"><span class="doxyHighlightComment"> */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00314"></a>314</span><span class="doxyLineContent"><span class="doxyHighlightComment">// clang-format on</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00315"></a>315</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00316"></a>316</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#include "<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a>"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00317"></a>317</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00318"></a>318</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#include &lt;math.h&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00319"></a>319</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#include &lt;windows.h&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00320"></a>320</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00321"></a>321</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#af720efda6e2714bd1d8a447ba7243b08">QAR_IMPLEMENT_DYNAMIC_LOADING</a>()</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00322"></a>322</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00323"></a>323</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The app tag the Hub remembers this program's peer id by: printable ASCII,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00324"></a>324</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * constant across versions. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00325"></a>325</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define APP_TAG "main.cpu-rendering-visualizer.examples.quaternar"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00326"></a>326</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00327"></a>327</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define DEFAULT_FRAME_COUNT 300u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00328"></a>328</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* Near and far planes in app units, the units of the poses a sender bound to an</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00329"></a>329</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * app volume hands out (QarNearFar). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00330"></a>330</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define NEAR_PLANE 0.1f</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00331"></a>331</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define FAR_PLANE 10.0f</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00332"></a>332</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define SPHERE_RADIUS 0.25f</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00333"></a>333</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* How often the peer list is read when no peer update arrived. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00334"></a>334</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define PEER_LIST_INTERVAL_MS 2000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00335"></a>335</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* How long creating a sender may block the render loop. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00336"></a>336</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define SENDER_CREATION_TIMEOUT_MS 10000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00337"></a>337</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* How long a target whose sender creation failed waits for the next attempt,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00338"></a>338</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * so a silent target blocks the loop for one timeout at most this often. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00339"></a>339</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define SENDER_RETRY_DELAY_MS 30000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00340"></a>340</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define IDLE_WAIT_MS 2u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00341"></a>341</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define MAX_SERVED_TARGETS 8u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00342"></a>342</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define MAX_LISTED_TARGETS 64u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00343"></a>343</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define TARGET_NAME_SIZE 128u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00344"></a>344</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00345"></a>345</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_frame_views]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00346"></a>346</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* Color of both eyes side by side in texture 0, depth side by side in texture</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00347"></a>347</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * 1 Views 0 and 1 are the left and the right eye for poses and fields of</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00348"></a>348</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * view. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00349"></a>349</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarrenderframeview">QarRenderFrameView</a> <a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>[] = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00350"></a>350</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 0 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00351"></a>351</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 0 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00352"></a>352</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 1 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00353"></a>353</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 1 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00354"></a>354</span><span class="doxyLineContent"><span class="doxyHighlight">};</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00355"></a>355</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_frame_views]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00356"></a>356</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00357"></a>357</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** One target app and, once it is served, the sender rendering for it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00358"></a><a href="/api/qar-streaming-c/structs/target">358</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/target">Target</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00359"></a>359</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00360"></a>360</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> <a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00361"></a>361</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>[<a href="#ade0c88eeacfe0744b65f7cc4618302b4">TARGET_NAME_SIZE</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00362"></a>362</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a>* <a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00363"></a>363</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/target/#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00364"></a>364</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/target">Target</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00365"></a>365</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00366"></a>366</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** A target whose sender creation failed, and when to try it again. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00367"></a><a href="/api/qar-streaming-c/structs/retrytime">367</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00368"></a>368</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00369"></a>369</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> <a href="/api/qar-streaming-c/structs/retrytime/#a201be490ba6f0469e6d994c248082626">peer</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00370"></a>370</span><span class="doxyLineContent"><span class="doxyHighlight">    ULONGLONG <a href="/api/qar-streaming-c/structs/retrytime/#a540a588e5f471c1c3cac171514ca7bb7">retry_at_ms</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00371"></a>371</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00372"></a>372</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00373"></a><a href="/api/qar-streaming-c/structs/targetlist">373</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/targetlist">TargetList</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00374"></a>374</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00375"></a>375</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a> <a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[<a href="#a4b6e9e23e8da7e1ad619b5bd0b1dd9db">MAX_SERVED_TARGETS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00376"></a>376</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00377"></a>377</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a> <a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[<a href="#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00378"></a>378</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/targetlist/#aa9982d41e8b202670a791a73e3901ff1">retry_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00379"></a>379</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00380"></a>380</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00381"></a>381</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">enum</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00382"></a>382</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00383"></a>383</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82">FRAME_SHOWN</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00384"></a>384</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00385"></a>385</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00386"></a>386</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00387"></a>387</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00388"></a>388</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00389"></a>389</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/target">Target</a>* target)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00390"></a>390</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00391"></a>391</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(target-&gt;<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>[0] != </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00392"></a>392</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00393"></a>393</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"%s"</span><span class="doxyHighlight">, target-&gt;<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00394"></a>394</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00395"></a>395</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00396"></a>396</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00397"></a>397</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>.<a href="/api/qar-streaming-c/structs/qarpeerid/#a4342e6bcd396de3a5f7b3dc0a780eb00">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00398"></a>398</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00399"></a>399</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00400"></a>400</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00401"></a>401</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_peer_updates]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00402"></a>402</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** Raised by the peer callback on a library thread, read and cleared by the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00403"></a>403</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  render loop: two threads, so only Interlocked calls touch it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00404"></a><a href="/api/qar-streaming-c/structs/peerwatch">404</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00405"></a>405</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00406"></a>406</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">volatile</span><span class="doxyHighlight"> LONG <a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00407"></a>407</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00408"></a>408</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00409"></a>409</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00410"></a>410</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ac984edf78c2c16f543a672200736eaed">on_peer_update</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>* peer, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00411"></a>411</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00412"></a>412</span><span class="doxyLineContent"><span class="doxyHighlight">    (void)peer; </span><span class="doxyHighlightComment">/* the render loop reads the whole list itself */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00413"></a>413</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>* watch = (<a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00414"></a>414</span><span class="doxyLineContent"><span class="doxyHighlight">    InterlockedExchange(&amp;watch-&gt;<a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>, 1);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00415"></a>415</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00416"></a>416</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00417"></a>417</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00418"></a>418</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a01b82e5cfb326afe60340dc4b4ff143e">take_peer_update</a>(<a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>* watch)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00419"></a>419</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00420"></a>420</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> InterlockedExchange(&amp;watch-&gt;<a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>, 0) != 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00421"></a>421</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00422"></a>422</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_peer_updates]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00423"></a>423</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00424"></a>424</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_list_targets]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00425"></a>425</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00426"></a>426</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ad4ea7e4beb44a5b44bc5f846cf84541a">collect_running_target</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>* peer, <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00427"></a>427</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00428"></a>428</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a> target = { <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga6bea9fa653fe1d4e64fcc8e3926fc298">qar_peer_id_default</a>(), { 0 }, NULL, </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00429"></a>429</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(*count == capacity || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ae147d22eb140e5209b8fb4427a6c4c06">example_is_running_target</a>(peer)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00430"></a>430</span><span class="doxyLineContent"><span class="doxyHighlight">       || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#gad6b5719db7ca585044a848adb524c9a5">qar_peer_spec_get_id</a>(peer, &amp;target.<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>)))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00431"></a>431</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00432"></a>432</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00433"></a>433</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00434"></a>434</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#gadda6ee675dc92a57c40fa8056bae8bd5">qar_peer_spec_get_display_name</a>(peer, target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>))))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00435"></a>435</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00436"></a>436</span><span class="doxyLineContent"><span class="doxyHighlight">        target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>[0] = </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* shown by its id instead */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00437"></a>437</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00438"></a>438</span><span class="doxyLineContent"><span class="doxyHighlight">    listed[(*count)++] = target;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00439"></a>439</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00440"></a>440</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00441"></a>441</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The running target apps the session lists. Returns false after</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00442"></a>442</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  printing why when the list cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00443"></a>443</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00444"></a>444</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aaa9cb9cc78c0c088068db82e86f0a9df">list_running_targets</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* out_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00445"></a>445</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00446"></a>446</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00447"></a>447</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> peer_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00448"></a>448</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> counted = <a href="/api/qar-streaming-c/groups/qar-c-peer/#gaafa17968693ca1c85d0748e34fcd2093">qar_query_peer_specs_count</a>(session, &amp;peer_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00449"></a>449</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(counted))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00450"></a>450</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00451"></a>451</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_query_peer_specs_count"</span><span class="doxyHighlight">, counted);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00452"></a>452</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00453"></a>453</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00454"></a>454</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peer_count == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00455"></a>455</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00456"></a>456</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* right after joining: the peer updates report them */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00457"></a>457</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00458"></a>458</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00459"></a>459</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>** peers = (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>**)calloc(peer_count, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(*peers));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00460"></a>460</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peers == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00461"></a>461</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00462"></a>462</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Out of memory listing %zu peers\n"</span><span class="doxyHighlight">, peer_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00463"></a>463</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00464"></a>464</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00465"></a>465</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00466"></a>466</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> queried = <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs</a>(session, peers, peer_count, &amp;written);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00467"></a>467</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed_all = <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(queried);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00468"></a>468</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!listed_all)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00469"></a>469</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00470"></a>470</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_query_peer_specs"</span><span class="doxyHighlight">, queried);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00471"></a>471</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00472"></a>472</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A failed query may still have written some specs: destroy those too. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00473"></a>473</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> owned = written &lt; peer_count ? written : peer_count;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00474"></a>474</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; owned; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00475"></a>475</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00476"></a>476</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peers[i] == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00477"></a>477</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00478"></a>478</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00479"></a>479</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00480"></a>480</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(listed_all)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00481"></a>481</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00482"></a>482</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#ad4ea7e4beb44a5b44bc5f846cf84541a">collect_running_target</a>(peers[i], listed, capacity, out_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00483"></a>483</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00484"></a>484</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga49d9669e5f3c5ba0b106bf9d3af34955">qar_peer_spec_handle_destroy</a>(peers[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00485"></a>485</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00486"></a>486</span><span class="doxyLineContent"><span class="doxyHighlight">    free(peers);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00487"></a>487</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> listed_all;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00488"></a>488</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00489"></a>489</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_list_targets]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00490"></a>490</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00491"></a>491</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_create_sender]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00492"></a>492</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00493"></a>493</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aacc77e0a91f55b2e57df775b49f59201">create_sender</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00494"></a>494</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00495"></a>495</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00496"></a>496</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> target_peer,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00497"></a>497</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a>** out_sender</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00498"></a>498</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00499"></a>499</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00500"></a>500</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarrendersenderinit">QarRenderSenderInit</a> sender_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5bbb69c69ea0b0c961c86905c4742c1b">qar_render_sender_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00501"></a>501</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a5395c0cc66f54d9db58ece93f8405422">graphics_api</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a51f21577060dbb5ba4f1ce0d1eaba53faf6f6c8497693996d74b87de8273d25c3">QAR_GRAPHICS_API_CPU</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00502"></a>502</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#aaea789b09c5fd7e1b629228641bbe8a3">peer_id</a> = target_peer;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00503"></a>503</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a9e643a49c3b4a8fa70593769f31b046e">app_volume_id</a> = volume_id;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00504"></a>504</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a6ffbea39964d85e2bb20b14fd5f469a6">texture_layout</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a7bc6cb027be2084342bb0a1b84bc92f8ada5cc420c41843c1ee83a8749b5496a0">QAR_FRAME_LAYOUT_SIDE_BY_SIDE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00505"></a>505</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a8b79293b9343958e90e1c75953b68039">color_format</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00506"></a>506</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a007a194ff6d030b9eed9c65de41300bb">depth_format</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00507"></a>507</span><span class="doxyLineContent"><span class="doxyHighlight">    memcpy(sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a563df772af437a104fca55d2c70d344f">frame_views</a>, <a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00508"></a>508</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a14e322d8bb8fb44ecd0a66587eebb6d2">frame_views_count</a> = </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00509"></a>509</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00510"></a>510</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Creation blocks until the target answers, and no target renders</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00511"></a>511</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * meanwhile. The timeout bounds that wait, and a target whose creation</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00512"></a>512</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * failed is tried again only after SENDER_RETRY_DELAY_MS. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00513"></a>513</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* timeout = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00514"></a>514</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> result = <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gaf8dce2d2931e3d6a4f6a23f99e129bc9">qar_cancel_token_create_with_timeout</a>(&amp;timeout, <a href="#a60b107570434411363f467d32708de22">SENDER_CREATION_TIMEOUT_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00515"></a>515</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00516"></a>516</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00517"></a>517</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> result;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00518"></a>518</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00519"></a>519</span><span class="doxyLineContent"><span class="doxyHighlight">    result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga7516be21e690ce67b9b10ef8dd897dde">qar_render_sender_create</a>(session, &amp;sender_init, timeout, out_sender);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00520"></a>520</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(timeout);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00521"></a>521</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> result;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00522"></a>522</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00523"></a>523</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_create_sender]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00524"></a>524</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00525"></a>525</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/target">Target</a>*</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00526"></a>526</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a858989c0ac1be2fd9270de653167b22f">find_target</a>(<a href="/api/qar-streaming-c/structs/target">Target</a>* targets, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> count, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a>* peer)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00527"></a>527</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00528"></a>528</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00529"></a>529</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00530"></a>530</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafc9e51c9ee10237a4f97f0dea6ff5d82">qar_peer_id_equals</a>(&amp;targets[i].peer, peer))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00531"></a>531</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00532"></a>532</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> &amp;targets[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00533"></a>533</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00534"></a>534</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00535"></a>535</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00536"></a>536</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00537"></a>537</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00538"></a>538</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00539"></a>539</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00540"></a>540</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00541"></a>541</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#gaa483cc940ae56a4d66545020f3957872">qar_render_stream_handle_destroy</a>(targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index].<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00542"></a>542</span><span class="doxyLineContent"><span class="doxyHighlight">    targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index] = targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> - 1];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00543"></a>543</span><span class="doxyLineContent"><span class="doxyHighlight">    --targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00544"></a>544</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00545"></a>545</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00546"></a>546</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a>*</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00547"></a>547</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a1e4f42c1d9229362527af0070dcde75f">find_retry</a>(<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a>* peer)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00548"></a>548</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00549"></a>549</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa9982d41e8b202670a791a73e3901ff1">retry_count</a>; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00550"></a>550</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00551"></a>551</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafc9e51c9ee10237a4f97f0dea6ff5d82">qar_peer_id_equals</a>(&amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[i].<a href="/api/qar-streaming-c/structs/retrytime/#a201be490ba6f0469e6d994c248082626">peer</a>, peer))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00552"></a>552</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00553"></a>553</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00554"></a>554</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00555"></a>555</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00556"></a>556</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00557"></a>557</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00558"></a>558</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00559"></a>559</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00560"></a>560</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ad0da798c3ac150a294fcb05fecfb6923">is_waiting_to_retry</a>(<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a>* peer, ULONGLONG now_ms)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00561"></a>561</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00562"></a>562</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a>* retry = <a href="#a1e4f42c1d9229362527af0070dcde75f">find_retry</a>(targets, peer);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00563"></a>563</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> retry != NULL &amp;&amp; now_ms &lt; retry-&gt;<a href="/api/qar-streaming-c/structs/retrytime/#a540a588e5f471c1c3cac171514ca7bb7">retry_at_ms</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00564"></a>564</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00565"></a>565</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00566"></a>566</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00567"></a>567</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#adafead2041f305763da3ecbe81d76d18">delay_retry</a>(<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a>* peer, ULONGLONG now_ms)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00568"></a>568</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00569"></a>569</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/retrytime">RetryTime</a>* retry = <a href="#a1e4f42c1d9229362527af0070dcde75f">find_retry</a>(targets, peer);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00570"></a>570</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(retry == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00571"></a>571</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00572"></a>572</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa9982d41e8b202670a791a73e3901ff1">retry_count</a> == <a href="#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00573"></a>573</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00574"></a>574</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* this target is then tried again on the next listing */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00575"></a>575</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00576"></a>576</span><span class="doxyLineContent"><span class="doxyHighlight">        retry = &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa9982d41e8b202670a791a73e3901ff1">retry_count</a>++];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00577"></a>577</span><span class="doxyLineContent"><span class="doxyHighlight">        retry-&gt;<a href="/api/qar-streaming-c/structs/retrytime/#a201be490ba6f0469e6d994c248082626">peer</a> = *peer;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00578"></a>578</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00579"></a>579</span><span class="doxyLineContent"><span class="doxyHighlight">    retry-&gt;<a href="/api/qar-streaming-c/structs/retrytime/#a540a588e5f471c1c3cac171514ca7bb7">retry_at_ms</a> = now_ms + <a href="#a60a8f40338d1e89296840d67bb1301d2">SENDER_RETRY_DELAY_MS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00580"></a>580</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00581"></a>581</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00582"></a>582</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Drop the retry times of targets the list no longer shows. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00583"></a>583</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00584"></a>584</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aaab544dfe7d7c618b674a6827c3d2d17">forget_unlisted_retries</a>(<a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets, <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> listed_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00585"></a>585</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00586"></a>586</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00587"></a>587</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(index &lt; targets-&gt;retry_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00588"></a>588</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00589"></a>589</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="#a858989c0ac1be2fd9270de653167b22f">find_target</a>(listed, listed_count, &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[index].<a href="/api/qar-streaming-c/structs/retrytime/#a201be490ba6f0469e6d994c248082626">peer</a>) != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00590"></a>590</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00591"></a>591</span><span class="doxyLineContent"><span class="doxyHighlight">            ++index;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00592"></a>592</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00593"></a>593</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00594"></a>594</span><span class="doxyLineContent"><span class="doxyHighlight">        targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[index] = targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#ac98c14614aca613efb7b940e1396a04e">retries</a>[--targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa9982d41e8b202670a791a73e3901ff1">retry_count</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00595"></a>595</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00596"></a>596</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00597"></a>597</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00598"></a>598</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00599"></a>599</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a34368e4bbc54ef97844e3fc7f62a49e2">start_target</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00600"></a>600</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00601"></a>601</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00602"></a>602</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00603"></a>603</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> == <a href="#a4b6e9e23e8da7e1ad619b5bd0b1dd9db">MAX_SERVED_TARGETS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00604"></a>604</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00605"></a>605</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"No sender for "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00606"></a>606</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(listed);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00607"></a>607</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">": this program serves at most %u target apps\n"</span><span class="doxyHighlight">, <a href="#a4b6e9e23e8da7e1ad619b5bd0b1dd9db">MAX_SERVED_TARGETS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00608"></a>608</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00609"></a>609</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00610"></a>610</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a>* sender = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00611"></a>611</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> created = <a href="#aacc77e0a91f55b2e57df775b49f59201">create_sender</a>(session, volume_id, listed-&gt;<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>, &amp;sender);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00612"></a>612</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(created))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00613"></a>613</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00614"></a>614</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_create"</span><span class="doxyHighlight">, created);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00615"></a>615</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"No sender for "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00616"></a>616</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(listed);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00617"></a>617</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">" yet; trying again in %u s\n"</span><span class="doxyHighlight">, <a href="#a60a8f40338d1e89296840d67bb1301d2">SENDER_RETRY_DELAY_MS</a> / 1000u);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00618"></a>618</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#adafead2041f305763da3ecbe81d76d18">delay_retry</a>(targets, &amp;listed-&gt;<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>, GetTickCount64());</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00619"></a>619</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00620"></a>620</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00621"></a>621</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a>* target = &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>++];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00622"></a>622</span><span class="doxyLineContent"><span class="doxyHighlight">    *target = *listed;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00623"></a>623</span><span class="doxyLineContent"><span class="doxyHighlight">    target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a> = sender;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00624"></a>624</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Rendering for "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00625"></a>625</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(target);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00626"></a>626</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">" (peer "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00627"></a>627</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>.<a href="/api/qar-streaming-c/structs/qarpeerid/#a4342e6bcd396de3a5f7b3dc0a780eb00">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00628"></a>628</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">")\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00629"></a>629</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00630"></a>630</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00631"></a>631</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_follow_targets]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00632"></a>632</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Create a sender for every running target app the list shows, and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00633"></a>633</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  destroy the senders of targets it no longer shows running. A target whose</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00634"></a>634</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sender creation failed is tried again only after SENDER_RETRY_DELAY_MS.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00635"></a>635</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Returns false when the list cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00636"></a>636</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00637"></a>637</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a41bd082501fb9a6ca6c931f500e6d01e">follow_targets</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00638"></a>638</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00639"></a>639</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a> listed[<a href="#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00640"></a>640</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> listed_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00641"></a>641</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#aaa9cb9cc78c0c088068db82e86f0a9df">list_running_targets</a>(session, listed, <a href="#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>, &amp;listed_count))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00642"></a>642</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00643"></a>643</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00644"></a>644</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00645"></a>645</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00646"></a>646</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00647"></a>647</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(index &lt; targets-&gt;count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00648"></a>648</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00649"></a>649</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="#a858989c0ac1be2fd9270de653167b22f">find_target</a>(listed, listed_count, &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index].<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>) != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00650"></a>650</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00651"></a>651</span><span class="doxyLineContent"><span class="doxyHighlight">            ++index;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00652"></a>652</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00653"></a>653</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00654"></a>654</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(&amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00655"></a>655</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">" left\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00656"></a>656</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(targets, index);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00657"></a>657</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00658"></a>658</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#aaab544dfe7d7c618b674a6827c3d2d17">forget_unlisted_retries</a>(targets, listed, listed_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00659"></a>659</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00660"></a>660</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG now_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00661"></a>661</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; listed_count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00662"></a>662</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00663"></a>663</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="#a858989c0ac1be2fd9270de653167b22f">find_target</a>(targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>, targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>, &amp;listed[i].peer) == NULL</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00664"></a>664</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; !<a href="#ad0da798c3ac150a294fcb05fecfb6923">is_waiting_to_retry</a>(targets, &amp;listed[i].peer, now_ms))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00665"></a>665</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00666"></a>666</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#a34368e4bbc54ef97844e3fc7f62a49e2">start_target</a>(session, volume_id, &amp;listed[i], targets);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00667"></a>667</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00668"></a>668</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00669"></a>669</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00670"></a>670</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00671"></a>671</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_follow_targets]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00672"></a>672</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00673"></a>673</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00674"></a>674</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00675"></a>675</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00676"></a>676</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> sum = { left.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> + right.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, left.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> + right.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, left.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> + right.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00677"></a>677</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> sum;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00678"></a>678</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00679"></a>679</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00680"></a>680</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00681"></a>681</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00682"></a>682</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00683"></a>683</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> difference = { left.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - right.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, left.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - right.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, left.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - right.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00684"></a>684</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> difference;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00685"></a>685</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00686"></a>686</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00687"></a>687</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00688"></a>688</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> factor)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00689"></a>689</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00690"></a>690</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> scaled = { vector.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> * factor, vector.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> * factor, vector.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> * factor };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00691"></a>691</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> scaled;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00692"></a>692</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00693"></a>693</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00694"></a>694</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00695"></a>695</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00696"></a>696</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00697"></a>697</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> left.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> + left.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> + left.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00698"></a>698</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00699"></a>699</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00700"></a>700</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00701"></a>701</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a2e0bb5ea08a9ce40d23f27852e60876d">vector_cross</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> left, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> right)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00702"></a>702</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00703"></a>703</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> cross = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00704"></a>704</span><span class="doxyLineContent"><span class="doxyHighlight">        left.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - left.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00705"></a>705</span><span class="doxyLineContent"><span class="doxyHighlight">        left.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - left.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00706"></a>706</span><span class="doxyLineContent"><span class="doxyHighlight">        left.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - left.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> * right.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00707"></a>707</span><span class="doxyLineContent"><span class="doxyHighlight">    };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00708"></a>708</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> cross;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00709"></a>709</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00710"></a>710</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00711"></a>711</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00712"></a>712</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a8bcaefc02f1eb74d96357da9c841f719">vector_normalize</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00713"></a>713</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00714"></a>714</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(vector, 1.0f / sqrtf(<a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(vector, vector)));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00715"></a>715</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00716"></a>716</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00717"></a>717</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief `vector` rotated by the unit quaternion `rotation`. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00718"></a>718</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00719"></a>719</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a>(<a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> rotation, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> vector)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00720"></a>720</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00721"></a>721</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> axis = { rotation.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, rotation.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, rotation.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00722"></a>722</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> twice_cross = <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(<a href="#a2e0bb5ea08a9ce40d23f27852e60876d">vector_cross</a>(axis, vector), 2.0f);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00723"></a>723</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00724"></a>724</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(vector, <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(twice_cross, rotation.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a>)), <a href="#a2e0bb5ea08a9ce40d23f27852e60876d">vector_cross</a>(axis, twice_cross)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00725"></a>725</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00726"></a>726</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00727"></a>727</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00728"></a>728</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_eye_ray]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00729"></a>729</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** Rays through an eye's pixels, in app content space. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00730"></a><a href="/api/qar-streaming-c/structs/eyeray">730</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00731"></a>731</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00732"></a>732</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> <a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00733"></a>733</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> <a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00734"></a>734</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00735"></a>735</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00736"></a>736</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00737"></a>737</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00738"></a>738</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00739"></a>739</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00740"></a>740</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00741"></a>741</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a7735c888e64bcfc3721c8de664f98c52">eye_ray_from</a>(<a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose, <a href="/api/qar-streaming-c/structs/qarfov">QarFov</a> fov)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00742"></a>742</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00743"></a>743</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> eye;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00744"></a>744</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a> = pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00745"></a>745</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a> = pose.<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00746"></a>746</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#ad98efc27af4a80d08e734ae3147a8eb0">angle_left</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00747"></a>747</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a5ea2fe9038eeec6c23be81d1871ebf18">angle_right</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00748"></a>748</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a6ae8bfd827b0c908fbadff9f38c76c97">angle_up</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00749"></a>749</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a915b2d58ac7c52cb659a1caf6956eb5a">angle_down</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00750"></a>750</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> eye;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00751"></a>751</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00752"></a>752</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00753"></a>753</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The direction through view-local pixel (u, v) of a width x height</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00754"></a>754</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  view, scaled so that its view-space Z is -1: the ray parameter at a hit is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00755"></a>755</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  then the hit's depth along the optical axis. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00756"></a>756</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00757"></a>757</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> u, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> v, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> width, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00758"></a>758</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00759"></a>759</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> view_space = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00760"></a>760</span><span class="doxyLineContent"><span class="doxyHighlight">        eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a> + (u + 0.5f) / width * (eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a> - eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>),</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00761"></a>761</span><span class="doxyLineContent"><span class="doxyHighlight">        eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> - (v + 0.5f) / height * (eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> - eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>),</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00762"></a>762</span><span class="doxyLineContent"><span class="doxyHighlight">        -1.0f,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00763"></a>763</span><span class="doxyLineContent"><span class="doxyHighlight">    };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00764"></a>764</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a>(eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>, view_space);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00765"></a>765</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00766"></a>766</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00767"></a>767</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The rays of one view, from its pose and field of view. Logs a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00768"></a>768</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  failed read when log_failure is true. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00769"></a>769</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00770"></a>770</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_index, </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> log_failure, <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* out_ray)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00771"></a>771</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00772"></a>772</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00773"></a>773</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarfov">QarFov</a> fov = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00774"></a>774</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> pose_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga018fad570406f0e5fbffdca125e1ef61">qar_render_frame_info_get_view_pose</a>(frame_info, view_index, &amp;pose);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00775"></a>775</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> fov_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga0173f19b6a3d9b9512465b899da18c9f">qar_render_frame_info_get_view_fov</a>(frame_info, view_index, &amp;fov);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00776"></a>776</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(pose_result) || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(fov_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00777"></a>777</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00778"></a>778</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(log_failure)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00779"></a>779</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00780"></a>780</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_frame_info_get_view_pose"</span><span class="doxyHighlight">, pose_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00781"></a>781</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_frame_info_get_view_fov"</span><span class="doxyHighlight">, fov_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00782"></a>782</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00783"></a>783</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00784"></a>784</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00785"></a>785</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_ray = <a href="#a7735c888e64bcfc3721c8de664f98c52">eye_ray_from</a>(pose, fov);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00786"></a>786</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00787"></a>787</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00788"></a>788</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00789"></a>789</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** The rays to render a frame's views with. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00790"></a><a href="/api/qar-streaming-c/structs/framerays">790</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/framerays">FrameRays</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00791"></a>791</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00792"></a>792</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00793"></a>793</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#a9e01d9fea49545ecb0dd060b47d61d5c">right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00794"></a>794</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* For the views of no eye, which the layout may add after the declared</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00795"></a>795</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * ones: such a view gets the head pose and the left eye's field of view.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00796"></a>796</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * The left eye's ray when their pose or field of view cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00797"></a>797</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00798"></a>798</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00799"></a>799</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00800"></a>800</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The rays of views 0 and 1, the left and the right eye as declared</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00801"></a>801</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  in FRAME_VIEWS, and of the first view of no eye when the frame has one.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00802"></a>802</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Only the eyes are required: a view of no eye falls back to the left eye's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00803"></a>803</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  ray, and the first such fallback on a sender is logged. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00804"></a>804</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00805"></a>805</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#afd49e8d7c8d5bc96c832416564ffbbbd">read_frame_rays</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00806"></a>806</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a>* target,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00807"></a>807</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00808"></a>808</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00809"></a>809</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a>* out_rays</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00810"></a>810</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00811"></a>811</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00812"></a>812</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, 0, </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00813"></a>813</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, 1, </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#a9e01d9fea49545ecb0dd060b47d61d5c">right</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00814"></a>814</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00815"></a>815</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00816"></a>816</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00817"></a>817</span><span class="doxyLineContent"><span class="doxyHighlight">    out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a> = out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00818"></a>818</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_index = 0; view_index &lt; frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a74e4ab3300a3adb1ef3277afe53b28bc">texture_views_count</a>; ++view_index)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00819"></a>819</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00820"></a>820</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a9de6cfafd187db695d8b47f6729dc71d">texture_views</a>[view_index].<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a67127a88873f012df0adb1d0312f3491">eye</a> != <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a62cf93c4208c8da57b2a4350587b04fa">QAR_VIDEO_FRAME_VIEW_EYE_NONE</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00821"></a>821</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00822"></a>822</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00823"></a>823</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00824"></a>824</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> log_failure = !target-&gt;<a href="/api/qar-streaming-c/structs/target/#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00825"></a>825</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, view_index, log_failure, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a>) &amp;&amp; log_failure)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00826"></a>826</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00827"></a>827</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span><span class="doxyHighlightStringLiteral">"Rendering the views of no eye for "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00828"></a>828</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(target);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00829"></a>829</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span><span class="doxyHighlightStringLiteral">" from the left eye: their pose or field of view cannot be read\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00830"></a>830</span><span class="doxyLineContent"><span class="doxyHighlight">            target-&gt;<a href="/api/qar-streaming-c/structs/target/#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00831"></a>831</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00832"></a>832</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">break</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00833"></a>833</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00834"></a>834</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00835"></a>835</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00836"></a>836</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_eye_ray]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00837"></a>837</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00838"></a>838</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** What one frame shows: the sphere bobs and changes color with the time. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00839"></a><a href="/api/qar-streaming-c/structs/scene">839</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/scene">Scene</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00840"></a>840</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00841"></a>841</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> <a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00842"></a>842</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Red, green and blue of a fully lit point, 0 to 1 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00843"></a>843</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[3];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00844"></a>844</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Unit length, toward the light. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00845"></a>845</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> <a href="/api/qar-streaming-c/structs/scene/#a6422a82e7a737e1b9f6464d85e516a4d">light_direction</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00846"></a>846</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/scene">Scene</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00847"></a>847</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00848"></a>848</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The scene at `seconds` after the start. Computed once per frame, not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00849"></a>849</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  per pixel. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00850"></a>850</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene">Scene</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00851"></a>851</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a55537d2c4d6154d6b69261cfc5cf022c">scene_at</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00852"></a>852</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00853"></a>853</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> hue = seconds * 0.4f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00854"></a>854</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> light_direction = { 0.4f, 0.8f, 0.5f };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00855"></a>855</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/scene">Scene</a> scene;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00856"></a>856</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00857"></a>857</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = 0.05f * sinf(seconds * 1.5f);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00858"></a>858</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00859"></a>859</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[0] = 0.55f + 0.45f * sinf(hue);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00860"></a>860</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[1] = 0.55f + 0.45f * sinf(hue + 2.1f);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00861"></a>861</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[2] = 0.55f + 0.45f * sinf(hue + 4.2f);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00862"></a>862</span><span class="doxyLineContent"><span class="doxyHighlight">    scene.<a href="/api/qar-streaming-c/structs/scene/#a6422a82e7a737e1b9f6464d85e516a4d">light_direction</a> = <a href="#a8bcaefc02f1eb74d96357da9c841f719">vector_normalize</a>(light_direction);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00863"></a>863</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> scene;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00864"></a>864</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00865"></a>865</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00866"></a><a href="/api/qar-streaming-c/structs/spherehit">866</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00867"></a>867</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00868"></a>868</span><span class="doxyLineContent"><span class="doxyHighlight">    uint8_t <a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a>[4];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00869"></a>869</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Along the optical axis, in app units. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00870"></a>870</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/spherehit/#a1bb87318e6bbd68e35e5f9d9a1b4d3f5">distance</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00871"></a>871</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00872"></a>872</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00873"></a>873</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> uint8_t</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00874"></a>874</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab7991328f7c3e4c1aeefea77a55cd51a">color_channel</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> value)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00875"></a>875</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00876"></a>876</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> scaled = value * 255.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00877"></a>877</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> (uint8_t)(scaled &lt; 0.0f ? 0.0f : (scaled &gt; 255.0f ? 255.0f : scaled));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00878"></a>878</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00879"></a>879</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00880"></a>880</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Lambert-shaded sphere color and its depth, or false on a miss. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00881"></a>881</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00882"></a>882</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a6f91d91cba360d7e17ee56bf04bae1c7">trace_sphere</a>(<a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> origin, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> direction, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene">Scene</a>* scene, <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a>* out_hit)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00883"></a>883</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00884"></a>884</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> center = scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00885"></a>885</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> offset = <a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(origin, center);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00886"></a>886</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> a = <a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(direction, direction);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00887"></a>887</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> half_b = <a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(offset, direction);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00888"></a>888</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> c = <a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(offset, offset) - <a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a> * <a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00889"></a>889</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> discriminant = half_b * half_b - a * c;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00890"></a>890</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(discriminant &lt; 0.0f)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00891"></a>891</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00892"></a>892</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00893"></a>893</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00894"></a>894</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> distance = (-half_b - sqrtf(discriminant)) / a;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00895"></a>895</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(distance &lt;= NEAR_PLANE || distance &gt;= <a href="#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00896"></a>896</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00897"></a>897</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00898"></a>898</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00899"></a>899</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> hit = <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(origin, <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(direction, distance));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00900"></a>900</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> normal = <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(<a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(hit, center), 1.0f / <a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00901"></a>901</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> lambert = <a href="#a31f01e4fb2c5dd750722cabed1ce50fd">vector_dot</a>(normal, scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#a6422a82e7a737e1b9f6464d85e516a4d">light_direction</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00902"></a>902</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> brightness = 0.25f + 0.75f * (lambert &gt; 0.0f ? lambert : 0.0f);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00903"></a>903</span><span class="doxyLineContent"><span class="doxyHighlight">    out_hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a>[0] = <a href="#ab7991328f7c3e4c1aeefea77a55cd51a">color_channel</a>(scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[0] * brightness);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00904"></a>904</span><span class="doxyLineContent"><span class="doxyHighlight">    out_hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a>[1] = <a href="#ab7991328f7c3e4c1aeefea77a55cd51a">color_channel</a>(scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[1] * brightness);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00905"></a>905</span><span class="doxyLineContent"><span class="doxyHighlight">    out_hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a>[2] = <a href="#ab7991328f7c3e4c1aeefea77a55cd51a">color_channel</a>(scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#a2a3e4dd6d421defa8eea8701c3bed36d">sphere_color</a>[2] * brightness);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00906"></a>906</span><span class="doxyLineContent"><span class="doxyHighlight">    out_hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a>[3] = 255;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00907"></a>907</span><span class="doxyLineContent"><span class="doxyHighlight">    out_hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a1bb87318e6bbd68e35e5f9d9a1b4d3f5">distance</a> = distance;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00908"></a>908</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00909"></a>909</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00910"></a>910</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00911"></a>911</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_forward_depth]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00912"></a>912</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief D3D/OpenXR-style forward depth: 0 at near, 1 at far. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00913"></a>913</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00914"></a>914</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a71d0c8b1097cbf7aff07de3543bbe1b6">forward_depth</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> distance)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00915"></a>915</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00916"></a>916</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a> * (distance - <a href="#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>) / (distance * (<a href="#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a> - <a href="#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00917"></a>917</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00918"></a>918</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_forward_depth]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00919"></a>919</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00920"></a>920</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_write_pixel]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00921"></a>921</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Formats with four bytes a pixel that write_pixel knows. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00922"></a>922</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00923"></a>923</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a71cf5b2733b6dc1fd084215360b3b610">is_known_format</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00924"></a>924</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00925"></a>925</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba465a432efc5588a46109ed3affae8462">QAR_PIXEL_FORMAT_R32_FLOAT</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00926"></a>926</span><span class="doxyLineContent"><span class="doxyHighlight">           || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba377d6b806e6d1553434b82bd2228b93b">QAR_PIXEL_FORMAT_B8G8R8A8</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00927"></a>927</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00928"></a>928</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00929"></a>929</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Color views get the sphere on transparent black, depth views its</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00930"></a>930</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  depth on the far plane. `hit` is NULL on a miss. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00931"></a>931</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00932"></a>932</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">write_pixel</a>(uint8_t* pixel, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a>* hit)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00933"></a>933</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00934"></a>934</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint8_t transparent_black[4] = { 0, 0, 0, 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00935"></a>935</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint8_t* color = hit != NULL ? hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a> : transparent_black;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00936"></a>936</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba465a432efc5588a46109ed3affae8462">QAR_PIXEL_FORMAT_R32_FLOAT</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00937"></a>937</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00938"></a>938</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> depth = hit != NULL ? <a href="#a71d0c8b1097cbf7aff07de3543bbe1b6">forward_depth</a>(hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a1bb87318e6bbd68e35e5f9d9a1b4d3f5">distance</a>) : 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00939"></a>939</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(pixel, &amp;depth, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(depth));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00940"></a>940</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00941"></a>941</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00942"></a>942</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00943"></a>943</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(pixel, color, 4);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00944"></a>944</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00945"></a>945</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba377d6b806e6d1553434b82bd2228b93b">QAR_PIXEL_FORMAT_B8G8R8A8</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00946"></a>946</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00947"></a>947</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[0] = color[2];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00948"></a>948</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[1] = color[1];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00949"></a>949</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[2] = color[0];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00950"></a>950</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[3] = color[3];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00951"></a>951</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00952"></a>952</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00953"></a>953</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_write_pixel]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00954"></a>954</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00955"></a>955</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_sphere_pixels]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00956"></a>956</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** View-local pixels: columns from left and rows from top, up to but not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00957"></a>957</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  including right and bottom. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00958"></a><a href="/api/qar-streaming-c/structs/pixelrect">958</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00959"></a>959</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00960"></a>960</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00961"></a>961</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00962"></a>962</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00963"></a>963</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00964"></a>964</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00965"></a>965</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00966"></a>966</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Where the ray with view-space tangent `tangent` crosses a view</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00967"></a>967</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  `size` pixels long whose edges have the tangents `first_edge` and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00968"></a>968</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  `last_edge`, clamped to the view: eye_ray_direction's mapping in reverse. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00969"></a>969</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00970"></a>970</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tangent, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> first_edge, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> last_edge, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> size)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00971"></a>971</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00972"></a>972</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> position = (tangent - first_edge) / (last_edge - first_edge) * size;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00973"></a>973</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Written so that NaN, from a field of view of zero width, gives 0 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00974"></a>974</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!(position &gt; 0.0f))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00975"></a>975</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00976"></a>976</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00977"></a>977</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00978"></a>978</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> position &lt; size ? position : size;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00979"></a>979</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00980"></a>980</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00981"></a>981</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The view-space tangents, lowest first, of the two rays from the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00982"></a>982</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  eye that touch the sphere, looking along one view axis.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00983"></a>983</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00984"></a>984</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Along that axis the sphere is a circle, `across` to the side of the eye's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00985"></a>985</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  optical axis and `ahead` in front of the eye. Each touching ray is the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00986"></a>986</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  direction to the center turned by the angle whose sine is radius over</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00987"></a>987</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  distance. Returns false when there is no such pair: the eye is inside the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00988"></a>988</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  circle, or a touching ray points sideways or behind the eye. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00989"></a>989</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00990"></a>990</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> across, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ahead, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">* out_lowest, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">* out_highest)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00991"></a>991</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00992"></a>992</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> quarter_turn = 1.57079633f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00993"></a>993</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> distance = sqrtf(across * across + ahead * ahead);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00994"></a>994</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(distance &lt;= <a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00995"></a>995</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00996"></a>996</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00997"></a>997</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00998"></a>998</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> center_angle = atan2f(across, ahead);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00999"></a>999</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> touching_angle = asinf(<a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a> / distance);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01000"></a>1000</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(fabsf(center_angle) + touching_angle &gt;= quarter_turn)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01001"></a>1001</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01002"></a>1002</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01003"></a>1003</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01004"></a>1004</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_lowest = tanf(center_angle - touching_angle);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01005"></a>1005</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_highest = tanf(center_angle + touching_angle);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01006"></a>1006</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01007"></a>1007</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01008"></a>1008</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01009"></a>1009</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The pixels of a width x height view whose rays can hit the sphere.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01010"></a>1010</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01011"></a>1011</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  The columns lie between the two rays that touch the sphere seen from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01012"></a>1012</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  above, and the rows between the two that touch it seen from the side.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01013"></a>1013</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Rays through the other pixels miss the sphere. When the touching rays do</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01014"></a>1014</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  not bound the view, the whole view is traced. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01015"></a>1015</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01016"></a>1016</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a844d3f26cbc1669805e057714b475b22">sphere_pixels</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> sphere_center, uint32_t width, uint32_t height)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01017"></a>1017</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01018"></a>1018</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> whole_view = { 0, 0, width, height };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01019"></a>1019</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> no_pixels = { 0, 0, 0, 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01020"></a>1020</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The inverse rotation takes app content space into view space, where the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01021"></a>1021</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * eye looks along -Z. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01022"></a>1022</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> to_view_space = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01023"></a>1023</span><span class="doxyLineContent"><span class="doxyHighlight">        -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01024"></a>1024</span><span class="doxyLineContent"><span class="doxyHighlight">    };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01025"></a>1025</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> center =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01026"></a>1026</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a>(to_view_space, <a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(sphere_center, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01027"></a>1027</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ahead = -center.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01028"></a>1028</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(ahead + <a href="#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a> &lt;= <a href="#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01029"></a>1029</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01030"></a>1030</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> no_pixels; </span><span class="doxyHighlightComment">/* trace_sphere finds no hit closer than the near plane */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01031"></a>1031</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01032"></a>1032</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> lowest_x = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01033"></a>1033</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> highest_x = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01034"></a>1034</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> lowest_y = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01035"></a>1035</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> highest_y = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01036"></a>1036</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(center.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, ahead, &amp;lowest_x, &amp;highest_x)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01037"></a>1037</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(center.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, ahead, &amp;lowest_y, &amp;highest_y))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01038"></a>1038</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01039"></a>1039</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> whole_view;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01040"></a>1040</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01041"></a>1041</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> left_column =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01042"></a>1042</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(lowest_x, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)width);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01043"></a>1043</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> right_column =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01044"></a>1044</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(highest_x, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)width);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01045"></a>1045</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> top_row = <a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(highest_y, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01046"></a>1046</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> bottom_row =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01047"></a>1047</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(lowest_y, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01048"></a>1048</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Rounded outward, so a pixel the edge cuts through is traced. fminf and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01049"></a>1049</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * fmaxf keep the order for a field of view whose sides are swapped. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01050"></a>1050</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> pixels;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01051"></a>1051</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a> = (uint32_t)floorf(fminf(left_column, right_column));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01052"></a>1052</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a> = (uint32_t)ceilf(fmaxf(left_column, right_column));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01053"></a>1053</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a> = (uint32_t)floorf(fminf(top_row, bottom_row));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01054"></a>1054</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a> = (uint32_t)ceilf(fmaxf(top_row, bottom_row));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01055"></a>1055</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> pixels;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01056"></a>1056</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01057"></a>1057</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_sphere_pixels]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01058"></a>1058</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01059"></a>1059</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The texture column or row of view-local column or row `local`. A</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01060"></a>1060</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  view whose start lies past its end is mirrored: its first pixel is the one</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01061"></a>1061</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  just before start. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01062"></a>1062</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> uint32_t</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01063"></a>1063</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a6fedd217251cea3b42590c0cf0b644a0">texture_coordinate</a>(uint32_t local, uint32_t <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a985575d17f8bbae29c036021474d5011">start</a>, uint32_t end)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01064"></a>1064</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01065"></a>1065</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a985575d17f8bbae29c036021474d5011">start</a> &lt;= end ? <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a985575d17f8bbae29c036021474d5011">start</a> + local : <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a985575d17f8bbae29c036021474d5011">start</a> - 1 - local;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01066"></a>1066</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01067"></a>1067</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01068"></a>1068</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The bytes of view-local pixel (column, row). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01069"></a>1069</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> uint8_t*</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01070"></a>1070</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab2146d04740ca29816a32d5f6dded709">view_pixel</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01071"></a>1071</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view, uint32_t column, uint32_t row</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01072"></a>1072</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01073"></a>1073</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01074"></a>1074</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideotexturecpu">QarVideoTextureCpu</a>* texture = &amp;frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a2f170e14de83b2017ca898ef2ddd5692">textures</a>[view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a40abe63ad075eed5fc6ad3f34a06275d">texture_index</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01075"></a>1075</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a2136dcbff173521e94c46acde9d79b55">texture_data</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01076"></a>1076</span><span class="doxyLineContent"><span class="doxyHighlight">           + (size_t)<a href="#a6fedd217251cea3b42590c0cf0b644a0">texture_coordinate</a>(row, view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a>, view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a>) * texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a35f045f3e66ee1915633c3bd19a67aad">pitch</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01077"></a>1077</span><span class="doxyLineContent"><span class="doxyHighlight">           + (size_t)<a href="#a6fedd217251cea3b42590c0cf0b644a0">texture_coordinate</a>(column, view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a>, view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a>) * 4;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01078"></a>1078</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01079"></a>1079</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01080"></a>1080</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> uint32_t</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01081"></a>1081</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a54776676f2b746936cc27efc635d9c14">view_width</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01082"></a>1082</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01083"></a>1083</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a> - view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> - view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01084"></a>1084</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01085"></a>1085</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01086"></a>1086</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> uint32_t</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01087"></a>1087</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aa88825518accb1f29ccceb25e284402f">view_height</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01088"></a>1088</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01089"></a>1089</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a> - view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> - view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01090"></a>1090</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01091"></a>1091</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01092"></a>1092</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief A view in a format write_pixel knows, inside a texture it fits. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01093"></a>1093</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01094"></a>1094</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab631877f1c00a69d9b1d23c0663bdf5a">is_writable_view</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01095"></a>1095</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01096"></a>1096</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a40abe63ad075eed5fc6ad3f34a06275d">texture_index</a> &gt;= frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#afae6693cdc8ba3ff56d6602b16e1e64e">textures_count</a> || !<a href="#a71cf5b2733b6dc1fd084215360b3b610">is_known_format</a>(view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a0805cb5b3a8272e2178b711355cf1a20">texture_format</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01097"></a>1097</span><span class="doxyLineContent"><span class="doxyHighlight">       || frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a2f170e14de83b2017ca898ef2ddd5692">textures</a>[view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a40abe63ad075eed5fc6ad3f34a06275d">texture_index</a>].<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a2136dcbff173521e94c46acde9d79b55">texture_data</a> == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01098"></a>1098</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01099"></a>1099</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01100"></a>1100</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01101"></a>1101</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideotexturecpu">QarVideoTextureCpu</a>* texture = &amp;frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a2f170e14de83b2017ca898ef2ddd5692">textures</a>[view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a40abe63ad075eed5fc6ad3f34a06275d">texture_index</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01102"></a>1102</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t column_end = view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01103"></a>1103</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t row_end = view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01104"></a>1104</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">((</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)row_end * texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a35f045f3e66ee1915633c3bd19a67aad">pitch</a> &gt; texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a05c74ec53faa56c6a5eecd4452b7990c">texture_data_size</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01105"></a>1105</span><span class="doxyLineContent"><span class="doxyHighlight">       || (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)column_end * 4 &gt; texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a35f045f3e66ee1915633c3bd19a67aad">pitch</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01106"></a>1106</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01107"></a>1107</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Leaving a view untouched that does not fit its texture\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01108"></a>1108</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01109"></a>1109</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01110"></a>1110</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01111"></a>1111</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01112"></a>1112</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01113"></a>1113</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Write the background into every pixel of a view: into its first</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01114"></a>1114</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  row, then copy that row to the others. Copying a row costs far less than</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01115"></a>1115</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  writing its pixels one by one. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01116"></a>1116</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01117"></a>1117</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#af1c1ce7bcff01be7bb390dd362269ce2">fill_background</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01118"></a>1118</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01119"></a>1119</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t width = <a href="#a54776676f2b746936cc27efc635d9c14">view_width</a>(view);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01120"></a>1120</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t height = <a href="#aa88825518accb1f29ccceb25e284402f">view_height</a>(view);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01121"></a>1121</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(width == 0 || height == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01122"></a>1122</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01123"></a>1123</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01124"></a>1124</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01125"></a>1125</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideotexturecpu">QarVideoTextureCpu</a>* texture = &amp;frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a2f170e14de83b2017ca898ef2ddd5692">textures</a>[view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a40abe63ad075eed5fc6ad3f34a06275d">texture_index</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01126"></a>1126</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t column_start = view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a6e8514662cf36528969a578a949f8792">start_x</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#acc90d70d0085bbf4460aabf2a9cbcf69">end_x</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01127"></a>1127</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t row_start = view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> &lt; view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a> ? view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a3cc6d98aef20a56db8c8cc06a3f54eba">start_y</a> : view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a9fec28c93ef2d33a6a4f39d6e71efc79">end_y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01128"></a>1128</span><span class="doxyLineContent"><span class="doxyHighlight">    uint8_t* first_row =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01129"></a>1129</span><span class="doxyLineContent"><span class="doxyHighlight">        texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a2136dcbff173521e94c46acde9d79b55">texture_data</a> + (size_t)row_start * texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a35f045f3e66ee1915633c3bd19a67aad">pitch</a> + (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)column_start * 4;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01130"></a>1130</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t column = 0; column &lt; width; ++column)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01131"></a>1131</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01132"></a>1132</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">write_pixel</a>(first_row + (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)column * 4, view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a0805cb5b3a8272e2178b711355cf1a20">texture_format</a>, NULL);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01133"></a>1133</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01134"></a>1134</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t row = 1; row &lt; height; ++row)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01135"></a>1135</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01136"></a>1136</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(first_row + (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)row * texture-&gt;<a href="/api/qar-streaming-c/structs/qarvideotexturecpu/#a35f045f3e66ee1915633c3bd19a67aad">pitch</a>, first_row, (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)width * 4);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01137"></a>1137</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01138"></a>1138</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01139"></a>1139</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01140"></a>1140</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Write a hit into the same pixel of each view. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01141"></a>1141</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01142"></a>1142</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab06e244d7b647e5eb761e4291db84ec2">write_hit</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01143"></a>1143</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01144"></a>1144</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight">* views,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01145"></a>1145</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_count,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01146"></a>1146</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t column,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01147"></a>1147</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t row,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01148"></a>1148</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a>* hit</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01149"></a>1149</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01150"></a>1150</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01151"></a>1151</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; view_count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01152"></a>1152</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01153"></a>1153</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">write_pixel</a>(<a href="#ab2146d04740ca29816a32d5f6dded709">view_pixel</a>(frame, views[i], column, row), views[i]-&gt;texture_format, hit);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01154"></a>1154</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01155"></a>1155</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01156"></a>1156</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01157"></a>1157</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_render_eye]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01158"></a>1158</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Render one eye into its views: the background everywhere, then the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01159"></a>1159</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sphere where a ray can hit it. The eye's color view and depth view show</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01160"></a>1160</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  the same pixels, so each ray is traced once and its hit written into</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01161"></a>1161</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  both. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01162"></a>1162</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01163"></a>1163</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01164"></a>1164</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01165"></a>1165</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048">QarVideoFrameViewEye</a> which_eye,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01166"></a>1166</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01167"></a>1167</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene">Scene</a>* scene</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01168"></a>1168</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01169"></a>1169</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01170"></a>1170</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* views[<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aa8328cb8261eb92b1e41ad69bd78c10e">QAR_MAX_FRAME_VIEWS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01171"></a>1171</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01172"></a>1172</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a74e4ab3300a3adb1ef3277afe53b28bc">texture_views_count</a>; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01173"></a>1173</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01174"></a>1174</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view = &amp;frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a9de6cfafd187db695d8b47f6729dc71d">texture_views</a>[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01175"></a>1175</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a67127a88873f012df0adb1d0312f3491">eye</a> != which_eye || !<a href="#ab631877f1c00a69d9b1d23c0663bdf5a">is_writable_view</a>(frame, view))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01176"></a>1176</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01177"></a>1177</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01178"></a>1178</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01179"></a>1179</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#af1c1ce7bcff01be7bb390dd362269ce2">fill_background</a>(frame, view);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01180"></a>1180</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view_count &gt; 0</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01181"></a>1181</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; (<a href="#a54776676f2b746936cc27efc635d9c14">view_width</a>(view) != <a href="#a54776676f2b746936cc27efc635d9c14">view_width</a>(views[0])</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01182"></a>1182</span><span class="doxyLineContent"><span class="doxyHighlight">               || <a href="#aa88825518accb1f29ccceb25e284402f">view_height</a>(view) != <a href="#aa88825518accb1f29ccceb25e284402f">view_height</a>(views[0])))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01183"></a>1183</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01184"></a>1184</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01185"></a>1185</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightStringLiteral">"Leaving a view at the background: its size differs from its eye's other view\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01186"></a>1186</span><span class="doxyLineContent"><span class="doxyHighlight">            );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01187"></a>1187</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01188"></a>1188</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01189"></a>1189</span><span class="doxyLineContent"><span class="doxyHighlight">        views[view_count++] = view;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01190"></a>1190</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01191"></a>1191</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view_count == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01192"></a>1192</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01193"></a>1193</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01194"></a>1194</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01195"></a>1195</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01196"></a>1196</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t width = <a href="#a54776676f2b746936cc27efc635d9c14">view_width</a>(views[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01197"></a>1197</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t height = <a href="#aa88825518accb1f29ccceb25e284402f">view_height</a>(views[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01198"></a>1198</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* eye_ray_direction is linear in the column and the row, so the next</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01199"></a>1199</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * pixel's direction is this one's plus a fixed step. Adding the step costs</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01200"></a>1200</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * far less than rotating every pixel's direction. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01201"></a>1201</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> width_pixels = (float)width;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01202"></a>1202</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height_pixels = (float)height;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01203"></a>1203</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> first_direction =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01204"></a>1204</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 0.0f, 0.0f, width_pixels, height_pixels);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01205"></a>1205</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> column_step = <a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01206"></a>1206</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 1.0f, 0.0f, width_pixels, height_pixels), first_direction</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01207"></a>1207</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01208"></a>1208</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> row_step = <a href="#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01209"></a>1209</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 0.0f, 1.0f, width_pixels, height_pixels), first_direction</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01210"></a>1210</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01211"></a>1211</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> pixels = <a href="#a844d3f26cbc1669805e057714b475b22">sphere_pixels</a>(eye, scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>, width, height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01212"></a>1212</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t row = pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a>; row &lt; pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a>; ++row)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01213"></a>1213</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01214"></a>1214</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> direction = <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01215"></a>1215</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(first_direction, <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(row_step, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)row)),</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01216"></a>1216</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(column_step, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01217"></a>1217</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01218"></a>1218</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t column = pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>; column &lt; pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a>; ++column)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01219"></a>1219</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01220"></a>1220</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> hit;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01221"></a>1221</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="#a6f91d91cba360d7e17ee56bf04bae1c7">trace_sphere</a>(eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>, direction, scene, &amp;hit))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01222"></a>1222</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01223"></a>1223</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="#ab06e244d7b647e5eb761e4291db84ec2">write_hit</a>(frame, views, view_count, column, row, &amp;hit);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01224"></a>1224</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01225"></a>1225</span><span class="doxyLineContent"><span class="doxyHighlight">            direction = <a href="#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(direction, column_step);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01226"></a>1226</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01227"></a>1227</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01228"></a>1228</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01229"></a>1229</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_render_eye]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01230"></a>1230</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01231"></a>1231</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01232"></a>1232</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ad9ec91aa88c52b9a78614f077dd061a0">render_frame</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a>* rays, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01233"></a>1233</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01234"></a>1234</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene">Scene</a> scene = <a href="#a55537d2c4d6154d6b69261cfc5cf022c">scene_at</a>(seconds);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01235"></a>1235</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a>(frame, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, &amp;rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>, &amp;scene);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01236"></a>1236</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a>(frame, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, &amp;rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#a9e01d9fea49545ecb0dd060b47d61d5c">right</a>, &amp;scene);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01237"></a>1237</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a>(frame, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a62cf93c4208c8da57b2a4350587b04fa">QAR_VIDEO_FRAME_VIEW_EYE_NONE</a>, &amp;rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a>, &amp;scene);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01238"></a>1238</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01239"></a>1239</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01240"></a>1240</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_render_next_frame]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01241"></a>1241</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Render and show the target's next frame when its sender has one.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01242"></a>1242</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  FRAME_NOT_SHOWN while none is ready or the stream is waiting; FRAME_FAILED</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01243"></a>1243</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  when this sender is finished. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01244"></a>1244</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01245"></a>1245</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ae59b46384009eed95d72d904c77ea9b7">render_next_frame</a>(<a href="/api/qar-streaming-c/structs/target">Target</a>* target, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01246"></a>1246</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01247"></a>1247</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01248"></a>1248</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> ready = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01249"></a>1249</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> begun = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga041ffabfe8961d8bda55f489b48ced97">qar_render_sender_try_begin_frame</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;frame_info, &amp;ready);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01250"></a>1250</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a13187490d7cab9a8a81045c5ac8a9747">example_is_waiting</a>(begun))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01251"></a>1251</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01252"></a>1252</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01253"></a>1253</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01254"></a>1254</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(begun))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01255"></a>1255</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01256"></a>1256</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_try_begin_frame"</span><span class="doxyHighlight">, begun);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01257"></a>1257</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01258"></a>1258</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01259"></a>1259</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!ready)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01260"></a>1260</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01261"></a>1261</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01262"></a>1262</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01263"></a>1263</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01264"></a>1264</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a> rays;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01265"></a>1265</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> frame = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga7b0d616c1fa7e3b1f87379e3d11b1276">qar_video_frame_cpu_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01266"></a>1266</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> frame_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga188d84f3109392a9d70f8a75d604e8dd">qar_render_sender_frame_cpu</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;frame);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01267"></a>1267</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(frame_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01268"></a>1268</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01269"></a>1269</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_frame_cpu"</span><span class="doxyHighlight">, frame_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01270"></a>1270</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01271"></a>1271</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> readable =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01272"></a>1272</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(frame_result) &amp;&amp; <a href="#afd49e8d7c8d5bc96c832416564ffbbbd">read_frame_rays</a>(target, &amp;frame, frame_info, &amp;rays);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01273"></a>1273</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(readable)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01274"></a>1274</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01275"></a>1275</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#ad9ec91aa88c52b9a78614f077dd061a0">render_frame</a>(&amp;frame, &amp;rays, seconds);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01276"></a>1276</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01277"></a>1277</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01278"></a>1278</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Show closes the frame cycle that begin opened, so it runs even when the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01279"></a>1279</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * frame could not be read. The frame info lives until then. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01280"></a>1280</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarrenderframeshow">QarRenderFrameShow</a> show = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga237acdde53d69706bfc13c10342cac6e">qar_render_frame_show_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01281"></a>1281</span><span class="doxyLineContent"><span class="doxyHighlight">    show.<a href="/api/qar-streaming-c/structs/qarrenderframeshow/#a7875666d3bf70962fb39a21f12c38eef">rendered_near_far</a>.<a href="/api/qar-streaming-c/structs/qarnearfar/#a783bca241e4d8a4880e3353bff0dddca">near_plane</a> = <a href="#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01282"></a>1282</span><span class="doxyLineContent"><span class="doxyHighlight">    show.<a href="/api/qar-streaming-c/structs/qarrenderframeshow/#a7875666d3bf70962fb39a21f12c38eef">rendered_near_far</a>.<a href="/api/qar-streaming-c/structs/qarnearfar/#a5434b10697987d5ee57580f00e8fb6cf">far_plane</a> = <a href="#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01283"></a>1283</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> shown = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga68a7b1e14c6d7f1d9198fdfc222cb0ef">qar_render_sender_show_frame</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;show);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01284"></a>1284</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga167970742e5e5b9415f7073b71a74db4">qar_render_frame_info_handle_destroy</a>(frame_info);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01285"></a>1285</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!readable)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01286"></a>1286</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01287"></a>1287</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01288"></a>1288</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01289"></a>1289</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a13187490d7cab9a8a81045c5ac8a9747">example_is_waiting</a>(shown))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01290"></a>1290</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01291"></a>1291</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01292"></a>1292</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01293"></a>1293</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(shown))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01294"></a>1294</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01295"></a>1295</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_show_frame"</span><span class="doxyHighlight">, shown);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01296"></a>1296</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01297"></a>1297</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01298"></a>1298</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82">FRAME_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01299"></a>1299</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01300"></a>1300</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [cpu_render_next_frame]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01301"></a>1301</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01302"></a>1302</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01303"></a>1303</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01304"></a>1304</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01305"></a>1305</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(session != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01306"></a>1306</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01307"></a>1307</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* Destroying the handle leaves the session. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01308"></a>1308</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01309"></a>1309</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01310"></a>1310</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>(runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01311"></a>1311</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01312"></a>1312</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01313"></a>1313</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01314"></a>1314</span><span class="doxyLineContent"><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01315"></a>1315</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c/#a840291bc02cba5474a4cb46a9b9566fe">main</a>(</span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> argc, </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">** argv)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01316"></a>1316</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01317"></a>1317</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a7f97be48e9fcb951b3adbfc40c5ac652">example_print_as_it_happens</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01318"></a>1318</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_startup]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01319"></a>1319</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> known_flags[] = { </span><span class="doxyHighlightStringLiteral">"--frames="</span><span class="doxyHighlight">, </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01320"></a>1320</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a709950fc3af5137fbf8abebeba9047f2">example_arguments_are_known</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01321"></a>1321</span><span class="doxyLineContent"><span class="doxyHighlight">           argc,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01322"></a>1322</span><span class="doxyLineContent"><span class="doxyHighlight">           argv,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01323"></a>1323</span><span class="doxyLineContent"><span class="doxyHighlight">           known_flags,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01324"></a>1324</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags[0]),</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01325"></a>1325</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"[--frames=N] [--qaros-library=PATH]"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01326"></a>1326</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01327"></a>1327</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01328"></a>1328</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01329"></a>1329</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01330"></a>1330</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> frame_limit = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01331"></a>1331</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#abd91e741aaec88ef522657328afb96f0">example_frame_limit_argument</a>(argc, argv, <a href="#ae82f76cb6fbe73037da335256450876c">DEFAULT_FRAME_COUNT</a>, &amp;frame_limit))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01332"></a>1332</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01333"></a>1333</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"--frames takes a whole number of frames, as in --frames=300\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01334"></a>1334</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01335"></a>1335</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01336"></a>1336</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* library_path = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a56a9747b6b05320fa0c881d9b69b44ad">example_library_path</a>(argc, argv);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01337"></a>1337</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01338"></a>1338</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ac13b248c81e8233cf85f809b74892fba">example_load_library</a>(library_path);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01339"></a>1339</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01340"></a>1340</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01341"></a>1341</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01342"></a>1342</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01343"></a>1343</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01344"></a>1344</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#abed0ac3734c7df75cf4636bc5631d306">example_create_runtime</a>(NULL, &amp;runtime))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01345"></a>1345</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01346"></a>1346</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01347"></a>1347</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01348"></a>1348</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01349"></a>1349</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01350"></a>1350</span><span class="doxyLineContent"><span class="doxyHighlight">    exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(runtime, </span><span class="doxyHighlightStringLiteral">"CPU Renderer"</span><span class="doxyHighlight">, <a href="#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01351"></a>1351</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01352"></a>1352</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01353"></a>1353</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01354"></a>1354</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01355"></a>1355</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01356"></a>1356</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_startup]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01357"></a>1357</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01358"></a>1358</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_volume]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01359"></a>1359</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A render sender requires the app volume its stream is shown in. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01360"></a>1360</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeinit">QarAppVolumeInit</a> volume_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafda139e7c1a2424c1c58ebe3c07aa1ba">qar_app_volume_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01361"></a>1361</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbd20eb46c7e9ef54b656102529b3b0c">common_name</a> = </span><span class="doxyHighlightStringLiteral">"cpu-volume.examples.qaros"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01362"></a>1362</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbb5e07d43c6c4458acfb4c7a20220bf">display_name</a> = </span><span class="doxyHighlightStringLiteral">"CPU Tutorial Volume"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01363"></a>1363</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01364"></a>1364</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01365"></a>1365</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01366"></a>1366</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01367"></a>1367</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01368"></a>1368</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> volume_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a>(session, &amp;volume_init, &amp;volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01369"></a>1369</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(volume_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01370"></a>1370</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01371"></a>1371</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_app_volumes_get_or_create"</span><span class="doxyHighlight">, volume_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01372"></a>1372</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01373"></a>1373</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01374"></a>1374</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01375"></a>1375</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_volume]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01376"></a>1376</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01377"></a>1377</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_render_loop]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01378"></a>1378</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Subscribe first, then list, so a target joining in between is not missed.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01379"></a>1379</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * The subscription needs a token: destroying it ends the subscription. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01380"></a>1380</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a> peer_watch = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01381"></a>1381</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* peer_subscription = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01382"></a>1382</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> subscribed = <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01383"></a>1383</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(subscribed))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01384"></a>1384</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01385"></a>1385</span><span class="doxyLineContent"><span class="doxyHighlight">        subscribed =</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01386"></a>1386</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-peer/#gae4d60a12fcbf093437a8e925f9318b53">qar_peer_subscribe_updates</a>(session, <a href="#ac984edf78c2c16f543a672200736eaed">on_peer_update</a>, &amp;peer_watch, peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01387"></a>1387</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01388"></a>1388</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(subscribed))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01389"></a>1389</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01390"></a>1390</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_peer_subscribe_updates"</span><span class="doxyHighlight">, subscribed);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01391"></a>1391</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peer_subscription != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01392"></a>1392</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01393"></a>1393</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01394"></a>1394</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01395"></a>1395</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01396"></a>1396</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01397"></a>1397</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01398"></a>1398</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01399"></a>1399</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> targets = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01400"></a>1400</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG started_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01401"></a>1401</span><span class="doxyLineContent"><span class="doxyHighlight">    ULONGLONG last_listing_ms = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01402"></a>1402</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed_once = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01403"></a>1403</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> frames_shown = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01404"></a>1404</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Looking for target apps in the peer list (open a visualizer or start a headset) ...\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01405"></a>1405</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(frames_shown &lt; frame_limit)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01406"></a>1406</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01407"></a>1407</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG now_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01408"></a>1408</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="#a01b82e5cfb326afe60340dc4b4ff143e">take_peer_update</a>(&amp;peer_watch) || !listed_once</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01409"></a>1409</span><span class="doxyLineContent"><span class="doxyHighlight">           || now_ms - last_listing_ms &gt;= <a href="#a0c99f0f6853cbcbcd36c34bf33385896">PEER_LIST_INTERVAL_MS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01410"></a>1410</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01411"></a>1411</span><span class="doxyLineContent"><span class="doxyHighlight">            listed_once = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01412"></a>1412</span><span class="doxyLineContent"><span class="doxyHighlight">            last_listing_ms = now_ms;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01413"></a>1413</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a41bd082501fb9a6ca6c931f500e6d01e">follow_targets</a>(session, &amp;volume_id, &amp;targets))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01414"></a>1414</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01415"></a>1415</span><span class="doxyLineContent"><span class="doxyHighlight">                exit_code = 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01416"></a>1416</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightKeywordFlow">break</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01417"></a>1417</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01418"></a>1418</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01419"></a>1419</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01420"></a>1420</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds = (float)(now_ms - started_ms) / 1000.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01421"></a>1421</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> showed_a_frame = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01422"></a>1422</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01423"></a>1423</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(index &lt; targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01424"></a>1424</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01425"></a>1425</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a> outcome = <a href="#ae59b46384009eed95d72d904c77ea9b7">render_next_frame</a>(&amp;targets.<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index], seconds);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01426"></a>1426</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(outcome == <a href="#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01427"></a>1427</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01428"></a>1428</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"Stopped streaming to "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01429"></a>1429</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(&amp;targets.<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01430"></a>1430</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01431"></a>1431</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(&amp;targets, index);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01432"></a>1432</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01433"></a>1433</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01434"></a>1434</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(outcome == <a href="#a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82">FRAME_SHOWN</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01435"></a>1435</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01436"></a>1436</span><span class="doxyLineContent"><span class="doxyHighlight">                showed_a_frame = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01437"></a>1437</span><span class="doxyLineContent"><span class="doxyHighlight">                ++frames_shown;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01438"></a>1438</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01439"></a>1439</span><span class="doxyLineContent"><span class="doxyHighlight">            ++index;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01440"></a>1440</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01441"></a>1441</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!showed_a_frame)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01442"></a>1442</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01443"></a>1443</span><span class="doxyLineContent"><span class="doxyHighlight">            Sleep(<a href="#a19a47c65f2c63ddba6c3642eac1689c4">IDLE_WAIT_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01444"></a>1444</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01445"></a>1445</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01446"></a>1446</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Submitted %zu frames.\n"</span><span class="doxyHighlight">, frames_shown);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01447"></a>1447</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_render_loop]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01448"></a>1448</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01449"></a>1449</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_teardown]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01450"></a>1450</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> &gt; 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01451"></a>1451</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01452"></a>1452</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(&amp;targets, targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> - 1);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01453"></a>1453</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01454"></a>1454</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Ends the subscription and waits for a running callback: peer_watch is not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01455"></a>1455</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * written after this returns. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01456"></a>1456</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01457"></a>1457</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01458"></a>1458</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01459"></a>1459</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [cpu_teardown]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01460"></a>1460</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
