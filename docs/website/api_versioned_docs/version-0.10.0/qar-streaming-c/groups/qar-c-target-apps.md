---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/groups/qar-c-target-apps
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - group

---

<div class="doxyPage">

# Target Apps



## Functions Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga872331f80701d4fe4f35293b0492ecfc">qar_session_invite_target_app</a> (QarSession *session, const QarSessionInviteTargetAppInit *init, qar_progress_callback_t on_progress, void *progress_state, QarCancelToken *cancel, QarPeerId *out_peer)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Ask this machine's hub to start the target app for one AR device. <a href="#ga872331f80701d4fe4f35293b0492ecfc">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gabc4f5dcaa403173487a890a42b189c22">qar_session_invite_target_app_async</a> (QarSession *session, const QarSessionInviteTargetAppInit *init, qar_target_app_invite_result_callback_t result_callback, qar_progress_callback_t update_callback, void *user_state, QarCancelToken *cancel)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Ask this machine's hub to start the target app for one AR device. <a href="#gabc4f5dcaa403173487a890a42b189c22">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga6d86b858ae95c80909817a97f3cdce42">qar_session_kill_target_app</a> (QarSession *session, const QarPeerId *target_app, qar_progress_callback_t on_progress, void *progress_state, QarCancelToken *cancel)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Ask this machine's hub to stop a target app, whatever kind it is. <a href="#ga6d86b858ae95c80909817a97f3cdce42">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga899c8270511e09594f580cd4d78bd999">qar_session_kill_target_app_async</a> (QarSession *session, const QarPeerId *target_app, qar_target_app_kill_result_callback_t result_callback, qar_progress_callback_t update_callback, void *user_state, QarCancelToken *cancel)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Ask this machine's hub to stop a target app, without blocking. <a href="#ga899c8270511e09594f580cd4d78bd999">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga112880c4eab7a9efe9682eef3b383d10">qar_target_app_connection_string_android</a> (const char *host, char *buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Build the connection string for a headset, spelled <span class="doxyComputerOutput">"android:&lt;host&gt;"</span>, an alias of <span class="doxyComputerOutput">"headset:&lt;host&gt;"</span>. Use it with qar_session_find_render_target to find a joined headset; an invite with it returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE (headsets pair themselves). <a href="#ga112880c4eab7a9efe9682eef3b383d10">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga6ddc4b4052aff76c3dd06e47f1836cb8">qar_target_app_connection_string_hololens</a> (const char *host, char *buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Build the connection string for a HoloLens target app. <a href="#ga6ddc4b4052aff76c3dd06e47f1836cb8">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga281806137d9d02453e731d27276e1ee3">qar_target_app_connection_string_quest</a> (const char *host, char *buffer, size_t buffer_size)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Build the connection string for a headset, spelled <span class="doxyComputerOutput">"quest:&lt;host&gt;"</span>, an alias of <span class="doxyComputerOutput">"headset:&lt;host&gt;"</span>. Use it with qar_session_find_render_target to find a joined headset; an invite with it returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE (headsets pair themselves). <a href="#ga281806137d9d02453e731d27276e1ee3">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>

## Description {#details}



<p>Starting and stopping the target app for one AR device. A <em>target app</em> is the process a hub runs on this machine to drive a HoloLens; the hub owns its whole lifecycle, and these calls ask the hub to act.</p>


<p>Android headsets (Meta Quest, METALENSE, Android XR) are never invited. A headset pairs itself once (Pair headset in the QAROS Visualizer, or a QR code) and from then on joins the session on its own; the hub serves it without an invite. Inviting one with <span class="doxyComputerOutput">"headset:"</span>, <span class="doxyComputerOutput">"quest:"</span> or <span class="doxyComputerOutput">"android:"</span> returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE.</p>


<p>Two rules hold for every call in this group.</p>


<ul class="doxyList ">
<li><b>Only this machine's hub answers.</b> Both the invite and the kill carry this machine's hardware id, and every other hub in the session ignores them. An application can start and stop target apps on its own hub and no other. An operator working in the QAROS Visualizer can reach any hub; an application cannot, by construction.</li>
<li><b>An invite is one-time.</b> The hub remembers the device so it shows up in the visualizer's device list, but never marks it for automatic re-invite. Only an operator in the visualizer can do that.</li>
</ul>

<p>A device is served by one hub at a time. Inviting a device that another hub is already hosting stops it there first, then starts it here.</p>


<div class="doxySectionDef">

## Functions

### qar\_session\_invite\_target\_app() {#ga872331f80701d4fe4f35293b0492ecfc}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_invite_target_app (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarsessioninvitetargetappinit">QarSessionInviteTargetAppInit</a> * init, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aedac0d2e5a28073a86b3505097fdf964">qar_progress_callback_t</a> on_progress, void * progress_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * cancel, <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * out_peer)</td>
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

<p>Ask this machine's hub to start the target app for one AR device.</p>


<p>Blocking form of qar_session_invite_target_app_async. Returns once the hub has started the target app and its peer has joined the session.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">init</td>
<td class="doxyParamItemDescription"><p>Invite parameters; see <a href="/api/qar-streaming-c/structs/qarsessioninvitetargetappinit">QarSessionInviteTargetAppInit</a>.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">on_progress</td>
<td class="doxyParamItemDescription"><p>Optional progress callback (can be NULL). Never fires after this call returns.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">progress_state</td>
<td class="doxyParamItemDescription"><p>User pointer passed to on_progress unchanged.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">cancel</td>
<td class="doxyParamItemDescription"><p>Optional cancellation token (can be NULL).</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_peer</td>
<td class="doxyParamItemDescription"><p>Receives the target app's peer id. Untouched on failure.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Return Values</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</td>
<td class="doxyParamItemDescription"><p>the connection string is malformed or names no host (a <span class="doxyComputerOutput">visualizer:</span> connection, which only qar_session_find_render_target resolves) - rebuild it with a qar_target_app_connection_string_* helper.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE</td>
<td class="doxyParamItemDescription"><p>the connection string names an Android headset (<span class="doxyComputerOutput">"headset:"</span>, <span class="doxyComputerOutput">"quest:"</span>, <span class="doxyComputerOutput">"android:"</span>), which pairs itself and is never invited - refused before the hub is asked; or the hub has no target app it can launch for the device family it names.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Only a HoloLens is invited (<span class="doxyComputerOutput">"hololens:&lt;host&gt;"</span>, or a bare <span class="doxyComputerOutput">"&lt;host&gt;"</span>).</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04101">4101</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_invite\_target\_app\_async() {#gabc4f5dcaa403173487a890a42b189c22}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_invite_target_app_async (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarsessioninvitetargetappinit">QarSessionInviteTargetAppInit</a> * init, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#add4949d3d69ddab4b833633bd6775ef6">qar_target_app_invite_result_callback_t</a> result_callback, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aedac0d2e5a28073a86b3505097fdf964">qar_progress_callback_t</a> update_callback, void * user_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * cancel)</td>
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

<p>Ask this machine's hub to start the target app for one AR device.</p>


<p>Non-blocking form of qar_session_invite_target_app. Only a HoloLens is invited (<span class="doxyComputerOutput">"hololens:&lt;host&gt;"</span>) - see <a href="/api/qar-streaming-c/structs/qarsessioninvitetargetappinit">QarSessionInviteTargetAppInit</a>. An Android headset connection string (<span class="doxyComputerOutput">"headset:"</span>, <span class="doxyComputerOutput">"quest:"</span>, <span class="doxyComputerOutput">"android:"</span>) returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE from this call and the result callback never fires.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">init</td>
<td class="doxyParamItemDescription"><p>Invite parameters; see <a href="/api/qar-streaming-c/structs/qarsessioninvitetargetappinit">QarSessionInviteTargetAppInit</a>.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">result_callback</td>
<td class="doxyParamItemDescription"><p>Fires exactly once with the outcome, see <a href="/api/qar-streaming-c/groups/qar-c-cancel/#qar_c_async_calls">Async calls</a>. Required.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">update_callback</td>
<td class="doxyParamItemDescription"><p>Optional progress callback (can be NULL).</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user_state</td>
<td class="doxyParamItemDescription"><p>User pointer passed to both callbacks unchanged.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">cancel</td>
<td class="doxyParamItemDescription"><p>Optional cancellation token (can be NULL).</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04126">4126</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_kill\_target\_app() {#ga6d86b858ae95c80909817a97f3cdce42}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_kill_target_app (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * target_app, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aedac0d2e5a28073a86b3505097fdf964">qar_progress_callback_t</a> on_progress, void * progress_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * cancel)</td>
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

<p>Ask this machine's hub to stop a target app, whatever kind it is.</p>


<p>What stopping means depends on the target app:</p>


<ul class="doxyList ">
<li>A target app this machine's hub started (an invited HoloLens, remoted through the HoloLens OpenXR desktop app on the PC): the desktop app and the whole streaming pipeline feeding it are stopped.</li>
<li>A headset that joined the session itself (Meta Quest and other Android headsets): the player application on the headset is asked to quit, and the Android streamer the hub runs on this PC to relay video to it is stopped. A headset player built before this call cannot be asked to quit: the relay still stops, and the player keeps running without a stream.</li>
<li>A receiver of the QAROS Visualizer on this machine (a target app of the Visualizer category): the Visualizer stops the receiver the way its Stop button does, so nothing streams into it. The receiver stays in the Visualizer and starts again from there.</li>
</ul>

<p>A stop is not remembered: nothing is revoked, forgotten or hidden. A target app that comes back - the receiver started again, the headset app relaunched, the HoloLens app restarted - appears in the session's target app list again. To forget or unpair a device, use the Visualizer's Forget or pair the device again with a new QR code.</p>


<p>The call succeeds once the target app has stopped. A target app that is none of the above - another hub's, one started outside QAROS that is neither a headset player nor a Visualizer receiver (for example an OpenXR desktop app started by hand), or one already gone - is refused with QAR_STATUS_HUB_TARGET_APP_NOT_HOSTED and nothing is stopped. A Visualizer that refuses to stop its receiver (it is being removed) fails the call with QAR_STATUS_ARGUMENT_NOT_SUPPORTED, and one that does not answer in time with QAR_STATUS_TIMEOUT; nothing changes then. An application can not act on another hub's target apps, and a hub on another machine never answers.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">target_app</td>
<td class="doxyParamItemDescription"><p>Peer id of the target app, from qar_session_invite_target_app or the session's peer list.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">on_progress</td>
<td class="doxyParamItemDescription"><p>Optional progress callback (can be NULL).</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">progress_state</td>
<td class="doxyParamItemDescription"><p>User pointer passed to on_progress unchanged.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">cancel</td>
<td class="doxyParamItemDescription"><p>Optional cancellation token (can be NULL).</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04175">4175</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_kill\_target\_app\_async() {#ga899c8270511e09594f580cd4d78bd999}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_kill_target_app_async (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * target_app, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1550b8f3b42e6419c67ae5c17b915871">qar_target_app_kill_result_callback_t</a> result_callback, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aedac0d2e5a28073a86b3505097fdf964">qar_progress_callback_t</a> update_callback, void * user_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * cancel)</td>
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

<p>Ask this machine's hub to stop a target app, without blocking.</p>


<p>Non-blocking form of qar_session_kill_target_app: stops any kind of target app and remembers nothing.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">target_app</td>
<td class="doxyParamItemDescription"><p>Peer id of the target app.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">result_callback</td>
<td class="doxyParamItemDescription"><p>Fires exactly once with the outcome, see <a href="/api/qar-streaming-c/groups/qar-c-cancel/#qar_c_async_calls">Async calls</a>. Required.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">update_callback</td>
<td class="doxyParamItemDescription"><p>Optional progress callback (can be NULL).</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user_state</td>
<td class="doxyParamItemDescription"><p>User pointer passed to both callbacks unchanged.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">cancel</td>
<td class="doxyParamItemDescription"><p>Optional cancellation token (can be NULL).</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04196">4196</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_target\_app\_connection\_string\_android() {#ga112880c4eab7a9efe9682eef3b383d10}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_target_app_connection_string_android (const char * host, char * buffer, size_t buffer_size)</td>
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

<p>Build the connection string for a headset, spelled <span class="doxyComputerOutput">"android:&lt;host&gt;"</span>, an alias of <span class="doxyComputerOutput">"headset:&lt;host&gt;"</span>. Use it with qar_session_find_render_target to find a joined headset; an invite with it returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE (headsets pair themselves).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">host</td>
<td class="doxyParamItemDescription"><p>Device hostname or IP address. Must not be NULL or empty.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer</td>
<td class="doxyParamItemDescription"><p>Output buffer for the NUL-terminated connection string.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of buffer in bytes.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04239">4239</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_target\_app\_connection\_string\_hololens() {#ga6ddc4b4052aff76c3dd06e47f1836cb8}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_target_app_connection_string_hololens (const char * host, char * buffer, size_t buffer_size)</td>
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

<p>Build the connection string for a HoloLens target app.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">host</td>
<td class="doxyParamItemDescription"><p>Device hostname or IP address. Must not be NULL or empty.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer</td>
<td class="doxyParamItemDescription"><p>Output buffer for the NUL-terminated connection string.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of buffer in bytes.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04211">4211</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_target\_app\_connection\_string\_quest() {#ga281806137d9d02453e731d27276e1ee3}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_target_app_connection_string_quest (const char * host, char * buffer, size_t buffer_size)</td>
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

<p>Build the connection string for a headset, spelled <span class="doxyComputerOutput">"quest:&lt;host&gt;"</span>, an alias of <span class="doxyComputerOutput">"headset:&lt;host&gt;"</span>. Use it with qar_session_find_render_target to find a joined headset; an invite with it returns QAR_STATUS_HUB_TARGET_APP_DEVICE_NOT_INVITABLE (headsets pair themselves).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">host</td>
<td class="doxyParamItemDescription"><p>Device hostname or IP address. Must not be NULL or empty.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer</td>
<td class="doxyParamItemDescription"><p>Output buffer for the NUL-terminated connection string.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">buffer_size</td>
<td class="doxyParamItemDescription"><p>Size of buffer in bytes.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04225">4225</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
