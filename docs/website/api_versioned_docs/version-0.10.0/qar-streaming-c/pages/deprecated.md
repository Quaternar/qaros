---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/deprecated
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# Deprecated List




<dl class="doxyVariableList">
<dt>Global <a href="/api/qar-streaming-c/groups/qar-c-peer/#gaf8eb8e79b55a5aa82ac5a9cb51908609">qar_peer_spec_get_app_state</a>  (QarPeerSpec *handle, QarAppState *out_state)</dt>
<dd><p><a id="_deprecated000010"></a>Use <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence()</a>. Kept working: the value is computed from the presence. OFFLINE and LEAVING read as QAR_APP_STATE_SHUTTING_DOWN, RETIRED as QAR_APP_STATE_RETIRED, and an ONLINE or not yet reconciled peer reads as what it claimed, which every current peer claims as QAR_APP_STATE_RUNNING from the moment it joins. RUNNING therefore means "joined", never "finished configuring".</p></dd>
<dt>Global <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga7ca2153bcf394e9e8de9722e14185692">qar_runtime_forget</a>  (QarRuntime *runtime, const <a href="/api/qar-streaming-c/structs/qarforgetinit">QarForgetInit</a> *init)</dt>
<dd><p><a id="_deprecated000009"></a>Only the deprecated code onboarding persists a slot; local apps and co-processes persist nothing.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga5603e1f9a493232af68bba3ce0527edb">qar_runtime_rejoin</a>  (QarRuntime *runtime, const <a href="/api/qar-streaming-c/structs/qarrejoininit">QarRejoinInit</a> *init, qar_progress_callback_t on_progress, void *progress_state, QarCancelToken *cancel, QarSession **out_session)</dt>
<dd><p><a id="_deprecated000007"></a>Join with <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (a source app on the QAROS PC), as a co-process with <a href="/api/qar-streaming-c/structs/qaronboardinviteext">QarOnboardInviteExt</a> and the invite of qar_session_request_onboarding_invite, or through a member hub. Kept working for applications that already use it.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaa241af1af5250ea819dd761df049ae0a">qar_runtime_rejoin_async</a>  (QarRuntime *runtime, const <a href="/api/qar-streaming-c/structs/qarrejoininit">QarRejoinInit</a> *init, qar_runtime_onboard_result_callback_t result_callback, qar_progress_callback_t update_callback, void *user_state, QarCancelToken *cancel)</dt>
<dd><p><a id="_deprecated000008"></a>See qar_runtime_rejoin.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ac0eaab1aa113c98bb4a0ff1c946ef462">QarAppState</a></dt>
<dd><p><a id="_deprecated000001"></a>Read <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence()</a> and QarPeerPresence instead. Every session claims QAR_APP_STATE_RUNNING as soon as it is created, so UNKNOWN, INITIALIZING and RUNNING say nothing beyond "the peer joined", and a peer is never "fully configured" by this value. Kept, with its values, for applications that already read it; <a href="/api/qar-streaming-c/groups/qar-c-peer/#gaf8eb8e79b55a5aa82ac5a9cb51908609">qar_peer_spec_get_app_state()</a> keeps working.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afca6c8543247a007487d7af0cfc0a8b2">QarForgetInit</a></dt>
<dd><p><a id="_deprecated000006"></a>Only the deprecated code onboarding persists a slot; local apps and co-processes persist nothing.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6f5c118d7c0dbd5ff2d296e61d0c4db0">QarOnboardCodeExt</a></dt>
<dd><p><a id="_deprecated000003"></a>Join with <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (a source app on the QAROS PC), as a co-process with <a href="/api/qar-streaming-c/structs/qaronboardinviteext">QarOnboardInviteExt</a> and the invite of qar_session_request_onboarding_invite, or through a member hub. Kept working for applications that already use it.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a45575b5009157ec0dfaa8820f10d3484">QarOnboardHostExt</a></dt>
<dd><p><a id="_deprecated000004"></a>Code onboarding is deprecated (see <a href="/api/qar-streaming-c/structs/qaronboardcodeext">QarOnboardCodeExt</a>).</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a3860d2bf571841ea7007578ea4e5ab7f">QarOnboardPeerIdExt</a></dt>
<dd><p><a id="_deprecated000005"></a>A local app gets its peer id from the hub, remembered per app tag (<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>), and a co-process from its invite. Kept working for applications that already use it.</p></dd>
<dt>Global <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a58a0c3584d36599d8e5123738f70a521">QarRejoinInit</a></dt>
<dd><p><a id="_deprecated000002"></a>Join with <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> (a source app on the QAROS PC), as a co-process with <a href="/api/qar-streaming-c/structs/qaronboardinviteext">QarOnboardInviteExt</a> and the invite of qar_session_request_onboarding_invite, or through a member hub. Kept working for applications that already use it.</p></dd>
</dl>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
