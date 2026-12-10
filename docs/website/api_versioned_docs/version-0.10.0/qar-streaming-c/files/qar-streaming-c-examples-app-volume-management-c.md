---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - file

---

<div class="doxyPage">

# `app_volume_management.c` File

<p>Gets or creates an app volume, moves and resizes it while following its updates, reads its latest values, maps a room point into it, sets its gestures and world anchor, and lists the session's volumes. <a href="#details">More...</a></p>

## Included Headers

<div class="doxyIncludesList">#include "<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a>"
#include &lt;math.h&gt;
</div>

## Classes Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_latest] <a href="/api/qar-streaming-c/structs/latestvolumevalues/#details">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">struct</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_same_snapshot] <a href="/api/qar-streaming-c/structs/volumeupdatelog/#details">More...</a></p>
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
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> <a href="#a73b9d5c9c37799e6376de2e611251d21">LatestVolumeValues</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_latest] <a href="#a73b9d5c9c37799e6376de2e611251d21">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> <a href="#ab6c2b4f7d1728c02975ab49bd34cfe58">VolumeSnapshot</a></td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top">struct <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a> <a href="#aa67393dcf7b2bd776fbee8eec137b61b">VolumeUpdateLog</a></td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_same_snapshot] <a href="#aa67393dcf7b2bd776fbee8eec137b61b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa0cf4d416cc1d54b0ac619e28f2f3165">change_volume_and_follow_updates</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_change] <a href="#aa0cf4d416cc1d54b0ac619e28f2f3165">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a2b287282b06751b30c46774ae2cf3bd3">clear_world_anchor</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_list] <a href="#a2b287282b06751b30c46774ae2cf3bd3">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a124f1fc85efc6abedc98852beac77171">configure_gestures</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_room_to_app] <a href="#a124f1fc85efc6abedc98852beac77171">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a> (QarAppVolume **handles, size_t count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_list_helpers] <a href="#af590a06b81685e30049f1c275b0fc38b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa91e710b938273f1219cfade9ed20d73">geo_anchor_from_lat_lon</a> (double lat_deg, double lon_deg, double height_m)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_gestures] <a href="#aa91e710b938273f1219cfade9ed20d73">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#abff586fa4f1f804d0fa8caef128b6c3f">get_or_create_volume</a> (QarSession *session, QarAppVolumeId *out_volume_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_list_helpers] <a href="#abff586fa4f1f804d0fa8caef128b6c3f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#accd1bb4133381383f3aa612fe4924efb">is_inside_volume</a> (const QarAppVolumeSize *size, QarVector3 volume_point)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>True when a point in app volume space lies inside the cuboid. <a href="#accd1bb4133381383f3aa612fe4924efb">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static const char *</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aa1a29e04ee6a6061d2c2bd9566c885f1">lifetime_name</a> (QarAppVolumeLifetimeStatus lifetime)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_create] <a href="#aa1a29e04ee6a6061d2c2bd9566c885f1">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#acb29e47998646601c07a00198c6729b6">list_volumes</a> (QarSession *session)</td>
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
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aad0e86c47f57accdb104609723c49689">map_point_above_volume_center</a> (QarSession *session, const QarAppVolumeId *volume_id, float height_above_center)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Map the room point height_above_center meters above the volume's latest center into app content space, and test it against the box. <a href="#aad0e86c47f57accdb104609723c49689">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a07e8499b13587efaeb278538be0dcc8d">move_and_resize_volume</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_update_callback] <a href="#a07e8499b13587efaeb278538be0dcc8d">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#abaa315868ef39e17c16c56d1495bbe23">on_volume_update</a> (QarAppVolume *volume, void *user_state)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Runs on a library thread for every update of every volume. The handle belongs to the library and is valid during this call only: copy what you need, never destroy it. <a href="#abaa315868ef39e17c16c56d1495bbe23">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a1c8368d8951a07f40ee4604fda76c30e">print_latest_volume_values</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#abb18d15a810a3c63e6d001472795c274">print_listed_volume</a> (QarAppVolume *volume)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_world_anchor] <a href="#abb18d15a810a3c63e6d001472795c274">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a6cbc23f917e564acca6bc47480f162de">query_app_volume_handles</a> (QarSession *session, QarAppVolume ***out_handles, size_t *out_count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Fetch a handle for every volume the session knows (count, then fetch). On success the caller owns the handles: release them with destroy_app_volume_handles. <a href="#a6cbc23f917e564acca6bc47480f162de">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a> (QarSession *session, const QarAppVolumeId *volume_id, LatestVolumeValues *out_values)</td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a1e78b723c2b2b6b4ad92acec786b3280">read_volume_snapshot</a> (QarAppVolume *volume, VolumeSnapshot *out_snapshot)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Copy a volume's values out of a handle; returns the first failure. <a href="#a1e78b723c2b2b6b4ad92acec786b3280">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#afd3b6928958ab167e118b84e15711785">room_to_volume</a> (const QarPose *volume_pose, QarVector3 room_point)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Room space -&gt; app volume space. The volume pose is the cuboid center, so the result is relative to that center. <a href="#afd3b6928958ab167e118b84e15711785">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a153832beff30ac69c56193700ee25021">rotate_by_inverse</a> (QarQuaternion q, QarVector3 v)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_latest] <a href="#a153832beff30ac69c56193700ee25021">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static int</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ab5898432e807b5159f5b605ef58d0355">run_volume_steps</a> (QarSession *session)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_clear_world_anchor] <a href="#ab5898432e807b5159f5b605ef58d0355">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a7857fb298734bf736810f1430a943324">same_volume_id</a> (const QarAppVolumeId *first, const QarAppVolumeId *second)</td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#aef7a88a67d72305e2c563a2d6a7fbf04">same_volume_snapshot</a> (const VolumeSnapshot *first, const VolumeSnapshot *second)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>[app_same_snapshot] <a href="#aef7a88a67d72305e2c563a2d6a7fbf04">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ae395c6f40b2acec93e7b9aa9a6bc71df">set_world_anchor</a> (QarSession *session, const QarAppVolumeId *volume_id)</td>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#a39fd8a6c4b440b04779481b7f607253d">volume_to_app_content</a> (const QarPose *app_pose, float app_scale, QarVector3 volume_point)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>App volume space -&gt; app content space: undo the app pose (volume meters, unscaled), then divide by app_scale (room meters per app meter). <a href="#a39fd8a6c4b440b04779481b7f607253d">More...</a></p>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>&nbsp;&nbsp;&nbsp;"main.app-volume-management.examples.quaternar"</td>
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

<p>Gets or creates an app volume, moves and resizes it while following its updates, reads its latest values, maps a room point into it, sets its gestures and world anchor, and lists the session's volumes.</p>

<div class="doxySectionDef">

## Typedefs

### LatestVolumeValues {#a73b9d5c9c37799e6376de2e611251d21}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct LatestVolumeValues LatestVolumeValues</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[app_latest]</p>


<p>The values a peer currently knows for a volume.</p>


<p>Definition at line <a href="#l00723">723</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### VolumeSnapshot {#ab6c2b4f7d1728c02975ab49bd34cfe58}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct VolumeSnapshot VolumeSnapshot</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">




<p>The values of a volume update this program prints and compares.</p>


<p>Definition at line <a href="#l00496">496</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### VolumeUpdateLog {#aa67393dcf7b2bd776fbee8eec137b61b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef struct VolumeUpdateLog VolumeUpdateLog</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>[app_same_snapshot]</p>


<p>[app_update_callback] What the update callback shares with the main thread.</p>


<p>Definition at line <a href="#l00556">556</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Functions

### change\_volume\_and\_follow\_updates() {#aa0cf4d416cc1d54b0ac619e28f2f3165}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool change_volume_and_follow_updates (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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

<p>[app_change]</p>


<p>Subscribe to volume updates, move and resize the volume, print the updates, and end the subscription. Returns false when a call failed or no update arrived.</p>


<p>Definition at line <a href="#l00649">649</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### clear\_world\_anchor() {#a2b287282b06751b30c46774ae2cf3bd3}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool clear_world_anchor (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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

<p>[app_list]</p>


<p>[app_clear_world_anchor]</p>


<p>Definition at line <a href="#l01009">1009</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### configure\_gestures() {#a124f1fc85efc6abedc98852beac77171}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool configure_gestures (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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

<p>[app_room_to_app]</p>


<p>[app_gestures]</p>


<p>Definition at line <a href="#l00862">862</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### destroy\_app\_volume\_handles() {#af590a06b81685e30049f1c275b0fc38b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void destroy_app_volume_handles (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a> ** handles, size_t count)</td>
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

<p>[app_list_helpers]</p>


<p>Destroy the first count handles of a listing, then the array.</p>


<p>Definition at line <a href="#l00386">386</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### geo\_anchor\_from\_lat\_lon() {#aa91e710b938273f1219cfade9ed20d73}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarGeoAnchorFrame geo_anchor_from_lat_lon (double lat_deg, double lon_deg, double height_m)</td>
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

<p>[app_gestures]</p>


<p>[app_world_anchor]</p>


<p>Build an east/up/south anchor frame at a WGS84 latitude/longitude (degrees) and ellipsoid height (meters).</p>


<p>Definition at line <a href="#l00895">895</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### get\_or\_create\_volume() {#abff586fa4f1f804d0fa8caef128b6c3f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool get_or_create_volume (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * out_volume_id)</td>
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

<p>[app_list_helpers]</p>


<p>[app_create]</p>


<p>Definition at line <a href="#l00445">445</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### is\_inside\_volume() {#accd1bb4133381383f3aa612fe4924efb}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool is_inside_volume (const <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> * size, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</td>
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

<p>True when a point in app volume space lies inside the cuboid.</p>

<p>Definition at line <a href="#l00821">821</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### lifetime\_name() {#aa1a29e04ee6a6061d2c2bd9566c885f1}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">const char * lifetime_name (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a70b470a0c02bc58de619b41adf85dd0b">QarAppVolumeLifetimeStatus</a> lifetime)</td>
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

<p>[app_create]</p>

<p>Definition at line <a href="#l00476">476</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### list\_volumes() {#acb29e47998646601c07a00198c6729b6}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool list_volumes (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session)</td>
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



<p>Definition at line <a href="#l00988">988</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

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



<p>Definition at line <a href="#l01040">1040</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### map\_point\_above\_volume\_center() {#aad0e86c47f57accdb104609723c49689}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool map_point_above_volume_center (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id, float height_above_center)</td>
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

<p>Map the room point height_above_center meters above the volume's latest center into app content space, and test it against the box.</p>

<p>Definition at line <a href="#l00831">831</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### move\_and\_resize\_volume() {#a07e8499b13587efaeb278538be0dcc8d}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool move_and_resize_volume (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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

<p>[app_update_callback]</p>


<p>[app_change]</p>


<p>Definition at line <a href="#l00611">611</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### on\_volume\_update() {#abaa315868ef39e17c16c56d1495bbe23}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void on_volume_update (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a> * volume, void * user_state)</td>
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

<p>Runs on a library thread for every update of every volume. The handle belongs to the library and is valid during this call only: copy what you need, never destroy it.</p>

<p>Definition at line <a href="#l00562">562</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### print\_latest\_volume\_values() {#a1c8368d8951a07f40ee4604fda76c30e}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool print_latest_volume_values (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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



<p>Definition at line <a href="#l00753">753</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### print\_listed\_volume() {#abb18d15a810a3c63e6d001472795c274}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void print_listed_volume (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a> * volume)</td>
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

<p>[app_world_anchor]</p>


<p>[app_list]</p>


<p>Definition at line <a href="#l00940">940</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### query\_app\_volume\_handles() {#a6cbc23f917e564acca6bc47480f162de}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool query_app_volume_handles (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a> *** out_handles, size_t * out_count)</td>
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

<p>Fetch a handle for every volume the session knows (count, then fetch). On success the caller owns the handles: release them with destroy_app_volume_handles.</p>

<p>Definition at line <a href="#l00402">402</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### read\_latest\_volume\_values() {#a33705002a3e7f010e2e14144f0f0705b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool read_latest_volume_values (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id, <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> * out_values)</td>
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



<p>Definition at line <a href="#l00726">726</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### read\_volume\_snapshot() {#a1e78b723c2b2b6b4ad92acec786b3280}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult read_volume_snapshot (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a> * volume, <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> * out_snapshot)</td>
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

<p>Copy a volume's values out of a handle; returns the first failure.</p>

<p>Definition at line <a href="#l00500">500</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### room\_to\_volume() {#afd3b6928958ab167e118b84e15711785}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 room_to_volume (const <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> * volume_pose, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> room_point)</td>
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

<p>Room space -&gt; app volume space. The volume pose is the cuboid center, so the result is relative to that center.</p>

<p>Definition at line <a href="#l00798">798</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### rotate\_by\_inverse() {#a153832beff30ac69c56193700ee25021}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 rotate_by_inverse (<a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> q, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> v)</td>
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

<p>[app_latest]</p>


<p>[app_room_to_app]</p>


<p>Rotate v by the inverse of the unit quaternion q.</p>


<p>Definition at line <a href="#l00781">781</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### run\_volume\_steps() {#ab5898432e807b5159f5b605ef58d0355}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">int run_volume_steps (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session)</td>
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

<p>[app_clear_world_anchor]</p>

<p>Definition at line <a href="#l01019">1019</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### same\_volume\_id() {#a7857fb298734bf736810f1430a943324}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool same_volume_id (const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * first, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * second)</td>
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



<p>Definition at line <a href="#l00378">378</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### same\_volume\_snapshot() {#aef7a88a67d72305e2c563a2d6a7fbf04}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool same_volume_snapshot (const <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> * first, const <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> * second)</td>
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

<p>[app_same_snapshot]</p>


<p>Whether two updates show the same volume: poses, size and scale at the precision of example_same_pose, the lifetime exactly.</p>


<p>Definition at line <a href="#l00527">527</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### set\_world\_anchor() {#ae395c6f40b2acec93e7b9aa9a6bc71df}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool set_world_anchor (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> * volume_id)</td>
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



<p>Definition at line <a href="#l00928">928</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

### volume\_to\_app\_content() {#a39fd8a6c4b440b04779481b7f607253d}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarVector3 volume_to_app_content (const <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> * app_pose, float app_scale, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</td>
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

<p>App volume space -&gt; app content space: undo the app pose (volume meters, unscaled), then divide by app_scale (room meters per app meter).</p>

<p>Definition at line <a href="#l00810">810</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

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
<td class="doxyMemberName">#define APP_TAG&nbsp;&nbsp;&nbsp;"main.app-volume-management.examples.quaternar"</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">



<p>Definition at line <a href="#l00375">375</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c">app_volume_management.c</a>.</p>

</div>
</div>

</div>

## File Listing

The file content with the documentation metadata removed is:

<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00001"></a>1</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \file app_volume_management.c</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00002"></a>2</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  \brief Gets or creates an app volume, moves and resizes it while following</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00003"></a>3</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  its updates, reads its latest values, maps a room point into it, sets its</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00004"></a>4</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  gestures and world anchor, and lists the session's volumes.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00005"></a>5</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  \example app_volume_management.c</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00006"></a>6</span><span class="doxyLineContent"><span class="doxyHighlightComment"> */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00007"></a>7</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00008"></a>8</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The page holds tables and command lines wider than the column limit. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00009"></a>9</span><span class="doxyLineContent"><span class="doxyHighlightComment">// clang-format off</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00010"></a>10</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \page qar_c_tutorial_app_volumes App Volume Management</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00011"></a>11</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \tableofcontents</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00012"></a>12</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00013"></a>13</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_what What you build</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00014"></a>14</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00015"></a>15</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A small program that gets or creates an app volume, the named box in the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00016"></a>16</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * room that holds your rendered content. It moves and resizes the box, moves</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00017"></a>17</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * and shrinks your content inside it, and prints the distinct updates its</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00018"></a>18</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * subscription delivers. It then reads the volume's latest values, maps a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00019"></a>19</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * room-space point into your content, changes the gesture rules, publishes a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00020"></a>20</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * world anchor with the volume, lists every volume in the session and clears</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00021"></a>21</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the anchor again.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00022"></a>22</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00023"></a>23</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What you will learn:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00024"></a>24</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - how a volume's common name makes creation idempotent,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00025"></a>25</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - the two transforms: the box in the room, and your content in the box,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00026"></a>26</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - why you read the latest values instead of applying an update's values,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00027"></a>27</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - how a point in room space becomes a point in your content,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00028"></a>28</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - how to change the gesture rules and set a world anchor,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00029"></a>29</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - which handles you destroy, and in which order.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00030"></a>30</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00031"></a>31</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_before Before you start</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00032"></a>32</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00033"></a>33</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Windows**, with QAROS installed on the Hub machine. The program runs on</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00034"></a>34</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   the Hub machine. Joining as a local app starts the Hub when it is not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00035"></a>35</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   running.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00036"></a>36</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Joining.** The program joins the Hub as a local app: click **Allow** in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00037"></a>37</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   the QAROS approval prompt on the first run of the executable. Nothing is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00038"></a>38</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   stored, and later runs join without a prompt while the executable is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00039"></a>39</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   unchanged.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00040"></a>40</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **The examples built**, with the repository's CMake presets (MSVC).</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00041"></a>41</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - The \ref qar_c_tutorial_gui_panels tutorial explains subscriptions and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00042"></a>42</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   the rule for ending them in more detail. This tutorial uses the same</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00043"></a>43</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   pattern.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00044"></a>44</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00045"></a>45</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_run Run it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00046"></a>46</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00047"></a>47</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * From the repository root, in a Developer PowerShell for Visual Studio:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00048"></a>48</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00049"></a>49</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \code{.ps1}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00050"></a>50</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * cmake --preset x64-windows</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00051"></a>51</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * cmake --build --preset x64-windows-debug --target app_volume_management</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00052"></a>52</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * .\build\x64-windows\qar-streaming-c\examples\Debug\app_volume_management.exe</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00053"></a>53</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \endcode</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00054"></a>54</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00055"></a>55</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The program loads the runtime of the installed QAROS. To load another one,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00056"></a>56</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * such as a development build, add `--qaros-library=PATH` with the path of its</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00057"></a>57</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `qar-streaming-c.dll`. Any other argument prints the usage and exits with 1</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00058"></a>58</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00059"></a>59</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Expected output after the join messages (`&lt;...&gt;` stands for values of your</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00060"></a>60</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * own run; the library's own log lines are left out):</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00061"></a>61</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00062"></a>62</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \code{.txt}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00063"></a>63</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_get_or_create: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00064"></a>64</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * App volume id: &lt;16 hex bytes&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00065"></a>65</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_subscribe_updates: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00066"></a>66</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_pose: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00067"></a>67</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_size: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00068"></a>68</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_app_pose: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00069"></a>69</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_app_scale: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00070"></a>70</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Update: center(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;l&gt; x &lt;h&gt;) app position(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) app scale &lt;s&gt; lifetime=ACTIVE</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00071"></a>71</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Update: ...</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00072"></a>72</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_cancel_token_cancel: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00073"></a>73</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Received &lt;n&gt; updates of this volume, printed &lt;m&gt;: the others matched the update printed before them.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00074"></a>74</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Latest: center(0.00, 0.00, -1.50) size(0.80 x 0.8 x 0.80) app position(0.00, -0.25, 0.00) app scale 0.5</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00075"></a>75</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Room point (0.00, 0.25, -1.50) -&gt; app (0.00, 1.00, 0.00), inside the volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00076"></a>76</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_gesture_configuration: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00077"></a>77</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_change_app_world_anchor: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00078"></a>78</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - Volume id: &lt;16 hex bytes&gt; name='Tutorial Volume' center(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;l&gt; x &lt;h&gt;) anchored=yes</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00079"></a>79</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_clear_app_world_anchor: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00080"></a>80</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_library_destroy: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00081"></a>81</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \endcode</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00082"></a>82</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00083"></a>83</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Every run prints the same id: it derives from the common name, and the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00084"></a>84</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * program leaves the volume open. The `Latest:` and `Room point` lines show</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00085"></a>85</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the values the program set, unless a user or another peer changed the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00086"></a>86</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * volume meanwhile. The program renders nothing, so in the room the box stays</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00087"></a>87</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * empty.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00088"></a>88</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00089"></a>89</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * When no update of the volume arrives within 10 s of the changes, the line</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00090"></a>90</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `No update of the volume arrived within 10 s of the changes.` replaces the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00091"></a>91</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `Update:` lines, the steps after the `Received` line are left out, and the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00092"></a>92</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * program exits with 1</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00093"></a>93</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00094"></a>94</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The Hub delivers updates on its own schedule, reports your own changes back</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00095"></a>95</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * to you, repeats them, and can deliver them out of order: the last update can</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00096"></a>96</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * carry an app scale of 1 after you set 0.50, while the `Latest:` line</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00097"></a>97</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * reads 0.50. That is why the program prints only an update that differs from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00098"></a>98</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the last one it printed, and why it takes the current values from the latest</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00099"></a>99</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * getters, not from an update. When no update repeated another, the `Received`</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00100"></a>100</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * line ends after `printed &lt;m&gt;`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00101"></a>101</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00102"></a>102</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Exit codes: 0 when every step succeeded; 1 for an unknown argument, when a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00103"></a>103</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * call failed (the line before names it and its status), or when no update of</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00104"></a>104</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the volume arrived within 10 s of the changes; 2 when no runtime loaded; 3 to 7 for a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00105"></a>105</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * refused local-app join (the program prints what to do): 3 when it could</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00106"></a>106</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * not start or reach the Hub, 4 when the approval was denied, 5 when nobody</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00107"></a>107</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * answered in time, 6 when the program answering is not the installed QAROS,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00108"></a>108</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * 7 when the executable no longer matches its approval.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00109"></a>109</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00110"></a>110</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_walkthrough Walkthrough</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00111"></a>111</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00112"></a>112</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_session 1 Get a session</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00113"></a>113</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00114"></a>114</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A volume is shared session state: every peer sees the same box at the same</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00115"></a>115</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * place. The program gets its session with the helpers of `common.h`, as</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00116"></a>116</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_gui_panels does: it joins the Hub on this machine as a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00117"></a>117</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * local app with its own app tag.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00118"></a>118</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00119"></a>119</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_startup</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00120"></a>120</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00121"></a>121</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The \ref qar_c_tutorial_local_app_onboarding tutorial explains the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00122"></a>122</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * local-app join, its approval prompt and its app tag.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00123"></a>123</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00124"></a>124</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_create 2 Get or create the volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00125"></a>125</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00126"></a>126</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Like a panel, a volume is identified by a stable **common name**.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00127"></a>127</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_get_or_create() returns the volume with that name and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00128"></a>128</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * creates it the first time, so the call is safe on every start and a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00129"></a>129</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * restarted app finds its box again. The id derives from the name, and it is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00130"></a>130</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * what a render sender needs.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00131"></a>131</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00132"></a>132</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Volumes persist: a volume stays in the session after your program ends,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00133"></a>133</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * until someone closes it. So the call returns the existing volume of that</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00134"></a>134</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * common name, or a new one, and does not say which. Do not try to tell them</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00135"></a>135</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * apart by listing the volumes first: right after joining, the list may not</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00136"></a>136</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * hold every volume yet. Write your app so that both cases work.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00137"></a>137</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00138"></a>138</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_create</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00139"></a>139</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00140"></a>140</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - `pose` is the pose of the box's **center** in room space (a panel's pose</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00141"></a>141</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   is its top-edge midpoint).</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00142"></a>142</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - `size` is width (X), length (Z, the horizontal depth) and height (Y), in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00143"></a>143</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   meters. The box covers half of each extent on either side of the center.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00144"></a>144</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - `app_pose` and `app_scale`, left at their defaults here, place your</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00145"></a>145</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   content in the box (step 4).</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00146"></a>146</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00147"></a>147</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The init describes a new volume only: an existing volume keeps its own</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00148"></a>148</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * values. Change what must change with the calls of step 4 and step 8</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00149"></a>149</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00150"></a>150</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What can go wrong: the common name must be ASCII, and the runtime rejects</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00151"></a>151</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * any other. When the call fails, the program stops: every later call needs</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00152"></a>152</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the volume id.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00153"></a>153</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00154"></a>154</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_subscribe 3 Subscribe to volume updates</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00155"></a>155</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00156"></a>156</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Users grab and scale volumes with gestures, and other peers change them</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00157"></a>157</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * too. A subscription tells you when. qar_app_volumes_subscribe_updates()</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00158"></a>158</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * reports changes to **every** volume in the session; there is no per-volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00159"></a>159</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * form, so the callback skips other volumes by id.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00160"></a>160</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00161"></a>161</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The callback runs on a library thread. Its QarAppVolume handle belongs to</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00162"></a>162</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the library and is valid only during the call: read it with the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00163"></a>163</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `qar_app_volume_get_*` getters, copy what you need, and do not destroy it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00164"></a>164</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The callback shares the update log with the main thread, so a lock guards</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00165"></a>165</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00166"></a>166</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00167"></a>167</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_update_callback</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00168"></a>168</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00169"></a>169</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The callback prints an update only when it differs from the last one it</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00170"></a>170</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * printed. A repeat need not be equal to the bit: its floats can differ from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00171"></a>171</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the earlier report below any precision you print or see. So the program</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00172"></a>172</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * compares poses, size and scale with a tolerance, the precision it cares</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00173"></a>173</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * about, and the lifetime exactly:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00174"></a>174</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00175"></a>175</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_same_snapshot</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00176"></a>176</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00177"></a>177</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The tolerances are in `common.h`, shared with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00178"></a>178</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_gui_panels :</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00179"></a>179</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00180"></a>180</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet common.h example_same_pose</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00181"></a>181</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00182"></a>182</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_subscribe</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00183"></a>183</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00184"></a>184</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_change 4 Move and resize the box, then your content</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00185"></a>185</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00186"></a>186</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A volume has two transforms</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00187"></a>187</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * ([Coordinate Systems](/docs/developer-guide/coordinate-systems)):</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00188"></a>188</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **The box in the room:** qar_app_volumes_change_pose() and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00189"></a>189</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   qar_app_volumes_change_size(). Moving the box moves everything in it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00190"></a>190</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   Users usually do this by grabbing the volume.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00191"></a>191</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - **Your content in the box:** qar_app_volumes_change_app_pose() and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00192"></a>192</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   qar_app_volumes_change_app_scale(). They pan and zoom your content</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00193"></a>193</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   without your renderer changing anything.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00194"></a>194</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00195"></a>195</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_change</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00196"></a>196</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00197"></a>197</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Here the box moves half a meter further away and shrinks to a 0.8 m cube.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00198"></a>198</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `app_pose` is in volume meters and is not scaled: your content's origin</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00199"></a>199</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * sits 25 cm below the box's center. `app_scale` is room meters per app</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00200"></a>200</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * meter: at 0.5 your content appears at half size.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00201"></a>201</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00202"></a>202</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What can go wrong: `QAR_STATUS_APP_VOLUME_INVALID_ID` means no volume has</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00203"></a>203</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * that id, for example because it was closed. Call</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00204"></a>204</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_get_or_create() again if your app still needs it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00205"></a>205</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00206"></a>206</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_receive 5 Receive the updates, then end the subscription</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00207"></a>207</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00208"></a>208</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The program waits up to 10 s for the first update of its volume, then until</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00209"></a>209</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * no update of it has arrived for half a second, and then ends the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00210"></a>210</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * subscription. The Hub can take a few seconds to deliver the first update, so</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00211"></a>211</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * a quiet period alone could end before anything arrived. When no update comes</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00212"></a>212</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * within 10 s, the program says so, skips the remaining steps and exits with 1</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00213"></a>213</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The wait is `example_wait_for_updates` from `common.h`, which</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00214"></a>214</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \ref qar_c_tutorial_gui_panels shows.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00215"></a>215</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00216"></a>216</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_receive</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00217"></a>217</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00218"></a>218</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_end_subscription</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00219"></a>219</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00220"></a>220</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A real application does not wait for a quiet period: it handles updates in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00221"></a>221</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * its own loop. When qar_cancel_token_cancel() returns, no callback is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00222"></a>222</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * running and none starts, so the update log may be read without the lock</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00223"></a>223</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * and freed. Never end a subscription while holding a lock its callback</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00224"></a>224</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * takes: ending it waits for the running callback.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00225"></a>225</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00226"></a>226</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_latest 6 Read the latest values</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00227"></a>227</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00228"></a>228</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_latest</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00229"></a>229</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00230"></a>230</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The `qar_app_volume_get_latest_*` getters return the latest values this</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00231"></a>231</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * peer knows, including changes by other peers and by gestures. An update</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00232"></a>232</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * tells you that the volume changed, but its values can be older than the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00233"></a>233</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * latest ones. So on each update, read the getters again and apply what they</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00234"></a>234</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * return.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00235"></a>235</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00236"></a>236</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_point 7 Map a room-space point into your content</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00237"></a>237</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00238"></a>238</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Gesture points already arrive in app content space. A point you hold only in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00239"></a>239</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * room space, such as a GUI panel's position or a device pose, takes two</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00240"></a>240</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * steps: room to app volume space through the volume pose, whose position is</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00241"></a>241</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the box's **center**, then app volume space to app content space through</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00242"></a>242</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * the app pose and app scale. The test whether the point is inside the box</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00243"></a>243</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * happens in app volume space, against half the extents.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00244"></a>244</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00245"></a>245</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_room_to_app</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00246"></a>246</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00247"></a>247</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The program maps the point 25 cm above the box's center. With the values of</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00248"></a>248</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * step 4 it lands at (0, 1, 0) in your content: 50 cm above your content's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00249"></a>249</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * origin in the volume, which at app scale 0.5 is one app meter.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00250"></a>250</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00251"></a>251</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_gestures 8 Change the gesture rules</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00252"></a>252</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00253"></a>253</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The gesture rules decide what a user's hands do to your content. Start from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00254"></a>254</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volume_gesture_configuration_default(), which mirrors what a volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00255"></a>255</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * created without a configuration gets: two-hand distance to app scale,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00256"></a>256</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * one-hand drag to app pose (rotation off), hover, click. Rules are in</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00257"></a>257</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * descending priority. Change a rule in place, then replace the volume's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00258"></a>258</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * default mode with qar_app_volumes_change_gesture_configuration().</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00259"></a>259</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00260"></a>260</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_gestures</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00261"></a>261</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00262"></a>262</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What can go wrong: `QAR_STATUS_APP_VOLUME_GESTURE_CONFIGURATION_INVALID`</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00263"></a>263</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * means a rule could never work, and the volume keeps its previous rules.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00264"></a>264</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00265"></a>265</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_anchor 9 Publish a world anchor</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00266"></a>266</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00267"></a>267</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A world anchor is geographic reference metadata the volume carries: an</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00268"></a>268</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Earth-fixed frame in ECEF WGS84 meters with unit axes. The SDK stores and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00269"></a>269</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * replicates it; it does not move the volume, change the app pose or scale, or</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00270"></a>270</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * transform render poses. Applications that read it apply their own mapping.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00271"></a>271</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * Here the frame's +X points east, +Y up and +Z south of a latitude and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00272"></a>272</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * longitude, which keeps it right-handed.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00273"></a>273</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00274"></a>274</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_world_anchor</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00275"></a>275</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00276"></a>276</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The latitude, longitude and height are an example: use the place your</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00277"></a>277</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * content belongs to. The anchor stays with the volume, for every peer, until</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00278"></a>278</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * someone clears it. The listing of step 10 shows whether a volume has an</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00279"></a>279</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * anchor, and step 11 clears it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00280"></a>280</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00281"></a>281</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * What can go wrong: `QAR_STATUS_ARGUMENT_NOT_SUPPORTED` means the frame's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00282"></a>282</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * handedness is `QAR_HANDEDNESS_UNSPECIFIED`.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00283"></a>283</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00284"></a>284</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_list 10 List the volumes</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00285"></a>285</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00286"></a>286</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_list</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00287"></a>287</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00288"></a>288</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The listing uses the count-then-fetch pattern: ask for the count, allocate</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00289"></a>289</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * that many handles, fetch them. You own each handle the fetch returns and</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00290"></a>290</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * destroy it when done. A fetch that returns an error may still have written</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00291"></a>291</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * some handles: destroy those too.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00292"></a>292</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00293"></a>293</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_list_helpers</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00294"></a>294</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00295"></a>295</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The listing is a snapshot of every volume the session knows. It can be</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00296"></a>296</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * stale the moment it returns: use it at startup or for display, and the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00297"></a>297</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * subscription to follow changes.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00298"></a>298</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00299"></a>299</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The program leaves its volume open, so the next run reuses it.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00300"></a>300</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_app_volumes_close_volume() would retire it for every peer.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00301"></a>301</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00302"></a>302</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \subsection app_volume_clear_anchor 11 Clear the anchor</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00303"></a>303</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00304"></a>304</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \snippet app_volume_management.c app_clear_world_anchor</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00305"></a>305</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00306"></a>306</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * The volume is shared and stays after the program ends, so the example anchor</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00307"></a>307</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * would stay too, for every peer. qar_app_volumes_clear_app_world_anchor()</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00308"></a>308</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * removes it. Clear an anchor of your own only when it no longer applies.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00309"></a>309</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00310"></a>310</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_rendering Using the volume for rendering</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00311"></a>311</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00312"></a>312</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * A render sender streams your frames into a volume: point</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00313"></a>313</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QarRenderSenderInit::app_volume_id` at the volume's id when you create the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00314"></a>314</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * sender</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00315"></a>315</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * (\ref qar_c_tutorial_cpu_rendering). The volume also defines the space the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00316"></a>316</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * sender hands you poses in, app content space, under the volume's current</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00317"></a>317</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `app_pose` and `app_scale`. While the volume does not resolve where the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00318"></a>318</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * stream is received, beginning a frame fails with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00319"></a>319</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * `QAR_STATUS_RENDERING_PRODUCER_APP_VOLUME_UNRESOLVED`. That is normal</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00320"></a>320</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * control flow: keep the sender and try again. A volume you closed never</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00321"></a>321</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * resolves again; create it anew with qar_app_volumes_get_or_create().</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00322"></a>322</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00323"></a>323</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_ownership Ownership and teardown in C</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00324"></a>324</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00325"></a>325</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Value | Who owns it | How it ends |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00326"></a>326</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | --- | --- | --- |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00327"></a>327</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QarRuntime*`, `QarSession*` | you | qar_session_handle_destroy(), then qar_runtime_handle_destroy(), then `example_unload_library` (qar_library_destroy() and the unload) |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00328"></a>328</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QarCancelToken*` | you | qar_cancel_token_cancel() ends the subscription; qar_cancel_token_handle_destroy() frees the token and also ends it |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00329"></a>329</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | the update log (`user_state`) | you | free it only after the subscription has ended |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00330"></a>330</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QarAppVolume*` in the callback | the library | valid during the call only; never destroy it |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00331"></a>331</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QarAppVolume*` from qar_query_app_volumes() | you | qar_app_volume_handle_destroy(), then free the array |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00332"></a>332</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `QarAppVolumeId` | a plain value | names the volume; not a handle, nothing to free |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00333"></a>333</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | the volume itself | the session, shared by every peer | qar_app_volumes_close_volume(); destroying your session does not close it |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00334"></a>334</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00335"></a>335</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * qar_session_handle_destroy() and qar_library_destroy() also end every</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00336"></a>336</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * subscription still running. Do not destroy the session or the library from</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00337"></a>337</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * a callback.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00338"></a>338</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00339"></a>339</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_troubleshooting Troubleshooting</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00340"></a>340</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00341"></a>341</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Symptom | Cause | What to do |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00342"></a>342</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | --- | --- | --- |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00343"></a>343</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `Could not start or reach QAROS on this machine. Start QAROS from the Start menu, then start this app again.`, exit code 3 | The local-app join could neither start the Hub nor reach it | Start QAROS from the Start menu and run again |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00344"></a>344</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Exit code 4 or 5 after `Joining the QAROS Hub on this machine as a local app` | The approval prompt was denied, closed or not answered within 120 s | Run again and click **Allow** |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00345"></a>345</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | The box already has another app's content or values on the first run of your own app | A volume with that common name already exists in the session, and get-or-create returned it | Expected: volumes persist. Pick a common name scoped to your app |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00346"></a>346</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `ERROR (code=325)` from a call or getter: `QAR_STATUS_APP_VOLUME_INVALID_ID` | The volume was closed, possibly by another peer | qar_app_volumes_get_or_create() again |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00347"></a>347</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `Latest:` values differ from what you set | A user or another peer moved or scaled the volume | Expected: apply the latest values, not your own copy |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00348"></a>348</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | The last `Update:` line differs from `Latest:` | Updates arrive repeated and out of order | Read the latest getters after each update |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00349"></a>349</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | Your content appears at the wrong size or offset | `app_pose` or `app_scale` set by a gesture or another peer | Read qar_app_volume_get_latest_app_pose() and qar_app_volume_get_latest_app_scale() again after each update |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00350"></a>350</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `Volume values not available` | The latest getters failed for this volume | Check the status in the line before; get or create the volume again |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00351"></a>351</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `No update of the volume arrived within 10 s of the changes.`, exit code 1 | The Hub delivered no update of the volume within 10 s after the changes | Check that the Hub is still running and run again. In your app, read updates as they come instead of waiting for them a fixed time |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00352"></a>352</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | The program hangs while ending the subscription | A callback is waiting for a lock the ending thread holds | Release the lock before qar_cancel_token_cancel() |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00353"></a>353</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * | `No QAROS runtime loaded` | The default lookup found no runtime | Install QAROS, fix or unset `QAR_INSTANCE`, or pass `--qaros-library=PATH` |</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00354"></a>354</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00355"></a>355</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * \section app_volume_next Next</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00356"></a>356</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00357"></a>357</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - \ref qar_c_tutorial_cpu_rendering : render into the volume.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00358"></a>358</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - [App Volumes and Gestures](/docs/developer-guide/app-volumes): gesture</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00359"></a>359</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   events, the editing lock and other ways peers coordinate on a volume.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00360"></a>360</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - [Coordinate Systems](/docs/developer-guide/coordinate-systems): every</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00361"></a>361</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   space in one place.</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00362"></a>362</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * - The same program in Rust:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00363"></a>363</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *   [App Volumes](/docs/developer-guide/tutorials/rust/app-volumes).</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00364"></a>364</span><span class="doxyLineContent"><span class="doxyHighlightComment"> */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00365"></a>365</span><span class="doxyLineContent"><span class="doxyHighlightComment">// clang-format on</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00366"></a>366</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00367"></a>367</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#include "<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a>"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00368"></a>368</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00369"></a>369</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#include &lt;math.h&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00370"></a>370</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00371"></a>371</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#af720efda6e2714bd1d8a447ba7243b08">QAR_IMPLEMENT_DYNAMIC_LOADING</a>()</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00372"></a>372</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00373"></a>373</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The app tag the Hub remembers this program's peer id by: printable ASCII,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00374"></a>374</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * constant across versions. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00375"></a>375</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define APP_TAG "main.app-volume-management.examples.quaternar"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00376"></a>376</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00377"></a>377</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00378"></a>378</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a7857fb298734bf736810f1430a943324">same_volume_id</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* first, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* second)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00379"></a>379</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00380"></a>380</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> memcmp(first-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumeid/#a42729c99b572ee8e41cdc7e7a7ddd932">data</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumeid/#a42729c99b572ee8e41cdc7e7a7ddd932">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>) == 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00381"></a>381</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00382"></a>382</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00383"></a>383</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_list_helpers]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00384"></a>384</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Destroy the first count handles of a listing, then the array. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00385"></a>385</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00386"></a>386</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** handles, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00387"></a>387</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00388"></a>388</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00389"></a>389</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00390"></a>390</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(handles[i] != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00391"></a>391</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00392"></a>392</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf7c6b09bc22d0cc36286a4c96f08fdff">qar_app_volume_handle_destroy</a>(handles[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00393"></a>393</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00394"></a>394</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00395"></a>395</span><span class="doxyLineContent"><span class="doxyHighlight">    free(handles);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00396"></a>396</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00397"></a>397</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00398"></a>398</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Fetch a handle for every volume the session knows (count, then</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00399"></a>399</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  fetch). On success the caller owns the handles: release them with</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00400"></a>400</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  destroy_app_volume_handles. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00401"></a>401</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00402"></a>402</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a6cbc23f917e564acca6bc47480f162de">query_app_volume_handles</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>*** out_handles, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* out_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00403"></a>403</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00404"></a>404</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_handles = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00405"></a>405</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00406"></a>406</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00407"></a>407</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00408"></a>408</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_query_app_volumes_count"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gadf709eb3fd8918f941eb4759fbfb9f4b">qar_query_app_volumes_count</a>(session, &amp;capacity)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00409"></a>409</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00410"></a>410</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00411"></a>411</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00412"></a>412</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00413"></a>413</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(capacity == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00414"></a>414</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00415"></a>415</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00416"></a>416</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00417"></a>417</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00418"></a>418</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** handles = (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>**)calloc(capacity, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>*));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00419"></a>419</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(handles == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00420"></a>420</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00421"></a>421</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Out of memory listing %zu app volumes.\n"</span><span class="doxyHighlight">, capacity);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00422"></a>422</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00423"></a>423</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00424"></a>424</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A volume closed between the two calls makes written smaller than</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00425"></a>425</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * capacity; one added meanwhile waits for the next listing. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00426"></a>426</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00427"></a>427</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00428"></a>428</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_query_app_volumes"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga93710b7daad904b3307807ed2eb9f6a8">qar_query_app_volumes</a>(session, handles, capacity, &amp;written)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00429"></a>429</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00430"></a>430</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> owned = written &lt; capacity ? written : capacity;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00431"></a>431</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!listed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00432"></a>432</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00433"></a>433</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* A failed query may still have written some handles: destroy those too. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00434"></a>434</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(handles, owned);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00435"></a>435</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00436"></a>436</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00437"></a>437</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_handles = handles;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00438"></a>438</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = owned;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00439"></a>439</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00440"></a>440</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00441"></a>441</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_list_helpers]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00442"></a>442</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00443"></a>443</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_create]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00444"></a>444</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00445"></a>445</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#abff586fa4f1f804d0fa8caef128b6c3f">get_or_create_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* out_volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00446"></a>446</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00447"></a>447</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeinit">QarAppVolumeInit</a> volume_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafda139e7c1a2424c1c58ebe3c07aa1ba">qar_app_volume_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00448"></a>448</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The identity: stable, ASCII, scoped to your app. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00449"></a>449</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbd20eb46c7e9ef54b656102529b3b0c">common_name</a> = </span><span class="doxyHighlightStringLiteral">"tutorial-volume.examples.qaros"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00450"></a>450</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbb5e07d43c6c4458acfb4c7a20220bf">display_name</a> = </span><span class="doxyHighlightStringLiteral">"Tutorial Volume"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00451"></a>451</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00452"></a>452</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00453"></a>453</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00454"></a>454</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00455"></a>455</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00456"></a>456</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00457"></a>457</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00458"></a>458</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Returns the existing volume of this common name, or a new one; the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00459"></a>459</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * result does not say which. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00460"></a>460</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00461"></a>461</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00462"></a>462</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_get_or_create"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00463"></a>463</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a>(session, &amp;volume_init, out_volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00464"></a>464</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00465"></a>465</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00466"></a>466</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00467"></a>467</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00468"></a>468</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"App volume id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00469"></a>469</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(out_volume_id-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumeid/#a42729c99b572ee8e41cdc7e7a7ddd932">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00470"></a>470</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00471"></a>471</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00472"></a>472</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00473"></a>473</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_create]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00474"></a>474</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00475"></a>475</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">*</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00476"></a>476</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aa1a29e04ee6a6061d2c2bd9566c885f1">lifetime_name</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a70b470a0c02bc58de619b41adf85dd0b">QarAppVolumeLifetimeStatus</a> lifetime)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00477"></a>477</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00478"></a>478</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">switch</span><span class="doxyHighlight">(lifetime)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00479"></a>479</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00480"></a>480</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">case</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a70b470a0c02bc58de619b41adf85dd0ba418b307726eb32307396d05adfabce49">QAR_APP_VOLUME_ACTIVE</a>:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00481"></a>481</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightStringLiteral">"ACTIVE"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00482"></a>482</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">case</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a70b470a0c02bc58de619b41adf85dd0ba9dceb3657f90a878a00b3b781b7f7c56">QAR_APP_VOLUME_CLOSED</a>:</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00483"></a>483</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightStringLiteral">"CLOSED"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00484"></a>484</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00485"></a>485</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightStringLiteral">"UNKNOWN"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00486"></a>486</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00487"></a>487</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00488"></a>488</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** The values of a volume update this program prints and compares. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00489"></a><a href="/api/qar-streaming-c/structs/volumesnapshot">489</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00490"></a>490</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00491"></a>491</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00492"></a>492</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> <a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00493"></a>493</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00494"></a>494</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00495"></a>495</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a70b470a0c02bc58de619b41adf85dd0b">QarAppVolumeLifetimeStatus</a> <a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00496"></a>496</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00497"></a>497</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00498"></a>498</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Copy a volume's values out of a handle; returns the first failure. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00499"></a>499</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00500"></a>500</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a1e78b723c2b2b6b4ad92acec786b3280">read_volume_snapshot</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>* volume, <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>* out_snapshot)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00501"></a>501</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00502"></a>502</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(out_snapshot, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(*out_snapshot));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00503"></a>503</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0b2414ac9f19997acac1e9ba039b6afc">qar_app_volume_get_pose</a>(volume, &amp;out_snapshot-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00504"></a>504</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00505"></a>505</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00506"></a>506</span><span class="doxyLineContent"><span class="doxyHighlight">        result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga96545524dc43b5038573f31a963694df">qar_app_volume_get_size</a>(volume, &amp;out_snapshot-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00507"></a>507</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00508"></a>508</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00509"></a>509</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00510"></a>510</span><span class="doxyLineContent"><span class="doxyHighlight">        result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga3fc609ca21893d773e27d9fa2e4e0e34">qar_app_volume_get_app_pose</a>(volume, &amp;out_snapshot-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00511"></a>511</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00512"></a>512</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00513"></a>513</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00514"></a>514</span><span class="doxyLineContent"><span class="doxyHighlight">        result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gab1076b6070e5c652d8659e9adfd98db0">qar_app_volume_get_app_scale</a>(volume, &amp;out_snapshot-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00515"></a>515</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00516"></a>516</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00517"></a>517</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00518"></a>518</span><span class="doxyLineContent"><span class="doxyHighlight">        result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaa57bb480cd560ecfb95d190b866cec34">qar_app_volume_get_lifetime_status</a>(volume, &amp;out_snapshot-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00519"></a>519</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00520"></a>520</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> result;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00521"></a>521</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00522"></a>522</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00523"></a>523</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_same_snapshot]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00524"></a>524</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Whether two updates show the same volume: poses, size and scale at</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00525"></a>525</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  the precision of example_same_pose, the lifetime exactly. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00526"></a>526</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00527"></a>527</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aef7a88a67d72305e2c563a2d6a7fbf04">same_volume_snapshot</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>* first, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>* second)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00528"></a>528</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00529"></a>529</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(&amp;first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>, &amp;second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00530"></a>530</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00531"></a>531</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00532"></a>532</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00533"></a>533</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00534"></a>534</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00535"></a>535</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00536"></a>536</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00537"></a>537</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00538"></a>538</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00539"></a>539</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(&amp;first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>, &amp;second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00540"></a>540</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a66ccbad942b7d0ab302761980faf982e">EXAMPLE_SAME_FACTOR</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00541"></a>541</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a> == second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00542"></a>542</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00543"></a>543</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_same_snapshot]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00544"></a>544</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00545"></a>545</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_update_callback]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00546"></a>546</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** What the update callback shares with the main thread. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00547"></a><a href="/api/qar-streaming-c/structs/volumeupdatelog">547</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00548"></a>548</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00549"></a>549</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Set before subscribing and never changed: read without the lock. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00550"></a>550</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00551"></a>551</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00552"></a>552</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00553"></a>553</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00554"></a>554</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00555"></a>555</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00556"></a>556</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00557"></a>557</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00558"></a>558</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Runs on a library thread for every update of every volume. The</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00559"></a>559</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  handle belongs to the library and is valid during this call only: copy</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00560"></a>560</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  what you need, never destroy it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00561"></a>561</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00562"></a>562</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#abaa315868ef39e17c16c56d1495bbe23">on_volume_update</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>* volume, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00563"></a>563</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00564"></a>564</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>* update_log = (<a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00565"></a>565</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00566"></a>566</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf404764ed9c2c6186ee524be5b10cf0d">qar_app_volume_get_id</a>(volume, &amp;volume_id))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00567"></a>567</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="#a7857fb298734bf736810f1430a943324">same_volume_id</a>(&amp;volume_id, &amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00568"></a>568</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00569"></a>569</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00570"></a>570</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00571"></a>571</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00572"></a>572</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="#a1e78b723c2b2b6b4ad92acec786b3280">read_volume_snapshot</a>(volume, &amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00573"></a>573</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00574"></a>574</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6cdbeca42ee02834a8637468a92d7030">example_lock_acquire</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00575"></a>575</span><span class="doxyLineContent"><span class="doxyHighlight">    update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00576"></a>576</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00577"></a>577</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00578"></a>578</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading an app volume update"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00579"></a>579</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00580"></a>580</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00581"></a>581</span><span class="doxyLineContent"><span class="doxyHighlight">        !update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a> || !<a href="#aef7a88a67d72305e2c563a2d6a7fbf04">same_volume_snapshot</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a>, &amp;snapshot)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00582"></a>582</span><span class="doxyLineContent"><span class="doxyHighlight">    )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00583"></a>583</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00584"></a>584</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* The Hub repeats updates; print only one that differs from the last</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00585"></a>585</span><span class="doxyLineContent"><span class="doxyHighlightComment">         * one printed. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00586"></a>586</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a> = snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00587"></a>587</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00588"></a>588</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00589"></a>589</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00590"></a>590</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"Update: center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) app position(%.2f, "</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00591"></a>591</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"%.2f, %.2f) app scale %.2f lifetime=%s\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00592"></a>592</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00593"></a>593</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00594"></a>594</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00595"></a>595</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00596"></a>596</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00597"></a>597</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00598"></a>598</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00599"></a>599</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00600"></a>600</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00601"></a>601</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00602"></a>602</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="#aa1a29e04ee6a6061d2c2bd9566c885f1">lifetime_name</a>(snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00603"></a>603</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00604"></a>604</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00605"></a>605</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af46bf5e499f8a6908a9b5305d5a824f6">example_lock_release</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00606"></a>606</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00607"></a>607</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_update_callback]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00608"></a>608</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00609"></a>609</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_change]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00610"></a>610</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00611"></a>611</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a07e8499b13587efaeb278538be0dcc8d">move_and_resize_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00612"></a>612</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00613"></a>613</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The box in the room: half a meter further away, a 0.8 m cube. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00614"></a>614</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> volume_pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00615"></a>615</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00616"></a>616</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> volume_size = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00617"></a>617</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00618"></a>618</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00619"></a>619</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00620"></a>620</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00621"></a>621</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Your content in the box: origin 25 cm below the center, half size. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00622"></a>622</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> app_pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00623"></a>623</span><span class="doxyLineContent"><span class="doxyHighlight">    app_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = -0.25f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00624"></a>624</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> app_scale = 0.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00625"></a>625</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00626"></a>626</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00627"></a>627</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00628"></a>628</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0f57f76fe79b59f34ed4c4d2d2e2875d">qar_app_volumes_change_pose</a>(session, volume_id, &amp;volume_pose)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00629"></a>629</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00630"></a>630</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00631"></a>631</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_size"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00632"></a>632</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga13c4244a8b083c92d0b137a0e585c42f">qar_app_volumes_change_size</a>(session, volume_id, &amp;volume_size)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00633"></a>633</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00634"></a>634</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00635"></a>635</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00636"></a>636</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gab61a244bdab51ef38d6920aa9674f8b3">qar_app_volumes_change_app_pose</a>(session, volume_id, &amp;app_pose)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00637"></a>637</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00638"></a>638</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00639"></a>639</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_scale"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00640"></a>640</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga7585bf066d0d3a26353e92b696987fec">qar_app_volumes_change_app_scale</a>(session, volume_id, app_scale)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00641"></a>641</span><span class="doxyLineContent"><span class="doxyHighlight">           );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00642"></a>642</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00643"></a>643</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_change]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00644"></a>644</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00645"></a>645</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Subscribe to volume updates, move and resize the volume, print the</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00646"></a>646</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  updates, and end the subscription. Returns false when a call failed or no</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00647"></a>647</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  update arrived. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00648"></a>648</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00649"></a>649</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aa0cf4d416cc1d54b0ac619e28f2f3165">change_volume_and_follow_updates</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00650"></a>650</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00651"></a>651</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_subscribe]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00652"></a>652</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a> update_log;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00653"></a>653</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;update_log, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(update_log));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00654"></a>654</span><span class="doxyLineContent"><span class="doxyHighlight">    update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a> = *volume_id;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00655"></a>655</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af9389b8775cdb6c6eeda74a4355ef455">example_lock_init</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00656"></a>656</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00657"></a>657</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* subscription_token = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00658"></a>658</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00659"></a>659</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_create"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00660"></a>660</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00661"></a>661</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00662"></a>662</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00663"></a>663</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00664"></a>664</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00665"></a>665</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00666"></a>666</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_subscribe_updates"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00667"></a>667</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga688219c3c6d44076df53c1ee0a12f685">qar_app_volumes_subscribe_updates</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00668"></a>668</span><span class="doxyLineContent"><span class="doxyHighlight">               session, <a href="#abaa315868ef39e17c16c56d1495bbe23">on_volume_update</a>, &amp;update_log, subscription_token</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00669"></a>669</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00670"></a>670</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00671"></a>671</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00672"></a>672</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00673"></a>673</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00674"></a>674</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00675"></a>675</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00676"></a>676</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_subscribe]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00677"></a>677</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00678"></a>678</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_receive]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00679"></a>679</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> changed = <a href="#a07e8499b13587efaeb278538be0dcc8d">move_and_resize_volume</a>(session, volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00680"></a>680</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> updated = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00681"></a>681</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(changed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00682"></a>682</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00683"></a>683</span><span class="doxyLineContent"><span class="doxyHighlight">        updated = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aa2da33e1a3eab3b1e7d98c0e6a47fc51">example_wait_for_updates</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>, &amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00684"></a>684</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!updated)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00685"></a>685</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00686"></a>686</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00687"></a>687</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightStringLiteral">"No update of the volume arrived within %u s of the changes.\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00688"></a>688</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a48e126c15e3173dbb963824cc1e9b365">EXAMPLE_FIRST_UPDATE_TIMEOUT_MS</a> / 1000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00689"></a>689</span><span class="doxyLineContent"><span class="doxyHighlight">            );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00690"></a>690</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00691"></a>691</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00692"></a>692</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_receive]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00693"></a>693</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00694"></a>694</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_end_subscription]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00695"></a>695</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Once this returns, no callback runs and none starts: the log is ours. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00696"></a>696</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> cancelled = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00697"></a>697</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_cancel"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel</a>(subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00698"></a>698</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00699"></a>699</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00700"></a>700</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00701"></a>701</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Received %u updates of this volume, printed %u"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00702"></a>702</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00703"></a>703</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00704"></a>704</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00705"></a>705</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a> &lt; update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00706"></a>706</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00707"></a>707</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">": the others matched the update printed before them"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00708"></a>708</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00709"></a>709</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">".\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00710"></a>710</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00711"></a>711</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_end_subscription]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00712"></a>712</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> changed &amp;&amp; updated &amp;&amp; cancelled;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00713"></a>713</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00714"></a>714</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00715"></a>715</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_latest]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00716"></a>716</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** The values a peer currently knows for a volume. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00717"></a><a href="/api/qar-streaming-c/structs/latestvolumevalues">717</a></span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00718"></a>718</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00719"></a>719</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00720"></a>720</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00721"></a>721</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00722"></a>722</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00723"></a>723</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00724"></a>724</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00725"></a>725</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00726"></a>726</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00727"></a>727</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a>* out_values</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00728"></a>728</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00729"></a>729</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00730"></a>730</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00731"></a>731</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00732"></a>732</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00733"></a>733</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00734"></a>734</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00735"></a>735</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00736"></a>736</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4007afa654390fadd509d0ea6a19a704">qar_app_volume_get_latest_pose</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00737"></a>737</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00738"></a>738</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00739"></a>739</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_size"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00740"></a>740</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga28ed3ba4c12104298235fb4d0a614ba7">qar_app_volume_get_latest_size</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00741"></a>741</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00742"></a>742</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00743"></a>743</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_app_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00744"></a>744</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2ef27f79813e6b84c2447a280e8631b9">qar_app_volume_get_latest_app_pose</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00745"></a>745</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00746"></a>746</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00747"></a>747</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_app_scale"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00748"></a>748</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga3f442b19c3a356ef0cfdcb193afbaf3f">qar_app_volume_get_latest_app_scale</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00749"></a>749</span><span class="doxyLineContent"><span class="doxyHighlight">           );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00750"></a>750</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00751"></a>751</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00752"></a>752</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00753"></a>753</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a1c8368d8951a07f40ee4604fda76c30e">print_latest_volume_values</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00754"></a>754</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00755"></a>755</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> latest;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00756"></a>756</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(session, volume_id, &amp;latest))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00757"></a>757</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00758"></a>758</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00759"></a>759</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00760"></a>760</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00761"></a>761</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Latest: center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) app position(%.2f, %.2f, "</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00762"></a>762</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"%.2f) app scale %.2f\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00763"></a>763</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00764"></a>764</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00765"></a>765</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00766"></a>766</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00767"></a>767</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00768"></a>768</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00769"></a>769</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00770"></a>770</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00771"></a>771</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00772"></a>772</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00773"></a>773</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00774"></a>774</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00775"></a>775</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00776"></a>776</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_latest]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00777"></a>777</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00778"></a>778</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_room_to_app]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00779"></a>779</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Rotate v by the inverse of the unit quaternion q. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00780"></a>780</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00781"></a>781</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a153832beff30ac69c56193700ee25021">rotate_by_inverse</a>(<a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> q, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> v)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00782"></a>782</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00783"></a>783</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* v' = v + w t + u x t with u = -q.xyz and t = 2 (u x v) */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00784"></a>784</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ux = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, uy = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, uz = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00785"></a>785</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tx = 2.0f * (uy * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - uz * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00786"></a>786</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ty = 2.0f * (uz * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - ux * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00787"></a>787</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tz = 2.0f * (ux * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - uy * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00788"></a>788</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> r;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00789"></a>789</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * tx + (uy * tz - uz * ty);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00790"></a>790</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * ty + (uz * tx - ux * tz);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00791"></a>791</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * tz + (ux * ty - uy * tx);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00792"></a>792</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> r;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00793"></a>793</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00794"></a>794</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00795"></a>795</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Room space -&gt; app volume space. The volume pose is the cuboid</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00796"></a>796</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  center, so the result is relative to that center. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00797"></a>797</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00798"></a>798</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* volume_pose, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> room_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00799"></a>799</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00800"></a>800</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> d;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00801"></a>801</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00802"></a>802</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00803"></a>803</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00804"></a>804</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="#a153832beff30ac69c56193700ee25021">rotate_by_inverse</a>(volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>, d);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00805"></a>805</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00806"></a>806</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00807"></a>807</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief App volume space -&gt; app content space: undo the app pose (volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00808"></a>808</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  meters, unscaled), then divide by app_scale (room meters per app meter). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00809"></a>809</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00810"></a>810</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a39fd8a6c4b440b04779481b7f607253d">volume_to_app_content</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* app_pose, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> app_scale, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00811"></a>811</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00812"></a>812</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> app = <a href="#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(app_pose, volume_point);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00813"></a>813</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00814"></a>814</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00815"></a>815</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00816"></a>816</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> app;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00817"></a>817</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00818"></a>818</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00819"></a>819</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief True when a point in app volume space lies inside the cuboid. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00820"></a>820</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00821"></a>821</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#accd1bb4133381383f3aa612fe4924efb">is_inside_volume</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a>* size, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00822"></a>822</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00823"></a>823</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00824"></a>824</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00825"></a>825</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00826"></a>826</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00827"></a>827</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00828"></a>828</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Map the room point height_above_center meters above the volume's</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00829"></a>829</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  latest center into app content space, and test it against the box. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00830"></a>830</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00831"></a>831</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aad0e86c47f57accdb104609723c49689">map_point_above_volume_center</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00832"></a>832</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height_above_center</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00833"></a>833</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00834"></a>834</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00835"></a>835</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> latest;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00836"></a>836</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(session, volume_id, &amp;latest) || latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a> &lt;= 0.0f)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00837"></a>837</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00838"></a>838</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Volume values not available\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00839"></a>839</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00840"></a>840</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00841"></a>841</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00842"></a>842</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> room_point = latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00843"></a>843</span><span class="doxyLineContent"><span class="doxyHighlight">    room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> += height_above_center;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00844"></a>844</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> in_volume = <a href="#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>, room_point);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00845"></a>845</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> in_app = <a href="#a39fd8a6c4b440b04779481b7f607253d">volume_to_app_content</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>, latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>, in_volume);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00846"></a>846</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00847"></a>847</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Room point (%.2f, %.2f, %.2f) -&gt; app (%.2f, %.2f, %.2f), %s the volume\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00848"></a>848</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00849"></a>849</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00850"></a>850</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00851"></a>851</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00852"></a>852</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00853"></a>853</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00854"></a>854</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#accd1bb4133381383f3aa612fe4924efb">is_inside_volume</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>, in_volume) ? </span><span class="doxyHighlightStringLiteral">"inside"</span><span class="doxyHighlight"> : </span><span class="doxyHighlightStringLiteral">"outside"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00855"></a>855</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00856"></a>856</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00857"></a>857</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00858"></a>858</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_room_to_app]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00859"></a>859</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00860"></a>860</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_gestures]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00861"></a>861</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00862"></a>862</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a124f1fc85efc6abedc98852beac77171">configure_gestures</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00863"></a>863</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00864"></a>864</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration">QarAppVolumeGestureConfiguration</a> config = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5d98c4f156839988e58289352ad92e54">qar_app_volume_gesture_configuration_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00865"></a>865</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00866"></a>866</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; config.<a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration/#aa12974dee7186973a4a14c55924c3f80">mapping_rule_count</a>; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00867"></a>867</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00868"></a>868</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule">QarAppVolumeGestureMappingRule</a>* rule = &amp;config.<a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration/#a7f4e480e481659916ca69048c5ff7b29">mapping_rules</a>[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00869"></a>869</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a6f8e692a4f340124cace32367f1b5332">gesture_kind</a> == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a53f8af808cd6fba6e9ad4d03f44fcde5ace89dd2a2f2c43aa3976fcb1102ba0de">QAR_GESTURE_SINGLE_POINTER_6DOF</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00870"></a>870</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00871"></a>871</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* Finer one-hand drag (2 cm of hand -&gt; 1 cm of app), sliding</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00872"></a>872</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * along the floor plane and turning about the vertical axis. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00873"></a>873</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a5362d138eff6dac2759db8586e50b053">precision</a> = 2.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00874"></a>874</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a1bd34a84d2118fb56ab1b1312e8496ec">translation_axes</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6baf2765a32a1b8e89f63de400178ee1f61">QAR_APP_VOLUME_AXIS_X</a> | <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6bab4eff00066aca3d4a3e2ee2cc8192b4d">QAR_APP_VOLUME_AXIS_Z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00875"></a>875</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a750fe6b97955df4176c3aacc258ac94a">rotation_axes</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6bae3b51ca72ca91d36f67ffb54f2eaa477">QAR_APP_VOLUME_AXIS_Y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00876"></a>876</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00877"></a>877</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a6f8e692a4f340124cace32367f1b5332">gesture_kind</a> == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a53f8af808cd6fba6e9ad4d03f44fcde5a387d679cc458aa77afe1a2489aa345e5">QAR_GESTURE_CLICK</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00878"></a>878</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00879"></a>879</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* Clicks only count when the ray starts inside the box. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00880"></a>880</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a658858ff324dd6db51dbea89470ab647">enable_gestures_from_outside_of_volume</a> = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00881"></a>881</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00882"></a>882</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00883"></a>883</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00884"></a>884</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00885"></a>885</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_gesture_configuration"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00886"></a>886</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4b7168291f07557695fc83803face6f9">qar_app_volumes_change_gesture_configuration</a>(session, volume_id, &amp;config)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00887"></a>887</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00888"></a>888</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00889"></a>889</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_gestures]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00890"></a>890</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00891"></a>891</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_world_anchor]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00892"></a>892</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Build an east/up/south anchor frame at a WGS84 latitude/longitude</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00893"></a>893</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  (degrees) and ellipsoid height (meters). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00894"></a>894</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00895"></a>895</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#aa91e710b938273f1219cfade9ed20d73">geo_anchor_from_lat_lon</a>(</span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> lat_deg, </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> lon_deg, </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> height_m)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00896"></a>896</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00897"></a>897</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> a = 6378137.0;         </span><span class="doxyHighlightComment">/* WGS84 semi-major axis */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00898"></a>898</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> e2 = 6.69437999014e-3; </span><span class="doxyHighlightComment">/* WGS84 first eccentricity^2 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00899"></a>899</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> deg = 3.14159265358979323846 / 180.0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00900"></a>900</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> sin_lat = sin(lat_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00901"></a>901</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> cos_lat = cos(lat_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00902"></a>902</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> sin_lon = sin(lon_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00903"></a>903</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> cos_lon = cos(lon_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00904"></a>904</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> n = a / sqrt(1.0 - e2 * sin_lat * sin_lat);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00905"></a>905</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00906"></a>906</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a> frame;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00907"></a>907</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a43c18adb5621b95c0cbc64941320a87f">world_ref_system</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#af9dfeda9ad976140064a6370708147d4ad9893f8000f8b8bef7b9ed205c72a558">QAR_WORLD_REF_SYSTEM_ECEF_WGS84_METERS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00908"></a>908</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a7026969367ed48e782bb129445d12ce2">handedness</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a656e3047aa5a0e853fd3f9067e0664d6a850856f9b8ce9192c0a4a005473a9b02">QAR_HANDEDNESS_RIGHT</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00909"></a>909</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = (n + height_m) * cos_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00910"></a>910</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = (n + height_m) * cos_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00911"></a>911</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = (n * (1.0 - e2) + height_m) * sin_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00912"></a>912</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +X east */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00913"></a>913</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = -sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00914"></a>914</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00915"></a>915</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = 0.0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00916"></a>916</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +Y up */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00917"></a>917</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = cos_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00918"></a>918</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = cos_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00919"></a>919</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = sin_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00920"></a>920</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +Z south = east x up */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00921"></a>921</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = sin_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00922"></a>922</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = sin_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00923"></a>923</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = -cos_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00924"></a>924</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> frame;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00925"></a>925</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00926"></a>926</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00927"></a>927</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00928"></a>928</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ae395c6f40b2acec93e7b9aa9a6bc71df">set_world_anchor</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00929"></a>929</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00930"></a>930</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a> anchor = <a href="#aa91e710b938273f1219cfade9ed20d73">geo_anchor_from_lat_lon</a>(50.0870, 14.4208, 200.0);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00931"></a>931</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00932"></a>932</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_world_anchor"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00933"></a>933</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2831f7924d7aaf86b6c77279c4a3f748">qar_app_volumes_change_app_world_anchor</a>(session, volume_id, &amp;anchor)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00934"></a>934</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00935"></a>935</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00936"></a>936</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_world_anchor]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00937"></a>937</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00938"></a>938</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_list]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00939"></a>939</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00940"></a>940</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#abb18d15a810a3c63e6d001472795c274">print_listed_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>* volume)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00941"></a>941</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00942"></a>942</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight"> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00943"></a>943</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> name[<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a48c60e5b127e7195a52790c8cbcde601">QAR_MAX_STRING_LENGTH</a>] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00944"></a>944</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00945"></a>945</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> size = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00946"></a>946</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappworldanchor">QarAppWorldAnchor</a> world_anchor;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00947"></a>947</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;world_anchor, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(world_anchor));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00948"></a>948</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00949"></a>949</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf404764ed9c2c6186ee524be5b10cf0d">qar_app_volume_get_id</a>(volume, &amp;</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00950"></a>950</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00951"></a>951</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00952"></a>952</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf8c0c2d59ba67ee5edcea8c8556851c6">qar_app_volume_get_display_name</a>(volume, name, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(name));</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00953"></a>953</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00954"></a>954</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00955"></a>955</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00956"></a>956</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0b2414ac9f19997acac1e9ba039b6afc">qar_app_volume_get_pose</a>(volume, &amp;pose);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00957"></a>957</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00958"></a>958</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00959"></a>959</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00960"></a>960</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga96545524dc43b5038573f31a963694df">qar_app_volume_get_size</a>(volume, &amp;size);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00961"></a>961</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00962"></a>962</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00963"></a>963</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00964"></a>964</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf3e5a0be14fa7200ca037fef9ee4c66e">qar_app_volume_get_app_world_anchor</a>(volume, &amp;world_anchor);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00965"></a>965</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00966"></a>966</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00967"></a>967</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00968"></a>968</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading a listed app volume"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00969"></a>969</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00970"></a>970</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00971"></a>971</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00972"></a>972</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"- Volume id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00973"></a>973</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">.data, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00974"></a>974</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00975"></a>975</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">" name='%s' center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) anchored=%s\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00976"></a>976</span><span class="doxyLineContent"><span class="doxyHighlight">        name,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00977"></a>977</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00978"></a>978</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00979"></a>979</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00980"></a>980</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00981"></a>981</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00982"></a>982</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00983"></a>983</span><span class="doxyLineContent"><span class="doxyHighlight">        world_anchor.<a href="/api/qar-streaming-c/structs/qarappworldanchor/#a703f91f060f8803c94397fd3b868f181">has_anchor</a> ? </span><span class="doxyHighlightStringLiteral">"yes"</span><span class="doxyHighlight"> : </span><span class="doxyHighlightStringLiteral">"no"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00984"></a>984</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00985"></a>985</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00986"></a>986</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00987"></a>987</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00988"></a>988</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#acb29e47998646601c07a00198c6729b6">list_volumes</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00989"></a>989</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00990"></a>990</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** volumes = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00991"></a>991</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> volume_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00992"></a>992</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#a6cbc23f917e564acca6bc47480f162de">query_app_volume_handles</a>(session, &amp;volumes, &amp;volume_count))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00993"></a>993</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00994"></a>994</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00995"></a>995</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00996"></a>996</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; volume_count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00997"></a>997</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00998"></a>998</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="#abb18d15a810a3c63e6d001472795c274">print_listed_volume</a>(volumes[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l00999"></a>999</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01000"></a>1000</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(volumes, volume_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01001"></a>1001</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01002"></a>1002</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01003"></a>1003</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_list]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01004"></a>1004</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01005"></a>1005</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_clear_world_anchor]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01006"></a>1006</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The volume is shared and persistent: without this, the example pin would</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01007"></a>1007</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * stay on it for every peer after the program ends. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01008"></a>1008</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01009"></a>1009</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#a2b287282b06751b30c46774ae2cf3bd3">clear_world_anchor</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01010"></a>1010</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01011"></a>1011</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01012"></a>1012</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_clear_app_world_anchor"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01013"></a>1013</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaec59bb278f3aeb12dfe4d0b6061bfe57">qar_app_volumes_clear_app_world_anchor</a>(session, volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01014"></a>1014</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01015"></a>1015</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01016"></a>1016</span><span class="doxyLineContent"><span class="doxyHighlightComment">//! [app_clear_world_anchor]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01017"></a>1017</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01018"></a>1018</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01019"></a>1019</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="#ab5898432e807b5159f5b605ef58d0355">run_volume_steps</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01020"></a>1020</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01021"></a>1021</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> volume_id;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01022"></a>1022</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="#abff586fa4f1f804d0fa8caef128b6c3f">get_or_create_volume</a>(session, &amp;volume_id))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01023"></a>1023</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01024"></a>1024</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01025"></a>1025</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01026"></a>1026</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01027"></a>1027</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Every step runs only when the one before succeeded, except the clear: a</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01028"></a>1028</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * world anchor that was set is cleared even when the listing failed. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01029"></a>1029</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> anchored = <a href="#aa0cf4d416cc1d54b0ac619e28f2f3165">change_volume_and_follow_updates</a>(session, &amp;volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01030"></a>1030</span><span class="doxyLineContent"><span class="doxyHighlight">                          &amp;&amp; <a href="#a1c8368d8951a07f40ee4604fda76c30e">print_latest_volume_values</a>(session, &amp;volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01031"></a>1031</span><span class="doxyLineContent"><span class="doxyHighlight">                          &amp;&amp; <a href="#aad0e86c47f57accdb104609723c49689">map_point_above_volume_center</a>(session, &amp;volume_id, 0.25f)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01032"></a>1032</span><span class="doxyLineContent"><span class="doxyHighlight">                          &amp;&amp; <a href="#a124f1fc85efc6abedc98852beac77171">configure_gestures</a>(session, &amp;volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01033"></a>1033</span><span class="doxyLineContent"><span class="doxyHighlight">                          &amp;&amp; <a href="#ae395c6f40b2acec93e7b9aa9a6bc71df">set_world_anchor</a>(session, &amp;volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01034"></a>1034</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed = anchored &amp;&amp; <a href="#acb29e47998646601c07a00198c6729b6">list_volumes</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01035"></a>1035</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> cleared = anchored &amp;&amp; <a href="#a2b287282b06751b30c46774ae2cf3bd3">clear_world_anchor</a>(session, &amp;volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01036"></a>1036</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> listed &amp;&amp; cleared ? 0 : 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01037"></a>1037</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01038"></a>1038</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01039"></a>1039</span><span class="doxyLineContent"><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01040"></a>1040</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c/#a840291bc02cba5474a4cb46a9b9566fe">main</a>(</span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> argc, </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">** argv)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01041"></a>1041</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01042"></a>1042</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a7f97be48e9fcb951b3adbfc40c5ac652">example_print_as_it_happens</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01043"></a>1043</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_startup]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01044"></a>1044</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> known_flags[] = { </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01045"></a>1045</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a709950fc3af5137fbf8abebeba9047f2">example_arguments_are_known</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01046"></a>1046</span><span class="doxyLineContent"><span class="doxyHighlight">           argc,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01047"></a>1047</span><span class="doxyLineContent"><span class="doxyHighlight">           argv,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01048"></a>1048</span><span class="doxyLineContent"><span class="doxyHighlight">           known_flags,</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01049"></a>1049</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags[0]),</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01050"></a>1050</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"[--qaros-library=PATH]"</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01051"></a>1051</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01052"></a>1052</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01053"></a>1053</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01054"></a>1054</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01055"></a>1055</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* library_path = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a56a9747b6b05320fa0c881d9b69b44ad">example_library_path</a>(argc, argv);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01056"></a>1056</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01057"></a>1057</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ac13b248c81e8233cf85f809b74892fba">example_load_library</a>(library_path);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01058"></a>1058</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01059"></a>1059</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01060"></a>1060</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01061"></a>1061</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01062"></a>1062</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01063"></a>1063</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#abed0ac3734c7df75cf4636bc5631d306">example_create_runtime</a>(NULL, &amp;runtime))</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01064"></a>1064</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01065"></a>1065</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01066"></a>1066</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01067"></a>1067</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01068"></a>1068</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01069"></a>1069</span><span class="doxyLineContent"><span class="doxyHighlight">    exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(runtime, </span><span class="doxyHighlightStringLiteral">"App Volume Peer"</span><span class="doxyHighlight">, <a href="#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01070"></a>1070</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01071"></a>1071</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01072"></a>1072</span><span class="doxyLineContent"><span class="doxyHighlight">        exit_code = <a href="#ab5898432e807b5159f5b605ef58d0355">run_volume_steps</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01073"></a>1073</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01074"></a>1074</span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01075"></a>1075</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Children before parents: session, runtime, then the library. Destroying</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01076"></a>1076</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * the session leaves it; the volume stays in the Hub's session. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01077"></a>1077</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(session != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01078"></a>1078</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01079"></a>1079</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01080"></a>1080</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01081"></a>1081</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>(runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01082"></a>1082</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01083"></a>1083</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01084"></a>1084</span><span class="doxyLineContent"><span class="doxyHighlightComment">    //! [app_startup]</span></span></div>
<div class="doxyCodeLine"><span class="doxyLineNumber"><a id="l01085"></a>1085</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
