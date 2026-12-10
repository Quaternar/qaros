---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/groups/qar-c-peer
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - group

---

<div class="doxyPage">

# Peer Management



## Typedefs Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">void(* <a href="#ga21ece6cc236c3f8ba69ffa702b02cb81">qar_peer_update_callback_t</a>)(QarPeerSpec *handle, void *user_state)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Callback invoked when a peer spec changes. <a href="#ga21ece6cc236c3f8ba69ffa702b02cb81">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga134eea0b4354b3b44a1acfc2fb5bba41">qar_peer_spec_get_app_custom_peer_info</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get custom peer info string (application-defined). <a href="#ga134eea0b4354b3b44a1acfc2fb5bba41">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gaf8eb8e79b55a5aa82ac5a9cb51908609">qar_peer_spec_get_app_state</a> (QarPeerSpec *handle, QarAppState *out_state)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get application state for this peer. <a href="#gaf8eb8e79b55a5aa82ac5a9cb51908609">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga037f5fefac98d219d829a76a86138a87">qar_peer_spec_get_app_version</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get application version string. <a href="#ga037f5fefac98d219d829a76a86138a87">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga7b9db3a776d7f6cf7921b52398189e0f">qar_peer_spec_get_category</a> (QarPeerSpec *handle, QarDeviceCategory *out_category)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>What kind of device the peer is: a headset, a Visualizer, a camera, a desktop PC, ... <a href="#ga7b9db3a776d7f6cf7921b52398189e0f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gaa5f1966c830cd389fc59db7bf0c89045">qar_peer_spec_get_device_family</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The peer's device family: an open UTF-8 string ("MetaQuest", "HoloLens", "Metalens", "Headset", "Zed"), the fallback for a device id an application does not know. Empty when the peer has no family. <a href="#gaa5f1966c830cd389fc59db7bf0c89045">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga533858fb55efb756df4f8d1f33036d76">qar_peer_spec_get_device_id</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The peer's device id: an open UTF-8 string naming the exact device or app ("MetaQuest3", "HoloLens2", "Zed2i", "Visualizer", "DesktopWindows"). <a href="#ga533858fb55efb756df4f8d1f33036d76">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga81a84a0c0fb7e05bed0f911a7d859878">qar_peer_spec_get_device_name</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The human name of the peer's device ("Meta Quest 3"), for showing it to a user. Empty when nothing better than the id is known. <a href="#ga81a84a0c0fb7e05bed0f911a7d859878">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gadda6ee675dc92a57c40fa8056bae8bd5">qar_peer_spec_get_display_name</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get display name string into provided buffer. <a href="#gadda6ee675dc92a57c40fa8056bae8bd5">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gad6b5719db7ca585044a848adb524c9a5">qar_peer_spec_get_id</a> (QarPeerSpec *handle, QarPeerId *out_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get peer id from spec. <a href="#gad6b5719db7ca585044a848adb524c9a5">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence</a> (QarPeerSpec *handle, QarPeerPresence *out_presence)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Whether this peer is here: the value to pick targets by. <a href="#ga6ff0d117d8b8546e482b44d19f85253b">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gaadc92bf4db7367450cde95f415be2647">qar_peer_spec_get_role</a> (QarPeerSpec *handle, QarPeerRole *out_role)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>What the peer is in the streaming graph. <a href="#gaadc92bf4db7367450cde95f415be2647">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gae4d8aacb56cc485bf011e082537d215d">qar_peer_spec_get_room_tag</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get current room tag string. <a href="#gae4d8aacb56cc485bf011e082537d215d">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga48a2d8fd66d34104a05fcd4181102d26">qar_peer_spec_get_version_id</a> (QarPeerSpec *handle, char *out_buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get internal version id string. <a href="#ga48a2d8fd66d34104a05fcd4181102d26">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga49d9669e5f3c5ba0b106bf9d3af34955">qar_peer_spec_handle_destroy</a> (QarPeerSpec *handle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Destroy a peer spec handle. <a href="#ga49d9669e5f3c5ba0b106bf9d3af34955">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static bool</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga0219d0aaaeae5075f29650585ba99e9a">qar_peer_spec_handle_is_valid</a> (QarPeerSpec *handle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Check if a peer spec handle is valid. <a href="#ga0219d0aaaeae5075f29650585ba99e9a">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga68f7921fe6b6a8c3614a02efb168fcd3">qar_peer_spec_is_target_app</a> (QarPeerSpec *handle, bool *out_is_target_app)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Whether this peer is a target app: a device or viewer that shows rendered content (a headset's serving app, a visualizer or camera receiver). The same as <a href="#gaadc92bf4db7367450cde95f415be2647">qar_peer_spec_get_role()</a> returning QAR_PEER_ROLE_TARGET. <a href="#ga68f7921fe6b6a8c3614a02efb168fcd3">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gae4d60a12fcbf093437a8e925f9318b53">qar_peer_subscribe_updates</a> (QarSession *session, qar_peer_update_callback_t callback, void *user_state, QarCancelToken *token)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Subscribe for asynchronous peer spec updates. <a href="#gae4d60a12fcbf093437a8e925f9318b53">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga0deb5af1f9886a9b3a4457c396646b09">qar_peer_update_device_identity</a> (QarSession *session, const QarPeerDeviceIdentity *identity)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Replace the device this application describes itself as, for example once a camera SDK has reported the exact model it opened. <a href="#ga0deb5af1f9886a9b3a4457c396646b09">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga60a66cf46946cf8040271ebb0ebfae86">qar_peer_update_display_name</a> (QarSession *session, const char *name)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Update current peer's display name. <a href="#ga60a66cf46946cf8040271ebb0ebfae86">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs</a> (QarSession *session, QarPeerSpec **out_handles, size_t handles_buffer_size, size_t *out_handles_written)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Enumerate peer specs into user-provided array. <a href="#ga865af89c95133decbe63c0a9bb159e7f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gaafa17968693ca1c85d0748e34fcd2093">qar_query_peer_specs_count</a> (QarSession *session, size_t *out_count)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Query number of known peer specs, retired peers excluded. <a href="#gaafa17968693ca1c85d0748e34fcd2093">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gadb8e55937c482ffddce390fa49200ec8">qar_session_get_my_spec</a> (const QarSession *session, QarPeerSpec **out_handle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get spec describing the current device/peer of a session. <a href="#gadb8e55937c482ffddce390fa49200ec8">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>


<div class="doxySectionDef">

## Typedefs

### qar\_peer\_update\_callback\_t {#ga21ece6cc236c3f8ba69ffa702b02cb81}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef void(* qar_peer_update_callback_t)(QarPeerSpec *handle, void *user_state)</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Callback invoked when a peer spec changes.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04497">4497</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Functions

### qar\_peer\_spec\_get\_app\_custom\_peer\_info() {#ga134eea0b4354b3b44a1acfc2fb5bba41}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_app_custom_peer_info (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>Get custom peer info string (application-defined).</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04274">4274</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_app\_state() {#gaf8eb8e79b55a5aa82ac5a9cb51908609}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_app_state (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a7acd6ca429e5534b5ea381fb3238392b">QarAppState</a> * out_state)</td>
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

<p>Get application state for this peer.</p>


<div class="doxyXrefSect">
<dl class="doxyXrefSectList">
<dt class="doxyXrefSectTitle"><a href=/api/qar-streaming-c/pages/deprecated/#_deprecated000010>Deprecated</a></dt>
<dd class="doxyXrefSectDescription">
<p>Use <a href="#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence()</a>. Kept working: the value is computed from the presence. OFFLINE and LEAVING read as QAR_APP_STATE_SHUTTING_DOWN, RETIRED as QAR_APP_STATE_RETIRED, and an ONLINE or not yet reconciled peer reads as what it claimed, which every current peer claims as QAR_APP_STATE_RUNNING from the moment it joins. RUNNING therefore means "joined", never "finished configuring".</p>
</dd>
</dl>
</div>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04288">4288</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_app\_version() {#ga037f5fefac98d219d829a76a86138a87}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_app_version (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>Get application version string.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04270">4270</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_category() {#ga7b9db3a776d7f6cf7921b52398189e0f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_category (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ad51006acd866dda21325b13592a775fc">QarDeviceCategory</a> * out_category)</td>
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

<p>What kind of device the peer is: a headset, a Visualizer, a camera, a desktop PC, ...</p>


<p>The rendering fallback when an application does not know the peer's device id or family: pick an icon or a model by id, else by family, else by category.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QarPeerRole role;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QAR_CHECK(qar_peer_spec_get_role(peer, &amp;role));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">if(role == QAR_PEER_ROLE_TARGET)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    QarDeviceCategory category;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    char name[128], family[64];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    QAR_CHECK(qar_peer_spec_get_category(peer, &amp;category));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    QAR_CHECK(qar_peer_spec_get_device_name(peer, name, sizeof name));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    QAR_CHECK(qar_peer_spec_get_device_family(peer, family, sizeof family));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    ShowTarget(name, IconFor(family, category)); // app's own icon table</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_category</td>
<td class="doxyParamItemDescription"><p>Receives the category; treat a value this header does not name as QAR_DEVICE_CATEGORY_UNKNOWN.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04388">4388</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_device\_family() {#gaa5f1966c830cd389fc59db7bf0c89045}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_device_family (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>The peer's device family: an open UTF-8 string ("MetaQuest", "HoloLens", "Metalens", "Headset", "Zed"), the fallback for a device id an application does not know. Empty when the peer has no family.</p>


<p>Same buffer contract as <a href="#ga533858fb55efb756df4f8d1f33036d76">qar_peer_spec_get_device_id()</a>.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_buffer</td>
<td class="doxyParamItemDescription"><p>Receives the NUL-terminated family.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of out_buffer in bytes; must be &gt; 0.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or buffer.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04423">4423</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_device\_id() {#ga533858fb55efb756df4f8d1f33036d76}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_device_id (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>The peer's device id: an open UTF-8 string naming the exact device or app ("MetaQuest3", "HoloLens2", "Zed2i", "Visualizer", "DesktopWindows").</p>


<p>Ids are not an enum: a new device model is a new id without a new API. The id can change while the peer runs (a serving app refines it once the device reports its model), so re-read it in the <a href="#gae4d60a12fcbf093437a8e925f9318b53">qar_peer_subscribe_updates()</a> callback instead of caching it. Same buffer contract as <a href="#gadda6ee675dc92a57c40fa8056bae8bd5">qar_peer_spec_get_display_name()</a>: NUL-terminated, truncated on a UTF-8 code point boundary.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_buffer</td>
<td class="doxyParamItemDescription"><p>Receives the NUL-terminated id.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of out_buffer in bytes; must be &gt; 0.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or buffer.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04408">4408</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_device\_name() {#ga81a84a0c0fb7e05bed0f911a7d859878}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_device_name (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>The human name of the peer's device ("Meta Quest 3"), for showing it to a user. Empty when nothing better than the id is known.</p>


<p>Same buffer contract as <a href="#ga533858fb55efb756df4f8d1f33036d76">qar_peer_spec_get_device_id()</a>; the name can change while the peer runs.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_buffer</td>
<td class="doxyParamItemDescription"><p>Receives the NUL-terminated name.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of out_buffer in bytes; must be &gt; 0.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or buffer.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04438">4438</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_display\_name() {#gadda6ee675dc92a57c40fa8056bae8bd5}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_display_name (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>Get display name string into provided buffer.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04265">4265</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_id() {#gad6b5719db7ca585044a848adb524c9a5}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_id (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * out_id)</td>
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

<p>Get peer id from spec.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04262">4262</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_presence() {#ga6ff0d117d8b8546e482b44d19f85253b}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_presence (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aeb3c8f8c9b43d13dc957b89b69b11774">QarPeerPresence</a> * out_presence)</td>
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

<p>Whether this peer is here: the value to pick targets by.</p>


<p>ONLINE while the hub sees the peer in the session. A peer the hub no longer sees reads as QAR_PEER_PRESENCE_OFFLINE (a killed process never announces its leave) and as ONLINE again once it is back, without the peer doing anything. A peer that announced its leave reads as QAR_PEER_PRESENCE_LEAVING, or QAR_PEER_PRESENCE_RETIRED when it never comes back under its id. QAR_PEER_PRESENCE_UNKNOWN is a peer the hub has not reconciled yet: an older hub that never reports presence, or one that has just started. Nothing says it is gone, so render for it like an ONLINE peer. A peer's readiness to receive a stream is negotiated by its render sender, not announced here.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QarPeerPresence presence;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QAR_CHECK(qar_peer_spec_get_presence(peer, &amp;presence));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">if(presence == QAR_PEER_PRESENCE_ONLINE</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">   || presence == QAR_PEER_PRESENCE_UNKNOWN)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    StartRenderingFor(peer);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    StopRenderingFor(peer); // offline, leaving or retired</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_presence</td>
<td class="doxyParamItemDescription"><p>Receives the presence; treat a value this header does not name as QAR_PEER_PRESENCE_UNKNOWN.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04323">4323</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_role() {#gaadc92bf4db7367450cde95f415be2647}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_role (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a76ac664d5474d7005efe55b6f7e6268c">QarPeerRole</a> * out_role)</td>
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

<p>What the peer is in the streaming graph.</p>


<p>A source application renders for the peers whose role is QAR_PEER_ROLE_TARGET (a headset's serving app, a Visualizer receiver, a camera's receiver slot). See "Basic flow" at the top of this header. An application using this API is always QAR_PEER_ROLE_SOURCE.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_role</td>
<td class="doxyParamItemDescription"><p>Receives the role.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04359">4359</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_room\_tag() {#gae4d8aacb56cc485bf011e082537d215d}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_room_tag (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>Get current room tag string.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04329">4329</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_get\_version\_id() {#ga48a2d8fd66d34104a05fcd4181102d26}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_get_version_id (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, char * out_buffer, size_t buffer_size)</td>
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

<p>Get internal version id string.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04325">4325</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_handle\_destroy() {#ga49d9669e5f3c5ba0b106bf9d3af34955}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void qar_peer_spec_handle_destroy (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle)</td>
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

<p>Destroy a peer spec handle.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04259">4259</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_handle\_is\_valid() {#ga0219d0aaaeae5075f29650585ba99e9a}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">bool qar_peer_spec_handle_is_valid (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle)</td>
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

<p>Check if a peer spec handle is valid.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04257">4257</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_spec\_is\_target\_app() {#ga68f7921fe6b6a8c3614a02efb168fcd3}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_spec_is_target_app (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> * handle, bool * out_is_target_app)</td>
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

<p>Whether this peer is a target app: a device or viewer that shows rendered content (a headset's serving app, a visualizer or camera receiver). The same as <a href="#gaadc92bf4db7367450cde95f415be2647">qar_peer_spec_get_role()</a> returning QAR_PEER_ROLE_TARGET.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">handle</td>
<td class="doxyParamItemDescription"><p>Peer spec handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_is_target_app</td>
<td class="doxyParamItemDescription"><p>Receives true for a target app, false for anything else (a hub, a source application, pipeline infrastructure).</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, or QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04344">4344</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_subscribe\_updates() {#gae4d60a12fcbf093437a8e925f9318b53}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_subscribe_updates (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="#ga21ece6cc236c3f8ba69ffa702b02cb81">qar_peer_update_callback_t</a> callback, void * user_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * token)</td>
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

<p>Subscribe for asynchronous peer spec updates.</p>


<p>The push form of <a href="#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs()</a>, and the way to learn that a peer invited with <a href="/api/qar-streaming-c/groups/qar-c-target-apps/#ga872331f80701d4fe4f35293b0492ecfc">qar_session_invite_target_app()</a> has joined: it is listed, and its <a href="#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence()</a> is QAR_PEER_PRESENCE_ONLINE (or UNKNOWN on a hub that does not report presence).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">token</td>
<td class="doxyParamItemDescription"><p>Required; cancelling or destroying it ends the subscription and waits for a running callback, see <a href="/api/qar-streaming-c/groups/qar-c-cancel/#qar_c_subscription_end">Ending a subscription</a>.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04512">4512</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_update\_device\_identity() {#ga0deb5af1f9886a9b3a4457c396646b09}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_update_device_identity (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpeerdeviceidentity">QarPeerDeviceIdentity</a> * identity)</td>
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

<p>Replace the device this application describes itself as, for example once a camera SDK has reported the exact model it opened.</p>


<p>Published as a normal peer spec update. The role stays QAR_PEER_ROLE_SOURCE. To join with an identity from the start, chain the same struct on QarPeerPresentation::header.next of <a href="/api/qar-streaming-c/structs/qaronboardinit">QarOnboardInit</a> or <a href="/api/qar-streaming-c/structs/qarrejoininit">QarRejoinInit</a>.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QarPeerDeviceIdentity refined = qar_peer_device_identity_default();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">refined.category = QAR_DEVICE_CATEGORY_CAMERA;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">refined.device_id = "LuxonisOakDPro";</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">refined.device_family = "Luxonis";</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">refined.device_name = "OAK-D Pro W";</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">QAR_CHECK(qar_peer_update_device_identity(session, &amp;refined));</span></span></div>

</div>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">identity</td>
<td class="doxyParamItemDescription"><p>Required; see <a href="/api/qar-streaming-c/structs/qarpeerdeviceidentity">QarPeerDeviceIdentity</a>.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Return Values</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_PEER_DEVICE_CATEGORY_NOT_ALLOWED</td>
<td class="doxyParamItemDescription"><p>the category is not DESKTOP_PC, SERVER or CAMERA. Nothing was changed.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</td>
<td class="doxyParamItemDescription"><p>device_id is NULL or empty.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_LOGIC_ERROR</td>
<td class="doxyParamItemDescription"><p>a NULL or wrongly typed struct, or an invalid session.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04493">4493</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_peer\_update\_display\_name() {#ga60a66cf46946cf8040271ebb0ebfae86}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_peer_update_display_name (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const char * name)</td>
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

<p>Update current peer's display name.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04466">4466</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_query\_peer\_specs() {#ga865af89c95133decbe63c0a9bb159e7f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_query_peer_specs (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> ** out_handles, size_t handles_buffer_size, size_t * out_handles_written)</td>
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

<p>Enumerate peer specs into user-provided array.</p>


<p>Size the array with <a href="#gaafa17968693ca1c85d0748e34fcd2093">qar_query_peer_specs_count()</a>. Retired peers (QAR_PEER_PRESENCE_RETIRED) never come back and are not listed; an update subscription still reports a peer turning retired. The list also contains this process' own peer; <a href="#gadb8e55937c482ffddce390fa49200ec8">qar_session_get_my_spec()</a> identifies it. Match <a href="#gad6b5719db7ca585044a848adb524c9a5">qar_peer_spec_get_id()</a> against the id <a href="/api/qar-streaming-c/groups/qar-c-target-apps/#ga872331f80701d4fe4f35293b0492ecfc">qar_session_invite_target_app()</a> returned to find an invited peer, and read <a href="#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence()</a> to see whether it has joined.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04458">4458</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_query\_peer\_specs\_count() {#gaafa17968693ca1c85d0748e34fcd2093}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_query_peer_specs_count (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, size_t * out_count)</td>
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

<p>Query number of known peer specs, retired peers excluded.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04446">4446</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_get\_my\_spec() {#gadb8e55937c482ffddce390fa49200ec8}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_get_my_spec (const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a> ** out_handle)</td>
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

<p>Get spec describing the current device/peer of a session.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04443">4443</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
