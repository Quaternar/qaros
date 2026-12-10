---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-app-volumes
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# App Volume Management




## What you build {#app_volume_what}


<p>A small program that gets or creates an app volume, the named box in the room that holds your rendered content. It moves and resizes the box, moves and shrinks your content inside it, and prints the distinct updates its subscription delivers. It then reads the volume's latest values, maps a room-space point into your content, changes the gesture rules, publishes a world anchor with the volume, lists every volume in the session and clears the anchor again.</p>


<p>What you will learn:</p>


<ul class="doxyList ">
<li>how a volume's common name makes creation idempotent,</li>
<li>the two transforms: the box in the room, and your content in the box,</li>
<li>why you read the latest values instead of applying an update's values,</li>
<li>how a point in room space becomes a point in your content,</li>
<li>how to change the gesture rules and set a world anchor,</li>
<li>which handles you destroy, and in which order.</li>
</ul>

## Before you start {#app_volume_before}


<ul class="doxyList ">
<li><b>Windows</b>, with QAROS installed on the Hub machine. The program runs on the Hub machine. Joining as a local app starts the Hub when it is not running.</li>
<li><b>Joining.</b> The program joins the Hub as a local app: click <b>Allow</b> in the QAROS approval prompt on the first run of the executable. Nothing is stored, and later runs join without a prompt while the executable is unchanged.</li>
<li><b>The examples built</b>, with the repository's CMake presets (MSVC).</li>
<li>The <a href="/api/qar-streaming-c/pages/qar-c-tutorial-gui-panels">GUI Panel Operations</a> tutorial explains subscriptions and the rule for ending them in more detail. This tutorial uses the same pattern.</li>
</ul>

## Run it {#app_volume_run}


<p>From the repository root, in a Developer PowerShell for Visual Studio:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --preset x64-windows</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">cmake --build --preset x64-windows-debug --target app_volume_management</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\app_volume_management.exe</span></span></div>

</div>


<p>The program loads the runtime of the installed QAROS. To load another one, such as a development build, add <span class="doxyComputerOutput">--qaros-library=PATH</span> with the path of its <span class="doxyComputerOutput">qar-streaming-c.dll</span>. Any other argument prints the usage and exits with 1.</p>


<p>Expected output after the join messages (<span class="doxyComputerOutput">&lt;...&gt;</span> stands for values of your own run; the library's own log lines are left out):</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">App volume </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">: &lt;16 hex bytes&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga688219c3c6d44076df53c1ee0a12f685">qar_app_volumes_subscribe_updates</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0f57f76fe79b59f34ed4c4d2d2e2875d">qar_app_volumes_change_pose</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga13c4244a8b083c92d0b137a0e585c42f">qar_app_volumes_change_size</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gab61a244bdab51ef38d6920aa9674f8b3">qar_app_volumes_change_app_pose</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga7585bf066d0d3a26353e92b696987fec">qar_app_volumes_change_app_scale</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Update: center(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;l&gt; x &lt;h&gt;) app position(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) app scale &lt;s&gt; lifetime=ACTIVE</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Update: ...</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Received &lt;n&gt; updates of this volume, printed &lt;m&gt;: the others matched the update printed before them.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Latest: center(0.00, 0.00, -1.50) size(0.80 x 0.8 x 0.80) app position(0.00, -0.25, 0.00) app scale 0.5</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Room point (0.00, 0.25, -1.50) -&gt; app (0.00, 1.00, 0.00), inside the volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4b7168291f07557695fc83803face6f9">qar_app_volumes_change_gesture_configuration</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2831f7924d7aaf86b6c77279c4a3f748">qar_app_volumes_change_app_world_anchor</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">- Volume </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">: &lt;16 hex bytes&gt; name='Tutorial Volume' center(&lt;x&gt;, &lt;y&gt;, &lt;z&gt;) size(&lt;w&gt; x &lt;l&gt; x &lt;h&gt;) anchored=yes</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaec59bb278f3aeb12dfe4d0b6061bfe57">qar_app_volumes_clear_app_world_anchor</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>: SUCCESS (code=0)</span></span></div>

</div>


<p>Every run prints the same id: it derives from the common name, and the program leaves the volume open. The <span class="doxyComputerOutput">Latest:</span> and <span class="doxyComputerOutput">Room point</span> lines show the values the program set, unless a user or another peer changed the volume meanwhile. The program renders nothing, so in the room the box stays empty.</p>


<p>When no update of the volume arrives within 10 s of the changes, the line <span class="doxyComputerOutput">No update of the volume arrived within 10 s of the changes.</span> replaces the <span class="doxyComputerOutput">Update:</span> lines, the steps after the <span class="doxyComputerOutput">Received</span> line are left out, and the program exits with 1.</p>


<p>The Hub delivers updates on its own schedule, reports your own changes back to you, repeats them, and can deliver them out of order: the last update can carry an app scale of 1.00 after you set 0.50, while the <span class="doxyComputerOutput">Latest:</span> line reads 0.50. That is why the program prints only an update that differs from the last one it printed, and why it takes the current values from the latest getters, not from an update. When no update repeated another, the <span class="doxyComputerOutput">Received</span> line ends after <span class="doxyComputerOutput">printed &lt;m&gt;</span>.</p>


<p>Exit codes: 0 when every step succeeded; 1 for an unknown argument, when a call failed (the line before names it and its status), or when no update of the volume arrived within 10 s of the changes; 2 when no runtime loaded; 3 to 7 for a refused local-app join (the program prints what to do): 3 when it could not start or reach the Hub, 4 when the approval was denied, 5 when nobody answered in time, 6 when the program answering is not the installed QAROS, 7 when the executable no longer matches its approval.</p>


## Walkthrough {#app_volume_walkthrough}


### 1. Get a session {#app_volume_session}


<p>A volume is shared session state: every peer sees the same box at the same place. The program gets its session with the helpers of <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, as <a href="/api/qar-streaming-c/pages/qar-c-tutorial-gui-panels">GUI Panel Operations</a> does: it joins the Hub on this machine as a local app with its own app tag.</p>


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
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(runtime, </span><span class="doxyHighlightStringLiteral">"App Volume Peer"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#ab5898432e807b5159f5b605ef58d0355">run_volume_steps</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Children before parents: session, runtime, then the library. Destroying</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * the session leaves it; the volume stays in the Hub's session. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(session != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>(runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>

</div>


<p>The <a href="/api/qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding">Local App Onboarding</a> tutorial explains the local-app join, its approval prompt and its app tag.</p>


### 2. Get or create the volume {#app_volume_create}


<p>Like a panel, a volume is identified by a stable <b>common name</b>. <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create()</a> returns the volume with that name and creates it the first time, so the call is safe on every start and a restarted app finds its box again. The id derives from the name, and it is what a render sender needs.</p>


<p>Volumes persist: a volume stays in the session after your program ends, until someone closes it. So the call returns the existing volume of that common name, or a new one, and does not say which. Do not try to tell them apart by listing the volumes first: right after joining, the list may not hold every volume yet. Write your app so that both cases work.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#abff586fa4f1f804d0fa8caef128b6c3f">get_or_create_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* out_volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeinit">QarAppVolumeInit</a> volume_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafda139e7c1a2424c1c58ebe3c07aa1ba">qar_app_volume_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The identity: stable, ASCII, scoped to your app. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbd20eb46c7e9ef54b656102529b3b0c">common_name</a> = </span><span class="doxyHighlightStringLiteral">"tutorial-volume.examples.qaros"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbb5e07d43c6c4458acfb4c7a20220bf">display_name</a> = </span><span class="doxyHighlightStringLiteral">"Tutorial Volume"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Returns the existing volume of this common name, or a new one; the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * result does not say which. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_get_or_create"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a>(session, &amp;volume_init, out_volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"App volume id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(out_volume_id-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumeid/#a42729c99b572ee8e41cdc7e7a7ddd932">data</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<ul class="doxyList ">
<li><span class="doxyComputerOutput">pose</span> is the pose of the box's <b>center</b> in room space (a panel's pose is its top-edge midpoint).</li>
<li><span class="doxyComputerOutput">size</span> is width (X), length (Z, the horizontal depth) and height (Y), in meters. The box covers half of each extent on either side of the center.</li>
<li><span class="doxyComputerOutput">app_pose</span> and <span class="doxyComputerOutput">app_scale</span>, left at their defaults here, place your content in the box (step 4).</li>
</ul>

<p>The init describes a new volume only: an existing volume keeps its own values. Change what must change with the calls of step 4 and step 8.</p>


<p>What can go wrong: the common name must be ASCII, and the runtime rejects any other. When the call fails, the program stops: every later call needs the volume id.</p>


### 3. Subscribe to volume updates {#app_volume_subscribe}


<p>Users grab and scale volumes with gestures, and other peers change them too. A subscription tells you when. <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga688219c3c6d44076df53c1ee0a12f685">qar_app_volumes_subscribe_updates()</a> reports changes to <b>every</b> volume in the session; there is no per-volume form, so the callback skips other volumes by id.</p>


<p>The callback runs on a library thread. Its QarAppVolume handle belongs to the library and is valid only during the call: read it with the <span class="doxyComputerOutput">qar_app_volume_get_*</span> getters, copy what you need, and do not destroy it. The callback shares the update log with the main thread, so a lock guards it.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** What the update callback shares with the main thread. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Set before subscribing and never changed: read without the lock. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6b226eca46c5208b693bdb3d7623d13e">ExampleLock</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> <a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Runs on a library thread for every update of every volume. The</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  handle belongs to the library and is valid during this call only: copy</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  what you need, never destroy it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#abaa315868ef39e17c16c56d1495bbe23">on_volume_update</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>* volume, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>* update_log = (<a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf404764ed9c2c6186ee524be5b10cf0d">qar_app_volume_get_id</a>(volume, &amp;volume_id))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a7857fb298734bf736810f1430a943324">same_volume_id</a>(&amp;volume_id, &amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a> snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a1e78b723c2b2b6b4ad92acec786b3280">read_volume_snapshot</a>(volume, &amp;snapshot);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a6cdbeca42ee02834a8637468a92d7030">example_lock_acquire</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading an app volume update"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        !update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a> || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aef7a88a67d72305e2c563a2d6a7fbf04">same_volume_snapshot</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a>, &amp;snapshot)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* The Hub repeats updates; print only one that differs from the last</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">         * one printed. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#a3ccd1bbb7e4f50f56d2c6572a4c4b9d6">last_printed</a> = snapshot;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ad0114181d83ed2d9693ab6311ae8c244">has_last_printed</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a> += 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"Update: center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) app position(%.2f, "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"%.2f, %.2f) app scale %.2f lifetime=%s\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aa1a29e04ee6a6061d2c2bd9566c885f1">lifetime_name</a>(snapshot.<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af46bf5e499f8a6908a9b5305d5a824f6">example_lock_release</a>(&amp;update_log-&gt;<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The callback prints an update only when it differs from the last one it printed. A repeat need not be equal to the bit: its floats can differ from the earlier report below any precision you print or see. So the program compares poses, size and scale with a tolerance, the precision it cares about, and the lifetime exactly:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Whether two updates show the same volume: poses, size and scale at</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  the precision of example_same_pose, the lifetime exactly. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aef7a88a67d72305e2c563a2d6a7fbf04">same_volume_snapshot</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>* first, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/volumesnapshot">VolumeSnapshot</a>* second)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(&amp;first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>, &amp;second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5c983ebe0d99899b367b5e2e3ebabffe">pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#ab4c2266e7aa4974a728643fc9abd0b95">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2d423f22fc1c6f92fbf52329c773fb11">EXAMPLE_SAME_LENGTH_METERS</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a17f54c837bef47dd3ef42ae218a72e99">example_same_pose</a>(&amp;first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>, &amp;second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a5aaa393d78a7111b71bdb60e2a692089">app_pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af0c0d19b38b29dbaec45379e01e98fe0">example_nearly_equal</a>(first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>, second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#af0dcfff76fb30cf08e669fa626a760f7">app_scale</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a66ccbad942b7d0ab302761980faf982e">EXAMPLE_SAME_FACTOR</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; first-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a> == second-&gt;<a href="/api/qar-streaming-c/structs/volumesnapshot/#a28398d8092b0a93bbe266bce17ca133d">lifetime</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The tolerances are in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, shared with <a href="/api/qar-streaming-c/pages/qar-c-tutorial-gui-panels">GUI Panel Operations</a> :</p>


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


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/volumeupdatelog">VolumeUpdateLog</a> update_log;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;update_log, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(update_log));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac7e94b7b3c6d08d707abafe4743dcc64">watched_volume_id</a> = *volume_id;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af9389b8775cdb6c6eeda74a4355ef455">example_lock_init</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* subscription_token = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_create"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_subscribe_updates"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga688219c3c6d44076df53c1ee0a12f685">qar_app_volumes_subscribe_updates</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               session, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#abaa315868ef39e17c16c56d1495bbe23">on_volume_update</a>, &amp;update_log, subscription_token</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


### 4. Move and resize the box, then your content {#app_volume_change}


<p>A volume has two transforms (<a href="/docs/developer-guide/coordinate-systems">Coordinate Systems</a>):</p>


<ul class="doxyList ">
<li><b>The box in the room:</b> <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0f57f76fe79b59f34ed4c4d2d2e2875d">qar_app_volumes_change_pose()</a> and <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga13c4244a8b083c92d0b137a0e585c42f">qar_app_volumes_change_size()</a>. Moving the box moves everything in it. Users usually do this by grabbing the volume.</li>
<li><b>Your content in the box:</b> <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gab61a244bdab51ef38d6920aa9674f8b3">qar_app_volumes_change_app_pose()</a> and <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga7585bf066d0d3a26353e92b696987fec">qar_app_volumes_change_app_scale()</a>. They pan and zoom your content without your renderer changing anything.</li>
</ul>

<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a07e8499b13587efaeb278538be0dcc8d">move_and_resize_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The box in the room: half a meter further away, a 0.8 m cube. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> volume_pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> volume_size = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a> = 0.8f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Your content in the box: origin 25 cm below the center, half size. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> app_pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    app_pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = -0.25f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> app_scale = 0.5f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0f57f76fe79b59f34ed4c4d2d2e2875d">qar_app_volumes_change_pose</a>(session, volume_id, &amp;volume_pose)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_size"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga13c4244a8b083c92d0b137a0e585c42f">qar_app_volumes_change_size</a>(session, volume_id, &amp;volume_size)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gab61a244bdab51ef38d6920aa9674f8b3">qar_app_volumes_change_app_pose</a>(session, volume_id, &amp;app_pose)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_scale"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga7585bf066d0d3a26353e92b696987fec">qar_app_volumes_change_app_scale</a>(session, volume_id, app_scale)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>Here the box moves half a meter further away and shrinks to a 0.8 m cube. <span class="doxyComputerOutput">app_pose</span> is in volume meters and is not scaled: your content's origin sits 25 cm below the box's center. <span class="doxyComputerOutput">app_scale</span> is room meters per app meter: at 0.5 your content appears at half size.</p>


<p>What can go wrong: <span class="doxyComputerOutput">QAR_STATUS_APP_VOLUME_INVALID_ID</span> means no volume has that id, for example because it was closed. Call <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create()</a> again if your app still needs it.</p>


### 5. Receive the updates, then end the subscription {#app_volume_receive}


<p>The program waits up to 10 s for the first update of its volume, then until no update of it has arrived for half a second, and then ends the subscription. The Hub can take a few seconds to deliver the first update, so a quiet period alone could end before anything arrived. When no update comes within 10 s, the program says so, skips the remaining steps and exits with 1. The wait is <span class="doxyComputerOutput">example_wait_for_updates</span> from <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, which <a href="/api/qar-streaming-c/pages/qar-c-tutorial-gui-panels">GUI Panel Operations</a> shows.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> changed = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a07e8499b13587efaeb278538be0dcc8d">move_and_resize_volume</a>(session, volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> updated = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(changed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        updated = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#aa2da33e1a3eab3b1e7d98c0e6a47fc51">example_wait_for_updates</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>, &amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!updated)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightStringLiteral">"No update of the volume arrived within %u s of the changes.\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a48e126c15e3173dbb963824cc1e9b365">EXAMPLE_FIRST_UPDATE_TIMEOUT_MS</a> / 1000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Once this returns, no callback runs and none starts: the log is ours. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> cancelled = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_cancel_token_cancel"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel</a>(subscription_token)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(subscription_token);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Received %u updates of this volume, printed %u"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#ac76dc785109b82b4a3f1e0be6ccd7fa5">printed_count</a> &lt; update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#afd29b0b71eff11c559a9c894a1b5f896">received_count</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">": the others matched the update printed before them"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">".\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a24716d2ba84f49c9a75e4889c88b234f">example_lock_destroy</a>(&amp;update_log.<a href="/api/qar-streaming-c/structs/volumeupdatelog/#aa73ba7f2867a7c5e8677c18c6fb9591b">lock</a>);</span></span></div>

</div>


<p>A real application does not wait for a quiet period: it handles updates in its own loop. When <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga3fa6944a5465d960a15a70d96e769c5e">qar_cancel_token_cancel()</a> returns, no callback is running and none starts, so the update log may be read without the lock and freed. Never end a subscription while holding a lock its callback takes: ending it waits for the running callback.</p>


### 6. Read the latest values {#app_volume_latest}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** The values a peer currently knows for a volume. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a>* out_values</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a> = 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4007afa654390fadd509d0ea6a19a704">qar_app_volume_get_latest_pose</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_size"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga28ed3ba4c12104298235fb4d0a614ba7">qar_app_volume_get_latest_size</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_app_pose"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2ef27f79813e6b84c2447a280e8631b9">qar_app_volume_get_latest_app_pose</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           )</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               </span><span class="doxyHighlightStringLiteral">"qar_app_volume_get_latest_app_scale"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga3f442b19c3a356ef0cfdcb193afbaf3f">qar_app_volume_get_latest_app_scale</a>(session, volume_id, &amp;out_values-&gt;<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a1c8368d8951a07f40ee4604fda76c30e">print_latest_volume_values</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> latest;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(session, volume_id, &amp;latest))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Latest: center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) app position(%.2f, %.2f, "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"%.2f) app scale %.2f\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The <span class="doxyComputerOutput">qar_app_volume_get_latest_*</span> getters return the latest values this peer knows, including changes by other peers and by gestures. An update tells you that the volume changed, but its values can be older than the latest ones. So on each update, read the getters again and apply what they return.</p>


### 7. Map a room-space point into your content {#app_volume_point}


<p>Gesture points already arrive in app content space. A point you hold only in room space, such as a GUI panel's position or a device pose, takes two steps: room to app volume space through the volume pose, whose position is the box's <b>center</b>, then app volume space to app content space through the app pose and app scale. The test whether the point is inside the box happens in app volume space, against half the extents.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Rotate v by the inverse of the unit quaternion q. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a153832beff30ac69c56193700ee25021">rotate_by_inverse</a>(<a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> q, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> v)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* v' = v + w t + u x t with u = -q.xyz and t = 2 (u x v) */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ux = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, uy = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, uz = -q.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tx = 2.0f * (uy * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - uz * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ty = 2.0f * (uz * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - ux * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tz = 2.0f * (ux * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - uy * v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> r;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * tx + (uy * tz - uz * ty);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * ty + (uz * tx - ux * tz);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    r.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = v.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> + q.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a> * tz + (ux * ty - uy * tx);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> r;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Room space -&gt; app volume space. The volume pose is the cuboid</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  center, so the result is relative to that center. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* volume_pose, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> room_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> d;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    d.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> - volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a153832beff30ac69c56193700ee25021">rotate_by_inverse</a>(volume_pose-&gt;<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>, d);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief App volume space -&gt; app content space: undo the app pose (volume</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  meters, unscaled), then divide by app_scale (room meters per app meter). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a39fd8a6c4b440b04779481b7f607253d">volume_to_app_content</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a>* app_pose, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> app_scale, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> app = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(app_pose, volume_point);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    app.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> /= app_scale;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> app;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief True when a point in app volume space lies inside the cuboid. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#accd1bb4133381383f3aa612fe4924efb">is_inside_volume</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a>* size, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> volume_point)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; fabsf(volume_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>) &lt;= 0.5f * size-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Map the room point height_above_center meters above the volume's</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  latest center into app content space, and test it against the box. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aad0e86c47f57accdb104609723c49689">map_point_above_volume_center</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height_above_center</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/latestvolumevalues">LatestVolumeValues</a> latest;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a33705002a3e7f010e2e14144f0f0705b">read_latest_volume_values</a>(session, volume_id, &amp;latest) || latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a> &lt;= 0.0f)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Volume values not available\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> room_point = latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a> += height_above_center;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> in_volume = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#afd3b6928958ab167e118b84e15711785">room_to_volume</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a9052e3b6443415b37e57dcf2731b6a6a">pose</a>, room_point);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> in_app = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a39fd8a6c4b440b04779481b7f607253d">volume_to_app_content</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a194a79e08556921f2d6da1704d33c7e3">app_pose</a>, latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#a13e32a67c17706427e2843b29c06d24f">app_scale</a>, in_volume);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Room point (%.2f, %.2f, %.2f) -&gt; app (%.2f, %.2f, %.2f), %s the volume\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        room_point.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        in_app.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#accd1bb4133381383f3aa612fe4924efb">is_inside_volume</a>(&amp;latest.<a href="/api/qar-streaming-c/structs/latestvolumevalues/#abbf2a2fd0075b6addf4c06747f44f95a">size</a>, in_volume) ? </span><span class="doxyHighlightStringLiteral">"inside"</span><span class="doxyHighlight"> : </span><span class="doxyHighlightStringLiteral">"outside"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The program maps the point 25 cm above the box's center. With the values of step 4 it lands at (0, 1, 0) in your content: 50 cm above your content's origin in the volume, which at app scale 0.5 is one app meter.</p>


### 8. Change the gesture rules {#app_volume_gestures}


<p>The gesture rules decide what a user's hands do to your content. Start from <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5d98c4f156839988e58289352ad92e54">qar_app_volume_gesture_configuration_default()</a>, which mirrors what a volume created without a configuration gets: two-hand distance to app scale, one-hand drag to app pose (rotation off), hover, click. Rules are in descending priority. Change a rule in place, then replace the volume's default mode with <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4b7168291f07557695fc83803face6f9">qar_app_volumes_change_gesture_configuration()</a>.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a124f1fc85efc6abedc98852beac77171">configure_gestures</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration">QarAppVolumeGestureConfiguration</a> config = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5d98c4f156839988e58289352ad92e54">qar_app_volume_gesture_configuration_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; config.<a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration/#aa12974dee7186973a4a14c55924c3f80">mapping_rule_count</a>; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule">QarAppVolumeGestureMappingRule</a>* rule = &amp;config.<a href="/api/qar-streaming-c/structs/qarappvolumegestureconfiguration/#a7f4e480e481659916ca69048c5ff7b29">mapping_rules</a>[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a6f8e692a4f340124cace32367f1b5332">gesture_kind</a> == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a53f8af808cd6fba6e9ad4d03f44fcde5ace89dd2a2f2c43aa3976fcb1102ba0de">QAR_GESTURE_SINGLE_POINTER_6DOF</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* Finer one-hand drag (2 cm of hand -&gt; 1 cm of app), sliding</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">             * along the floor plane and turning about the vertical axis. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a5362d138eff6dac2759db8586e50b053">precision</a> = 2.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a1bd34a84d2118fb56ab1b1312e8496ec">translation_axes</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6baf2765a32a1b8e89f63de400178ee1f61">QAR_APP_VOLUME_AXIS_X</a> | <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6bab4eff00066aca3d4a3e2ee2cc8192b4d">QAR_APP_VOLUME_AXIS_Z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a750fe6b97955df4176c3aacc258ac94a">rotation_axes</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a39d168c033223f533eaeeeb522fc2f6bae3b51ca72ca91d36f67ffb54f2eaa477">QAR_APP_VOLUME_AXIS_Y</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a6f8e692a4f340124cace32367f1b5332">gesture_kind</a> == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a53f8af808cd6fba6e9ad4d03f44fcde5a387d679cc458aa77afe1a2489aa345e5">QAR_GESTURE_CLICK</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightComment">/* Clicks only count when the ray starts inside the box. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            rule-&gt;<a href="/api/qar-streaming-c/structs/qarappvolumegesturemappingrule/#a658858ff324dd6db51dbea89470ab647">enable_gestures_from_outside_of_volume</a> = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_gesture_configuration"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga4b7168291f07557695fc83803face6f9">qar_app_volumes_change_gesture_configuration</a>(session, volume_id, &amp;config)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>What can go wrong: <span class="doxyComputerOutput">QAR_STATUS_APP_VOLUME_GESTURE_CONFIGURATION_INVALID</span> means a rule could never work, and the volume keeps its previous rules.</p>


### 9. Publish a world anchor {#app_volume_anchor}


<p>A world anchor is geographic reference metadata the volume carries: an Earth-fixed frame in ECEF WGS84 meters with unit axes. The SDK stores and replicates it; it does not move the volume, change the app pose or scale, or transform render poses. Applications that read it apply their own mapping. Here the frame's +X points east, +Y up and +Z south of a latitude and longitude, which keeps it right-handed.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Build an east/up/south anchor frame at a WGS84 latitude/longitude</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  (degrees) and ellipsoid height (meters). */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aa91e710b938273f1219cfade9ed20d73">geo_anchor_from_lat_lon</a>(</span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> lat_deg, </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> lon_deg, </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> height_m)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> a = 6378137.0;         </span><span class="doxyHighlightComment">/* WGS84 semi-major axis */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> e2 = 6.69437999014e-3; </span><span class="doxyHighlightComment">/* WGS84 first eccentricity^2 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> deg = 3.14159265358979323846 / 180.0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> sin_lat = sin(lat_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> cos_lat = cos(lat_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> sin_lon = sin(lon_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> cos_lon = cos(lon_deg * deg);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">double</span><span class="doxyHighlight"> n = a / sqrt(1.0 - e2 * sin_lat * sin_lat);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a> frame;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a43c18adb5621b95c0cbc64941320a87f">world_ref_system</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#af9dfeda9ad976140064a6370708147d4ad9893f8000f8b8bef7b9ed205c72a558">QAR_WORLD_REF_SYSTEM_ECEF_WGS84_METERS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a7026969367ed48e782bb129445d12ce2">handedness</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a656e3047aa5a0e853fd3f9067e0664d6a850856f9b8ce9192c0a4a005473a9b02">QAR_HANDEDNESS_RIGHT</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = (n + height_m) * cos_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = (n + height_m) * cos_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac07bd5f1c3f5c9d7a145be087d4d7f53">origin_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = (n * (1.0 - e2) + height_m) * sin_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +X east */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = -sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#aac50b3e514e19429b503f5cb6de086e9">axis_x_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = 0.0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +Y up */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = cos_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = cos_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#a6cbcbdb0b8f91f50f7b3ef41ea832543">axis_y_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = sin_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* +Z south = east x up */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a73bfc74bd5cae9e007a16c45bc1a318c">x</a> = sin_lat * cos_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#ace2a55cecb5ef4812e950b81fd2baed9">y</a> = sin_lat * sin_lon;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    frame.<a href="/api/qar-streaming-c/structs/qargeoanchorframe/#ac3ec4509e328d74cd7422dee806ca042">axis_z_world</a>.<a href="/api/qar-streaming-c/structs/qarvector3d/#a060c3b166df9b59e60b51315a5c2dea8">z</a> = -cos_lat;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> frame;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#ae395c6f40b2acec93e7b9aa9a6bc71df">set_world_anchor</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qargeoanchorframe">QarGeoAnchorFrame</a> anchor = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#aa91e710b938273f1219cfade9ed20d73">geo_anchor_from_lat_lon</a>(50.0870, 14.4208, 200.0);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_change_app_world_anchor"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2831f7924d7aaf86b6c77279c4a3f748">qar_app_volumes_change_app_world_anchor</a>(session, volume_id, &amp;anchor)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The latitude, longitude and height are an example: use the place your content belongs to. The anchor stays with the volume, for every peer, until someone clears it. The listing of step 10 shows whether a volume has an anchor, and step 11 clears it.</p>


<p>What can go wrong: <span class="doxyComputerOutput">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</span> means the frame's handedness is <span class="doxyComputerOutput">QAR_HANDEDNESS_UNSPECIFIED</span>.</p>


### 10. List the volumes {#app_volume_list}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#abb18d15a810a3c63e6d001472795c274">print_listed_volume</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>* volume)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight"> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> name[<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a48c60e5b127e7195a52790c8cbcde601">QAR_MAX_STRING_LENGTH</a>] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumesize">QarAppVolumeSize</a> size = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappworldanchor">QarAppWorldAnchor</a> world_anchor;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;world_anchor, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(world_anchor));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf404764ed9c2c6186ee524be5b10cf0d">qar_app_volume_get_id</a>(volume, &amp;</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf8c0c2d59ba67ee5edcea8c8556851c6">qar_app_volume_get_display_name</a>(volume, name, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(name));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga0b2414ac9f19997acac1e9ba039b6afc">qar_app_volume_get_pose</a>(volume, &amp;pose);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga96545524dc43b5038573f31a963694df">qar_app_volume_get_size</a>(volume, &amp;size);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        read_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf3e5a0be14fa7200ca037fef9ee4c66e">qar_app_volume_get_app_world_anchor</a>(volume, &amp;world_anchor);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(read_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"reading a listed app volume"</span><span class="doxyHighlight">, read_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"- Volume id: "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4d02de32cbe028f4e7c5011362b1f775">print_hex_id</a>(</span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">.data, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ae7887fdbfe8d612382c31171d55012dd">QAR_MAX_ID_LENGTH</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">" name='%s' center(%.2f, %.2f, %.2f) size(%.2f x %.2f x %.2f) anchored=%s\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        name,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#aae5fa8eb081d2d741815132b89eb5837">width_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a9a1934c1fc17783ffff15717e8821564">length_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        size.<a href="/api/qar-streaming-c/structs/qarappvolumesize/#a4588bfc36f49bf06870b9ccc4e2532be">height_meters</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        world_anchor.<a href="/api/qar-streaming-c/structs/qarappworldanchor/#a703f91f060f8803c94397fd3b868f181">has_anchor</a> ? </span><span class="doxyHighlightStringLiteral">"yes"</span><span class="doxyHighlight"> : </span><span class="doxyHighlightStringLiteral">"no"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#acb29e47998646601c07a00198c6729b6">list_volumes</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** volumes = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> volume_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a6cbc23f917e564acca6bc47480f162de">query_app_volume_handles</a>(session, &amp;volumes, &amp;volume_count))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; volume_count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#abb18d15a810a3c63e6d001472795c274">print_listed_volume</a>(volumes[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(volumes, volume_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The listing uses the count-then-fetch pattern: ask for the count, allocate that many handles, fetch them. You own each handle the fetch returns and destroy it when done. A fetch that returns an error may still have written some handles: destroy those too.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Destroy the first count handles of a listing, then the array. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** handles, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(handles[i] != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf7c6b09bc22d0cc36286a4c96f08fdff">qar_app_volume_handle_destroy</a>(handles[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    free(handles);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Fetch a handle for every volume the session knows (count, then</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  fetch). On success the caller owns the handles: release them with</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  destroy_app_volume_handles. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a6cbc23f917e564acca6bc47480f162de">query_app_volume_handles</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>*** out_handles, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* out_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_handles = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"qar_query_app_volumes_count"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gadf709eb3fd8918f941eb4759fbfb9f4b">qar_query_app_volumes_count</a>(session, &amp;capacity)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(capacity == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>** handles = (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>**)calloc(capacity, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a530cd548ecb0ec991d68ca1ddc47de41">QarAppVolume</a>*));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(handles == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Out of memory listing %zu app volumes.\n"</span><span class="doxyHighlight">, capacity);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A volume closed between the two calls makes written smaller than</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * capacity; one added meanwhile waits for the next listing. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a3ecfc725ff7c27527d78f8b521160cca">example_quiet_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_query_app_volumes"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga93710b7daad904b3307807ed2eb9f6a8">qar_query_app_volumes</a>(session, handles, capacity, &amp;written)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> owned = written &lt; capacity ? written : capacity;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!listed)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* A failed query may still have written some handles: destroy those too. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#af590a06b81685e30049f1c275b0fc38b">destroy_app_volume_handles</a>(handles, owned);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_handles = handles;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = owned;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The listing is a snapshot of every volume the session knows. It can be stale the moment it returns: use it at startup or for display, and the subscription to follow changes.</p>


<p>The program leaves its volume open, so the next run reuses it. <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga93cae823d562ebf2ede131be358721ad">qar_app_volumes_close_volume()</a> would retire it for every peer.</p>


### 11. Clear the anchor {#app_volume_clear_anchor}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* The volume is shared and persistent: without this, the example pin would</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * stay on it for every peer after the program ends. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#a2b287282b06751b30c46774ae2cf3bd3">clear_world_anchor</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a487fb4afa20d552ef4557410487e9c59">example_logged_success</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"qar_app_volumes_clear_app_world_anchor"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaec59bb278f3aeb12dfe4d0b6061bfe57">qar_app_volumes_clear_app_world_anchor</a>(session, volume_id)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The volume is shared and stays after the program ends, so the example anchor would stay too, for every peer. <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaec59bb278f3aeb12dfe4d0b6061bfe57">qar_app_volumes_clear_app_world_anchor()</a> removes it. Clear an anchor of your own only when it no longer applies.</p>


## Using the volume for rendering {#app_volume_rendering}


<p>A render sender streams your frames into a volume: point <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a9e643a49c3b4a8fa70593769f31b046e">QarRenderSenderInit::app_volume_id</a></span> at the volume's id when you create the sender (<a href="/api/qar-streaming-c/pages/qar-c-tutorial-cpu-rendering">CPU Rendering with a Visualizer</a>). The volume also defines the space the sender hands you poses in, app content space, under the volume's current <span class="doxyComputerOutput">app_pose</span> and <span class="doxyComputerOutput">app_scale</span>. While the volume does not resolve where the stream is received, beginning a frame fails with <span class="doxyComputerOutput">QAR_STATUS_RENDERING_PRODUCER_APP_VOLUME_UNRESOLVED</span>. That is normal control flow: keep the sender and try again. A volume you closed never resolves again; create it anew with <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create()</a>.</p>


## Ownership and teardown in C {#app_volume_ownership}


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
<td>free it only after the subscription has ended</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarAppVolume*</span> in the callback</td>
<td>the library</td>
<td>valid during the call only; never destroy it</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QarAppVolume*</span> from <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga93710b7daad904b3307807ed2eb9f6a8">qar_query_app_volumes()</a></td>
<td>you</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#gaf7c6b09bc22d0cc36286a4c96f08fdff">qar_app_volume_handle_destroy()</a>, then free the array</td>
</tr>
<tr>
<td><span class="doxyComputerOutput"><a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a></span></td>
<td>a plain value</td>
<td>names the volume; not a handle, nothing to free</td>
</tr>
<tr>
<td>the volume itself</td>
<td>the session, shared by every peer</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga93cae823d562ebf2ede131be358721ad">qar_app_volumes_close_volume()</a>; destroying your session does not close it</td>
</tr>
</table>

<p><a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy()</a> and <a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy()</a> also end every subscription still running. Do not destroy the session or the library from a callback.</p>


## Troubleshooting {#app_volume_troubleshooting}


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
<td>The box already has another app's content or values on the first run of your own app</td>
<td>A volume with that common name already exists in the session, and get-or-create returned it</td>
<td>Expected: volumes persist. Pick a common name scoped to your app</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">ERROR (code=325)</span> from a call or getter: <span class="doxyComputerOutput">QAR_STATUS_APP_VOLUME_INVALID_ID</span></td>
<td>The volume was closed, possibly by another peer</td>
<td><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create()</a> again</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Latest:</span> values differ from what you set</td>
<td>A user or another peer moved or scaled the volume</td>
<td>Expected: apply the latest values, not your own copy</td>
</tr>
<tr>
<td>The last <span class="doxyComputerOutput">Update:</span> line differs from <span class="doxyComputerOutput">Latest:</span></td>
<td>Updates arrive repeated and out of order</td>
<td>Read the latest getters after each update</td>
</tr>
<tr>
<td>Your content appears at the wrong size or offset</td>
<td><span class="doxyComputerOutput">app_pose</span> or <span class="doxyComputerOutput">app_scale</span> set by a gesture or another peer</td>
<td>Read <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga2ef27f79813e6b84c2447a280e8631b9">qar_app_volume_get_latest_app_pose()</a> and <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga3f442b19c3a356ef0cfdcb193afbaf3f">qar_app_volume_get_latest_app_scale()</a> again after each update</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Volume values not available</span></td>
<td>The latest getters failed for this volume</td>
<td>Check the status in the line before; get or create the volume again</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No update of the volume arrived within 10 s of the changes.</span>, exit code 1</td>
<td>The Hub delivered no update of the volume within 10 s after the changes</td>
<td>Check that the Hub is still running and run again. In your app, read updates as they come instead of waiting for them a fixed time</td>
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

## Next {#app_volume_next}


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-cpu-rendering">CPU Rendering with a Visualizer</a> : render into the volume.</li>
<li><a href="/docs/developer-guide/app-volumes">App Volumes and Gestures</a>: gesture events, the editing lock and other ways peers coordinate on a volume.</li>
<li><a href="/docs/developer-guide/coordinate-systems">Coordinate Systems</a>: every space in one place.</li>
<li>The same program in Rust: <a href="/docs/developer-guide/tutorials/rust/app-volumes">App Volumes</a>.</li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
