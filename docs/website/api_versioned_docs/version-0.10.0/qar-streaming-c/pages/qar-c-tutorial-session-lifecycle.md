---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-session-lifecycle
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# Session Lifecycle




## What You Will Learn {#session_lifecycle_intro}


<ul class="doxyList ">
<li>Read the session's lifecycle state with <a href="/api/qar-streaming-c/groups/qar-c-session/#gabf5da8556c8fbbff8d981e634b1d7f11">qar_session_get_lifecycle_state()</a></li>
<li>Subscribe to its changes with <a href="/api/qar-streaming-c/groups/qar-c-session/#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle()</a>, keep the callback short and react on the app's own thread</li>
<li>Notice a move into a new session by a change of the session id, not by one particular state, and get or create what the app owns again</li>
<li>Recover from QAR_SESSION_LIFECYCLE_STATE_RE_PAIR_REQUIRED: destroy the session, onboard again, recreate what the app owns</li>
</ul>

## When It Matters {#session_lifecycle_when}


<p>A session follows its hub by itself. When the hub's operator starts a new session, or the hub joins another hub as its member, the same QarSession moves into the new session and keeps everything the app created or took over with a get_or_create call: its app volumes, GUI panels and rooms are proposed again, senders renegotiate and frames pause for a few seconds. Objects of other peers disappear until their owners have moved too. Only the session id changes.</p>


<p>On each new session id the app still calls get_or_create again for every common name it owns. The calls are idempotent: each returns the same id, takes the object over when it is there (a previous run of the app may have left it) and re-creates it when it is missing. After onboarding again they are the only way the app's objects come back.</p>


<p>A hub reset to a new install, a revoked approval, or a peer that missed too many rotations ends the session for good: RE_PAIR_REQUIRED. Nothing is retried, and the app must onboard again.</p>


## Build and Run {#session_lifecycle_run}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --build --preset x64-windows-debug --target session_lifecycle</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">./build/x64-windows/Debug/session_lifecycle.exe [run-seconds]</span></span></div>

</div>


<p>While it runs (default 300 s), start a new session in the QAROS Visualizer to see a move, or revoke the app's approval to see RE_PAIR_REQUIRED and the new approval prompt.</p>


## Step 1: A Short Callback {#session_lifecycle_callback}


<p>The callback runs on a library thread. It copies the state into a mailbox and returns; <span class="doxyComputerOutput">info</span> and its <span class="doxyComputerOutput">reason</span> are valid only during the call. Never destroy the session or the library from it.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The newest lifecycle state, handed from the library thread to main. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/lifecyclemailbox">LifecycleMailbox</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    CRITICAL_SECTION <a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ab1a74da0d677f808348d02c935754465">lock</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/lifecyclemailbox/#a939462a058adcb4ddc114c907b29827e">has_news</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo">QarSessionLifecycleInfo</a> <a href="/api/qar-streaming-c/structs/lifecyclemailbox/#af92d80f91acc623af6c7f4d9d79473fd">latest</a>; </span><span class="doxyHighlightComment">/* `reason` is not kept: see below */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ade19bcbbfea711ea3fd8df87173fa550">reason</a>[256];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/lifecyclemailbox">LifecycleMailbox</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a1db66485566e1916da45f848689a2861">on_lifecycle</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo">QarSessionLifecycleInfo</a>* info, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/lifecyclemailbox">LifecycleMailbox</a>* mailbox = (<a href="/api/qar-streaming-c/structs/lifecyclemailbox">LifecycleMailbox</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    EnterCriticalSection(&amp;mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ab1a74da0d677f808348d02c935754465">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#af92d80f91acc623af6c7f4d9d79473fd">latest</a> = *info;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#af92d80f91acc623af6c7f4d9d79473fd">latest</a>.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a232649ce58c7f086b7d136cb46569bf5">reason</a> = NULL; </span><span class="doxyHighlightComment">/* valid only during this callback */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    snprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ade19bcbbfea711ea3fd8df87173fa550">reason</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ade19bcbbfea711ea3fd8df87173fa550">reason</a>), </span><span class="doxyHighlightStringLiteral">"%s"</span><span class="doxyHighlight">, info-&gt;<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a232649ce58c7f086b7d136cb46569bf5">reason</a> != NULL ? info-&gt;<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a232649ce58c7f086b7d136cb46569bf5">reason</a> : </span><span class="doxyHighlightStringLiteral">""</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#a939462a058adcb4ddc114c907b29827e">has_news</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    LeaveCriticalSection(&amp;mailbox-&gt;<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ab1a74da0d677f808348d02c935754465">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


## Step 2: Subscribe {#session_lifecycle_subscribe}


<p>The first callback carries the current state. The subscription belongs to its cancel token: destroying the token ends it and waits for a running callback.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Subscribe to the session's lifecycle. Returns the token owning the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  subscription, or NULL on failure. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>*</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#afd88e86518d341862ab5b486c196f382">subscribe_lifecycle</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/lifecyclemailbox">LifecycleMailbox</a>* mailbox)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* token = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> created = <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(created) || token == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_cancel_token_create"</span><span class="doxyHighlight">, created);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> subscribed = <a href="/api/qar-streaming-c/groups/qar-c-session/#ga2ccdd1cab70d48a6109f2fef19296cf8">qar_session_subscribe_lifecycle</a>(session, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a1db66485566e1916da45f848689a2861">on_lifecycle</a>, mailbox, token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(subscribed))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_session_subscribe_lifecycle"</span><span class="doxyHighlight">, subscribed);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> token;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


## Step 3: React on the App's Thread {#session_lifecycle_react}


<ul class="doxyList ">
<li>A move reports MIGRATING with the old id, then CONNECTED with the new id, the previous id and a cause. A move whose new session answers late reports HUB_UNREACHABLE with the new id first, and a callback that falls behind sees only the newest state. Compare the session id with the last one seen.</li>
<li>The cause (ROTATED, JOINED_PRIMARY) is for logs only: the move is the same, and a join can be reported as ROTATED.</li>
<li>HUB_UNREACHABLE alone needs nothing: the session keeps trying.</li>
<li>On a new session id, get or create what the app owns again.

<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        EnterCriticalSection(&amp;mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ab1a74da0d677f808348d02c935754465">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> has_news = mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#a939462a058adcb4ddc114c907b29827e">has_news</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo">QarSessionLifecycleInfo</a> info = mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#af92d80f91acc623af6c7f4d9d79473fd">latest</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> reason[</span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ade19bcbbfea711ea3fd8df87173fa550">reason</a>)];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(reason, mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ade19bcbbfea711ea3fd8df87173fa550">reason</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(reason));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#a939462a058adcb4ddc114c907b29827e">has_news</a> = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        LeaveCriticalSection(&amp;mailbox.<a href="/api/qar-streaming-c/structs/lifecyclemailbox/#ab1a74da0d677f808348d02c935754465">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!has_news)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"State %s%s%s\n"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a70388b7aa2d39d5d11b44ff3ea784be5">state_name</a>(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#aafe4e14b3be4211b462732e5e782c827">state</a>), reason[0] != </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight"> ? </span><span class="doxyHighlightStringLiteral">": "</span><span class="doxyHighlight"> : </span><span class="doxyHighlightStringLiteral">""</span><span class="doxyHighlight">, reason);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(memcmp(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a58c8701ffb41e5f0f9e21a5516b059c8">session_id</a>.<a href="/api/qar-streaming-c/structs/qarsessionid/#a6c54fffb320fba9034b04985c4a2ff3b">data</a>, seen_id.data, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(seen_id.data)) != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* A new session: re-read whatever the app keyed by the session id,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * and get or create what the app owns again (the same ids; a</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * missing object comes back). Handles and senders are still there. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            seen_id = info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a58c8701ffb41e5f0f9e21a5516b059c8">session_id</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a19f1d002e87f01d24a31153e8bbed4ae">print_session_id</a>(</span><span class="doxyHighlightStringLiteral">"Now in session"</span><span class="doxyHighlight">, &amp;info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a58c8701ffb41e5f0f9e21a5516b059c8">session_id</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a311bfea36fe3774e7d267d470b6471d9">has_previous_session</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a19f1d002e87f01d24a31153e8bbed4ae">print_session_id</a>(</span><span class="doxyHighlightStringLiteral">"  moved from"</span><span class="doxyHighlight">, &amp;info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#a85c940d0d40d63b54d5269c789450465">previous_session_id</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"  because %s\n"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a747e2a6309ac5552e2dbc5bf3c2886bc">cause_name</a>(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#ac3c91da3be283e27a38dd928c5cac803">cause</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#aafe4e14b3be4211b462732e5e782c827">state</a> != <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9b8f5e5119ddc357cfdf793efc7719c1aedaee28ed71d2f0a7e469eca1a67ae10">QAR_SESSION_LIFECYCLE_STATE_RE_PAIR_REQUIRED</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               &amp;&amp; !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#af05cac080389704f8db539c863b6b5de">get_or_create_owned_objects</a>(session))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"Could not get or create the app's volume in the new session.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>

</div></li>
</ul>

## Step 4: Onboard Again After RE\_PAIR\_REQUIRED {#session_lifecycle_repair}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(info.<a href="/api/qar-streaming-c/structs/qarsessionlifecycleinfo/#aafe4e14b3be4211b462732e5e782c827">state</a> == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9b8f5e5119ddc357cfdf793efc7719c1aedaee28ed71d2f0a7e469eca1a67ae10">QAR_SESSION_LIFECYCLE_STATE_RE_PAIR_REQUIRED</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* Terminal: nothing is retried. Leave the old session, join again</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * (the user may be asked to approve the app again) and recreate</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * what the app owns. Here, on the app's thread, never in the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * callback. A hub that keeps refusing is not asked forever. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span><span class="doxyHighlightStringLiteral">"The hub no longer admits this app. Joining again ...\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#af30bb2cbfb4e74729a21941df5567da8">stop_session</a>(session, token, &amp;mailbox);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(++joins_again &gt; 3)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"Still refused after 3 joins; giving up.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                exit_code = 6;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/session-lifecycle-c/#a2fdc2d2c044e6970b35a01ba186d539b">start_session</a>(runtime, &amp;mailbox, &amp;session, &amp;token, &amp;seen_id))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                exit_code = 6;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>

</div>


<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
