---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-gui-panels
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# GUI Panel Operations




## What you build {#gui_panels_what}


<p>A small program that puts a web panel into the shared QAROS room. It subscribes to the panel's updates, then moves, resizes, minimizes and navigates the panel, and prints each distinct update the subscription delivers. It then lists every panel in the session and closes its own.</p>


<p>What you will learn:</p>


<ul class="doxyList ">
<li>how a panel's common name makes creation idempotent,</li>
<li>how to subscribe to one panel's updates, and why the callback needs a lock,</li>
<li>why an update tells you that the panel changed, not what you should apply,</li>
<li>when it is safe to end a subscription and free the state its callback uses,</li>
<li>which handles you destroy, and in which order.</li>
</ul>

## Before you start {#gui_panels_before}


<ul class="doxyList ">
<li><b>Windows</b>, with QAROS installed on the Hub machine. The program runs on the Hub machine. Joining as a local app starts the Hub when it is not running.</li>
<li><b>Joining.</b> The program joins the Hub as a local app: click <b>Allow</b> in the QAROS approval prompt on the first run of the executable. Nothing is stored, and later runs join without a prompt while the executable is unchanged.</li>
<li><b>The examples built</b>, with the repository's CMake presets (MSVC).</li>
</ul>

## Run it {#gui_panels_run}


<p>From the repository root, in a Developer PowerShell for Visual Studio:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --preset x64-windows</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --build --preset x64-windows-debug --target gui_panel_operations</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\gui_panel_operations.exe</span></span></div>

</div>


<p>The program loads the runtime of the installed QAROS. To load another one, such as a development build, add <span class="doxyComputerOutput">--qaros-library=PATH</span> with the path of its <span class="doxyComputerOutput">qar-streaming-c.dll</span>. Any other argument prints the usage and exits with 1.</p>


<p>Expected output after the join messages (<span class="doxyComputerOutput">&lt;...&gt;</span> stands for values of your own run; the library's own log lines are left out):</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">GUI panel </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">: &lt;16 hex bytes&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#gad8b91f89d8e711acfda677ffa85d0be4">qar_gui_panels_subscribe_panel_updates</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga88a8b5119ef11a2dc70d8b054c2ea95f">qar_gui_panels_update_pose</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#gae5f7577e17d42493143bd37b31971c9f">qar_gui_panels_change_size</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#gadb86352d6421388d3979163ac2541516">qar_gui_panels_set_state</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga52f5db0bab40989e7aa4c57a2f280dbc">qar_gui_panels_navigate_to_uri</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Update: position(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;h&gt;) state=&lt;STATE&gt; uri='&lt;uri&gt;'</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Update: ...</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Received &lt;n&gt; updates, printed &lt;m&gt;: the others matched the update printed before them.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">- Panel </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">: &lt;16 hex bytes&gt; name='&lt;name&gt;' position(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;h&gt;) state=&lt;STATE&gt; uri='&lt;uri&gt;'</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga7151e36d0c019e4eb5a30648f9ef738d">qar_gui_panels_close_panel</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>: SUCCESS (code=0)</span></span></div>

</div>


<p>In the room you see the panel appear, shrink and minimize, then disappear when the program closes it.</p>


<p>When no update arrives within 10 s of the changes, the line <span class="doxyComputerOutput">No update of the panel arrived within 10 s of the changes.</span> replaces the <span class="doxyComputerOutput">Update:</span> lines, the listing is left out, and the program exits with 1.</p>


<p>The Hub delivers updates on its own schedule and reports your own changes back to you, often several times. A few changes can arrive as dozens of updates, most of them the same to the millimeter, and an update can carry an older state than the one you set. That is why the program prints only an update that differs from the last one it printed, and why the <span class="doxyComputerOutput">Update:</span> lines need not match the calls one to one. When no update repeated another, the <span class="doxyComputerOutput">Received</span> line ends after <span class="doxyComputerOutput">printed &lt;m&gt;</span>.</p>


<p>Exit codes: 0 when every step succeeded; 1 for an unknown argument, when a call failed (the line before names it and its status), or when no update of the panel arrived within 10 s of the changes; 2 when no runtime loaded; 3 to 7 for a refused local-app join (the program prints what to do): 3 when it could not start or reach the Hub, 4 when the approval was denied, 5 when nobody answered in time, 6 when the program answering is not the installed QAROS, 7 when the executable no longer matches its approval.</p>


## Walkthrough {#gui_panels_walkthrough}


### 1. Get a session {#gui_panels_session}


<p>A panel is shared session state: every peer sees the same panel at the same place. So everything starts with a session. The program loads the runtime, creates a runtime handle and joins with the helpers of <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>: <span class="doxyComputerOutput">example_join_session</span> joins the Hub on this machine as a local app with the program's app tag.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> known_flags[] = { </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a709950fc3af5137fbf8abebeba9047f2">example_arguments_are_known</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           argc,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           argv,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           known_flags,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags[0]),</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"[--qaros-library=PATH]"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* library_path = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a56a9747b6b05320fa0c881d9b69b44ad">example_library_path</a>(argc, argv);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ac13b248c81e8233cf85f809b74892fba">example_load_library</a>(library_path);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#abed0ac3734c7df75cf4636bc5631d306">example_create_runtime</a>(NULL, &amp;runtime))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(runtime, </span><span class="doxyHighlightStringLiteral">"GUI Panel Peer"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a422f05ba479e8d128fac65862be35bb6">run_panel_steps</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Children before parents: session, runtime, then the library. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(session != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>(runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>

</div>


<p>The <a href="/api/qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding">Local App Onboarding</a> tutorial explains the local-app join, its approval prompt and its app tag.</p>


### 2. Get or create the panel {#gui_panels_create}


<p>A panel is identified by its <b>common name</b>, not by a handle. <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create()</a> returns the panel with that name and creates it the first time, so the same call is safe on every start: a restarted app reattaches to its panel instead of adding a second one. The id derives from the name. Use a DNS-style, app-scoped name and keep it stable across versions.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#abf72fde7a258a4c6292064844edd35cc">get_or_create_panel</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/qarguipanelid">QarGuiPanelId</a>* out_panel_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarguipanelinit">QarGuiPanelInit</a> panel_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga18a71cf97c53dbf7ecb2506d469f2221">qar_gui_panel_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The identity: stable, ASCII, scoped to your app. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#a32f6fbc23514dc738fd2626dd55858f8">common_name</a> = </span><span class="doxyHighlightStringLiteral">"tutorial-panel.examples.qaros"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#a7e7ea1e4b461b0b1e741499a9c9c7869">display_name</a> = </span><span class="doxyHighlightStringLiteral">"Tutorial Panel"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#ad23ccc05995e70c8ab57cd5f86666f58">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#ad23ccc05995e70c8ab57cd5f86666f58">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = 0.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#ad23ccc05995e70c8ab57cd5f86666f58">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = 1.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#ad23ccc05995e70c8ab57cd5f86666f58">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.2f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#a99a1421c70ebea7911196f029f64fb40">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga752d00e64781ba17bd770ea32f24f898">qar_gui_panel_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#a99a1421c70ebea7911196f029f64fb40">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a636241e50d8269f2da8cd06244fd1e45">width_meters</a> = 1.2f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    panel_init.<a href="/api/qar-streaming-c/structs/qarguipanelinit/#a99a1421c70ebea7911196f029f64fb40">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a1f80787522197037b60623db51f58f39">height_meters</a> = 0.7f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_panel_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga1119ac424b5f2d87acf2e423d565df51">qar_gui_panel_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_get_or_create"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create</a>(session, &amp;panel_init, out_panel_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"GUI panel id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(out_panel_id-&gt;<a href="/api/qar-streaming-c/structs/qarguipanelid/#aadfd0f935c84663124e8a52caf0c071d">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The call does not say whether it created the panel or found it. This program closes its panel at the end, so a normal run creates it; after a run that ended early, it finds the one left behind.</p>


<p>The pose is the <b>midpoint of the panel's top edge</b> in room space, not its center; the surface hangs below it (<a href="/docs/developer-guide/coordinate-systems">Coordinate Systems</a>). <a href="/api/qar-streaming-c/structs/qarguipanelsize/#ab010ed5f80f1d333bf08edf1fb15684e">QarGuiPanelSize::content_scale</a> zooms the web content; the default keeps it at 1. With no content extension chained to the init, the panel starts with the default website content until you navigate it.</p>


<p>What can go wrong: the common name must be ASCII, and the runtime rejects any other. Put other text in <span class="doxyComputerOutput">display_name</span>. When the call fails, the program stops: every later call needs the panel id.</p>


### 3. Subscribe before you change anything {#gui_panels_subscribe}


<p>Other peers, other apps and users grabbing the panel all change it. A subscription tells you when. Subscribe before your own changes so you do not miss any.</p>


<p>The callback runs on a <b>library thread</b>, while your main thread does something else. It receives a QarGuiPanel handle that the library owns and that is valid only during the call: read what you need with the <span class="doxyComputerOutput">qar_gui_panel_get_*</span> getters, copy it, and do not destroy the handle. Keep the callback short and do not call blocking QAROS functions from it.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** What the update callback shares with the main thread. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/panelupdatelog">PanelUpdateLog</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a> <a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/panelupdatelog/#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/panelupdatelog/#ac4e0e6a138150f53a2b774e6e81c9abd">printed_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/panelupdatelog/#ac8987817b7ff17861ef04592c30bb02f">has_last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a> <a href="/api/qar-streaming-c/structs/panelupdatelog/#a98e023386e9aeb29a020b3c5b0ae196f">last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/panelupdatelog">PanelUpdateLog</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Runs on a library thread for every update of the subscribed panel.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  The handle belongs to the library and is valid during this call only:</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  copy what you need, never destroy it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a27e6be1e1e5f0d26eb9cf70019d1127a">on_panel_update</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a94027a9e702d7d3f95c7d9202e86eb3a">QarGuiPanel</a>* panel, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/panelupdatelog">PanelUpdateLog</a>* update_log = (<a href="/api/qar-streaming-c/structs/panelupdatelog">PanelUpdateLog</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a> snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a6e51b6b6360e19697318ea9baae5baff">read_panel_snapshot</a>(panel, &amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6cdbeca42ee02834a8637468a92d7030">example_lock_acquire</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading a GUI panel update"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        !update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#ac8987817b7ff17861ef04592c30bb02f">has_last_printed</a> || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a3ff67562d93d055b433319393fbb7e9c">same_panel_snapshot</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#a98e023386e9aeb29a020b3c5b0ae196f">last_printed</a>, &amp;snapshot)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* The Hub repeats updates; print only one that differs from the last</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">         * one printed. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#a98e023386e9aeb29a020b3c5b0ae196f">last_printed</a> = snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#ac8987817b7ff17861ef04592c30bb02f">has_last_printed</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#ac4e0e6a138150f53a2b774e6e81c9abd">printed_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Update: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#aedc89f7feae252daa927b4de7818850c">print_panel_snapshot</a>(&amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af46bf5e499f8a6908a9b5305d5a824f6">example_lock_release</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The callback and the main thread share the update log, so a lock guards it. The callback skips an update that matches the last one it printed: the Hub repeats updates, and a repeat tells you nothing new.</p>


<p>A repeat need not be equal to the bit. Its pose and size can differ from the earlier report below any precision you print or see, so comparing floats with <span class="doxyComputerOutput">==</span> takes most repeats for changes. Compare at the precision your app cares about. This program allows a millimeter for pose and size, and compares the state and the address exactly:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Whether two updates show the same panel: pose and size at the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  precision of example_same_pose, state and address exactly. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a3ff67562d93d055b433319393fbb7e9c">same_panel_snapshot</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a>* first, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a>* second)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(&amp;first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a1f81a9efd492f1d9582f49f8252894da">pose</a>, &amp;second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a1f81a9efd492f1d9582f49f8252894da">pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a636241e50d8269f2da8cd06244fd1e45">width_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a636241e50d8269f2da8cd06244fd1e45">width_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a1f80787522197037b60623db51f58f39">height_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a1f80787522197037b60623db51f58f39">height_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#ab010ed5f80f1d333bf08edf1fb15684e">content_scale</a>, second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a8decbb92286bb1f940b06608a79c0c71">size</a>.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#ab010ed5f80f1d333bf08edf1fb15684e">content_scale</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a66ccbad942b7d0ab302761980faf982e">EXAMPLE_SAME_FACTOR</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a43325369e3ad851f36a65e606f72d7ef">state</a> == second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a43325369e3ad851f36a65e606f72d7ef">state</a> &amp;&amp; strcmp(first-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a1929809f51390fcb9e1a6b715dd6f1d5">content_uri</a>, second-&gt;<a href="/api/qar-streaming-c/structs/panelsnapshot/#a1929809f51390fcb9e1a6b715dd6f1d5">content_uri</a>) == 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The tolerances are in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, shared with <a href="/api/qar-streaming-c/pages/qar-c-tutorial-app-volumes">App Volume Management</a> :</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The Hub reports a value back that can differ from the one you set, and from</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * its own earlier report, below the precision anyone sees. Compared exactly,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * such an echo looks like a change. So compare at the precision your app</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * cares about. These samples print centimeters; a millimeter is far below</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * what a viewer notices. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_SAME_LENGTH_METERS 0.001f</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* For each component of a unit quaternion: 0.0001 is about a hundredth of a</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * degree. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_SAME_ROTATION 0.0001f</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* For a factor such as a scale: one part in a thousand. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_SAME_FACTOR 0.001f</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> first, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> second, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tolerance)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> fabsf(first - second) &lt;= tolerance;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Whether two poses are the same at the precision above. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* first, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* second)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> length = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> rotation = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af8f31bb010adb6077a984fb5a67b3755">EXAMPLE_SAME_ROTATION</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, length)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, length)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>, length)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, rotation)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, rotation)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>, rotation)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a>, second-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a>, rotation);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>Every <span class="doxyComputerOutput">qar_*_subscribe_*</span> call hands its subscription to a cancel token. The token is how you end it (step 5).</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/panelupdatelog">PanelUpdateLog</a> update_log;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;update_log, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(update_log));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af9389b8775cdb6c6eeda74a4355ef455">example_lock_init</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* subscription_token = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_create"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_subscribe_panel_updates"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-gui/#gad8b91f89d8e711acfda677ffa85d0be4">qar_gui_panels_subscribe_panel_updates</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               session, panel_id, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a27e6be1e1e5f0d26eb9cf70019d1127a">on_panel_update</a>, &amp;update_log, subscription_token</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga82a174ff07daf6f0c08da4202f344447">qar_gui_panels_subscribe_updates()</a> works the same way for every panel in the session; <a href="/api/qar-streaming-c/groups/qar-c-gui/#gad8b91f89d8e711acfda677ffa85d0be4">qar_gui_panels_subscribe_panel_updates()</a> filters to one.</p>


### 4. Change the panel {#gui_panels_change}


<p>Every change goes through the session and the panel id. Each call is checked, and the first failure stops the chain.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a4681384d207248cd6d01e95bcf65be2e">change_panel</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarguipanelid">QarGuiPanelId</a>* panel_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> new_pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    new_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = 0.2f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    new_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = 1.6f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    new_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarguipanelsize">QarGuiPanelSize</a> new_size = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga752d00e64781ba17bd770ea32f24f898">qar_gui_panel_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    new_size.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a636241e50d8269f2da8cd06244fd1e45">width_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    new_size.<a href="/api/qar-streaming-c/structs/qarguipanelsize/#a1f80787522197037b60623db51f58f39">height_meters</a> = 0.6f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_update_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga88a8b5119ef11a2dc70d8b054c2ea95f">qar_gui_panels_update_pose</a>(session, panel_id, &amp;new_pose)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_change_size"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae5f7577e17d42493143bd37b31971c9f">qar_gui_panels_change_size</a>(session, panel_id, &amp;new_size)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_set_state"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-gui/#gadb86352d6421388d3979163ac2541516">qar_gui_panels_set_state</a>(session, panel_id, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a2e9bb864d68409e9d78a8a5e2e358c6ba9e12b2178b4be52f8af3e7d274e39969">QAR_GUI_PANEL_STATE_MINIMIZED</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_navigate_to_uri"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga52f5db0bab40989e7aa4c57a2f280dbc">qar_gui_panels_navigate_to_uri</a>(session, panel_id, </span><span class="doxyHighlightStringLiteral">"https://example.com/tutorial"</span><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga88a8b5119ef11a2dc70d8b054c2ea95f">qar_gui_panels_update_pose()</a> moves the top-edge midpoint.</li>
<li><a href="/api/qar-streaming-c/groups/qar-c-gui/#gae5f7577e17d42493143bd37b31971c9f">qar_gui_panels_change_size()</a> changes the physical size and the content scale together.</li>
<li><a href="/api/qar-streaming-c/groups/qar-c-gui/#gadb86352d6421388d3979163ac2541516">qar_gui_panels_set_state()</a> switches between <span class="doxyComputerOutput">QAR_GUI_PANEL_STATE_VISIBLE</span>, <span class="doxyComputerOutput">_MINIMIZED</span> and <span class="doxyComputerOutput">_HIDDEN</span>. To remove a panel, close it (step 7).</li>
<li><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga52f5db0bab40989e7aa4c57a2f280dbc">qar_gui_panels_navigate_to_uri()</a> points the panel at web content.</li>
</ul>

<p>What can go wrong: <span class="doxyComputerOutput">QAR_STATUS_GUI_PANEL_INVALID_ID</span> means no panel has that id, for example because another peer closed it. Call <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create()</a> again if your app still needs it. <span class="doxyComputerOutput">QAR_STATUS_GUI_PANEL_CHANGE_NOT_PERMITTED</span> from the navigate call means the panel shows a stream, not a website.</p>


### 5. Receive the updates, then end the subscription {#gui_panels_receive}


<p>The program waits up to 10 s for the first update, then until no update has arrived for half a second, and then ends the subscription. The Hub can take a few seconds to deliver the first update, so a quiet period alone could end before anything arrived. When no update comes within 10 s, the program says so, skips the listing, closes the panel and exits with 1: a program that follows updates and sees none should not report success.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> changed = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a4681384d207248cd6d01e95bcf65be2e">change_panel</a>(session, panel_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> updated = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(changed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        updated = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aa2da33e1a3eab3b1e7d98c0e6a47fc51">example_wait_for_updates</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>, &amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!updated)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightStringLiteral">"No update of the panel arrived within %u s of the changes.\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a48e126c15e3173dbb963824cc1e9b365">EXAMPLE_FIRST_UPDATE_TIMEOUT_MS</a> / 1000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p>The wait lives in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, shared with <a href="/api/qar-streaming-c/pages/qar-c-tutorial-app-volumes">App Volume Management</a>. The callback counts updates under the lock, so the wait reads the count under the same lock:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The Hub delivers the first update on its own schedule, which can take a few</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * seconds after the subscription. Ten seconds leaves room for that and still</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * ends a run in which no update comes. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_FIRST_UPDATE_TIMEOUT_MS 10000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* After the first update, how long the wait lasts without one more. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_UPDATE_QUIET_PERIOD_MS 500u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_UPDATE_POLL_INTERVAL_MS 50u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ad556d49046cdde8e90a4b0f6d7022d57">example_read_locked_count</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a>* lock, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight">* count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6cdbeca42ee02834a8637468a92d7030">example_lock_acquire</a>(lock);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> value = *count;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af46bf5e499f8a6908a9b5305d5a824f6">example_lock_release</a>(lock);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> value;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Wait for the first update, then until no update has arrived for</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  EXAMPLE_UPDATE_QUIET_PERIOD_MS. received_count is the counter a callback</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  increments while holding lock. Returns false when no update arrived within</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  EXAMPLE_FIRST_UPDATE_TIMEOUT_MS. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aa2da33e1a3eab3b1e7d98c0e6a47fc51">example_wait_for_updates</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a>* lock, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight">* received_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> waited_milliseconds = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ad556d49046cdde8e90a4b0f6d7022d57">example_read_locked_count</a>(lock, received_count) == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(waited_milliseconds &gt;= <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a48e126c15e3173dbb963824cc1e9b365">EXAMPLE_FIRST_UPDATE_TIMEOUT_MS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aed2f1053aa80df5b52832f28d522a80a">example_sleep_milliseconds</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0d356ee598f0631e620eb7d26c61120a">EXAMPLE_UPDATE_POLL_INTERVAL_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        waited_milliseconds += <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0d356ee598f0631e620eb7d26c61120a">EXAMPLE_UPDATE_POLL_INTERVAL_MS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> last_count = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ad556d49046cdde8e90a4b0f6d7022d57">example_read_locked_count</a>(lock, received_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> quiet_milliseconds = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(quiet_milliseconds &lt; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a59758ae665fb6a18479018511e436bb0">EXAMPLE_UPDATE_QUIET_PERIOD_MS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aed2f1053aa80df5b52832f28d522a80a">example_sleep_milliseconds</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0d356ee598f0631e620eb7d26c61120a">EXAMPLE_UPDATE_POLL_INTERVAL_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> count = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ad556d49046cdde8e90a4b0f6d7022d57">example_read_locked_count</a>(lock, received_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(count != last_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            last_count = count;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            quiet_milliseconds = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            quiet_milliseconds += <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0d356ee598f0631e620eb7d26c61120a">EXAMPLE_UPDATE_POLL_INTERVAL_MS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Once this returns, no callback runs and none starts: the log is ours. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> cancelled = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_cancel"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel</a>(subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Received %u updates, printed %u"</span><span class="doxyHighlight">, update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a>, update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#ac4e0e6a138150f53a2b774e6e81c9abd">printed_count</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#ac4e0e6a138150f53a2b774e6e81c9abd">printed_count</a> &lt; update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#a50b564d671b0cb7e93a2bcd6ac7a7e72">received_count</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">": the others matched the update printed before them"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">".\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/panelupdatelog/#adfec57552f67d590901a32b41f57a930">lock</a>);</span></span></div>

</div>


<p>A real application does not wait for a quiet period. It reads what the callback stored from its own loop, such as a UI frame, and never blocks a callback waiting for that loop.</p>


<p>Treat an update as news that the panel changed, not as an instruction. Expect your own changes to come back, repeated and sometimes older than what you set: skip an update that matches the last one you handled, and do not take an update for a user's action, since it may be the echo of your own call.</p>


<p>When <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel()</a> returns, a callback that was running on another thread has finished, and no callback starts afterwards. That is what makes it safe to read the counts without the lock, and to free the update log once the function returns. The guarantee comes with one rule: <b>never end a subscription while holding a lock its callback takes.</b> Ending it waits for the running callback; if that callback waits for your lock, neither returns. Ending a subscription from inside its own callback is allowed, and does not wait for that callback. The full rules are under <a href="/api/qar-streaming-c/groups/qar-c-cancel/#qar_c_subscription_end">Ending a subscription</a> in the API reference.</p>


### 6. List the panels {#gui_panels_list}


<p>The listing is a snapshot of every panel in the session, read with the count-then-fetch pattern: ask for the count, allocate that many handles, fetch them. You own each handle the fetch returns: read it, then destroy it. A fetch that returns an error may still have written some handles: destroy those too.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a1a0a99f0de8e6b0f958786258e204dff">print_listed_panel</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a94027a9e702d7d3f95c7d9202e86eb3a">QarGuiPanel</a>* panel)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarguipanelid">QarGuiPanelId</a> </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight"> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga1119ac424b5f2d87acf2e423d565df51">qar_gui_panel_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> name[<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a48c60e5b127e7195a52790c8cbcde601">QAR_MAX_STRING_LENGTH</a>] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/panelsnapshot">PanelSnapshot</a> snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="/api/qar-streaming-c/groups/qar-c-gui/#gacc1f3b175faf098aab42a4e7e4be4c88">qar_gui_panel_get_id</a>(panel, &amp;</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga8ecec7a810bdfa32c313eb6e7577772e">qar_gui_panel_get_display_name</a>(panel, name, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(name));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a6e51b6b6360e19697318ea9baae5baff">read_panel_snapshot</a>(panel, &amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"- Panel id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">.data, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">" name='%s' "</span><span class="doxyHighlight">, name);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#aedc89f7feae252daa927b4de7818850c">print_panel_snapshot</a>(&amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading a listed GUI panel"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a0a43ca9125ed1d5d7c32a76e21257dde">list_panels</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> panel_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_query_gui_panels_count"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga2efbe85e332acbdae9d4069b7a217ebc">qar_query_gui_panels_count</a>(session, &amp;panel_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(panel_count == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a94027a9e702d7d3f95c7d9202e86eb3a">QarGuiPanel</a>** panels = (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a94027a9e702d7d3f95c7d9202e86eb3a">QarGuiPanel</a>**)calloc(panel_count, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a94027a9e702d7d3f95c7d9202e86eb3a">QarGuiPanel</a>*));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(panels == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Out of memory listing %zu panels.\n"</span><span class="doxyHighlight">, panel_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_query_gui_panels"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga49e5b5fe0aac0457c7649b15f68cc737">qar_query_gui_panels</a>(session, panels, panel_count, &amp;written)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The fetch handed us every handle it wrote, also when it then failed: we</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * destroy them all. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> owned = written &lt; panel_count ? written : panel_count;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; owned; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(panels[i] == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(listed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/gui-panel-operations-c/#a1a0a99f0de8e6b0f958786258e204dff">print_listed_panel</a>(panels[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga337b3189bf4ff1b129765f11ae09f91e">qar_gui_panel_handle_destroy</a>(panels[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    free(panels);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> listed;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The listing can be stale the moment it returns. Use it at startup or for display, and the subscription to follow changes. A panel's display name can come back empty from the Hub, so tell panels apart by id, which derives from the common name, not by display name.</p>


### 7. Close the panel {#gui_panels_close}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Close the panel even when a step failed, so no run leaves one behind. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    succeeded = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                    </span><span class="doxyHighlightStringLiteral">"qar_gui_panels_close_panel"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga7151e36d0c019e4eb5a30648f9ef738d">qar_gui_panels_close_panel</a>(session, &amp;panel_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                &amp;&amp; succeeded;</span></span></div>

</div>


<p>Closing removes the panel for every peer, since panels are shared. A later <a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create()</a> with the same name creates it again.</p>


## Ownership and teardown in C {#gui_panels_ownership}


<table class="doxyTable">
<tr>
<th>Value</th>
<th>Who owns it</th>
<th>How it ends</th>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarRuntime*</span>, <span class="doxyComputerOutput">QarSession*</span></td>
<td>you</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy()</a>, then <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy()</a>, then <span class="doxyComputerOutput">example_unload_library</span> (<a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy()</a> and the unload)</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarCancelToken*</span></td>
<td>you</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel()</a> ends the subscription; <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy()</a> frees the token and also ends it</td>
</tr>
<tr>
<td>the update log (<span class="doxyComputerOutput">user_state</span>)</td>
<td>you</td>
<td>free it only after the subscription has ended; here it lives on the stack of the function that ends it</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarGuiPanel*</span> in the callback</td>
<td>the library</td>
<td>valid during the call only; never destroy it</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarGuiPanel*</span> from <a href="/api/qar-streaming-c/groups/qar-c-gui/#ga49e5b5fe0aac0457c7649b15f68cc737">qar_query_gui_panels()</a></td>
<td>you</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga337b3189bf4ff1b129765f11ae09f91e">qar_gui_panel_handle_destroy()</a> after reading it, then free the array</td>
</tr>
<tr>
<td><span class="doxyComputerOutput"><a href="/api/qar-streaming-c/structs/qarguipanelid">QarGuiPanelId</a></span></td>
<td>a plain value</td>
<td>names the panel; not a handle, nothing to free</td>
</tr>
<tr>
<td>the panel itself</td>
<td>the session, shared by every peer</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-gui/#ga7151e36d0c019e4eb5a30648f9ef738d">qar_gui_panels_close_panel()</a>; destroying your session does not close it</td>
</tr>
</table>

<p><a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy()</a> and <a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy()</a> also end every subscription still running, so a forgotten token does not outlive the session. Do not destroy the session or the library from a callback.</p>


## Troubleshooting {#gui_panels_troubleshooting}


<table class="doxyTable">
<tr>
<th>Symptom</th>
<th>Cause</th>
<th>What to do</th>
</tr>
<tr>
<td><span class="doxyComputerOutput">Could not start or reach QAROS on this machine. Start QAROS from the Start menu, then start this app again.</span>, exit code 3</td>
<td>The local-app join could neither start the Hub nor reach it</td>
<td>Start QAROS from the Start menu and run again</td>
</tr>
<tr>
<td>Exit code 4 or 5 after <span class="doxyComputerOutput">Joining the QAROS Hub on this machine as a local app</span></td>
<td>The approval prompt was denied, closed or not answered within 120 s</td>
<td>Run again and click <b>Allow</b></td>
</tr>
<tr>
<td><span class="doxyComputerOutput">qar_gui_panels_get_or_create: ERROR</span></td>
<td>The common name is not ASCII, or the session is gone</td>
<td>Keep the name ASCII; put other text in <span class="doxyComputerOutput">display_name</span></td>
</tr>
<tr>
<td><span class="doxyComputerOutput">ERROR (code=305)</span> from a setter: <span class="doxyComputerOutput">QAR_STATUS_GUI_PANEL_INVALID_ID</span></td>
<td>The panel was closed, possibly by another peer</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-gui/#gae564de938ca8c589d2a533dc7df71496">qar_gui_panels_get_or_create()</a> again</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No update of the panel arrived within 10 s of the changes.</span>, exit code 1</td>
<td>The Hub delivered no update of the panel within 10 s after the changes</td>
<td>Check that the Hub is still running and run again. In your app, read updates as they come instead of waiting for them a fixed time</td>
</tr>
<tr>
<td>Many more updates received than printed</td>
<td>The Hub reports your own changes back, repeated</td>
<td>Expected; skip repeats as the callback does</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Update:</span> or listing values differ from what you set</td>
<td>Updates arrive asynchronously and can be older than your last call</td>
<td>Do not apply an update's values blindly; treat it as a sign that the panel changed</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">name=''</span> in the listing</td>
<td>The Hub returned an empty display name</td>
<td>Identify panels by id, not by display name</td>
</tr>
<tr>
<td>The program hangs while ending the subscription</td>
<td>A callback is waiting for a lock the ending thread holds</td>
<td>Release the lock before <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel()</a></td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No QAROS runtime loaded</span></td>
<td>The default lookup found no runtime</td>
<td>Install QAROS, fix or unset <span class="doxyComputerOutput">QAR_INSTANCE</span>, or pass <span class="doxyComputerOutput">--qaros-library=PATH</span></td>
</tr>
</table>

## Next {#gui_panels_next}


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-app-volumes">App Volume Management</a> : the 3D box your app renders into, with the same get-or-create and update patterns.</li>
<li><a href="/docs/developer-guide/gui-panels">Custom GUI Panels</a>: visibility per peer and integration patterns.</li>
<li><a href="/docs/developer-guide/api-conventions">API Conventions</a>: handles, results, callbacks and count-then-fetch in every language.</li>
<li>The same program in Rust: <a href="/docs/developer-guide/tutorials/rust/gui-panels">GUI Panels</a>.</li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
