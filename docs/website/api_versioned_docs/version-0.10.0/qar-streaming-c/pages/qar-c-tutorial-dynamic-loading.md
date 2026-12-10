---

# DO NOT EDIT!
# Automatically generated via doxygen2docusaurus by Doxygen.

slug: /qar-streaming-c/pages/qar-c-tutorial-dynamic-loading
custom_edit_url: null
toc_max_heading_level: 4
keywords:
  - doxygen
  - reference
  - page

---

<div class="doxyPage">

# Dynamic Loading




## What you build {#dynamic_loading_build}


<p>A program that finds <span class="doxyComputerOutput">qar-streaming-c.dll</span>, the QAROS runtime library, loads it, prints which file it loaded and which runtime that is, then initializes the library and tears it down again. Every other QAROS program in C starts with these lines.</p>


<p>What you will learn:</p>


<ul class="doxyList ">
<li>how <span class="doxyComputerOutput">qar_library_load(NULL)</span> finds the runtime, and when to pass a path instead</li>
<li>why loading is all or nothing</li>
<li>what to print so a user can tell which runtime your program runs against</li>
<li>the order of init, destroy and unload</li>
</ul>

## Before you start {#dynamic_loading_prereq}


<ul class="doxyList ">
<li><b>Windows</b>, with QAROS installed. No Hub needs to run: this program only loads the library.</li>
<li><b>This repository built</b> with CMake: <span class="doxyComputerOutput">cmake --preset x64-windows</span>, then <span class="doxyComputerOutput">cmake --build --preset x64-windows-debug</span>. The programs land in <span class="doxyComputerOutput">build/x64-windows/qar-streaming-c/examples/Debug/</span>.</li>
<li><b>A runtime at least as new as the header.</b> The loader needs every function <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h">qar_streaming.h</a></span> declares, so the installed QAROS must be at least as new as this repository's header.</li>
</ul>

## Run it {#dynamic_loading_run}


<p>With QAROS installed, run it without arguments. The default lookup finds the installed runtime:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\dynamic_loading.exe</span></span></div>

</div>


<p>It prints this, with your runtime's version in place of <span class="doxyComputerOutput">&lt;version&gt;</span>:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Loading the QAROS runtime (</span><span class="doxyHighlightKeywordFlow">default</span><span class="doxyHighlight"> lookup)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Loaded C:\Program Files\Quaternar\QAROS\bin\qar-streaming-c.dll (the installed QAROS)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Runtime &lt;version&gt; (release, C API v0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Library initialized.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">qar_library_destroy: SUCCESS (code=0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">Library unloaded. Dynamic loading tutorial complete.</span></span></div>

</div>


<p>The <span class="doxyComputerOutput">Loaded</span> line names the file and, in brackets, the lookup step that found it. The <span class="doxyComputerOutput">Runtime</span> line shows the flavor, <span class="doxyComputerOutput">release</span> or <span class="doxyComputerOutput">demo</span>. Started by a QAROS development hub, or with <span class="doxyComputerOutput">QAR_INSTANCE</span> set to an instance's name, the same run loads that instance's runtime and prints <span class="doxyComputerOutput">(QAR_INSTANCE)</span>.</p>


<p>To load one library file and nothing else, name it:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">.\build\x64-windows\qar-streaming-c\examples\Debug\dynamic_loading.exe --qaros-library=C:\path\to\qar-streaming-c.dll</span></span></div>

</div>


<p>Exit codes:</p>


<table class="doxyTable">
<tr>
<th>Code</th>
<th>Meaning</th>
</tr>
<tr>
<td>0</td>
<td>loaded, initialized and torn down</td>
</tr>
<tr>
<td>1</td>
<td>an argument other than <span class="doxyComputerOutput">--qaros-library=PATH</span>, or <span class="doxyComputerOutput">qar_library_init</span> failed</td>
</tr>
<tr>
<td>2</td>
<td>no runtime loaded</td>
</tr>
</table>

## Walkthrough {#dynamic_loading_walkthrough}


### 1. Decide where the runtime comes from {#dynamic_loading_args}


<p>A distributed application never names a file. It runs against the QAROS installed on the machine, so the Hub and the application use the same runtime. A path is for one specific file, such as a development build of QAROS.</p>


<p>The program takes the path from <span class="doxyComputerOutput">--qaros-library=PATH</span> and refuses any other argument:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* library_path = <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a56a9747b6b05320fa0c881d9b69b44ad">example_library_path</a>(argc, argv);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> i = 1; i &lt; argc; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(strncmp(argv[i], </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight">, strlen(</span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight">)) != 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/dynamic-loading-c/#a7bf4a3818b91f144183c65e1d555b627">print_usage</a>(argv[0]);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p>The helper it calls returns NULL when the flag is absent:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief The value of `--qaros-library=PATH` among the arguments, else NULL.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  NULL is what a shipped application passes to qar_library_load: the default</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  lookup finds the runtime of the QAROS installed on this machine. A path is</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  for one specific library file, such as a development build of QAROS. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">*</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a56a9747b6b05320fa0c881d9b69b44ad">example_library_path</a>(</span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> argc, </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">** argv)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> flag[] = </span><span class="doxyHighlightStringLiteral">"--qaros-library="</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">for</span><span class="doxyHighlight">(</span><span class="doxyHighlightKeywordType">int</span><span class="doxyHighlight"> i = 1; i &lt; argc; ++i)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(strncmp(argv[i], flag, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(flag) - 1) == 0)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> argv[i] + </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(flag) - 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


### 2. Load the library {#dynamic_loading_load}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(library_path != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Loading qar-streaming-c from: %s\n"</span><span class="doxyHighlight">, library_path);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span><span class="doxyHighlightStringLiteral">"Loading the QAROS runtime (default lookup)\n"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* NULL runs the default lookup. On failure it has already printed why. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(!<a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga2f183f2df1f2f9db71fe520d154b1606">qar_library_load</a>(library_path))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        fprintf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            stderr,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"No QAROS runtime loaded. Install QAROS, fix or unset QAR_INSTANCE, or pass "</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"--qaros-library=PATH.\n"</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 2;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga2f183f2df1f2f9db71fe520d154b1606">qar_library_load</a> opens the library and resolves every function the header declares. If one is missing, it prints the missing name, unloads the file and returns <span class="doxyComputerOutput">false</span>. You never hold a half-bound API that fails at its first call. A second call while the library is loaded returns <span class="doxyComputerOutput">true</span> and loads nothing.</p>


<p>With a path, it tries that one file and nothing else. With NULL, it runs the default lookup that every QAROS binding follows. The first match wins:</p>


<table class="doxyTable">
<tr>
<th>Step</th>
<th>Where it looks</th>
<th>Printed as</th>
</tr>
<tr>
<td>0</td>
<td>a <span class="doxyComputerOutput">qar-streaming-c.dll</span> already loaded in this process</td>
<td></td>
</tr>
<tr>
<td>1</td>
<td>the folder of the executable (or of the DLL that holds this code)</td>
<td><span class="doxyComputerOutput">beside the executable</span></td>
</tr>
<tr>
<td>2</td>
<td>when <span class="doxyComputerOutput">QAR_INSTANCE</span> names a QAROS instance, its runtime folder: <span class="doxyComputerOutput">default</span> is the installed QAROS, any other name the <span class="doxyComputerOutput">RuntimeFolder</span> recorded under <span class="doxyComputerOutput">HKCU\SOFTWARE\Quaternar\QAROS\Instances\&lt;name&gt;</span></td>
<td><span class="doxyComputerOutput">QAR_INSTANCE</span></td>
</tr>
<tr>
<td>3</td>
<td>the installed QAROS: the <span class="doxyComputerOutput">bin</span> folder of the <span class="doxyComputerOutput">InstallFolder</span> the installer records in the registry (HKLM)</td>
<td><span class="doxyComputerOutput">the installed QAROS</span></td>
</tr>
<tr>
<td>4</td>
<td>each folder on <span class="doxyComputerOutput">PATH</span>, in order</td>
<td><span class="doxyComputerOutput">PATH</span></td>
</tr>
</table>

<p>Two steps end the lookup when they fail. When steps 0 and 1 find nothing and <span class="doxyComputerOutput">QAR_INSTANCE</span> is set, the lookup ends at step 2: an unknown instance or a runtime missing there is an error, and the installed QAROS and <span class="doxyComputerOutput">PATH</span> are not tried, even when they hold a good one. An installed QAROS whose runtime fails to load is an error too. The current directory is never searched. Each file loads from its absolute path, and its dependencies come from its own folder and System32, never from your executable's folder.</p>


<p>Do not ship <span class="doxyComputerOutput">qar-streaming-c.dll</span> with your application. A copy beside the executable wins over the installation (step 1), and the Hub refuses a local app whose runtime is another version or flavor than its own.</p>


### 3. Print what you loaded {#dynamic_loading_which}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a5f911f6bb8fc85d14377886519ab0e33">example_print_loaded_runtime</a>(library_path);</span></span></div>

</div>


<p>The C API does not report which step found the runtime. Since the lookup stops at the first step that has one, and steps 2 and 3 stop it even when they fail, the helper reads the step back from what is set on this machine, in the lookup's own order:</p>


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment">/** \brief Print which runtime file was loaded, which lookup step found it, and</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  the runtime's version. Call it after qar_library_load succeeded.</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  The default lookup stops at the first step that has a runtime, and steps 2</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  and 3 stop it even when they fail. So the step can be read back from what</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightComment"> *  is set on this machine, in the lookup's own order. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightKeyword">static</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">void</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight"><a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a5f911f6bb8fc85d14377886519ab0e33">example_print_loaded_runtime</a>(</span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* library_path)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">{</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#ifdef _WIN32</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">wchar_t</span><span class="doxyHighlight"> loaded_file[MAX_PATH] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">wchar_t</span><span class="doxyHighlight"> executable_file[MAX_PATH] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> DWORD loaded_length =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        GetModuleFileNameW(<a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#aba5ace22ea6f86b771cba2020609eab9">g_qar_dynamic_library_handle</a>, loaded_file, MAX_PATH);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> DWORD executable_length = GetModuleFileNameW(NULL, executable_file, MAX_PATH);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">wchar_t</span><span class="doxyHighlight">* loaded_separator = wcsrchr(loaded_file, L</span><span class="doxyHighlightCharLiteral">'\\'</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">wchar_t</span><span class="doxyHighlight">* executable_separator = wcsrchr(executable_file, L</span><span class="doxyHighlightCharLiteral">'\\'</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">bool</span><span class="doxyHighlight"> beside_executable =</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        loaded_length &gt; 0 &amp;&amp; loaded_length &lt; MAX_PATH &amp;&amp; executable_length &gt; 0</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        &amp;&amp; executable_length &lt; MAX_PATH &amp;&amp; loaded_separator != NULL &amp;&amp; executable_separator != NULL</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        &amp;&amp; (size_t)(loaded_separator - loaded_file)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">               == (size_t)(executable_separator - executable_file)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        &amp;&amp; _wcsnicmp(loaded_file, executable_file, (</span><span class="doxyHighlightKeywordType">size_t</span><span class="doxyHighlight">)(loaded_separator - loaded_file)) == 0;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight"> folder[1024] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordType">wchar_t</span><span class="doxyHighlight"> instance[QAR_INSTANCE_NAME_MAX_LENGTH + 2] = { 0 };</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeyword">const</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordType">char</span><span class="doxyHighlight">* lookup_step = NULL;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(library_path != NULL)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        lookup_step = </span><span class="doxyHighlightStringLiteral">"the file you named"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(beside_executable)</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        lookup_step = </span><span class="doxyHighlightStringLiteral">"beside the executable"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(qar_requested_instance_w(instance, QAR_INSTANCE_NAME_MAX_LENGTH + 2))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        lookup_step = </span><span class="doxyHighlightStringLiteral">"QAR_INSTANCE"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span><span class="doxyHighlight"> </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga72274776a80c578002c81a4b4c513c5f">qar_installed_bin_folder</a>(folder, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(folder)))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        lookup_step = </span><span class="doxyHighlightStringLiteral">"the installed QAROS"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        lookup_step = </span><span class="doxyHighlightStringLiteral">"PATH"</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Loaded %ls (%s)\n"</span><span class="doxyHighlight">, loaded_file, lookup_step);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Loaded %s\n"</span><span class="doxyHighlight">, library_path != NULL ? library_path : </span><span class="doxyHighlightStringLiteral">"qar-streaming-c"</span><span class="doxyHighlight">);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlightPreprocessor">#endif</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarruntimeinfo">QarRuntimeInfo</a> runtime_info;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    memset(&amp;runtime_info, 0, </span><span class="doxyHighlightKeyword">sizeof</span><span class="doxyHighlight">(runtime_info));</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> info_result = <a href="/api/qar-streaming-c/groups/qar-c-library/#ga81119075d5b3b9d5f9208f0dcec48941">qar_runtime_info</a>(&amp;runtime_info);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga6a523b6292e03a1886c12d84fcf91826">qar_result_is_success</a>(info_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        printf(</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            </span><span class="doxyHighlightStringLiteral">"Runtime %s (%s, C API %s)\n"</span><span class="doxyHighlight">,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            runtime_info.<a href="/api/qar-streaming-c/structs/qarruntimeinfo/#ac0511248215c1ea772cd94f0622a4dd0">version</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            runtime_info.<a href="/api/qar-streaming-c/structs/qarruntimeinfo/#a74df5173266af96f17b066ed7e7793a7">flavor</a>,</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">            runtime_info.<a href="/api/qar-streaming-c/structs/qarruntimeinfo/#ab814222f5f87f83639dd92249f4c21c1">c_api</a></span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        );</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">else</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_runtime_info"</span><span class="doxyHighlight">, info_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">}</span></span></div>

</div>


<p><span class="doxyComputerOutput">GetModuleFileNameW</span> on <span class="doxyComputerOutput">g_qar_dynamic_library_handle</span>, the handle <span class="doxyComputerOutput"><a href="/api/qar-streaming-c/files/qar-streaming-c/include/qar-streaming-h/#af720efda6e2714bd1d8a447ba7243b08">QAR_IMPLEMENT_DYNAMIC_LOADING()</a></span> defines, gives the file. <a href="/api/qar-streaming-c/groups/qar-c-library/#ga81119075d5b3b9d5f9208f0dcec48941">qar_runtime_info</a> gives the runtime's version, its flavor and the C API generation; it works before <a href="/api/qar-streaming-c/groups/qar-c-library/#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a>. <span class="doxyComputerOutput">qar_requested_instance_w</span> and <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga72274776a80c578002c81a4b4c513c5f">qar_installed_bin_folder</a> read the same environment variable and registry value the lookup reads.</p>


<p>Print this in your own application too. A copy of the runtime beside the executable wins over the installation, and this line is how you notice. A bug report with the file and the version saves a round of questions.</p>


### 4. Initialize the library {#dynamic_loading_init}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarlibraryinit">QarLibraryInit</a> library_init = <a href="/api/qar-streaming-c/groups/qar-c-defaults/#gac75cdcedfeb7cbbfae40405d5821e5b0">qar_library_init_default</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    library_init.<a href="/api/qar-streaming-c/structs/qarlibraryinit/#a4a4126bb11230817ddd769e5c2b41df1">enable_console_logging</a> = </span><span class="doxyHighlightKeyword">true</span><span class="doxyHighlight">;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    library_init.<a href="/api/qar-streaming-c/structs/qarlibraryinit/#aa18f2b91dad7039446034cdd2b78ba6b">log_folder_path</a> = NULL; </span><span class="doxyHighlightComment">/* no log file: the console is enough here */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/structs/qarresult">QarResult</a> init_result = <a href="/api/qar-streaming-c/groups/qar-c-library/#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a>(&amp;library_init);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightKeywordFlow">if</span><span class="doxyHighlight">(<a href="/api/qar-streaming-c/groups/qar-c-error/#ga926cc10284202d684d5cb1908969bd77">qar_result_is_error</a>(init_result))</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    {</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_library_init"</span><span class="doxyHighlight">, init_result);</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">        </span><span class="doxyHighlightKeywordFlow">return</span><span class="doxyHighlight"> 1;</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    }</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Library initialized.\n"</span><span class="doxyHighlight">);</span></span></div>

</div>


<p><a href="/api/qar-streaming-c/groups/qar-c-library/#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a> sets up the process-wide state, once per process, before any runtime is created. Console logging prints the library's log lines to the console; <span class="doxyComputerOutput">log_folder_path</span> names a folder for a log file, <span class="doxyComputerOutput">qar_streaming.log</span>. When it fails, unload the library before you stop.</p>


### 5. Tear down {#dynamic_loading_teardown}


<div class="doxyProgramListing">

<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    </span><span class="doxyHighlightComment">/* Destroy first: it needs the functions that unloading removes. */</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/files/qar-streaming-c/examples/common-h/#a0078bc3763ae2e11c1cd28a58059f73c">log_result</a>(</span><span class="doxyHighlightStringLiteral">"qar_library_destroy"</span><span class="doxyHighlight">, <a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>());</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload</a>();</span></span></div>
<div class="doxyCodeLine"><span class="doxyNoLineNumber">&nbsp;</span><span class="doxyLineContent"><span class="doxyHighlight">    printf(</span><span class="doxyHighlightStringLiteral">"Library unloaded. Dynamic loading tutorial complete.\n"</span><span class="doxyHighlight">);</span></span></div>

</div>


## Ownership and teardown in C {#dynamic_loading_ownership}


<ul class="doxyList ">
<li><b>One library per process.</b> <a href="/api/qar-streaming-c/groups/qar-c-library/#ga7cc03dea04e7fd44d19fe459363d1df0">qar_library_init</a> and <a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a> are process-wide. Call each once.</li>
<li><b>Reverse order.</b> Destroy every session, then every runtime, then call <a href="/api/qar-streaming-c/groups/qar-c-library/#gae9bfab210d6bac6953d61b4b93ceee68">qar_library_destroy</a>, then <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload</a>. Nothing is destroyed for you.</li>
<li><b>Unload last.</b> <a href="/api/qar-streaming-c/groups/qar-c-dynamic-loading/#ga927983ced8b11c98ef8e033182560572">qar_library_unload</a> frees the file and clears every function pointer. Call nothing of the API after it.</li>
<li><b>The strings of <a href="/api/qar-streaming-c/structs/qarruntimeinfo">QarRuntimeInfo</a></b> are static and stay valid until the library is unloaded. Copy them if you keep them longer.</li>
<li><b>Leave <a href="/api/qar-streaming-c/structs/qarruntimeinit/#aa3da4381535f98bb43257058308d9f86">QarRuntimeInit::runtime_binaries_folder_path</a> empty</b> when you create a runtime. The runtime then uses the folder the library came from.</li>
</ul>

## Troubleshooting {#dynamic_loading_troubleshooting}


<table class="doxyTable">
<tr>
<th>What you see</th>
<th>Cause</th>
<th>What to do</th>
</tr>
<tr>
<td><span class="doxyComputerOutput">qar-streaming-c.dll is not beside this module, QAR_INSTANCE is not set, QAROS is not installed ...</span>, exit 2</td>
<td>no runtime in any step of the lookup</td>
<td>install QAROS</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">QAR_INSTANCE is '...', but no runtime folder is recorded for that instance ...</span> or <span class="doxyComputerOutput">... but no loadable qar-streaming-c.dll is in its runtime folder ...</span>, exit 2</td>
<td>the variable names an instance without a loadable runtime; the lookup does not go on</td>
<td>start that instance's hub, or fix or unset the variable</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Failed to load symbol '...' for module '...'.</span>, exit 2</td>
<td>the runtime is older than the header: it lacks a function the header declares</td>
<td>install a QAROS at least as new as this repository's header</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">No QAROS runtime loaded.</span> alone, after <span class="doxyComputerOutput">Loading qar-streaming-c from:</span></td>
<td>the file you named does not exist or does not load</td>
<td>name the <span class="doxyComputerOutput">qar-streaming-c.dll</span> inside the runtime's folder, where its dependencies are</td>
</tr>
<tr>
<td><span class="doxyComputerOutput">Loaded ... (beside the executable)</span> when you expected the installation</td>
<td>a copy of the runtime sits beside your executable and wins</td>
<td>remove it; do not ship the runtime with your application</td>
</tr>
</table>

<p>The <a href="/docs/developer-guide/troubleshooting">Troubleshooting</a> page covers what comes after loading.</p>


## Next {#dynamic_loading_next}


<ul class="doxyList ">
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-local-app-onboarding">Local App Onboarding</a>: how an app on the Hub machine joins, with nothing to type.</li>
<li><a href="/api/qar-streaming-c/pages/qar-c-tutorial-co-process-onboarding">Co-Process Onboarding</a>: how a process your app starts joins under the app's approval.</li>
<li><a href="/docs/developer-guide/authoring-a-binding#the-default-lookup">The default lookup</a>, the rules every QAROS binding follows.</li>
<li><a href="/docs/developer-guide/tutorials/rust/dynamic-loading">Dynamic Loading in Rust</a>: the same program with the Rust binding.</li>
</ul>

<hr/>

<p class="doxyGeneratedBy">Generated via <a href="https://xpack.github.io/doxygen2docusaurus">doxygen2docusaurus</a> 2.2.1 by <a href="https://www.doxygen.nl">Doxygen</a> 1.9.8.</p>

</div>
