---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-remote-app-onboarding
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# Remote App on Another PC




## What You Will Learn {#remote_app_intro}


<ul class="doxyList ">
<li>Create a member-hub invitation that carries a remote-app grant (<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationappgrantext">QarMemberHubInvitationAppGrantExt</a>) on the primary hub's PC</li>
<li>Carry it to the other PC over your application's own channel</li>
<li>Join that PC's hub to the primary as a member (<a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeefd959c0cf0f224d38b069a4ee34c3a">qar_runtime_join_hub_as_member</a>)</li>
<li>Onboard the app there as a local app, redeeming the grant (<a href="/api/qar-streaming-c/structs/qaronboardremoteappgrantext">QarOnboardRemoteAppGrantExt</a>), and later start it with nothing</li>
</ul>

## When to Use It {#remote_app_when}


<p>Your application already spans two PCs (a simulation server on the QAROS PC and its clients on other PCs) and the part on the other PC should stream into the same QAROS session, without an operator walking over to pair it. The other PC needs QAROS installed; its hub becomes a member of the primary hub. Windows only.</p>


<p>An app cannot obtain a pairing code or an unbound invite for another PC: the grant is the only app-issued way in, and it admits exactly one app.</p>


## Build and Run {#remote_app_run}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --build --preset x64-windows-debug --target remote_app_onboarding</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"># On the primary hub's PC (the app's approval needs "May bring in member hubs"):</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">remote_app_onboarding.exe issue | &lt;your encrypted, authenticated channel&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"># On the other PC, first start:</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">&lt;your channel&gt; | remote_app_onboarding.exe join</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"># On the other PC, every later start:</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">remote_app_onboarding.exe start</span></span></div>

</div>


<p><span class="doxyComputerOutput">issue</span> writes the invitation to stdout and refuses to print it on a console, so it never lands on screen or in a terminal log; its messages go to stderr. To try it out by hand, redirect it to a file you delete right after <span class="doxyComputerOutput">join</span> read it.</p>


## Step 1: Issue the Invitation on the Primary's PC {#remote_app_issue}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarmemberhubinvitationinit">QarMemberHubInvitationInit</a> init = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga1d1c3ab3a6b529678e25cbaee794d1c0">qar_member_hub_invitation_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationinit/#a1da017d01a542bf149ce0aff157c5421">label</a> = </span><span class="doxyHighlightStringLiteral">"Remote app example"</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* shown to the primary's operator */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Defaults: valid 24 h, one hub. Keep both as small as your flow allows. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarmemberhubinvitationappgrantext">QarMemberHubInvitationAppGrantExt</a> grant = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga37eda5ba5d763a1c76851286a2c3ab2b">qar_member_hub_invitation_app_grant_ext_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    grant.<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationappgrantext/#af9b727ed534ac4ef09d5cb421c33ceaf">app_tag</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#afb72b2ee4b2c19387ba10c1017ae411b">GRANT_TAG</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationinit/#a7fdeab07e2d3be995737a8eb44c296b4">header</a>.<a href="/api/qar-streaming-c/structs/qarstructureheader/#a10911ac494fae9cb85f835c9097c8c09">next</a> = &amp;grant.<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationappgrantext/#a77145836672c252b90d18c50da390ff7">header</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae30aa6c3078a69a61503c13441a7f364">QarMemberHubInvitation</a>* invitation = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> created = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gadd1c2ebfc9795ae01af0877137860134">qar_runtime_create_member_hub_invitation</a>(runtime, &amp;init, NULL, &amp;invitation);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_create_member_hub_invitation"</span><span class="doxyHighlight">, created);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(created, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a243e6f6302689fb6f32f2fab2e27793c">QAR_STATUS_MEMBER_SPONSOR_NOT_ALLOWED</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Ask the operator to allow this app to bring in member hubs.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> size = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    uint8_t* bytes = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(created))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> sized = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gafbd9ade926a386cadaff0742eaa11d63">qar_member_hub_invitation_serialized_size</a>(invitation, &amp;size);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(sized) &amp;&amp; size &gt; 0 &amp;&amp; size &lt;= <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#afbf3c0bef8df8ed7d84d698f893822cc">MAX_INVITATION_BYTES</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            bytes = (uint8_t*)calloc(1, size);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_member_hub_invitation_serialized_size"</span><span class="doxyHighlight">, sized);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(bytes != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> serialized =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga8fe1dff218a4928242d350a2bd446422">qar_member_hub_invitation_serialize</a>(invitation, bytes, size, &amp;written);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_member_hub_invitation_serialize"</span><span class="doxyHighlight">, serialized); </span><span class="doxyHighlightComment">/* never the bytes */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* stdout stands in for your channel to the other PC. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(serialized) &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#ad509f9129c670bd08a83e1de29fdfa27">set_binary</a>(stdout)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; fwrite(bytes, 1, written, stdout) == written &amp;&amp; fflush(stdout) == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            exit_code = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"The invitation was not handed over.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        memset(bytes, 0, size); </span><span class="doxyHighlightComment">/* clear the secret before freeing it */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        free(bytes);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga6b36154f4fc12747dd89d00c7b11590d">qar_member_hub_invitation_handle_destroy</a>(invitation); </span><span class="doxyHighlightComment">/* NULL is ignored */</span></span></div>

</div>


<p>What the primary hub checks:</p>


<ul class="doxyList ">
<li>The calling process is an app it approved (the hub identifies it from Windows, as for a local app: <a href="/api/qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding">Local App Onboarding</a>). This example joins as a local app first so the user can approve it. Unknown: <span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_APPROVAL_DENIED</span>.</li>
<li>The operator gave that approval the right to bring in member hubs, with quota left: otherwise <span class="doxyComputerOutput">QAR_STATUS_MEMBER_SPONSOR_NOT_ALLOWED</span> or <span class="doxyComputerOutput">QAR_STATUS_MEMBER_SPONSOR_QUOTA_EXCEEDED</span>.</li>
<li>The hub on this PC is a primary, not a member itself (<span class="doxyComputerOutput">QAR_STATUS_SESSION_WIDE_ACTION_ON_MEMBER</span>).</li>
<li>The grant's tag follows the app tag rules (<span class="doxyComputerOutput">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</span> otherwise).</li>
</ul>

<p>The invitation is signed by the primary hub, valid 24 h and for one hub by default (<a href="/api/qar-streaming-c/structs/qarmemberhubinvitationinit">QarMemberHubInvitationInit</a>), and listed in the primary's visualizer, where the operator can revoke it. It is a <b>bearer secret</b>: whoever holds it can join a hub until it expires or is used up. Send it only over an encrypted, authenticated channel, never log it, never put it on a command line.</p>


## Step 2: Join the Other PC's Hub as a Member {#remote_app_join}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarjoinhubasmemberinit">QarJoinHubAsMemberInit</a> join_init = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga5de5775d9532204cb87f6f94223b533d">qar_join_hub_as_member_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    join_init.<a href="/api/qar-streaming-c/structs/qarjoinhubasmemberinit/#af0963ee2ff9eccdc247809a3b81a9e76">invitation</a> = invitation; </span><span class="doxyHighlightComment">/* borrowed for the call */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> joined_hub =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeefd959c0cf0f224d38b069a4ee34c3a">qar_runtime_join_hub_as_member</a>(runtime, &amp;join_init, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c/#a6e7b95a63e2004498e13950d95bf06f5">on_progress</a>, NULL, NULL);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_join_hub_as_member"</span><span class="doxyHighlight">, joined_hub);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(joined_hub, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a9daa9ffbfbc0071e7a1851fe312fd6db">QAR_STATUS_TIMEOUT</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"The join is committed; run join again once the hub is back.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<ul class="doxyList ">
<li>This joins the <b>hub</b> of that PC, not the app. The call starts the installed hub when none runs, checks the invitation's signature and expiry, checks that this PC trusts the primary (an administrator's allow-list, else the primary this hub joined first), joins and waits through the hub's restart into the primary's session.</li>
<li>Typical failures: <span class="doxyComputerOutput">QAR_STATUS_MEMBER_INVITATION_EXPIRED</span>, <span class="doxyComputerOutput">_USED_UP</span>, <span class="doxyComputerOutput">_REVOKED</span> (ask for a new invitation), <span class="doxyComputerOutput">_PRIMARY_NOT_ALLOWED</span> (this PC does not trust that primary), <span class="doxyComputerOutput">QAR_STATUS_PRIMARY_UNREACHABLE</span>, <span class="doxyComputerOutput">QAR_STATUS_TIMEOUT</span> (the join is committed; calling again succeeds once the hub is back).</li>
<li>Called again for the primary it already belongs to, it succeeds at once.</li>
</ul>

## Step 3: Onboard, Redeeming the Grant {#remote_app_redeem}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> joined = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#aa92e7d63695b1c48c222bc2a2c176d0f">onboard_local</a>(runtime, NULL, invitation, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_onboard (remote app)"</span><span class="doxyHighlight">, joined);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(joined, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a06b5d3c3901eb657c6b8f0df0c51b02e">QAR_STATUS_ONBOARDING_APPROVAL_DENIED</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"The grant already admitted another app, or it was revoked.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>

</div>


<ul class="doxyList ">
<li>The first executable that redeems the grant is approved on the primary without a prompt and recorded by its publisher (signed) or file hash (unsigned). A different executable is refused afterwards (<span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_APPROVAL_DENIED</span>), also with a later invitation of the same app and tag.</li>
<li>The primary picks the peer id and remembers it under the grant's tag; no <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a> is needed.</li>
<li>With a grant, the issuing app's own approval is not extended to the member hub: the grant admits this one app only.</li>
</ul>

## Step 4: Every Later Start {#remote_app_later}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* No tag needed: the primary remembers a granted app under the grant's</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * tag, whatever tag the app sends. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> joined = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#aa92e7d63695b1c48c222bc2a2c176d0f">onboard_local</a>(runtime, NULL, NULL, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a66449d0587b270beeb19b908cb25fdd2">report</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_onboard (remote app)"</span><span class="doxyHighlight">, joined);</span></span></div>

</div>


<p>A plain local onboard: the app is approved now, so no invitation and no prompt are needed, and the primary gives it the same peer id while no other live process holds it.</p>


## What Is Stored, and for How Long {#remote_app_stored}


<ul class="doxyList ">
<li>Either app: nothing; onboarding ids stay zero.</li>
<li>The channel: the invitation, until used up or expired (default one hub, 24 h).</li>
<li>The remote app's memory: key and a 30-minute certificate, renewed while it runs, as for any local app.</li>
<li>The primary hub: the granted approval (until revoked) and the remembered peer id (until unused for 30 days).</li>
</ul>

<p>Revoking the issuing app's approval, or the granted one, on the primary revokes the remote app and forgets its peer id.</p>


<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
