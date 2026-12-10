---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/groups/qar-c-session
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - group

---

<div class="doxyPage">

# Session



## Typedefs Index

<table class="doxyMembersIndex">

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">typedef</td>
<td class="doxyMemberIndexItemName" align="left" valign="top">void(* <a href="#ga9ba5b30758f6c755cbe84a75e7f2647c">qar_session_lifecycle_callback_t</a>)(const QarSessionLifecycleInfo *info, void *user_state)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Callback of <a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle()</a>. <a href="#ga9ba5b30758f6c755cbe84a75e7f2647c">More...</a></p>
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
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga9da16c82285a89d4b3edcdd61f1f813f">qar_session_find_render_target</a> (const QarSession *session, const char *connection, QarPeerId *out_peer)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Find an already-connected render target from its connection string. <a href="#ga9da16c82285a89d4b3edcdd61f1f813f">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga31f27a3aa22e5cdacc5a008a4a02a586">qar_session_get_graphics_device_id</a> (const QarSession *session, QarGraphicsDeviceId *out_device_id, bool *out_present)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The GPU adapter the session's graphics devices were created on. <a href="#ga31f27a3aa22e5cdacc5a008a4a02a586">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga3954edc93631d87c470ee0965fe6bf64">qar_session_get_id</a> (const QarSession *session, QarSessionId *out_session_id)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Get the current session id. <a href="#ga3954edc93631d87c470ee0965fe6bf64">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gabf5da8556c8fbbff8d981e634b1d7f11">qar_session_get_lifecycle_state</a> (const QarSession *session, QarSessionLifecycleInfo *out_info)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>The session's current lifecycle state. <a href="#gabf5da8556c8fbbff8d981e634b1d7f11">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static void</td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a> (QarSession *handle)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Destroy a session opaque handle. <a href="#gac86c6b3bc519f110d0d9db8adea0c5fa">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#gab4af62841962594fa887592d18b03ff9">qar_session_open_qaros_view</a> (QarSession *session, const QarOpenQarosViewInfo *info)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Open a predefined view of the QAROS Visualizer of this session's QAROS: the Pair Headset QR code, the Room Origin marker or the setup of one device type. <a href="#gab4af62841962594fa887592d18b03ff9">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

<tr class="doxyMemberIndexItem">
<td class="doxyMemberIndexItemType" align="left" valign="top">static <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></td>
<td class="doxyMemberIndexItemName" align="left" valign="top"><a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle</a> (QarSession *session, qar_session_lifecycle_callback_t callback, void *user_state, QarCancelToken *token)</td>
</tr>
<tr class="doxyMemberIndexDescription">
<td class="doxyMemberIndexDescriptionLeft"></td>
<td class="doxyMemberIndexDescriptionRight">
<p>Subscribe to the session's lifecycle: every state change from now on, the current state first. <a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">More...</a></p>
</td>
</tr>
<tr class="doxyMemberIndexSeparator">
<td class="doxyMemberIndexSeparator" colspan="2"></td>
</tr>

</table>


<div class="doxySectionDef">

## Typedefs

### qar\_session\_lifecycle\_callback\_t {#ga9ba5b30758f6c755cbe84a75e7f2647c}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">typedef void(* qar_session_lifecycle_callback_t)(const QarSessionLifecycleInfo *info, void *user_state)</td>
</tr>
</table>
</td>
</tr>
</table>
</div>
<div class="doxyMemberDoc">

<p>Callback of <a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle()</a>.</p>


<p>Documented in api.h (qar_session_subscribe_lifecycle).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">info</td>
<td class="doxyParamItemDescription"><p>The new state; valid only during the callback, <span class="doxyComputerOutput">info-&gt;reason</span> included. Copy what you keep.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user_state</td>
<td class="doxyParamItemDescription"><p>The pointer passed to <a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle()</a>.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03957">3957</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<div class="doxySectionDef">

## Functions

### qar\_session\_find\_render\_target() {#ga9da16c82285a89d4b3edcdd61f1f813f}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_find_render_target (const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const char * connection, <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> * out_peer)</td>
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

<p>Find an already-connected render target from its connection string.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03864">3864</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_get\_graphics\_device\_id() {#ga31f27a3aa22e5cdacc5a008a4a02a586}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_get_graphics_device_id (const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/structs/qargraphicsdeviceid">QarGraphicsDeviceId</a> * out_device_id, bool * out_present)</td>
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

<p>The GPU adapter the session's graphics devices were created on.</p>


<p>Every render sender's frame textures live on this adapter, so create your own graphics device on it. It is the adapter actually in use: the one a chained <a href="/api/qar-streaming-c/structs/qargraphicsdeviceid">QarGraphicsDeviceId</a> named, else the one QAROS selected - the GPU of the target named in the launch invite of an application QAROS started - else the one the library picked.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_device_id</td>
<td class="doxyParamItemDescription"><p>Receives id_type, and luid (Windows) or uuid (other platforms). Initialize it with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gae27c16b75b1a929654c669f387846e3e">qar_graphics_device_id_default()</a>; its header is left untouched so it can be chained as it is. Left unchanged when no adapter is known.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_present</td>
<td class="doxyParamItemDescription"><p>Receives whether the session knows its adapter.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success, QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output, or QAR_STATUS_GRAPHICS_DEVICE_NOT_INITIALIZED for a session created with <a href="/api/qar-streaming-c/structs/qargraphicsdevicedisabledext">QarGraphicsDeviceDisabledExt</a> (out_present is false).</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03887">3887</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_get\_id() {#ga3954edc93631d87c470ee0965fe6bf64}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_get_id (const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/structs/qarsessionid">QarSessionId</a> * out_session_id)</td>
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

<p>Get the current session id.</p>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03860">3860</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_get\_lifecycle\_state() {#gabf5da8556c8fbbff8d981e634b1d7f11}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_get_lifecycle_state (const <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo">QarSessionLifecycleInfo</a> * out_info)</td>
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

<p>The session's current lifecycle state.</p>


<p><a id="qar_c_session_lifecycle"></a></p>


<dl class="doxySectionUser">
<dt>Session lifecycle: rotation, join, reset</dt>
<dd>
<p>A session follows its hub by itself, in place. When the hub starts a new session (its operator's <em>New session</em>, a member hub's <em>Leave</em>) or joins another hub as its member, the same QarSession moves into the new session:</p>


<ul class="doxyList ">
<li><b>Kept, nothing to do:</b> this QarSession and every handle obtained from it; the app volumes, GUI panels and rooms this session created or took over with a get_or_create call (one a previous run of the app left, say), which it proposes again in the new session; its render and video senders, which renegotiate through their reconnect path (create them with <a href="/api/qar-streaming-c/structs/qarrendersenderinit/#acacb647b1555ebdf5278e51a65caf333">QarRenderSenderInit::enable_auto_reconnects</a> or <a href="/api/qar-streaming-c/structs/qarvideosenderinit/#aa0366d2ca7e4c77f7f897cd68b00262d">QarVideoSenderInit::enable_reconnects</a>, or recreate them after a move); its subscriptions, which keep delivering; its peer id.</li>
<li><b>Interrupted:</b> frames stop for the move (a few seconds) while senders renegotiate. Objects owned by other peers disappear until their owners have moved too.</li>
<li><b>Changed:</b> <a href="#ga3954edc93631d87c470ee0965fe6bf64">qar_session_get_id()</a> answers the new id. Anything the app keyed by the session id (its own files, caches, a shared link) belongs to the old session.</li>
<li><b>Lost for good:</b> QAR_SESSION_LIFECYCLE_STATE_RE_PAIR_REQUIRED (the approval was revoked, the hub was reset to a new install, or it missed too many rotations). Nothing is retried: destroy the session, onboard again, and recreate what you own in the new session.</li>
</ul>
</dd>
</dl>


<p>Subscribe with <a href="#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle()</a> to learn about each step: react to a change of <a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a58c8701ffb41e5f0f9e21a5516b059c8">QarSessionLifecycleInfo::session_id</a> (re-read session-scoped state, re-announce what only the app knows), to HUB_UNREACHABLE (show it, keep running), and to RE_PAIR_REQUIRED (reinitialize). An app that only polls sees a move as a new <a href="#ga3954edc93631d87c470ee0965fe6bf64">qar_session_get_id()</a>.</p>


<p>Recommended pattern: on a new session_id, and after onboarding again on RE_PAIR_REQUIRED, call <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create()</a> and <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create()</a> again for every common name the app owns. The calls are idempotent: each returns the same id, takes the object over when it is there and re-creates it when it is missing (a move that outran it, or a new install after a re-pair, where nothing else brings it back).</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">out_info</td>
<td class="doxyParamItemDescription"><p>Initialized with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga8e85d3ae44ac9a58ce26e3393af4da3a">qar_session_lifecycle_info_default()</a>; receives the state, the current session id and, after a move, the previous one and its cause. <span class="doxyComputerOutput">reason</span> is set to NULL. Its header is left untouched.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success; QAR_STATUS_LOGIC_ERROR for an invalid handle or a null output; QAR_STATUS_ARGUMENT_NOT_SUPPORTED when <span class="doxyComputerOutput">out_info-&gt;header.type</span> is not QAR_STRUCTURE_TYPE_SESSION_LIFECYCLE_INFO.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03946">3946</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_handle\_destroy() {#gac86c6b3bc519f110d0d9db8adea0c5fa}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">void qar_session_handle_destroy (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * handle)</td>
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

<p>Destroy a session opaque handle.</p>


<p>Tears down the active session while keeping persisted state, so a later qar_runtime_rejoin can restore it without onboarding.</p>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03856">3856</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_open\_qaros\_view() {#gab4af62841962594fa887592d18b03ff9}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_open_qaros_view (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, const <a href="/api/qar-streaming-c/structs/qaropenqarosviewinfo">QarOpenQarosViewInfo</a> * info)</td>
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

<p>Open a predefined view of the QAROS Visualizer of this session's QAROS: the Pair Headset QR code, the Room Origin marker or the setup of one device type.</p>


<p>The same dialog the matching qaros://visualizer link opens, in the QAROS whose hub this session joined, never another one running beside it. The app needs neither the link, nor the qaros:// scheme to be registered, nor to find that QAROS itself:</p>


<ul class="doxyList ">
<li>Installed QAROS: its own qaros.exe opens the view.</li>
<li>Developer setup (a QAROS run from a build folder, the app started with its QAR_INSTANCE): the qaros.exe of the instance's runtime folder, else of the folder <a href="/api/qar-streaming-c/structs/qarruntimeinit/#aa3da4381535f98bb43257058308d9f86">QarRuntimeInit::runtime_binaries_folder_path</a> named, else of the folder this library was loaded from. The registered qaros:// handler is never used: it may belong to another build.</li>
</ul>

<p>That qaros.exe hands the view to its running QAROS, or starts that QAROS when it does not run. The Visualizer brings the dialog to the front, and shows only that dialog while its main window is hidden.</p>


<p>Only a session onboarded as a local app (<a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a>) can open a view: its hub is the QAROS of this PC. Returns once the view was handed over, not when it shows. Windows only.</p>


<p>Added after a release: an app built against this header that runs with an older runtime gets QAR_STATUS_NOT_IMPLEMENTED.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">info</td>
<td class="doxyParamItemDescription"><p>The view; initialize with <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa58e5a497f2d0777875bf8afc6edf7a7">qar_open_qaros_view_info_default()</a>.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success: the view was handed to this session's QAROS.</p></dd>
</dl>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Return Values</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</td>
<td class="doxyParamItemDescription"><p><span class="doxyComputerOutput">info-&gt;header.type</span> is not QAR_STRUCTURE_TYPE_SESSION_OPEN_QAROS_VIEW_INFO; an unknown view or device kind; no device kind for QAR_QAROS_VIEW_DEVICE_SETUP or one for another view; or the session was not onboarded as a local app, so no QAROS of this PC is behind it.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_ONBOARDING_HUB_UNREACHABLE</td>
<td class="doxyParamItemDescription"><p>this session's QAROS has no qaros.exe where it should be (its build or install is gone), or it could not be started.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_NOT_IMPLEMENTED</td>
<td class="doxyParamItemDescription"><p>not Windows, or a runtime older than this function.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">QAR_STATUS_LOGIC_ERROR</td>
<td class="doxyParamItemDescription"><p>an invalid session handle or a null <span class="doxyComputerOutput">info</span>.</p></td>
</tr>
</table>
</dd>
</dl>

<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l04040">4040</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

### qar\_session\_subscribe\_lifecycle() {#ga2ccdd1cab70d48a6109f2fef19296cf8}

<div class="doxyMemberItem">
<div class="doxyMemberProto">
<table class="doxyMemberLabels">
<tr class="doxyMemberLabels">
<td class="doxyMemberLabelsLeft">
<table class="doxyMemberName">
<tr>
<td class="doxyMemberName">QarResult qar_session_subscribe_lifecycle (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a> * session, <a href="#ga9ba5b30758f6c755cbe84a75e7f2647c">qar_session_lifecycle_callback_t</a> callback, void * user_state, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a> * token)</td>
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

<p>Subscribe to the session's lifecycle: every state change from now on, the current state first.</p>


<p>A move reports MIGRATING (still the old session_id), then CONNECTED with the new session_id, the previous one and the cause (QAR_SESSION_CHANGE_CAUSE_ROTATED or QAR_SESSION_CHANGE_CAUSE_JOINED_PRIMARY). A move whose new session does not answer in time reports HUB_UNREACHABLE with the new id and later CONNECTED without a previous id, so compare session_id with the last one you saw rather than waiting for one particular state. A callback that falls behind may miss intermediate states, never the newest one.</p>


<p>Callbacks run on a library thread, one at a time. Keep them short: copy the info and do the reinitialization on a thread of your own. Never destroy the session or the library from the callback. See Session lifecycle for what the session keeps by itself.</p>


<dl class="doxyParamsList">
<dt class="doxyParamsTableTitle">Parameters</dt>
<dd>
<table class="doxyParamsTable">
<tr class="doxyParamItem">
<td class="doxyParamItemName">session</td>
<td class="doxyParamItemDescription"><p>Active session handle.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">callback</td>
<td class="doxyParamItemDescription"><p>Required.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">user_state</td>
<td class="doxyParamItemDescription"><p>Passed to every callback; keep it valid until the subscription has ended.</p></td>
</tr>
<tr class="doxyParamItem">
<td class="doxyParamItemName">token</td>
<td class="doxyParamItemDescription"><p>Required; cancelling or destroying it ends the subscription and waits for a running callback, see <a href="/api/qar-streaming-c/groups/qar-c-cancel/#qar_c_subscription_end">Ending a subscription</a>.</p></td>
</tr>
</table>
</dd>
</dl>

<dl class="doxySectionUser">
<dt>Returns</dt>
<dd><p>Success; QAR_STATUS_LOGIC_ERROR for an invalid handle, a null callback or a null token.</p></dd>
</dl>


<p>Definition at line <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#l03990">3990</a> of file <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a>.</p>

</div>
</div>

</div>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
