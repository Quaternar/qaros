---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# Local App Onboarding




## What you build {#local_app_build}


<p>The smallest source app that joins QAROS on the Hub machine. It loads the installed runtime, asks the Hub to let it in, and exits with a code that says what happened. The first time, QAROS asks the user to allow the app; later starts of the same executable join silently.</p>


<p>This is how a source app on the Hub machine joins QAROS. There is nothing to type and no onboarding id to store. A process the app starts joins as its companion (<a href="/api/qar-streaming-c/pages/qar-c-tutorial-co-process-onboarding">Co-Process Onboarding</a>), and an app on another PC joins through a member hub (<a href="/api/qar-streaming-c/pages/qar-c-tutorial-remote-app-onboarding">Remote App on Another PC</a>).</p>


<p>What you will learn:</p>


<ul class="doxyList ">
<li>how <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> joins, and what the user sees during the approval</li>
<li>why a local app always loads the installed runtime</li>
<li>how an app tag (<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>) gives the app the same peer id on every start</li>
<li>how to follow the approval wait through progress messages</li>
<li>which status codes a refusal comes with, and what to tell the user for each</li>
</ul>

## Before you start {#local_app_prereq}


<ul class="doxyList ">
<li>Work through <a href="/api/qar-streaming-c/pages/qar-c-tutorial-dynamic-loading">Dynamic Loading</a> first: this program loads the runtime the same way.</li>
<li><b>Windows or Linux, with QAROS installed</b> on the machine the app runs on. When the Hub is not running, joining as a local app starts it, and the Hub keeps running after the app exits. Elsewhere the call fails with <span class="doxyComputerOutput">QAR_STATUS_NOT_IMPLEMENTED</span>.</li>
<li><b>Someone at the Hub machine</b> to click <b>Allow</b> on the first run. The prompt waits up to 120 seconds by default.</li>
</ul>

## Run it {#local_app_run}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\local_app_onboarding.exe</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"># Wait up to 90 s for the approval instead of the Hub's default.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\local_app_onboarding.exe 90000</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"># A second instance beside the first, with an app tag of its own.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\local_app_onboarding.exe 0 second.local-app-onboarding.examples.quaternar</span></span></div>

</div>


<p>The first argument is the approval timeout in milliseconds. Absent or <span class="doxyComputerOutput">0</span> means the Hub's default of 120 s; the Hub caps longer waits at 10 minutes. The second is the app tag, <span class="doxyComputerOutput">main.local-app-onboarding.examples.quaternar</span> when absent. The program takes no library path: like a shipped app, it always runs the default lookup.</p>


<p>On the first run, the expected output while the approval prompt is open and after the user clicks <b>Allow</b> is this. The lines before <span class="doxyComputerOutput">Joined QAROS.</span> are the runtime's own progress messages:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Connecting to the local QAROS hub.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Waiting </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight"> approval in QAROS hub</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Certificate </span><span class="doxyHighlightKeywordType">signed</span><span class="doxyHighlight">.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Onboarding complete.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Joined QAROS.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">This app joined as peer &lt;uuid&gt;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>: SUCCESS (code=0)</span></span></div>

</div>


<p>Later starts of the same executable print the same lines without <span class="doxyComputerOutput">Waiting for approval in QAROS hub</span>, and the same peer id while no other instance with the same tag runs.</p>


<p>Exit codes, for scripts:</p>


<table class="doxyTable">
<tr>
<th>Code</th>
<th>Status</th>
<th>Meaning</th>
</tr>
<tr>
<td>0</td>
<td></td>
<td>joined</td>
</tr>
<tr>
<td>1</td>
<td>any other</td>
<td>other error, an approval timeout that is not a number, or a refused app tag (<span class="doxyComputerOutput">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</span>)</td>
</tr>
<tr>
<td>2</td>
<td></td>
<td>no runtime loaded: QAROS is not installed, or its runtime could not be loaded</td>
</tr>
<tr>
<td>3</td>
<td><span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_HUB_UNREACHABLE</span> (1802)</td>
<td>no Hub answers on this machine, and none could be started</td>
</tr>
<tr>
<td>4</td>
<td><span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_APPROVAL_DENIED</span> (1805)</td>
<td>Deny, a closed prompt, or a revoked approval</td>
</tr>
<tr>
<td>5</td>
<td><span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_APPROVAL_TIMEOUT</span> (1806)</td>
<td>nobody answered in time</td>
</tr>
<tr>
<td>6</td>
<td><span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_HUB_NOT_AUTHENTIC</span> (1807)</td>
<td>the program answering on this machine is not the installed QAROS</td>
</tr>
<tr>
<td>7</td>
<td><span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_APP_IDENTITY_MISMATCH</span> (1808)</td>
<td>the executable no longer matches its approval</td>
</tr>
</table>

## Walkthrough {#local_app_walkthrough}


### 1. Read the approval timeout {#local_app_timeout_step}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Parse the optional approval timeout in milliseconds. Absent or 0</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  asks for the Hub's default. Returns false for text that is not a whole</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  number of milliseconds that fits in 32 bits. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/local-app-onboarding-c/#ac792083c0a28ea23cf6eafe53eeb4d0f">parse_approval_timeout</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* text, uint32_t* out_timeout_ms)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_timeout_ms = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(text == NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* strtoul alone reads "soon" as 0 (the Hub's default) and "-1" as a huge</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * number, so check that the whole text is digits and in range. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(text[0] &lt; </span><span class="doxyHighlightCharLiteral">'0'</span><span class="doxyHighlight"> || text[0] &gt; </span><span class="doxyHighlightCharLiteral">'9'</span><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* end = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    errno = 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">unsigned</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">long</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">long</span><span class="doxyHighlight"> value = strtoull(text, &amp;end, 10);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(errno != 0 || *end != </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight"> || value &gt; UINT32_MAX)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    *out_timeout_ms = (uint32_t)value;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The API reads a zero timeout as "the Hub's default", so a mistyped argument that turned into 0 would silently become 120 s. The program refuses text that is not a whole number of milliseconds and exits with 1:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">approval timeout </span><span class="doxyHighlightStringLiteral">'soon'</span><span class="doxyHighlight"> is not a number of milliseconds</span></span></div>

</div>


### 2. Load the installed runtime {#local_app_load_step}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A local app always runs the default lookup: the Hub refuses a runtime of</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * another version or flavor than its own. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga2f183f2df1f2f9db71fe520d154b1606">qar_library_load</a>(NULL))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* The lookup has printed why: nothing found, a QAR_INSTANCE without a</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">         * runtime, a broken install, or a runtime older than the header. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Could not load QAROS: install or repair it; the line above says why.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 2;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarlibraryinit">QarLibraryInit</a> library_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac75cdcedfeb7cbbfae40405d5821e5b0">qar_library_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    library_init.<a href="/api/qar-streaming-c/structs/qarlibraryinit/#a4a4126bb11230817ddd769e5c2b41df1">enable_console_logging</a> = </span><span class="doxyHighlightKeyword">false</span><span class="doxyHighlight">; </span><span class="doxyHighlightComment">/* this app talks to a user */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(<a href="/api/qar-streaming-c/groups/qar-c-library/#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a>(&amp;library_init)))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"The QAROS runtime failed to initialize.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p>A local app always calls <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga2f183f2df1f2f9db71fe520d154b1606">qar_library_load</a> with NULL, never with a path of its own (<a href="/docs/developer-guide/getting-started#load-the-installed-runtime">Load the installed runtime</a>). The Hub refuses a runtime of another version or flavor than its own, such as a private copy shipped with the app, with <span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_FAILED</span> and the reason in the message.</p>


<p>Console logging is off: this app talks to a user, not a developer. When no runtime loads, the header's loader has already printed where it looked; the program adds one line for the user and exits with 2.</p>


### 3. Create a runtime {#local_app_runtime_step}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* A local app stores no identity, so it needs no storage folder of its own,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * and the runtime binaries folder stays empty. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarruntimeinit">QarRuntimeInit</a> runtime_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga356269ae6fe65b091aa705537030ed98">qar_runtime_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a84d3648b0a3e2280fcb5b2272a753587">QarRuntime</a>* runtime = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> created = <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga6a057004f666fdb8632dded376d634c3">qar_runtime_create</a>(&amp;runtime_init, &amp;runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(created))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_create"</span><span class="doxyHighlight">, created);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p><span class="doxyComputerOutput"><a href="/api/qar-streaming-c/groups/qar-c-defaults/#ga356269ae6fe65b091aa705537030ed98">qar_runtime_init_default()</a></span> is all a local app needs. With <a href="/api/qar-streaming-c/structs/qarruntimeinit/#aa3da4381535f98bb43257058308d9f86">QarRuntimeInit::runtime_binaries_folder_path</a> empty, the runtime uses the folder the library was loaded from, the installed <span class="doxyComputerOutput">bin</span> folder.</p>


### 4. Join, and follow the approval {#local_app_onboard_step}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardinit">QarOnboardInit</a> init = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga2a31c9abdeb3fc92c413a97ce6dce82c">qar_onboard_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qaronboardinit/#ac055d692343c02999988c5e33f0257b7">presentation</a>.<a href="/api/qar-streaming-c/structs/qarpeerpresentation/#a7b78144161e112a93b4f624721eb5a14">display_name</a> = </span><span class="doxyHighlightStringLiteral">"Local App Onboarding Example"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a> local_app = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaa5b752b1552e21faa30669b992f777db">qar_onboard_local_app_ext_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    local_app.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a05ade65f64eeb306f2bc6bf99150aa42">approval_timeout_ms</a> = approval_timeout_ms;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Optional: without it the app has the default tag. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a> tag = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga8f3358616d6d235828c51ae9cef4b980">qar_onboard_local_app_tag_ext_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    tag.<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext/#a237f4c3a29fd75f4bca595521b7040b1">app_tag</a> = app_tag;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    init.<a href="/api/qar-streaming-c/structs/qaronboardinit/#a8e50f1404dcbac0e16dc6b0f0e447714">header</a>.<a href="/api/qar-streaming-c/structs/qarstructureheader/#a10911ac494fae9cb85f835c9097c8c09">next</a> = &amp;local_app.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a55d76a35fbec53bf387b62df8506c7e4">header</a>; </span><span class="doxyHighlightComment">/* the one mode extension */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    local_app.<a href="/api/qar-streaming-c/structs/qaronboardlocalappext/#a55d76a35fbec53bf387b62df8506c7e4">header</a>.<a href="/api/qar-streaming-c/structs/qarstructureheader/#a10911ac494fae9cb85f835c9097c8c09">next</a> = &amp;tag.<a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext/#a7c6721fc3e8343c8cd2093c1fafd35b0">header</a>;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Blocks until the Hub answers, which can take minutes on the first run.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">     * The onboarding id comes back zero: a local app has nothing to persist. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qaronboardingid">QarOnboardingId</a> onboarding_id = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#ga0f002137f2f3d3e5d7b27cc52742cb86">qar_onboarding_id_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a1c52c4c4175fadcb6c94a9dbe775113d">QarSession</a>* session = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> joined = <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a>(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        runtime, &amp;init, <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a61850ae6e8f34bce9f298231ec06f943">example_print_progress</a>, NULL, NULL, &amp;onboarding_id, &amp;session</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    );</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/structs/qaronboardlocalappext">QarOnboardLocalAppExt</a>, chained as the only mode extension, asks the Hub on this machine to let the process in. <a href="/api/qar-streaming-c/structs/qaronboardlocalapptagext">QarOnboardLocalAppTagExt</a>, chained after it, names this instance (see <a href="#local_app_tag_step">the app tag</a> below). The Hub identifies the process from Windows: its path, file hash, signature and user. Your <span class="doxyComputerOutput">display_name</span> is shown to the user separately, labelled "App says:".</p>


<ul class="doxyList ">
<li><b>Approved before and unchanged:</b> the session comes back at once, with no prompt.</li>
<li><b>Otherwise</b> QAROS shows "Allow local_app_onboarding.exe to join QAROS?" in the Visualizer and as a tray window, in front of every other window. <b>Deny</b> is the default button, and closing the prompt counts as Deny.</li>
<li><b>Allow</b> saves a trust record on the Hub. For an unsigned executable it holds the exact path and file hash, so every rebuild asks again. That is expected during development; sign release builds and users approve them once (<a href="/docs/developer-guide/onboarding-and-sessions#the-trust-record">The trust record</a>).</li>
</ul>

<p><a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a> blocks until the Hub answers, which can take minutes. The progress callback shows what it waits for. The library calls it on its own thread while your thread is blocked, and the last call returns before <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a> does. The callback only prints, so it needs no state:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Progress callback that prints each message. The library calls it on</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  its own thread while the blocking call waits; it returns before the call</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  does. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a61850ae6e8f34bce9f298231ec06f943">example_print_progress</a>(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#a54faa40efc085370007c1113cd9130f2">QarActionSeverity</a> severity, </span><span class="doxyHighlightKeywordType">float</span><span class="doxyHighlight"> percent, </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* message, </span><span class="doxyHighlightKeywordType">void</span><span class="doxyHighlight">* state)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    (void)severity;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    (void)percent;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    (void)state;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(message != NULL &amp;&amp; message[0] != </span><span class="doxyHighlightCharLiteral">'\0'</span><span class="doxyHighlight">)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"%s\n"</span><span class="doxyHighlight">, message);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Exit code for the result of a local-app join, after telling the user</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  what to do: 0 joined, 3 to 7 for the refusals below, 1 for anything else.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  Each refusal needs a different answer from the user, so each has its own</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  code. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2b2d9bd2ef2216576c82919af22bea27">example_local_app_exit_code</a>(<a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> result)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675ac0022c3aff51cd858d8deebb85845002">QAR_STATUS_ONBOARDING_HUB_UNREACHABLE</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            stderr,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"Could not start or reach QAROS on this machine. Start QAROS, "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"then start this app again.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 3;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a06b5d3c3901eb657c6b8f0df0c51b02e">QAR_STATUS_ONBOARDING_APPROVAL_DENIED</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"QAROS did not allow this app: the approval was denied or revoked.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 4;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675a0dfdc87d2704b3454e43656d329bb614">QAR_STATUS_ONBOARDING_APPROVAL_TIMEOUT</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            stderr, </span><span class="doxyHighlightStringLiteral">"Nobody answered the approval prompt in QAROS in time. Start the app again.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 5;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675ab929e133f3df92328d71b40bc9c9a2aa">QAR_STATUS_ONBOARDING_HUB_NOT_AUTHENTIC</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            stderr,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"The program answering on this machine is not the installed QAROS. Reinstall QAROS.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 6;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga5e4a211cbea61f9161be837c8a90117b">qar_result_has_code</a>(result, <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#acaacdad8607932f63f8028df909f1675afb3739a81ec66142aff2a32904732aca">QAR_STATUS_ONBOARDING_APP_IDENTITY_MISMATCH</a>))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            stderr,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"This app no longer matches what QAROS approved. Revoke it in QAROS and approve it "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"again.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 7;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_onboard"</span><span class="doxyHighlight">, result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p>The program passes no cancel token, so it can only wait. An application passes a QarCancelToken and cancels it when the user quits.</p>


<p>A local app is <b>stateless</b>. The onboarding id comes back zero, and there is nothing to save or erase: every start calls <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a> again, and the Hub remembers the approval.</p>


<p><a id="local_app_tag_step"></a>The app tag and the peer id:</p>


<ul class="doxyList ">
<li>The Hub picks the peer id and remembers one per approval and app tag. The next start with the same tag gets the same peer id back, so viewers and your own bookkeeping see the same peer, not a new one. An app cannot choose the id.</li>
<li>While another live process holds the remembered id (a second instance with the same tag), the newcomer gets a one-off id that is not remembered. Give instances that run together different tags.</li>
<li>The tag is an identity key like the common name of an app volume: printable ASCII, no space at either end, at most <a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#afb3d3084b2c0d03edf69bac23dc2858e">QAR_MAX_APP_TAG_LENGTH</a> bytes, compared exactly, never starting with <span class="doxyComputerOutput">member/</span>, and kept the same across versions of the app. Anything else is refused with <span class="doxyComputerOutput">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</span> before the Hub is asked. Text for people goes in the display name.</li>
<li>No tag is the default tag, remembered the same way.</li>
<li>The Hub keeps at most 64 tags per approval (least recently used dropped first) and forgets a tag unused for 30 days. Revoking or narrowing the approval revokes the running instances and forgets every remembered id.</li>
<li>A tag is not a secret and not a permission: it only selects among the peer ids of your own approval.</li>
</ul>

### 5. Tell the user, and leave {#local_app_explain_step}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> exit_code = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a2b2d9bd2ef2216576c82919af22bea27">example_local_app_exit_code</a>(joined);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(exit_code == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Joined QAROS.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(session != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightComment">/* The same tag prints the same peer id on the next start. Joining</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">         * succeeded either way, so a failure here is only logged. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#af92bd5ba99805017267a822e5c27b312">example_print_own_peer_id</a>(</span><span class="doxyHighlightStringLiteral">"This app"</span><span class="doxyHighlight">, session))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            fprintf(stderr, </span><span class="doxyHighlightStringLiteral">"Could not read this app's peer id.\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a>(session);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>(runtime);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a4291615d18c3f5c17493b68502eaf59f">example_unload_library</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> exit_code;</span></span></div>

</div>


<p>Each refusal comes with its own status code, and each needs a different answer from the user. <span class="doxyComputerOutput">example_local_app_exit_code</span>, shown in step 4, maps them to the exit codes above and prints what to do. None of them is worth retrying silently. A timeout may be offered again; a denial is retried only when the user asks; a Hub that is not authentic is never retried (<a href="/docs/developer-guide/onboarding-and-sessions#status-codes-and-what-to-tell-the-user">Status codes and what to tell the user</a>).</p>


<p>The sample programs that use a session join the same way, each with an app tag of its own (<span class="doxyComputerOutput">example_join_session</span> in <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h">common.h</a></span>).</p>


## Ownership and teardown in C {#local_app_ownership}


<ul class="doxyList ">
<li><b>The session is yours.</b> On success <a href="/api/qar-streaming-c/groups/qar-c-onboarding/#gaeb44a81788acdf67c591ecc3f660189a">qar_runtime_onboard</a> writes the only handle to it. <a href="/api/qar-streaming-c/groups/qar-c-session/#gac86c6b3bc519f110d0d9db8adea0c5fa">qar_session_handle_destroy</a> ends it; the Hub keeps the approval, not the session.</li>
<li><b>Reverse order.</b> The session, then the runtime (<a href="/api/qar-streaming-c/groups/qar-c-runtime/#ga23511fe544a6e7d8dc75ec86195f8142">qar_runtime_handle_destroy</a>), then the library.</li>
<li><b>The init structures are copied.</b> <span class="doxyComputerOutput">init</span> and <span class="doxyComputerOutput">local_app</span> live on the stack and are only read during the call.</li>
<li><b>The progress callback</b> runs only during the blocking call. Anything it reaches through its state pointer must live that long.</li>
<li><b>Nothing is written to disk</b> by the app.</li>
</ul>

## Troubleshooting {#local_app_troubleshooting}


<table class="doxyTable">
<tr>
<th>What you see</th>
<th>Cause</th>
<th>What to do</th>
</tr>
<tr>
<td>exit 2, <span class="doxyComputerOutput">Could not load QAROS: install or repair it; the line above says why.</span> after <span class="doxyComputerOutput">qar-streaming-c.dll is not beside this module, ...</span></td>
<td>no runtime in any step of the lookup</td>
<td>install QAROS (<a href="/docs/operator-guide/installation">Installation</a>)</td>
</tr>
<tr>
<td>exit 2, the same line after <span class="doxyComputerOutput">QAR_INSTANCE is '...', but ...</span></td>
<td>the variable names an instance without a loadable runtime; the lookup stops there</td>
<td>start that instance's hub, or fix or unset <span class="doxyComputerOutput">QAR_INSTANCE</span></td>
</tr>
<tr>
<td>exit 2, the same line after <span class="doxyComputerOutput">The installed QAROS runtime in '...' could not be loaded.</span></td>
<td>a broken installation</td>
<td>repair or reinstall QAROS</td>
</tr>
<tr>
<td>exit 2, the same line after <span class="doxyComputerOutput">Failed to load symbol '...'</span></td>
<td>the runtime is older than this repository's header</td>
<td>install a QAROS at least as new as the header</td>
</tr>
<tr>
<td>exit 3, <span class="doxyComputerOutput">Could not start or reach QAROS on this machine. Start QAROS from the Start menu, then start this app again.</span></td>
<td>QAROS is installed but its Hub does not answer, and the runtime did not start it</td>
<td>start <b>QAROS</b> from the Start menu, then the app again</td>
</tr>
<tr>
<td>exit 4</td>
<td>someone clicked <b>Deny</b>, closed the prompt, or an operator revoked the app</td>
<td>start the app again and click <b>Allow</b></td>
</tr>
<tr>
<td>exit 5</td>
<td>nobody answered within the timeout</td>
<td>answer the prompt in the Visualizer or the tray window; pass a longer timeout if users need it</td>
</tr>
<tr>
<td>exit 6</td>
<td>the program serving the local enrollment is not the installed, signed QAROS</td>
<td>do not retry; reinstall QAROS from the official installer</td>
</tr>
<tr>
<td>exit 7</td>
<td>the executable was moved, copied, re-signed or changed since its approval</td>
<td>revoke the old approval in the Visualizer (<a href="/docs/operator-guide/source-applications#approved-local-apps">Approved local apps</a>) and start again</td>
</tr>
<tr>
<td>exit 1, <span class="doxyComputerOutput">QAR_STATUS_ONBOARDING_FAILED</span> with a runtime version or flavor in the message</td>
<td>the app loaded a runtime other than the Hub's, through <span class="doxyComputerOutput">QAR_INSTANCE</span> or a copy beside the executable</td>
<td>unset the variable, remove the copy</td>
</tr>
<tr>
<td>exit 1, <span class="doxyComputerOutput">approval timeout '...' is not a number of milliseconds</span></td>
<td>the argument is not a number</td>
<td>pass milliseconds, or nothing</td>
</tr>
<tr>
<td>exit 1, <span class="doxyComputerOutput">QAR_STATUS_ARGUMENT_NOT_SUPPORTED</span></td>
<td>the app tag is not printable ASCII, has a space at either end, is too long, or starts with <span class="doxyComputerOutput">member/</span></td>
<td>pass a valid tag, or none</td>
</tr>
<tr>
<td>a new peer id on every start</td>
<td>another instance with the same tag still runs, or the tag changed</td>
<td>give instances that run together different tags; keep the tag constant</td>
</tr>
<tr>
<td>the prompt comes back after every build</td>
<td>the executable is unsigned, so its approval is for one exact file</td>
<td>expected during development</td>
</tr>
</table>

<p>More in <a href="/docs/developer-guide/troubleshooting#joining-qaros-as-a-local-app">Troubleshooting: Joining QAROS as a local app</a>.</p>


## Next {#local_app_next}


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-cpu-rendering">CPU Rendering</a>: join the same way, then stream frames to the target apps.</li>
<li><a href="/docs/developer-guide/onboarding-and-sessions">Onboarding and Sessions</a>: every onboarding mode, and what changes when QAROS itself starts your app.</li>
<li><a href="/docs/developer-guide/tutorials/rust/local-app-onboarding">Local App Onboarding in Rust</a>: the same program with the Rust binding.</li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
