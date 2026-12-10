---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-cpu-rendering
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# CPU Rendering with a Visualizer




## What you build {#cpu_rendering_build}


<p>A source application that floats a lit sphere, 25 cm in radius, in the middle of its own app volume. It finds every target app in the session (a Visualizer, a headset), gives each one a render sender, and renders every frame on the CPU from that target's eye poses and fields of view, with color and depth for both eyes.</p>


<p>What you will learn:</p>


<ul class="doxyList ">
<li>why a source app finds its targets in the peer list instead of waiting for render requests</li>
<li>how to declare the frame views of a stereo color-and-depth stream</li>
<li>the frame cycle: begin a frame, read the pose and field of view of each view, write pixels, show</li>
<li>which status codes mean "keep the sender and try again" and which mean "this sender is finished"</li>
<li>which handles you destroy, and in which order</li>
</ul>

## Before you start {#cpu_rendering_prereq}


<ul class="doxyList ">
<li><b>Windows</b>, with QAROS installed on the Hub machine. The program runs on the Hub machine. Read <a href="/api/qar-streaming-c/pages/qar-c-tutorial-dynamic-loading">Dynamic Loading</a> first: this program loads the runtime the same way.</li>
<li><b>A target.</b> At least one target app in the session: open the Visualizer, or start a headset.</li>
<li><b>Joining.</b> The program joins the Hub on this machine as a local app. The first run of the executable opens the QAROS approval prompt; click <b>Allow</b> once. Later runs of the same executable join without a prompt. Nothing is stored. Joining as a local app starts the Hub when it is not running.</li>
<li><b>This repository built</b> with CMake: <span class="doxyComputerOutput">cmake --preset x64-windows</span>, then <span class="doxyComputerOutput">cmake --build --preset x64-windows-debug --target cpu_rendering_visualizer</span>.</li>
</ul>

## Run it {#cpu_rendering_run}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\cpu_rendering_visualizer.exe --frames=300</span></span></div>

</div>


<p><span class="doxyComputerOutput">--frames=N</span> stops the program after N shown frames, counted over all targets; without it, the program stops after 300. <span class="doxyComputerOutput">--qaros-library=PATH</span> loads one library file instead of the installed runtime. Flags take their value after <span class="doxyComputerOutput">=</span>: <span class="doxyComputerOutput">--frames 300</span> is refused. Any other argument prints the usage and exits with 1. An executable that changes after a rebuild asks for <b>Allow</b> again.</p>


<p>Expected output, without the library's own log lines and the approval progress messages:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Loading the QAROS runtime (</span><span class="doxyHighlightKeywordFlow">default</span><span class="doxyHighlight"> lookup)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Loaded &lt;path&gt;\qar-streaming-c.dll (the installed QAROS)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Runtime &lt;version&gt; (&lt;flavor&gt;, C API &lt;version&gt;)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga6a057004f666fdb8632dded376d634c3">qar_runtime_create</a>: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Joining the QAROS Hub on this machine as a local app. On the first <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c/#abb4165c8c8c85290d866912a1342846d">run</a> of this executable, click Allow in the QAROS approval prompt (waiting up to 120 s).</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a>: SUCCESS (local app). Nothing is stored: the next <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/api-instances-in-one-process-c/#abb4165c8c8c85290d866912a1342846d">run</a> joins the same way, without a prompt while this executable is unchanged.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Looking for target apps in the peer list (open a visualizer or <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/remote-app-onboarding-c/#a985575d17f8bbae29c036021474d5011">start</a> a headset) ...</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Rendering for &lt;target name&gt; (peer &lt;peer </span><span class="doxyHighlightKeywordType">id</span><span class="doxyHighlight">&gt;)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Submitted 300 frames.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>: SUCCESS (code=0)</span></span></div>

</div>


<p>On each target, the "CPU Tutorial Volume" app volume shows the sphere.</p>


<p>Exit codes:</p>


<table class="doxyTable">
<tr>
<th>Code</th>
<th>Meaning</th>
</tr>
<tr>
<td>0</td>
<td>the frames were shown</td>
</tr>
<tr>
<td>1</td>
<td>an unknown argument, a bad <span class="doxyComputerOutput">--frames</span> value, <span class="doxyComputerOutput">qar_library_init</span> or <span class="doxyComputerOutput">qar_runtime_create</span> failed, or a failure after joining</td>
</tr>
<tr>
<td>2</td>
<td>no runtime loaded</td>
</tr>
<tr>
<td>3</td>
<td>the local-app join could not start or reach the Hub</td>
</tr>
<tr>
<td>4</td>
<td>the approval was denied</td>
</tr>
<tr>
<td>5</td>
<td>nobody answered the approval prompt in time</td>
</tr>
<tr>
<td>6</td>
<td>the program answering on this machine is not the installed QAROS</td>
</tr>
<tr>
<td>7</td>
<td>this executable no longer matches what QAROS approved</td>
</tr>
</table>

## Walkthrough {#cpu_rendering_walkthrough}


### 1. Declare the frame views {#cpu_rendering_views}


<p>A render sender streams one video frame per display frame. The frame views say what is in it and where: which eye, color or depth, and in which texture. This program declares four views: both eyes' color side by side in texture 0, both eyes' depth side by side in texture 1.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/* Color of both eyes side by side in texture 0, depth side by side in texture</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * 1 Views 0 and 1 are the left and the right eye for poses and fields of</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> * view. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarrenderframeview">QarRenderFrameView</a> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>[] = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 0 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba8dbee13eb437c8059e91298f5c831eba">QAR_VIDEO_FRAME_VIEW_TYPE_COLOR</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 0 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a43fbbf9e1ff35fbadd6d00ef2dfd8c84">QAR_VIDEO_FRAME_VIEW_EYE_LEFT</a>, 1 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    { <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afd4eed6c42419cb509cfc7563f21c93ba7562b3e1e593d58928282a54674fd2f5">QAR_VIDEO_FRAME_VIEW_TYPE_DEPTH</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a37a2c4b9e2c2746f5f9a14708e33d67a">QAR_VIDEO_FRAME_VIEW_EYE_RIGHT</a>, 1 },</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">};</span></span></div>

</div>


<p>The order matters. Every frame lists its views in the order you declared them, and the view index you pass to <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga018fad570406f0e5fbffdca125e1ef61">qar_render_frame_info_get_view_pose</a> is that position: view 0 is the left eye, view 1 the right eye. A sender created with no views hands out frames without poses: reading the pose of view 0 then fails with <span class="doxyComputerOutput">QAR_STATUS_LOGIC_ERROR</span>.</p>


<p>Send depth whenever you can. QAROS uses it for occlusion between app volumes and to warp your frame to the viewer's latest head pose.</p>


### 2. Load the runtime and join {#cpu_rendering_session}


<p>Every session comes from onboarding: there is no "connect" call. The program reads its arguments, loads the runtime, creates a runtime, and joins with the helpers in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> known_flags[] = { </span><span class="doxyHighlightStringLiteral">"--frames="</span><span class="doxyHighlight">, </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a709950fc3af5137fbf8abebeba9047f2">example_arguments_are_known</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           argc,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           argv,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           known_flags,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(known_flags[0]),</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           </span><span class="doxyHighlightStringLiteral">"[--frames=N] [--qaros-library=PATH]"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       ))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> frame_limit = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#abd91e741aaec88ef522657328afb96f0">example_frame_limit_argument</a>(argc, argv, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae82f76cb6fbe73037da335256450876c">DEFAULT_FRAME_COUNT</a>, &amp;frame_limit))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"--frames takes a whole number of frames, as in --frames=300\n"</span><span class="doxyHighlight">);</span></span></div>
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
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(runtime, </span><span class="doxyHighlightStringLiteral">"CPU Renderer"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/app-volume-management-c/#acffb27537ffa4419754e12f2a5110d67">APP_TAG</a>, &amp;session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p><span class="doxyComputerOutput">example_join_session</span> joins the Hub on this machine as a local app with the program's app tag:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The startup of the samples that use a session: join the QAROS Hub</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  on this machine as a local app with the sample's app tag.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Returns 0 with *out_session set, or an exit code after printing why: 3 to 7</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  for a refused join (see example_local_app_exit_code), 1 for anything else.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  A local app stores nothing, so every run joins this way again. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a85e19157c29a77bda2e25077fce03b0c">example_join_session</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* display_name, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* app_tag, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>** out_session</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"Joining the QAROS Hub on this machine as a local app. On the first run of this "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightStringLiteral">"executable, click Allow in the QAROS approval prompt (waiting up to %u s).\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#afae84515418ba014b464a1a2d8d055e1">EXAMPLE_LOCAL_APP_APPROVAL_TIMEOUT_MS</a> / 1000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a5628b01f4fdcbb8925af04bf54a0de28">example_join_as_local_app</a>(runtime, display_name, app_tag, out_session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"qar_runtime_onboard: SUCCESS (local app). Nothing is stored: the next run joins "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"the same way, without a prompt while this executable is unchanged.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The join itself, an onboard with <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> and QarOnboardLocalAppTagExt:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** How long the first run of an executable waits for someone to click Allow. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#define EXAMPLE_LOCAL_APP_APPROVAL_TIMEOUT_MS 120000u</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Join the QAROS Hub on this machine as a local app with an app tag:</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  no code, the user approves the app once in QAROS, and the tag keeps the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  peer id across restarts. Nothing is stored, so every start calls it again.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  See the \ref qar_c_tutorial_local_app_onboarding tutorial.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Returns 0 with *out_session set, or the exit code of</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  example_local_app_exit_code after printing why. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a5628b01f4fdcbb8925af04bf54a0de28">example_join_as_local_app</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* display_name, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* app_tag, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>** out_session</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardinit">QarOnboardInit</a> init = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga2a31c9abdeb3fc92c413a97ce6dce82c">qar_onboard_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qaronboardinit/#ac055d692343c02999988c5e33f0257b7">presentation</a>.<a href="/api/qar-streaming-c/structs/qarpeerpresentation/#a7b78144161e112a93b4f624721eb5a14">display_name</a> = display_name; </span><span class="doxyHighlightComment">/* any UTF-8 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> local = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaa5b752b1552e21faa30669b992f777db">qar_onboard_local_app_ext_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    local.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a05ade65f64eeb306f2bc6bf99150aa42">approval_timeout_ms</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#afae84515418ba014b464a1a2d8d055e1">EXAMPLE_LOCAL_APP_APPROVAL_TIMEOUT_MS</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a> tag = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga8f3358616d6d235828c51ae9cef4b980">qar_onboard_local_app_tag_ext_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    tag.<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext/#a237f4c3a29fd75f4bca595521b7040b1">app_tag</a> = app_tag;            </span><span class="doxyHighlightComment">/* printable ASCII, constant across versions */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qaronboardinit/#a8e50f1404dcbac0e16dc6b0f0e447714">header</a>.<a href="/api/qar-streaming-c/structs/qarstructureheader/#a10911ac494fae9cb85f835c9097c8c09">next</a> = &amp;local.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a55d76a35fbec53bf387b62df8506c7e4">header</a>; </span><span class="doxyHighlightComment">/* the one mode extension */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    local.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a55d76a35fbec53bf387b62df8506c7e4">header</a>.<a href="/api/qar-streaming-c/structs/qarstructureheader/#a10911ac494fae9cb85f835c9097c8c09">next</a> = &amp;tag.<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext/#a7c6721fc3e8343c8cd2093c1fafd35b0">header</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardingid">QarOnboardingId</a> unused = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga0f002137f2f3d3e5d7b27cc52742cb86">qar_onboarding_id_default</a>(); </span><span class="doxyHighlightComment">/* stays zero */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A GUI app passes a QarCancelToken: the call can wait minutes for the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * user's answer. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> joined = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        runtime, &amp;init, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a61850ae6e8f34bce9f298231ec06f943">example_print_progress</a>, NULL, NULL, &amp;unused, out_session</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2b2d9bd2ef2216576c82919af22bea27">example_local_app_exit_code</a>(joined);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding">Local App Onboarding</a> explains the local-app join, its app tag and its exit codes, 3 to 7.</p>


### 3. Create the app volume {#cpu_rendering_volume}


<p>A render sender needs an app volume. The mixer composites the stream inside that box, and a sender for a target is what attaches the target to it.</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A render sender requires the app volume its stream is shown in. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeinit">QarAppVolumeInit</a> volume_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gafda139e7c1a2424c1c58ebe3c07aa1ba">qar_app_volume_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbd20eb46c7e9ef54b656102529b3b0c">common_name</a> = </span><span class="doxyHighlightStringLiteral">"cpu-volume.examples.qaros"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#adbb5e07d43c6c4458acfb4c7a20220bf">display_name</a> = </span><span class="doxyHighlightStringLiteral">"CPU Tutorial Volume"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a27fd0d3ea7c3b277ecea35a563680454">pose</a>.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a> = -1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    volume_init.<a href="/api/qar-streaming-c/structs/qarappvolumeinit/#a71fc823912cc40c74f798a97aecd77dc">size</a> = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga9a06d2b56897aa2048f3651defb1c3d4">qar_app_volume_size_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a> volume_id = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gaa01cc36e4fc2dbbd70faf2c78d07d43f">qar_app_volume_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> volume_result = <a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a>(session, &amp;volume_init, &amp;volume_id);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(volume_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_app_volumes_get_or_create"</span><span class="doxyHighlight">, volume_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-app-volumes/#ga76e9061c6e95e92787686a130604a140">qar_app_volumes_get_or_create</a> is idempotent: the common name identifies the volume, so a second run gets the same one back. The pose puts its center 1 m in front of the room origin, in room space. The default size is 1 m along each axis.</p>


### 4. Follow the target apps in the peer list {#cpu_rendering_targets}


<p>Your application decides which targets it renders for; QAROS does not choose for it. This program serves every running target app.</p>


<p>Do not wait for render requests to find targets. A target requests your content only once it is attached to your app volume, and a sender is what attaches it. Nothing is attached to a new application's own volume, so an application that waits for requests waits forever.</p>


<p>A peer is a target to render for when its role is <span class="doxyComputerOutput">QAR_PEER_ROLE_TARGET</span> and its presence is <span class="doxyComputerOutput">QAR_PEER_PRESENCE_ONLINE</span>, or <span class="doxyComputerOutput">QAR_PEER_PRESENCE_UNKNOWN</span> on a Hub that has not reconciled it yet. The check is in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>, shared with the D3D11 program:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief A target app you can render for: role target, and online or not yet</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  reconciled by the Hub. Offline, leaving and retired peers are gone. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ae147d22eb140e5209b8fb4427a6c4c06">example_is_running_target</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>* peer)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a76ac664d5474d7005efe55b6f7e6268c">QarPeerRole</a> role = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a76ac664d5474d7005efe55b6f7e6268caa4c383b467a0e2892d917a5959694b58">QAR_PEER_ROLE_INTERNAL</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aeb3c8f8c9b43d13dc957b89b69b11774">QarPeerPresence</a> presence = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aeb3c8f8c9b43d13dc957b89b69b11774aeeaed69e72c300d752bcbb7a2b173bd8">QAR_PEER_PRESENCE_UNKNOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#gaadc92bf4db7367450cde95f415be2647">qar_peer_spec_get_role</a>(peer, &amp;role))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; role == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a76ac664d5474d7005efe55b6f7e6268cae8275f7ed02d5c827fd49f18189e2af9">QAR_PEER_ROLE_TARGET</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#ga6ff0d117d8b8546e482b44d19f85253b">qar_peer_spec_get_presence</a>(peer, &amp;presence))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; (presence == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aeb3c8f8c9b43d13dc957b89b69b11774a2d6c5de70ce148d0296c50a6505a19e4">QAR_PEER_PRESENCE_ONLINE</a> || presence == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aeb3c8f8c9b43d13dc957b89b69b11774aeeaed69e72c300d752bcbb7a2b173bd8">QAR_PEER_PRESENCE_UNKNOWN</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The program collects those peers from the list:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad4ea7e4beb44a5b44bc5f846cf84541a">collect_running_target</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>* peer, <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a> target = { <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga6bea9fa653fe1d4e64fcc8e3926fc298">qar_peer_id_default</a>(), { 0 }, NULL, </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight"> };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(*count == capacity || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#ae147d22eb140e5209b8fb4427a6c4c06">example_is_running_target</a>(peer)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#gad6b5719db7ca585044a848adb524c9a5">qar_peer_spec_get_id</a>(peer, &amp;target.<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>)))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-peer/#gadda6ee675dc92a57c40fa8056bae8bd5">qar_peer_spec_get_display_name</a>(peer, target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>))))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        target.<a href="/api/qar-streaming-c/structs/target/#ac657a371c9d3ac1920e390da581d2192">name</a>[0] = </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* shown by its id instead */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    listed[(*count)++] = target;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The running target apps the session lists. Returns false after</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  printing why when the list cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aaa9cb9cc78c0c088068db82e86f0a9df">list_running_targets</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, <a href="/api/qar-streaming-c/structs/target">Target</a>* listed, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> capacity, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">* out_count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> peer_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> counted = <a href="/api/qar-streaming-c/groups/qar-c-peer/#gaafa17968693ca1c85d0748e34fcd2093">qar_query_peer_specs_count</a>(session, &amp;peer_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(counted))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_query_peer_specs_count"</span><span class="doxyHighlight">, counted);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peer_count == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* right after joining: the peer updates report them */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>** peers = (<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>**)calloc(peer_count, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(*peers));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peers == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Out of memory listing %zu peers\n"</span><span class="doxyHighlight">, peer_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> written = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> queried = <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs</a>(session, peers, peer_count, &amp;written);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed_all = <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(queried);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!listed_all)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_query_peer_specs"</span><span class="doxyHighlight">, queried);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A failed query may still have written some specs: destroy those too. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> owned = written &lt; peer_count ? written : peer_count;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; owned; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peers[i] == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(listed_all)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad4ea7e4beb44a5b44bc5f846cf84541a">collect_running_target</a>(peers[i], listed, capacity, out_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga49d9669e5f3c5ba0b106bf9d3af34955">qar_peer_spec_handle_destroy</a>(peers[i]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    free(peers);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> listed_all;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-peer/#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs</a> takes an array you size with <a href="/api/qar-streaming-c/groups/qar-c-peer/#gaafa17968693ca1c85d0748e34fcd2093">qar_query_peer_specs_count</a>. Each spec it writes is a handle: destroy it with <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga49d9669e5f3c5ba0b106bf9d3af34955">qar_peer_spec_handle_destroy</a> once you have read it. A call that returns an error may still have written some specs: destroy those too. The list also holds this program's own peer, a source, which the role check skips.</p>


<p>On every listing, the program drops the senders of targets that left or stopped running, and creates a sender for every new one:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Create a sender for every running target app the list shows, and</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  destroy the senders of targets it no longer shows running. A target whose</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sender creation failed is tried again only after SENDER_RETRY_DELAY_MS.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Returns false when the list cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a41bd082501fb9a6ca6c931f500e6d01e">follow_targets</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id, <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a>* targets)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a> listed[<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> listed_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aaa9cb9cc78c0c088068db82e86f0a9df">list_running_targets</a>(session, listed, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad81d74d808810f912ea30160c4ceb054">MAX_LISTED_TARGETS</a>, &amp;listed_count))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(index &lt; targets-&gt;count)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a858989c0ac1be2fd9270de653167b22f">find_target</a>(listed, listed_count, &amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index].<a href="/api/qar-streaming-c/structs/target/#aa8004085242de32407617537839cd4d4">peer</a>) != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            ++index;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(&amp;targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">" left\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(targets, index);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aaab544dfe7d7c618b674a6827c3d2d17">forget_unlisted_retries</a>(targets, listed, listed_count);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG now_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; listed_count; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a858989c0ac1be2fd9270de653167b22f">find_target</a>(targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>, targets-&gt;<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>, &amp;listed[i].peer) == NULL</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad0da798c3ac150a294fcb05fecfb6923">is_waiting_to_retry</a>(targets, &amp;listed[i].peer, now_ms))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a34368e4bbc54ef97844e3fc7f62a49e2">start_target</a>(session, volume_id, &amp;listed[i], targets);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The main loop subscribes to peer updates before it lists the peers, so a target that joins in between is not missed. The callback runs on a library thread. It does nothing but raise a flag, with an Interlocked call because two threads touch it. The loop reads the list again after any update, and at least every 2 s:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** Raised by the peer callback on a library thread, read and cleared by the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  render loop: two threads, so only Interlocked calls touch it. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">volatile</span><span class="doxyHighlight"> LONG <a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ac984edf78c2c16f543a672200736eaed">on_peer_update</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5962a4a5b94738c2492f69f710497430">QarPeerSpec</a>* peer, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* user_state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    (void)peer; </span><span class="doxyHighlightComment">/* the render loop reads the whole list itself */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>* watch = (<a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>*)user_state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    InterlockedExchange(&amp;watch-&gt;<a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>, 1);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a01b82e5cfb326afe60340dc4b4ff143e">take_peer_update</a>(<a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a>* watch)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> InterlockedExchange(&amp;watch-&gt;<a href="/api/qar-streaming-c/structs/peerwatch/#a47f439af0c9a50ffd960e2013861c15c">changed</a>, 0) != 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Subscribe first, then list, so a target joining in between is not missed.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * The subscription needs a token: destroying it ends the subscription. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/peerwatch">PeerWatch</a> peer_watch = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* peer_subscription = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> subscribed = <a href="/api/qar-streaming-c/groups/qar-c-cancel/#ga2c72ce9d5c23a1223d56d0dfe4472e6b">qar_cancel_token_create</a>(&amp;peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(subscribed))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        subscribed =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-peer/#gae4d60a12fcbf093437a8e925f9318b53">qar_peer_subscribe_updates</a>(session, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ac984edf78c2c16f543a672200736eaed">on_peer_update</a>, &amp;peer_watch, peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(subscribed))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_peer_subscribe_updates"</span><span class="doxyHighlight">, subscribed);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(peer_subscription != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/targetlist">TargetList</a> targets = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG started_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    ULONGLONG last_listing_ms = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> listed_once = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> frames_shown = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Looking for target apps in the peer list (open a visualizer or start a headset) ...\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(frames_shown &lt; frame_limit)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> ULONGLONG now_ms = GetTickCount64();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a01b82e5cfb326afe60340dc4b4ff143e">take_peer_update</a>(&amp;peer_watch) || !listed_once</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           || now_ms - last_listing_ms &gt;= <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a0c99f0f6853cbcbcd36c34bf33385896">PEER_LIST_INTERVAL_MS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            listed_once = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            last_listing_ms = now_ms;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a41bd082501fb9a6ca6c931f500e6d01e">follow_targets</a>(session, &amp;volume_id, &amp;targets))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                exit_code = 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightKeywordFlow">break</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds = (float)(now_ms - started_ms) / 1000.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> showed_a_frame = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> index = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(index &lt; targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a> outcome = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae59b46384009eed95d72d904c77ea9b7">render_next_frame</a>(&amp;targets.<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index], seconds);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(outcome == <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"Stopped streaming to "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(&amp;targets.<a href="/api/qar-streaming-c/structs/targetlist/#aa68be0fae0eb36bd993cf8330fd5a29c">items</a>[index]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                printf(</span><span class="doxyHighlightStringLiteral">"\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(&amp;targets, index);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(outcome == <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82">FRAME_SHOWN</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                showed_a_frame = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                ++frames_shown;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            ++index;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!showed_a_frame)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            Sleep(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a19a47c65f2c63ddba6c3642eac1689c4">IDLE_WAIT_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Submitted %zu frames.\n"</span><span class="doxyHighlight">, frames_shown);</span></span></div>

</div>


<p>One thread does all the QAROS work. The loop serves the targets in turn with the non-blocking begin (step 6), and sleeps 2 ms only when no target had a frame ready.</p>


### 5. Create a render sender per target {#cpu_rendering_sender}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aacc77e0a91f55b2e57df775b49f59201">create_sender</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarappvolumeid">QarAppVolumeId</a>* volume_id,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpeerid">QarPeerId</a> target_peer,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a5ef0bf17db281fce97fa942ac054f2fc">QarRenderSender</a>** out_sender</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarrendersenderinit">QarRenderSenderInit</a> sender_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5bbb69c69ea0b0c961c86905c4742c1b">qar_render_sender_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a5395c0cc66f54d9db58ece93f8405422">graphics_api</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a51f21577060dbb5ba4f1ce0d1eaba53faf6f6c8497693996d74b87de8273d25c3">QAR_GRAPHICS_API_CPU</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#aaea789b09c5fd7e1b629228641bbe8a3">peer_id</a> = target_peer;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a9e643a49c3b4a8fa70593769f31b046e">app_volume_id</a> = volume_id;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a6ffbea39964d85e2bb20b14fd5f469a6">texture_layout</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a7bc6cb027be2084342bb0a1b84bc92f8ada5cc420c41843c1ee83a8749b5496a0">QAR_FRAME_LAYOUT_SIDE_BY_SIDE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a8b79293b9343958e90e1c75953b68039">color_format</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a007a194ff6d030b9eed9c65de41300bb">depth_format</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    memcpy(sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a563df772af437a104fca55d2c70d344f">frame_views</a>, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    sender_init.<a href="/api/qar-streaming-c/structs/qarrendersenderinit/#a14e322d8bb8fb44ecd0a66587eebb6d2">frame_views_count</a> = </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>) / </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6bbc0fae1bb166b238e9148f48f04631">FRAME_VIEWS</a>[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Creation blocks until the target answers, and no target renders</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * meanwhile. The timeout bounds that wait, and a target whose creation</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * failed is tried again only after SENDER_RETRY_DELAY_MS. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#adff046297201925e9eb5f1bfcfcbe3b2">QarCancelToken</a>* timeout = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> result = <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gaf8dce2d2931e3d6a4f6a23f99e129bc9">qar_cancel_token_create_with_timeout</a>(&amp;timeout, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a60b107570434411363f467d32708de22">SENDER_CREATION_TIMEOUT_MS</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> result;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga7516be21e690ce67b9b10ef8dd897dde">qar_render_sender_create</a>(session, &amp;sender_init, timeout, out_sender);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(timeout);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> result;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga5bbb69c69ea0b0c961c86905c4742c1b">qar_render_sender_init_default</a> starts with auto-reconnect on, the side-by-side layout, BGRA8 color and D32 depth. The program sets the CPU graphics API, the target, the app volume, RGBA8 color and its views. <span class="doxyComputerOutput">QAR_GRAPHICS_API_CPU</span> takes no extension in <span class="doxyComputerOutput">header.next</span>.</p>


<p><a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga7516be21e690ce67b9b10ef8dd897dde">qar_render_sender_create</a> blocks until the target answers. A cancel token with a 10 s timeout bounds that wait. A target that does not answer gets no sender; the program prints <span class="doxyComputerOutput">No sender for ... yet</span> and tries that target again 30 s later at the earliest.</p>


<p>This program creates senders on the thread that renders, to keep the code short. While a creation waits, no other target gets a frame: up to 10 s for each attempt. A target that keeps not answering therefore blocks the loop for up to 10 s, then leaves it alone for at least 30 s. A real application creates senders off its render thread, with <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga0b6267c098c68c87f47d2900c3ca0280">qar_render_sender_create_async</a> or with a thread per target, as the <a href="/api/qar-streaming-c/pages/qar-c-tutorial-vulkan-rendering">Vulkan cube</a> does.</p>


### 6. Begin, render, show {#cpu_rendering_frames}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Render and show the target's next frame when its sender has one.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  FRAME_NOT_SHOWN while none is ready or the stream is waiting; FRAME_FAILED</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  when this sender is finished. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695">FrameOutcome</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae59b46384009eed95d72d904c77ea9b7">render_next_frame</a>(<a href="/api/qar-streaming-c/structs/target">Target</a>* target, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> seconds)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> ready = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> begun = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga041ffabfe8961d8bda55f489b48ced97">qar_render_sender_try_begin_frame</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;frame_info, &amp;ready);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a13187490d7cab9a8a81045c5ac8a9747">example_is_waiting</a>(begun))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(begun))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_try_begin_frame"</span><span class="doxyHighlight">, begun);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!ready)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a> rays;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a> frame = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga7b0d616c1fa7e3b1f87379e3d11b1276">qar_video_frame_cpu_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> frame_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga188d84f3109392a9d70f8a75d604e8dd">qar_render_sender_frame_cpu</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;frame);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(frame_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_frame_cpu"</span><span class="doxyHighlight">, frame_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> readable =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(frame_result) &amp;&amp; <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#afd49e8d7c8d5bc96c832416564ffbbbd">read_frame_rays</a>(target, &amp;frame, frame_info, &amp;rays);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(readable)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ad9ec91aa88c52b9a78614f077dd061a0">render_frame</a>(&amp;frame, &amp;rays, seconds);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Show closes the frame cycle that begin opened, so it runs even when the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * frame could not be read. The frame info lives until then. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarrenderframeshow">QarRenderFrameShow</a> show = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga237acdde53d69706bfc13c10342cac6e">qar_render_frame_show_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    show.<a href="/api/qar-streaming-c/structs/qarrenderframeshow/#a7875666d3bf70962fb39a21f12c38eef">rendered_near_far</a>.<a href="/api/qar-streaming-c/structs/qarnearfar/#a783bca241e4d8a4880e3353bff0dddca">near_plane</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    show.<a href="/api/qar-streaming-c/structs/qarrenderframeshow/#a7875666d3bf70962fb39a21f12c38eef">rendered_near_far</a>.<a href="/api/qar-streaming-c/structs/qarnearfar/#a5434b10697987d5ee57580f00e8fb6cf">far_plane</a> = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> shown = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga68a7b1e14c6d7f1d9198fdfc222cb0ef">qar_render_sender_show_frame</a>(target-&gt;<a href="/api/qar-streaming-c/structs/target/#a8b4fda08c283fc164298ef1e91c4ed64">sender</a>, &amp;show);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga167970742e5e5b9415f7073b71a74db4">qar_render_frame_info_handle_destroy</a>(frame_info);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!readable)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a13187490d7cab9a8a81045c5ac8a9747">example_is_waiting</a>(shown))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a6a0e7db7e3b73b961dba2e66d010c840">FRAME_NOT_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(shown))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_sender_show_frame"</span><span class="doxyHighlight">, shown);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a3abb05715ddaf12f0e741bfd86989eb5">FRAME_FAILED</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a78f03392ac620f6840b1a4a6f394a695a9e49681b7d081d6144d032ad3c325f82">FRAME_SHOWN</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga041ffabfe8961d8bda55f489b48ced97">qar_render_sender_try_begin_frame</a> starts the begin-frame wait on its first call and polls it on later calls. <span class="doxyComputerOutput">ready</span> false means no frame yet: the target does not want one, or the receiver paused the stream. Poll again later.</p>


<p>A frame you get carries the pose and field of view to render each view with. They are in your app volume's app content space, the space you render in. <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga018fad570406f0e5fbffdca125e1ef61">qar_render_frame_info_get_view_pose</a> and <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga0173f19b6a3d9b9512465b899da18c9f">qar_render_frame_info_get_view_fov</a> return them for views 0 and 1, the two eyes, as declared in step 1. A view of no eye, which the layout may add after the declared ones, gets the head pose and the left eye's field of view; the program renders such views from the head, or from the left eye when their pose or field of view cannot be read. The program turns each pose into rays through the pixels:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** Rays through an eye's pixels, in app content space. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> <a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> <a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a7735c888e64bcfc3721c8de664f98c52">eye_ray_from</a>(<a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose, <a href="/api/qar-streaming-c/structs/qarfov">QarFov</a> fov)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> eye;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a> = pose.<a href="/api/qar-streaming-c/structs/qarpose/#ab84fc35f38bcfc57d7deb9a3daf24cb2">position</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a> = pose.<a href="/api/qar-streaming-c/structs/qarpose/#a6126e2b33a2d253c286ff287f7d73b29">orientation</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#ad98efc27af4a80d08e734ae3147a8eb0">angle_left</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a5ea2fe9038eeec6c23be81d1871ebf18">angle_right</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a6ae8bfd827b0c908fbadff9f38c76c97">angle_up</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    eye.<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a> = tanf(fov.<a href="/api/qar-streaming-c/structs/qarfov/#a915b2d58ac7c52cb659a1caf6956eb5a">angle_down</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> eye;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The direction through view-local pixel (u, v) of a width x height</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  view, scaled so that its view-space Z is -1: the ray parameter at a hit is</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  then the hit's depth along the optical axis. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> u, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> v, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> width, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> view_space = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a> + (u + 0.5f) / width * (eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a> - eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>),</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> - (v + 0.5f) / height * (eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a> - eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>),</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        -1.0f,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a>(eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>, view_space);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The rays of one view, from its pose and field of view. Logs a</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  failed read when log_failure is true. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info, </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_index, </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> log_failure, <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* out_ray)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarpose">QarPose</a> pose = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac50f0d1a5c21bc238f3293230ca94359">qar_pose_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarfov">QarFov</a> fov = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> pose_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga018fad570406f0e5fbffdca125e1ef61">qar_render_frame_info_get_view_pose</a>(frame_info, view_index, &amp;pose);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> fov_result = <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga0173f19b6a3d9b9512465b899da18c9f">qar_render_frame_info_get_view_fov</a>(frame_info, view_index, &amp;fov);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(pose_result) || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(fov_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(log_failure)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_frame_info_get_view_pose"</span><span class="doxyHighlight">, pose_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_render_frame_info_get_view_fov"</span><span class="doxyHighlight">, fov_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_ray = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a7735c888e64bcfc3721c8de664f98c52">eye_ray_from</a>(pose, fov);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** The rays to render a frame's views with. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/framerays">FrameRays</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#a9e01d9fea49545ecb0dd060b47d61d5c">right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* For the views of no eye, which the layout may add after the declared</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * ones: such a view gets the head pose and the left eye's field of view.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * The left eye's ray when their pose or field of view cannot be read. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a> <a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The rays of views 0 and 1, the left and the right eye as declared</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  in FRAME_VIEWS, and of the first view of no eye when the frame has one.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Only the eyes are required: a view of no eye falls back to the left eye's</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  ray, and the first such fallback on a sender is logged. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#afd49e8d7c8d5bc96c832416564ffbbbd">read_frame_rays</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/target">Target</a>* target,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#ade0e9e62ce0c96cf65e5e8215027b62c">QarRenderFrameInfo</a>* frame_info,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/framerays">FrameRays</a>* out_rays</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, 0, </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, 1, </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#a9e01d9fea49545ecb0dd060b47d61d5c">right</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a> = out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ad5d11e2956c65ed8251c328baf938452">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_index = 0; view_index &lt; frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a74e4ab3300a3adb1ef3277afe53b28bc">texture_views_count</a>; ++view_index)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a9de6cfafd187db695d8b47f6729dc71d">texture_views</a>[view_index].<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a67127a88873f012df0adb1d0312f3491">eye</a> != <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048a62cf93c4208c8da57b2a4350587b04fa">QAR_VIDEO_FRAME_VIEW_EYE_NONE</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> log_failure = !target-&gt;<a href="/api/qar-streaming-c/structs/target/#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6cda926f9860a26d69b3c7479732075b">read_view_ray</a>(frame_info, view_index, log_failure, &amp;out_rays-&gt;<a href="/api/qar-streaming-c/structs/framerays/#ae7be8424b838088e7930e33a550c7fce">head</a>) &amp;&amp; log_failure)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span><span class="doxyHighlightStringLiteral">"Rendering the views of no eye for "</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae726de5b09771e43a40ca4e9499d7d00">print_target_name</a>(target);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span><span class="doxyHighlightStringLiteral">" from the left eye: their pose or field of view cannot be read\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            target-&gt;<a href="/api/qar-streaming-c/structs/target/#a33eb87075d479477d455c224e0d697f0">head_ray_failure_logged</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">break</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga188d84f3109392a9d70f8a75d604e8dd">qar_render_sender_frame_cpu</a> hands out the frame's textures as bytes with their pitch, and the views with their pixel rectangles. A view whose start lies past its end is mirrored. The program writes color views as RGBA or BGRA bytes and depth views as 32-bit floats:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Formats with four bytes a pixel that write_pixel knows. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a71cf5b2733b6dc1fd084215360b3b610">is_known_format</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba465a432efc5588a46109ed3affae8462">QAR_PIXEL_FORMAT_R32_FLOAT</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba377d6b806e6d1553434b82bd2228b93b">QAR_PIXEL_FORMAT_B8G8R8A8</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Color views get the sphere on transparent black, depth views its</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  depth on the far plane. `hit` is NULL on a miss. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a62b650ccfaf3ee5c9a4f0f6f8f9ce18f">write_pixel</a>(uint8_t* pixel, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9b">QarPixelFormat</a> format, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a>* hit)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint8_t transparent_black[4] = { 0, 0, 0, 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint8_t* color = hit != NULL ? hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a287b39eaf1211c4f2fd26a777ff62f09">color</a> : transparent_black;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba99b4b66aee94f1e1426c8b400a53dcd3">QAR_PIXEL_FORMAT_D32_FLOAT</a> || format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba465a432efc5588a46109ed3affae8462">QAR_PIXEL_FORMAT_R32_FLOAT</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> depth = hit != NULL ? <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a71d0c8b1097cbf7aff07de3543bbe1b6">forward_depth</a>(hit-&gt;<a href="/api/qar-streaming-c/structs/spherehit/#a1bb87318e6bbd68e35e5f9d9a1b4d3f5">distance</a>) : 1.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(pixel, &amp;depth, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(depth));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba878eea3a82678e6bfc2301c6f451d3d2">QAR_PIXEL_FORMAT_R8G8B8A8</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        memcpy(pixel, color, 4);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(format == <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a6359f08dfcf95d5248972f66a4978b9ba377d6b806e6d1553434b82bd2228b93b">QAR_PIXEL_FORMAT_B8G8R8A8</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[0] = color[2];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[1] = color[1];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[2] = color[0];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        pixel[3] = color[3];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The header does not specify the depth encoding. The program writes forward depth, 0 at the near plane and 1 at the far plane, as the Vulkan cube does:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief D3D/OpenXR-style forward depth: 0 at near, 1 at far. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a71d0c8b1097cbf7aff07de3543bbe1b6">forward_depth</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> distance)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a> * (distance - <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>) / (distance * (<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae69d04c4d256d9db0ff98b5c97646a80">FAR_PLANE</a> - <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga68a7b1e14c6d7f1d9198fdfc222cb0ef">qar_render_sender_show_frame</a> presents the frame with the near and far planes the frame was rendered with, in app units. QAROS reprojects with exactly this metadata and your depth. Wrong values show up as swimming or misplaced content, never as an error code. Destroy the frame info after the show, not before.</p>


<p>A frame that began is always shown, because the show closes the frame cycle that begin opened. When the frame record or the view poses cannot be read, the program renders nothing into the frame, shows it anyway, and then treats the sender as finished: it destroys it and prints <span class="doxyComputerOutput">Stopped streaming to ...</span>. The D3D11 and Vulkan programs follow the same rule.</p>


<p>Tracing rays is what costs time: a frame has a ray for each of millions of pixels. So the program traces only where the sphere can be. Seen from above, the sphere is a circle, and the two rays from the eye that touch it bound the columns it can cover; seen from the side, two more rays bound the rows. Every other pixel keeps the background, which the program writes into a view's first row and copies to the others:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** View-local pixels: columns from left and rows from top, up to but not</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  including right and bottom. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">typedef</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">struct </span><span class="doxyHighlight"><a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    uint32_t <a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">} <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Where the ray with view-space tangent `tangent` crosses a view</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  `size` pixels long whose edges have the tangents `first_edge` and</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  `last_edge`, clamped to the view: eye_ray_direction's mapping in reverse. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> tangent, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> first_edge, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> last_edge, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> size)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> position = (tangent - first_edge) / (last_edge - first_edge) * size;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Written so that NaN, from a field of view of zero width, gives 0 */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!(position &gt; 0.0f))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> position &lt; size ? position : size;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The view-space tangents, lowest first, of the two rays from the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  eye that touch the sphere, looking along one view axis.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Along that axis the sphere is a circle, `across` to the side of the eye's</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  optical axis and `ahead` in front of the eye. Each touching ray is the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  direction to the center turned by the angle whose sine is radius over</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  distance. Returns false when there is no such pair: the eye is inside the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  circle, or a touching ray points sideways or behind the eye. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> across, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ahead, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">* out_lowest, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">* out_highest)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> quarter_turn = 1.57079633f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> distance = sqrtf(across * across + ahead * ahead);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(distance &lt;= <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> center_angle = atan2f(across, ahead);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> touching_angle = asinf(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a> / distance);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(fabsf(center_angle) + touching_angle &gt;= quarter_turn)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_lowest = tanf(center_angle - touching_angle);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_highest = tanf(center_angle + touching_angle);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The pixels of a width x height view whose rays can hit the sphere.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  The columns lie between the two rays that touch the sphere seen from</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  above, and the rows between the two that touch it seen from the side.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Rays through the other pixels miss the sphere. When the touching rays do</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  not bound the view, the whole view is traced. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a844d3f26cbc1669805e057714b475b22">sphere_pixels</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye, <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> sphere_center, uint32_t width, uint32_t height)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> whole_view = { 0, 0, width, height };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> no_pixels = { 0, 0, 0, 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* The inverse rotation takes app content space into view space, where the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * eye looks along -Z. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarquaternion">QarQuaternion</a> to_view_space = {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#aed738efd42014fa19df2b441a2817758">x</a>, -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a464915e95da94e85a8f9a735a95fd2c6">y</a>, -eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#ae97035c3e3947e062d5075630d57d19d">z</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a03f6f0826d7fce49264957e683998fb7">orientation</a>.<a href="/api/qar-streaming-c/structs/qarquaternion/#a2ec8f59503aacd69637beb491953590d">w</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> center =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a9aef4e3534df2cdbb967269648a282e2">vector_rotate</a>(to_view_space, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(sphere_center, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> ahead = -center.<a href="/api/qar-streaming-c/structs/qarvector3/#a6ebf6173153df8c50b63b842204d48b4">z</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(ahead + <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a06cbc978d899ab7e6f6dfc6c6b54da2e">SPHERE_RADIUS</a> &lt;= <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a2a63d0f9e8c8889d4fdd2b668c23c289">NEAR_PLANE</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> no_pixels; </span><span class="doxyHighlightComment">/* trace_sphere finds no hit closer than the near plane */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> lowest_x = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> highest_x = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> lowest_y = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> highest_y = 0.0f;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(center.<a href="/api/qar-streaming-c/structs/qarvector3/#a8998e28822a8949bafd32d6fb24084a2">x</a>, ahead, &amp;lowest_x, &amp;highest_x)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">       || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#abd2326cb7a94c4e597448e876f8d081a">touching_tangents</a>(center.<a href="/api/qar-streaming-c/structs/qarvector3/#a5c6b4d03c4255d53ee7a387c500fe56b">y</a>, ahead, &amp;lowest_y, &amp;highest_y))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> whole_view;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> left_column =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(lowest_x, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)width);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> right_column =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(highest_x, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#afe640d97c3549cc60262f280ed332591">tangent_left</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#ac9155cdad3c2dbaacaddb266da5d205e">tangent_right</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)width);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> top_row = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(highest_y, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> bottom_row =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a249c2bb211712c837a60cac716a0a441">pixel_edge</a>(lowest_y, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a80f08d827c888fdc619f931627c43c79">tangent_up</a>, eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a1838fa23d42a7680d07fb8a4336f8cb2">tangent_down</a>, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Rounded outward, so a pixel the edge cuts through is traced. fminf and</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * fmaxf keep the order for a field of view whose sides are swapped. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> pixels;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a> = (uint32_t)floorf(fminf(left_column, right_column));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a> = (uint32_t)ceilf(fmaxf(left_column, right_column));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a> = (uint32_t)floorf(fminf(top_row, bottom_row));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a> = (uint32_t)ceilf(fmaxf(top_row, bottom_row));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> pixels;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The color view and the depth view of an eye show the same pixels, so each ray is traced once and its hit written into both. The direction of a pixel's ray is the previous pixel's plus a fixed step, not rotated anew:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Render one eye into its views: the background everywhere, then the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sphere where a ray can hit it. The eye's color view and depth view show</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  the same pixels, so each ray is traced once and its hit written into</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  both. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a375a83d7ae60e6bca68e8ee4d6ebae41">render_eye</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframecpu">QarVideoFrameCpu</a>* frame,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a9f8b5253bfeca206f47bb55fa55ad048">QarVideoFrameViewEye</a> which_eye,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/eyeray">EyeRay</a>* eye,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/scene">Scene</a>* scene</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* views[<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aa8328cb8261eb92b1e41ad69bd78c10e">QAR_MAX_FRAME_VIEWS</a>];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> view_count = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight"> i = 0; i &lt; frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a74e4ab3300a3adb1ef3277afe53b28bc">texture_views_count</a>; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvideoframeview">QarVideoFrameView</a>* view = &amp;frame-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframecpu/#a9de6cfafd187db695d8b47f6729dc71d">texture_views</a>[i];</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view-&gt;<a href="/api/qar-streaming-c/structs/qarvideoframeview/#a67127a88873f012df0adb1d0312f3491">eye</a> != which_eye || !<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab631877f1c00a69d9b1d23c0663bdf5a">is_writable_view</a>(frame, view))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#af1c1ce7bcff01be7bb390dd362269ce2">fill_background</a>(frame, view);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view_count &gt; 0</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           &amp;&amp; (<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a54776676f2b746936cc27efc635d9c14">view_width</a>(view) != <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a54776676f2b746936cc27efc635d9c14">view_width</a>(views[0])</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               || <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aa88825518accb1f29ccceb25e284402f">view_height</a>(view) != <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aa88825518accb1f29ccceb25e284402f">view_height</a>(views[0])))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                </span><span class="doxyHighlightStringLiteral">"Leaving a view at the background: its size differs from its eye's other view\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">continue</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        views[view_count++] = view;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(view_count == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t width = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a54776676f2b746936cc27efc635d9c14">view_width</a>(views[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> uint32_t height = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#aa88825518accb1f29ccceb25e284402f">view_height</a>(views[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* eye_ray_direction is linear in the column and the row, so the next</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * pixel's direction is this one's plus a fixed step. Adding the step costs</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * far less than rotating every pixel's direction. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> width_pixels = (float)width;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> height_pixels = (float)height;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> first_direction =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 0.0f, 0.0f, width_pixels, height_pixels);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> column_step = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 1.0f, 0.0f, width_pixels, height_pixels), first_direction</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> row_step = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a3b5dd28299b78d470f51b6b3c0a00bc6">vector_subtract</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab01fdea49ce90a56d8f820f7b1c1750d">eye_ray_direction</a>(eye, 0.0f, 1.0f, width_pixels, height_pixels), first_direction</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/structs/pixelrect">PixelRect</a> pixels = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a844d3f26cbc1669805e057714b475b22">sphere_pixels</a>(eye, scene-&gt;<a href="/api/qar-streaming-c/structs/scene/#af13c0eedcca91d0b9dcd906678fbf3eb">sphere_center</a>, width, height);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t row = pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a53e9a75cedce8ba44a2e26abfcf60799">top</a>; row &lt; pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a91ffe0a22fb71282673a9cb9641cfaab">bottom</a>; ++row)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/structs/qarvector3">QarVector3</a> direction = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(first_direction, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(row_step, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)row)),</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ae9880379e40ebdee904d53914cce5da9">vector_scale</a>(column_step, (</span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight">)pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(uint32_t column = pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#aa1fb38701255df6a06783017af0dcbab">left</a>; column &lt; pixels.<a href="/api/qar-streaming-c/structs/pixelrect/#a817833b84c7c855ce9c6ab78a48f1b10">right</a>; ++column)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/structs/spherehit">SphereHit</a> hit;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a6f91d91cba360d7e17ee56bf04bae1c7">trace_sphere</a>(eye-&gt;<a href="/api/qar-streaming-c/structs/eyeray/#a16936bd1a46152b966747f49613b2747">origin</a>, direction, scene, &amp;hit))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">                <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ab06e244d7b647e5eb761e4291db84ec2">write_hit</a>(frame, views, view_count, column, row, &amp;hit);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            direction = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#ade16a501ceffa62158ec41d41c2669a3">vector_add</a>(direction, column_step);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The frame rate follows how much of the view the sphere covers: up close, most pixels need a ray. The program renders on one thread to keep the code short. A Debug build calls each small vector function for every pixel; a Release build inlines them and runs several times faster. A real renderer splits the rows across threads, or renders on the GPU (see <a href="/api/qar-streaming-c/pages/qar-c-tutorial-d3d11-rendering">D3D11 Rendering</a>).</p>


### 7. Keep the sender, or end it {#cpu_rendering_status}


<p>Some failures are part of the normal flow. The stream may be reconnecting, may have no transfer yet, or your app volume may not resolve yet where the receiver runs. For these, keep the sender and try the next frame. The check is in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief A stream that is paused, reconnecting or has no transfer yet is not</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  broken, and an app volume that does not resolve yet is recoverable: keep the</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  sender and try the next frame. qar_result_has_code also matches a wrapped</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  cause, which is how begin-frame reports these. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a13187490d7cab9a8a81045c5ac8a9747">example_is_waiting</a>(<a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> result)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> <a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675aef29fb54b2cf94425575a71f6269006b">QAR_STATUS_MEDIA_STREAMING_STREAM_IS_PAUSED</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a4df07068c0a7ad478dd5a3ce37aa8f6c">QAR_STATUS_MEDIA_STREAMING_STREAM_IS_RECONNECTING</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a483272f603a5b23c6e8d56e3d4932069">QAR_STATUS_MEDIA_STREAMING_NO_ACTIVE_TRANSFERS</a>)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">           || <a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675ad5fa6237bdcce529c26a047651864d52">QAR_STATUS_RENDERING_PRODUCER_APP_VOLUME_UNRESOLVED</a>);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<table class="doxyTable">
<tr>
<th>Status</th>
<th>What the program does</th>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_STATUS_MEDIA_STREAMING_STREAM_IS_PAUSED</span></td>
<td>keeps the sender; begin-frame waits through a pause, so it mostly shows up as <span class="doxyComputerOutput">ready</span> false</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_STATUS_MEDIA_STREAMING_STREAM_IS_RECONNECTING</span></td>
<td>keeps the sender, tries the next frame</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_STATUS_MEDIA_STREAMING_NO_ACTIVE_TRANSFERS</span></td>
<td>keeps the sender, tries the next frame</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_STATUS_RENDERING_PRODUCER_APP_VOLUME_UNRESOLVED</span></td>
<td>keeps the sender, tries the next frame</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_STATUS_RENDERING_PRODUCER_STREAM_IS_CLOSED</span></td>
<td>destroys the sender; the next listing creates a new one if the target still runs</td>
</tr>
<tr>
<td>anything else</td>
<td>destroys the sender and prints <span class="doxyComputerOutput">Stopped streaming to ...</span></td>
</tr>
</table>

<p>Begin-frame reports the waiting codes wrapped inside <span class="doxyComputerOutput">QAR_STATUS_RENDERING_PRODUCER_UNABLE_TO_DO_BEGIN_FRAME</span>. <a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a> matches a wrapped code too, so check with it, not by comparing <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/structs/qarresult/#aed158a5247abc4cc3600d6a7878f335b">QarResult::code</a></span>.</p>


## Ownership and teardown in C {#cpu_rendering_ownership}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">while</span><span class="doxyHighlight">(targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> &gt; 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a03fdb827f659c78166e6dc33bc52054f">remove_target</a>(&amp;targets, targets.<a href="/api/qar-streaming-c/structs/targetlist/#a72e1342891048c20daaec090d1ffd393">count</a> - 1);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Ends the subscription and waits for a running callback: peer_watch is not</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * written after this returns. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a>(peer_subscription);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/cpu-rendering-visualizer-c/#a42996b4bc244553bd3fb38cd960879e1">teardown</a>(runtime, session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>

</div>


<ul class="doxyList ">
<li><b>Senders first.</b> Destroy each sender with <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#gaa483cc940ae56a4d66545020f3957872">qar_render_stream_handle_destroy</a> before its session.</li>
<li><b>The subscription before its state.</b> The peer callback writes to <span class="doxyComputerOutput">peer_watch</span>, which lives on <span class="doxyComputerOutput">main</span>'s stack. <a href="/api/qar-streaming-c/groups/qar-c-cancel/#gabcc3ab8cd3c4576b6b90fb135b18e827">qar_cancel_token_handle_destroy</a> ends the subscription and waits for a running callback, so after it returns nothing writes to <span class="doxyComputerOutput">peer_watch</span>.</li>
<li><b>Then the session, the runtime and the library</b>, in that order. <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a> leaves the session.</li>
<li><b>One frame info per cycle.</b> Destroy it with <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga167970742e5e5b9415f7073b71a74db4">qar_render_frame_info_handle_destroy</a> after the show. The texture bytes of <a href="/api/qar-streaming-c/groups/qar-c-render-sender/#ga188d84f3109392a9d70f8a75d604e8dd">qar_render_sender_frame_cpu</a> belong to the sender: write them only between begin and show, and never free them.</li>
<li><b>Peer specs are yours.</b> Destroy every spec <a href="/api/qar-streaming-c/groups/qar-c-peer/#ga865af89c95133decbe63c0a9bb159e7f">qar_query_peer_specs</a> wrote, also when it returned an error.</li>
<li><b>Callbacks run on library threads.</b> Keep them short, and never call blocking QAROS functions or destroy the session from one.</li>
</ul>

## Troubleshooting {#cpu_rendering_troubleshooting}


<table class="doxyTable">
<tr>
<th>What you see</th>
<th>Cause</th>
<th>What to do</th>
</tr>
<tr>
<td>exit 4 or 5 after <span class="doxyComputerOutput">Joining the QAROS Hub on this machine as a local app</span></td>
<td>the approval prompt was denied, closed or not answered within 120 s</td>
<td>run again and click <b>Allow</b></td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Could not start or reach QAROS on this machine. Start QAROS from the Start menu, then start this app again.</span>, exit 3</td>
<td>the local-app join could neither start the Hub nor reach it</td>
<td>start QAROS from the Start menu and run again</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No QAROS runtime loaded.</span>, exit 2</td>
<td>no runtime found</td>
<td>install QAROS, fix or unset <span class="doxyComputerOutput">QAR_INSTANCE</span>, or pass <span class="doxyComputerOutput">--qaros-library=PATH</span></td>
</tr>
<tr>
<td>stays at <span class="doxyComputerOutput">Looking for target apps ...</span></td>
<td>no running target app in the session</td>
<td>open the Visualizer or start a headset</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No sender for &lt;target&gt; yet; trying again in 30 s</span>, repeated</td>
<td>the target does not answer the sender creation within 10 s</td>
<td>check that the target is running; each attempt blocks the loop for up to 10 s</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Stopped streaming to &lt;target&gt;</span></td>
<td>a failure that is not part of the normal flow, <span class="doxyComputerOutput">QAR_STATUS_RENDERING_PRODUCER_STREAM_IS_CLOSED</span> included</td>
<td>the next listing creates a new sender while the target still runs</td>
</tr>
<tr>
<td>content swims or sits at the wrong depth</td>
<td>the near and far planes of the show do not match the frame, or poses not taken from this frame</td>
<td>render with this frame's poses and report the planes you used</td>
</tr>
</table>

## Next {#cpu_rendering_next}


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-d3d11-rendering">D3D11 Rendering</a>: the same frame cycle with shared GPU textures, on a D3D11 device of your own.</li>
<li><a href="/docs/developer-guide/rendering-streams">Rendering Streams</a>: layouts, layout changes, hand tracking.</li>
<li><a href="/docs/developer-guide/tutorials/rust/cpu-rendering">CPU Rendering in Rust</a>: the same program on the Rust binding.</li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
