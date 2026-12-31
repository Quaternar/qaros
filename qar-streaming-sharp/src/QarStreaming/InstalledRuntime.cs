using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Quaternar.Qaros.Interop;

namespace Quaternar.Qaros
{
    /// <summary>
    /// Finds and loads the QAROS runtime, <c>qar-streaming-c.dll</c>, the same way as the C
    /// header's <c>qar_library_load(NULL)</c> and every other QAROS binding. The first
    /// match wins:
    /// <list type="number">
    /// <item>(step 0) a <c>qar-streaming-c.dll</c> already loaded in the process: nothing is
    /// loaded;</item>
    /// <item>beside this binding: the folder of the <c>Quaternar.Qaros</c> assembly, then the
    /// application's base directory (a test project's output folder, a development ZIP);</item>
    /// <item>when the <c>QAR_INSTANCE</c> environment variable names a QAROS instance, that
    /// instance's runtime folder (<see cref="TryGetInstanceRuntimeFolder"/>): <c>default</c> is
    /// the installed QAROS, any other name the folder recorded as <c>RuntimeFolder</c> under
    /// <c>HKCU\SOFTWARE\Quaternar\QAROS\Instances\&lt;name&gt;</c>, which a QAROS development hub
    /// writes for the apps it starts (else a registered instance's <c>&lt;InstallFolder&gt;\bin</c>).
    /// When the variable is set, an invalid or unknown instance or
    /// a runtime missing there is an error, never a reason to load another instance's
    /// runtime;</item>
    /// <item>the installed QAROS: <c>&lt;InstallFolder&gt;\bin</c>, read from <c>HKLM</c>
    /// <c>SOFTWARE\Quaternar\QAROS</c>, value <c>InstallFolder</c>; an installed copy that fails
    /// to load is an error;</item>
    /// <item>every folder on <c>PATH</c>, in order. The current directory is never searched.</item>
    /// </list>
    /// Each loads from its absolute path, its dependencies from its own folder and System32 only.
    /// A copy from a folder any process of the user can name (a named instance's HKCU record,
    /// <c>PATH</c>) loads only when its Authenticode signature is intact and its signer key is the
    /// installed QAROS runtime's, or one compiled into the binding (MSBuild property
    /// <c>QarosRuntimeSignerPins</c>); otherwise the load fails and says why. The copy beside the
    /// binding ships with the application and the installation is admin-only: neither is checked.
    /// <see cref="Library.Init"/> loads it on first use, so calling <see cref="Load()"/> yourself
    /// is only needed to learn about a missing runtime early. Windows only; elsewhere the
    /// binding's <c>DllImport</c> probing finds the library.
    /// </summary>
    public static class InstalledRuntime
    {
        /// <summary>File name of the C runtime library inside the installed <c>bin</c> folder.</summary>
        public const string LibraryFileName = "qar-streaming-c.dll";

        private const string RegistryKey = @"SOFTWARE\Quaternar\QAROS";
        private const string InstallFolderValue = "InstallFolder";
        private const string InstancesRegistryKey = @"SOFTWARE\Quaternar\QAROS\Instances";
        private const string RuntimeFolderValue = "RuntimeFolder";
        private const int MaxInstanceNameLength = 64;
        private const int MaxRuntimeFolderLength = 260 - 2 - 19; // MAX_PATH, separator, NUL, LibraryFileName

        /// <summary>
        /// Environment variable naming the QAROS instance the application belongs to (step 2):
        /// the runtime is loaded from that instance's folder, and enrols with its hub.
        /// </summary>
        public const string InstanceEnvironmentVariable = "QAR_INSTANCE";

        /// <summary>Name of the installed (HKLM) instance.</summary>
        public const string DefaultInstanceName = "default";

        private const string NotFoundMessage =
            @"qar-streaming-c.dll is not beside the application, QAR_INSTANCE is not set, QAROS is not installed (no InstallFolder under HKLM\SOFTWARE\Quaternar\QAROS), and it is not on PATH. Install QAROS to run this application.";

        private static readonly object s_lock = new object();
        private static IntPtr s_handle = IntPtr.Zero;
        private static string? s_loadedPath;

        /// <summary>
        /// Full path of the loaded <c>qar-streaming-c.dll</c>, or null before a successful
        /// <see cref="Load()"/>.
        /// </summary>
        public static string? LoadedLibraryPath
        {
            get { lock (s_lock) { return s_loadedPath; } }
        }

        /// <summary>
        /// <c>&lt;InstallFolder&gt;\bin</c> of the installed QAROS, read from HKLM (never
        /// HKCU, which every process of the user can write). Null when QAROS is not installed
        /// or the platform is not Windows.
        /// </summary>
        public static string? TryGetBinFolder()
        {
            if (!IsWindows())
                return null;
            var installFolder = ReadInstallFolder(RegistryRoots.LocalMachine);
            if (string.IsNullOrEmpty(installFolder))
                return null;
            return Path.Combine(installFolder, "bin");
        }

        /// <summary>
        /// Loads the runtime by the lookup described on <see cref="InstalledRuntime"/>: already
        /// loaded, else beside the binding, else the instance <c>QAR_INSTANCE</c> names, else the
        /// installed QAROS, else on <c>PATH</c>. Returns the loaded file's path. Fails with
        /// <see cref="StatusCode.LogicError"/> when nothing is found, when <c>QAR_INSTANCE</c>
        /// names an invalid or unknown instance, or when the copy that instance or the
        /// installation names is missing or does not load.
        /// </summary>
        public static Result<string> Load()
        {
            lock (s_lock)
            {
                return LoadDefaultLocked();
            }
        }

        /// <summary>
        /// Loads <c>qar-streaming-c.dll</c> from <paramref name="libraryPath"/> instead of the
        /// lookup <see cref="Load()"/> runs. For development builds; a distributed application uses
        /// <see cref="Load()"/>. Must run before the first QAR call.
        /// </summary>
        public static Result<string> Load(string libraryPath)
        {
            if (libraryPath == null)
                throw new ArgumentNullException(nameof(libraryPath));
            lock (s_lock)
            {
                if (s_handle != IntPtr.Zero)
                {
                    if (string.Equals(s_loadedPath, Path.GetFullPath(libraryPath), StringComparison.OrdinalIgnoreCase))
                        return Result<string>.Success(SuccessInfo(), s_loadedPath!);
                    return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                        "qar-streaming-c is already loaded from '" + s_loadedPath + "'; it cannot be replaced by '" + libraryPath + "'."));
                }
                return LoadLocked(Path.GetFullPath(libraryPath));
            }
        }

        /// <summary>Used by <see cref="Library.Init"/>: <see cref="Load()"/>.</summary>
        internal static Result<string> EnsureLoaded()
        {
            return Load();
        }

        private static Result<string> LoadDefaultLocked()
        {
            if (s_handle != IntPtr.Zero)
                return Result<string>.Success(SuccessInfo(), s_loadedPath!);
            if (!IsWindows())
                return Result<string>.Success(SuccessInfo(), LibraryFileName);
            // 1. Already in the process (a host, or a load outside this class).
            var existing = Kernel32.GetModuleHandleW(LibraryFileName);
            if (existing != IntPtr.Zero)
            {
                s_handle = existing;
                s_loadedPath = ModulePath(existing) ?? LibraryFileName;
                RegisterResolver();
                return Result<string>.Success(SuccessInfo(), s_loadedPath);
            }
            // 1. Beside this binding.
            var beside = FirstExisting(BindingFolders());
            if (beside != null)
                return LoadLocked(beside);
            // 2. The instance QAR_INSTANCE names; when set, it is the only copy considered.
            var instance = TryGetRequestedInstance();
            if (instance != null)
                return LoadRequestedInstanceLocked(instance);
            // 3. The installed QAROS; an installed copy that fails to load is an error.
            var binFolder = TryGetBinFolder();
            if (binFolder != null)
                return LoadLocked(Path.GetFullPath(Path.Combine(binFolder, LibraryFileName)));
            // 4. Each folder on PATH; any process of the user can change it, so the copy is checked.
            var onPath = FirstExisting(PathFolders());
            if (onPath != null)
                return LoadCheckedLocked(onPath);
            return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0, NotFoundMessage));
        }

        /// <summary>
        /// The instance <c>QAR_INSTANCE</c> names, exactly as set, or null when it is unset or
        /// empty.
        /// </summary>
        public static string? TryGetRequestedInstance()
        {
            var instance = Environment.GetEnvironmentVariable(InstanceEnvironmentVariable);
            return string.IsNullOrEmpty(instance) ? null : instance;
        }

        /// <summary>Whether <paramref name="name"/> is a QAROS instance name: 1-64 of A-Z a-z 0-9 . _ -.</summary>
        public static bool IsValidInstanceName(string? name)
        {
            if (string.IsNullOrEmpty(name) || name!.Length > MaxInstanceNameLength)
                return false;
            foreach (var c in name)
            {
                var allowed = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                    || c == '.' || c == '_' || c == '-';
                if (!allowed)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// The folder holding the runtime of instance <paramref name="instance"/>: for
        /// <c>default</c> the installed QAROS's <c>bin</c> (<see cref="TryGetBinFolder"/>), for any
        /// other name the value <c>RuntimeFolder</c> of
        /// <c>HKCU\SOFTWARE\Quaternar\QAROS\Instances\&lt;name&gt;</c>, else that record's
        /// <c>&lt;InstallFolder&gt;\bin</c> (a registered named instance). Null when the name is not
        /// valid, no fully qualified folder is recorded, or the platform is not Windows. HKCU is writable by every
        /// process of the user, like the environment <c>QAR_INSTANCE</c> comes from: the record
        /// carries the same trust as an environment variable naming a folder, and is read only
        /// when <c>QAR_INSTANCE</c> names that instance.
        /// </summary>
        public static string? TryGetInstanceRuntimeFolder(string instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));
            if (!IsWindows() || !IsValidInstanceName(instance))
                return null;
            if (instance == DefaultInstanceName)
                return TryGetBinFolder();
            var key = InstancesRegistryKey + @"\" + instance;
            var folder = ReadRegistryString(RegistryRoots.CurrentUser, key, RuntimeFolderValue);
            if (IsFullyQualifiedFolder(folder))
                return folder;
            // A registered named instance (InstallFolder) without a RuntimeFolder: its bin.
            var installFolder = ReadRegistryString(RegistryRoots.CurrentUser, key, InstallFolderValue);
            if (!IsFullyQualifiedFolder(installFolder))
                return null;
            var bin = Path.Combine(installFolder!, "bin");
            return IsFullyQualifiedFolder(bin) ? bin : null;
        }

        /// <summary>
        /// <c>X:\...</c> or a UNC <c>\\server\...</c>. A relative or drive-relative folder would
        /// load against the current directory, which the lookup never searches.
        /// </summary>
        private static bool IsFullyQualifiedFolder(string? folder)
        {
            // The C loader builds <folder>\qar-streaming-c.dll in a MAX_PATH buffer: a longer folder
            // fails there, so it counts as none here too.
            if (folder == null || folder.Length < 3 || folder.Length > MaxRuntimeFolderLength)
                return false;
            var letter = folder[0];
            var drive = ((letter >= 'A' && letter <= 'Z') || (letter >= 'a' && letter <= 'z'))
                && folder[1] == ':' && (folder[2] == '\\' || folder[2] == '/');
            var unc = folder[0] == '\\' && folder[1] == '\\';
            return drive || unc;
        }

        private static Result<string> LoadRequestedInstanceLocked(string instance)
        {
            var library = ResolveInstanceLibrary(instance);
            if (!library.IsSuccess)
                return library;
            // "default" is the HKLM installation, which only an administrator can change; any other
            // name comes from HKCU, which every process of the user can write.
            return instance == DefaultInstanceName ? LoadLocked(library.Value) : LoadCheckedLocked(library.Value);
        }

        /// <summary>
        /// Step 2 without loading: the full path of <c>qar-streaming-c.dll</c> in the runtime
        /// folder of <paramref name="instance"/>, or a failure naming the instance.
        /// </summary>
        internal static Result<string> ResolveInstanceLibrary(string instance)
        {
            if (!IsValidInstanceName(instance))
                return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                    "QAR_INSTANCE='" + instance + "' is not a QAROS instance name (1-64 of A-Z a-z 0-9 . _ -); no runtime is loaded."));
            var folder = TryGetInstanceRuntimeFolder(instance);
            if (folder == null)
            {
                var reason = instance == DefaultInstanceName
                    ? @"QAR_INSTANCE is 'default', but QAROS is not installed (no InstallFolder under HKLM\SOFTWARE\Quaternar\QAROS)."
                    : "QAR_INSTANCE is '" + instance + @"', but no runtime folder is recorded for that instance (no full-path RuntimeFolder or InstallFolder under HKCU\SOFTWARE\Quaternar\QAROS\Instances\" + instance + "). Start its hub, or unset QAR_INSTANCE.";
                return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0, reason));
            }
            return Result<string>.Success(SuccessInfo(), Path.GetFullPath(Path.Combine(folder, LibraryFileName)));
        }

        private static string? FirstExisting(System.Collections.Generic.IEnumerable<string> folders)
        {
            foreach (var folder in folders)
            {
                var candidate = Path.Combine(folder, LibraryFileName);
                if (File.Exists(candidate))
                    return Path.GetFullPath(candidate);
            }
            return null;
        }

        /// <summary>
        /// Step 1: the folder of the <c>Quaternar.Qaros</c> assembly, then the application's base
        /// directory. Empty for an assembly loaded from memory.
        /// </summary>
        private static System.Collections.Generic.IEnumerable<string> BindingFolders()
        {
            var assembly = typeof(InstalledRuntime).Assembly.Location;
            if (!string.IsNullOrEmpty(assembly))
            {
                var folder = Path.GetDirectoryName(assembly);
                if (!string.IsNullOrEmpty(folder))
                    yield return folder!;
            }
            if (!string.IsNullOrEmpty(AppContext.BaseDirectory))
                yield return AppContext.BaseDirectory;
        }

        /// <summary>Step 4: every rooted folder on <c>PATH</c>. Never the current directory.</summary>
        private static System.Collections.Generic.IEnumerable<string> PathFolders()
        {
            var path = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            foreach (var raw in path.Split(Path.PathSeparator))
            {
                var entry = raw.Trim().Trim('"');
                if (entry.Length > 0 && Path.IsPathRooted(entry))
                    yield return entry;
            }
        }

        private static Result<string> LoadLocked(string fullPath)
        {
            if (!IsWindows())
                return Result<string>.Failure(new ResultInfo(StatusCode.NotImplemented, 0, "Loading the QAROS runtime is supported on Windows only."));
            if (!File.Exists(fullPath))
                return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                    "QAROS runtime library not found at '" + fullPath + "'. Check QAR_INSTANCE, or repair or reinstall QAROS."));
            // Absolute path; dependencies from the library's own folder and System32 only,
            // never from the application's folder (same rule as the C loader).
            var handle = Kernel32.LoadLibraryExW(fullPath, IntPtr.Zero, Kernel32.LoadLibrarySearchDllLoadDir | Kernel32.LoadLibrarySearchSystem32);
            if (handle == IntPtr.Zero)
            {
                var error = Marshal.GetLastWin32Error();
                return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                    "Loading the QAROS runtime '" + fullPath + "' failed: Win32 error " + error + "."));
            }
            s_handle = handle;
            s_loadedPath = fullPath;
            RegisterResolver();
            return Result<string>.Success(SuccessInfo(), fullPath);
        }

        /// <summary>
        /// The name of the assembly metadata (MSBuild property <c>QarosRuntimeSignerPins</c>) holding
        /// further keys a runtime found in a user-writable folder may be signed with: SHA-256 (hex) of
        /// their SubjectPublicKeyInfo, separated by commas, semicolons or spaces.
        /// </summary>
        internal const string SignerPinsMetadataKey = "QarosRuntimeSignerPins";

        /// <summary>The verdict on a runtime found in a user-writable folder.</summary>
        internal enum RuntimeTrust
        {
            /// <summary>No trusted key exists to compare with: the copy loads unchecked.</summary>
            NothingToCheck,
            /// <summary>Intact signature by a trusted key: the copy loads.</summary>
            Trusted,
            /// <summary>Unsigned, altered or signed by another key: the copy is not loaded.</summary>
            Refused,
        }

        /// <summary>
        /// Loads a runtime found in a folder any process of the user can name (the HKCU instance
        /// record, PATH) only when its Authenticode signature is intact (an untrusted root is fine)
        /// and its signer key is the installed QAROS runtime's (HKLM, admin-only) or compiled in
        /// (<see cref="SignerPinsMetadataKey"/>). With no trusted key at all there is nothing to
        /// compare with and it loads unchecked. The file stays open without write, rename or delete
        /// sharing from the check until it is mapped.
        /// </summary>
        private static Result<string> LoadCheckedLocked(string fullPath)
        {
            if (!IsWindows() || !File.Exists(fullPath))
                return LoadLocked(fullPath);
            FileStream held;
            try
            {
                held = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                    "The QAROS runtime '" + fullPath + "' cannot be opened for its signature check: " + error.Message));
            }
            using (held)
            {
                var refusal = CheckRuntimeFile(held, fullPath, InstalledRuntimeSignerKey(), CompiledInSignerPins());
                return refusal ?? LoadLocked(fullPath);
            }
        }

        /// <summary>
        /// Null when the open runtime <paramref name="file"/> may load, given the installed runtime's
        /// signer key <paramref name="anchor"/> and the compiled-in keys <paramref name="pins"/>;
        /// otherwise the failure naming why it is refused.
        /// </summary>
        internal static Result<string>? CheckRuntimeFile(FileStream file, string fullPath, string? anchor, string[] pins)
        {
            var signer = SignerKeyOf(file, fullPath);
            if (DecideRuntimeTrust(signer, anchor, pins) != RuntimeTrust.Refused)
                return null;
            var reason = signer == null
                ? "it carries no intact Authenticode signature (unsigned, altered or revoked)."
                : "it is signed by key " + signer + ", which is neither the installed QAROS runtime's signing key nor a key this binding trusts.";
            return Result<string>.Failure(new ResultInfo(StatusCode.LogicError, 0,
                "The QAROS runtime '" + fullPath + "' is not loaded: " + reason));
        }

        /// <summary>
        /// The verdict for a copy signed by <paramref name="signer"/> (null: no intact signature),
        /// given the installed runtime's signer key <paramref name="anchor"/> (null: none) and the
        /// compiled-in keys <paramref name="pins"/>. Keys compare ignoring case.
        /// </summary>
        internal static RuntimeTrust DecideRuntimeTrust(string? signer, string? anchor, string[] pins)
        {
            var anchored = !string.IsNullOrEmpty(anchor);
            if (!anchored && pins.Length == 0)
                return RuntimeTrust.NothingToCheck;
            if (string.IsNullOrEmpty(signer))
                return RuntimeTrust.Refused;
            if (anchored && string.Equals(signer, anchor, StringComparison.OrdinalIgnoreCase))
                return RuntimeTrust.Trusted;
            foreach (var pin in pins)
            {
                if (string.Equals(signer, pin, StringComparison.OrdinalIgnoreCase))
                    return RuntimeTrust.Trusted;
            }
            return RuntimeTrust.Refused;
        }

        /// <summary>The keys of <see cref="SignerPinsMetadataKey"/>, split and trimmed.</summary>
        internal static string[] ParseSignerPins(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return new string[0];
            return text!.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private static string[] CompiledInSignerPins()
        {
            var attributes = typeof(InstalledRuntime).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyMetadataAttribute), false);
            foreach (System.Reflection.AssemblyMetadataAttribute attribute in attributes)
            {
                if (attribute.Key == SignerPinsMetadataKey)
                    return ParseSignerPins(attribute.Value);
            }
            return new string[0];
        }

        /// <summary>
        /// The signer key of the installed QAROS runtime (HKLM
        /// <c>&lt;InstallFolder&gt;\bin\qar-streaming-c.dll</c>), or null when QAROS is not installed
        /// or its runtime carries no intact signature.
        /// </summary>
        internal static string? InstalledRuntimeSignerKey()
        {
            var bin = TryGetBinFolder();
            if (bin == null)
                return null;
            var path = Path.Combine(bin, LibraryFileName);
            if (!File.Exists(path))
                return null;
            try
            {
                using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                    return SignerKeyOf(file, path);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return null;
            }
        }

        /// <summary>
        /// The signer key (SHA-256 of the SubjectPublicKeyInfo, lower-case hex) of the intact
        /// Authenticode signature of the open <paramref name="file"/>, or null when it is unsigned,
        /// altered, revoked or cannot be read. Revocation the local cache cannot answer passes; a
        /// revoked signer does not.
        /// </summary>
        internal static string? SignerKeyOf(FileStream file, string fullPath)
        {
            if (!IsWindows())
                return null;
            string? key;
            var status = WinTrust.Verify(file, fullPath, true, out key);
            if (status == WinTrust.CertERevocationFailure || status == WinTrust.CryptERevocationOffline
                || status == WinTrust.CryptENoRevocationCheck)
                WinTrust.Verify(file, fullPath, false, out key);
            return key;
        }

        /// <summary>
        /// The DER SubjectPublicKeyInfo of an X.509 certificate: the seventh element of its
        /// TBSCertificate, counting the optional explicit version. Null when it does not parse.
        /// </summary>
        internal static byte[]? SubjectPublicKeyInfo(byte[] certificate)
        {
            int contentStart, contentLength;
            if (!DerElement(certificate, 0, out _, out contentStart, out contentLength))
                return null;
            int tbsStart, tbsLength;
            if (!DerElement(certificate, contentStart, out _, out tbsStart, out tbsLength))
                return null;
            var at = tbsStart;
            var end = tbsStart + tbsLength;
            // [0] version (optional), serialNumber, signature, issuer, validity, subject.
            var skip = certificate.Length > at && certificate[at] == 0xA0 ? 6 : 5;
            for (var index = 0; index < skip; ++index)
            {
                int start, length;
                if (at >= end || !DerElement(certificate, at, out _, out start, out length))
                    return null;
                at = start + length;
            }
            int keyStart, keyLength;
            if (at >= end || !DerElement(certificate, at, out _, out keyStart, out keyLength) || certificate[at] != 0x30)
                return null;
            var element = new byte[keyStart + keyLength - at];
            Array.Copy(certificate, at, element, 0, element.Length);
            return element;
        }

        // One DER element at `at`: its tag, and where its content starts and how long it is.
        private static bool DerElement(byte[] data, int at, out byte tag, out int contentStart, out int contentLength)
        {
            tag = 0;
            contentStart = 0;
            contentLength = 0;
            if (at + 2 > data.Length)
                return false;
            tag = data[at];
            int first = data[at + 1];
            var cursor = at + 2;
            if (first < 0x80)
            {
                contentLength = first;
            }
            else
            {
                var count = first & 0x7F;
                if (count == 0 || count > 4 || cursor + count > data.Length)
                    return false;
                long length = 0;
                for (var index = 0; index < count; ++index)
                    length = (length << 8) | data[cursor + index];
                cursor += count;
                if (length > int.MaxValue)
                    return false;
                contentLength = (int)length;
            }
            contentStart = cursor;
            return contentStart + (long)contentLength <= data.Length;
        }

        private static string HexLower(byte[] bytes)
        {
            var text = new StringBuilder(bytes.Length * 2);
            foreach (var value in bytes)
                text.Append(value.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
            return text.ToString();
        }

        // WinVerifyTrust over an open file, and the leaf signer of a verified state.
        private static class WinTrust
        {
            internal const int CertEUntrustedRoot = unchecked((int)0x800B0109);
            internal const int CertEChaining = unchecked((int)0x800B010A);
            internal const int CertERevocationFailure = unchecked((int)0x800B010E);
            internal const int CryptERevocationOffline = unchecked((int)0x80092013);
            internal const int CryptENoRevocationCheck = unchecked((int)0x80092012);

            private const uint UiNone = 2;
            private const uint RevokeNone = 0;
            private const uint RevokeWholeChain = 1;
            private const uint ChoiceFile = 1;
            private const uint StateActionVerify = 1;
            private const uint StateActionClose = 2;
            private const uint CacheOnlyUrlRetrieval = 0x00001000;
            private const uint RevocationCheckNone = 0x00000010;
            private const uint RevocationCheckChain = 0x00000040;

            private static readonly Guid GenericVerifyV2 = new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");

            [StructLayout(LayoutKind.Sequential)]
            private struct TrustFileInfo
            {
                internal uint Size;
                internal IntPtr FilePath;
                internal IntPtr File;
                internal IntPtr KnownSubject;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct Data
            {
                internal uint Size;
                internal IntPtr PolicyCallbackData;
                internal IntPtr SipClientData;
                internal uint UiChoice;
                internal uint RevocationChecks;
                internal uint UnionChoice;
                internal IntPtr File;
                internal uint StateAction;
                internal IntPtr StateData;
                internal IntPtr UrlReference;
                internal uint ProvFlags;
                internal uint UiContext;
                internal IntPtr SignatureSettings;
            }

            /// <summary>
            /// One WinVerifyTrust pass; <paramref name="key"/> is the signer key when the signature is
            /// intact (verified, or verified up to an untrusted root), else null.
            /// </summary>
            internal static int Verify(FileStream file, string fullPath, bool checkRevocation, out string? key)
            {
                key = null;
                file.Seek(0, SeekOrigin.Begin);
                var path = Marshal.StringToHGlobalUni(fullPath);
                var fileInfo = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(TrustFileInfo)));
                try
                {
                    var info = new TrustFileInfo
                    {
                        Size = (uint)Marshal.SizeOf(typeof(TrustFileInfo)),
                        FilePath = path,
                        File = file.SafeFileHandle.DangerousGetHandle(),
                        KnownSubject = IntPtr.Zero,
                    };
                    Marshal.StructureToPtr(info, fileInfo, false);
                    var data = new Data
                    {
                        Size = (uint)Marshal.SizeOf(typeof(Data)),
                        UiChoice = UiNone,
                        RevocationChecks = checkRevocation ? RevokeWholeChain : RevokeNone,
                        UnionChoice = ChoiceFile,
                        File = fileInfo,
                        StateAction = StateActionVerify,
                        ProvFlags = CacheOnlyUrlRetrieval | (checkRevocation ? RevocationCheckChain : RevocationCheckNone),
                    };
                    var action = GenericVerifyV2;
                    var status = WinVerifyTrust(new IntPtr(-1), ref action, ref data);
                    try
                    {
                        // The chain is judged only after the file digest and the signer's signature
                        // verified (an altered file is TRUST_E_BAD_DIGEST): an untrusted root is intact.
                        if (status == 0 || status == CertEUntrustedRoot || status == CertEChaining)
                            key = LeafSignerKey(data.StateData);
                    }
                    finally
                    {
                        data.StateAction = StateActionClose;
                        WinVerifyTrust(new IntPtr(-1), ref action, ref data);
                    }
                    return status;
                }
                finally
                {
                    Marshal.FreeHGlobal(fileInfo);
                    Marshal.FreeHGlobal(path);
                    GC.KeepAlive(file);
                }
            }

            private static string? LeafSignerKey(IntPtr stateData)
            {
                var provider = WTHelperProvDataFromStateData(stateData);
                var signer = provider != IntPtr.Zero ? WTHelperGetProvSignerFromChain(provider, 0, false, 0) : IntPtr.Zero;
                var leaf = signer != IntPtr.Zero ? WTHelperGetProvCertFromChain(signer, 0) : IntPtr.Zero;
                if (leaf == IntPtr.Zero)
                    return null;
                // CRYPT_PROVIDER_CERT { DWORD cbStruct; PCCERT_CONTEXT pCert; ... }
                var context = Marshal.ReadIntPtr(leaf, IntPtr.Size);
                if (context == IntPtr.Zero)
                    return null;
                // CERT_CONTEXT { DWORD dwCertEncodingType; BYTE* pbCertEncoded; DWORD cbCertEncoded; ... }
                var encoded = Marshal.ReadIntPtr(context, IntPtr.Size);
                var length = Marshal.ReadInt32(context, 2 * IntPtr.Size);
                if (encoded == IntPtr.Zero || length <= 0)
                    return null;
                var certificate = new byte[length];
                Marshal.Copy(encoded, certificate, 0, length);
                var spki = SubjectPublicKeyInfo(certificate);
                if (spki == null)
                    return null;
                using (var sha = System.Security.Cryptography.SHA256.Create())
                    return HexLower(sha.ComputeHash(spki));
            }

            [DllImport("wintrust.dll", ExactSpelling = true)]
            private static extern int WinVerifyTrust(IntPtr window, ref Guid action, ref Data data);
            [DllImport("wintrust.dll", ExactSpelling = true)]
            private static extern IntPtr WTHelperProvDataFromStateData(IntPtr stateData);
            [DllImport("wintrust.dll", ExactSpelling = true)]
            private static extern IntPtr WTHelperGetProvSignerFromChain(IntPtr providerData, uint signerIndex, [MarshalAs(UnmanagedType.Bool)] bool counterSigner, uint counterSignerIndex);
            [DllImport("wintrust.dll", ExactSpelling = true)]
            private static extern IntPtr WTHelperGetProvCertFromChain(IntPtr signer, uint certificateIndex);
        }

        // On Windows a bare DllImport name binds to an already-loaded module of the same
        // name, which the preload above provides. .NET 8 additionally gets an explicit
        // resolver so the binding never depends on the default search.
        private static void RegisterResolver()
        {
#if NET8_0_OR_GREATER
            if (s_resolverRegistered)
                return;
            s_resolverRegistered = true;
            NativeLibrary.SetDllImportResolver(typeof(InstalledRuntime).Assembly, ResolveImport);
#endif
        }

#if NET8_0_OR_GREATER
        private static bool s_resolverRegistered;

        private static IntPtr ResolveImport(string libraryName, System.Reflection.Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (libraryName != NativeMethods.LibraryName)
                return IntPtr.Zero;
            lock (s_lock)
            {
                return s_handle;
            }
        }
#endif

        private static ResultInfo SuccessInfo()
        {
            return new ResultInfo(StatusCode.Success, 0, string.Empty);
        }

        private static bool IsWindows()
        {
            return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
        }

        private static string? ReadInstallFolder(IntPtr root)
        {
            return ReadRegistryString(root, RegistryKey, InstallFolderValue);
        }

        private static string? ReadRegistryString(IntPtr root, string subKey, string valueName)
        {
            uint size = 0;
            uint type;
            var status = Advapi32.RegGetValueW(root, subKey, valueName, Advapi32.RrfRtRegSz, out type, null, ref size);
            if (status != 0 || size == 0)
                return null;
            var buffer = new char[(size / 2) + 1];
            status = Advapi32.RegGetValueW(root, subKey, valueName, Advapi32.RrfRtRegSz, out type, buffer, ref size);
            if (status != 0)
                return null;
            var text = new string(buffer);
            var end = text.IndexOf('\0');
            return end >= 0 ? text.Substring(0, end) : text;
        }

        private static string? ModulePath(IntPtr module)
        {
            var buffer = new StringBuilder(1024);
            var length = Kernel32.GetModuleFileNameW(module, buffer, (uint)buffer.Capacity);
            return length == 0 ? null : buffer.ToString(0, (int)length);
        }

        private static class RegistryRoots
        {
            internal static readonly IntPtr LocalMachine = new IntPtr(unchecked((int)0x80000002));
            internal static readonly IntPtr CurrentUser = new IntPtr(unchecked((int)0x80000001));
        }

        private static class Advapi32
        {
            internal const uint RrfRtRegSz = 0x00000002;
            [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            internal static extern int RegGetValueW(IntPtr hkey, string subKey, string value, uint flags, out uint type, [Out] char[]? data, ref uint dataSize);
        }

        private static class Kernel32
        {
            internal const uint LoadLibrarySearchDllLoadDir = 0x00000100;
            internal const uint LoadLibrarySearchSystem32 = 0x00000800;
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, ExactSpelling = true)]
            internal static extern IntPtr LoadLibraryExW(string fileName, IntPtr file, uint flags);
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            internal static extern IntPtr GetModuleHandleW(string moduleName);
            [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            internal static extern uint GetModuleFileNameW(IntPtr module, StringBuilder fileName, uint size);
        }
    }

    /// <summary>What the loaded runtime reports about itself (<see cref="Library.GetRuntimeInfo"/>).</summary>
    public sealed class RuntimeInfo
    {
        internal RuntimeInfo(string version, string flavor, string cApi)
        {
            Version = version;
            Flavor = flavor;
            CApi = cApi;
        }

        /// <summary>Product version, e.g. "0.9.0" or "0.9.0-rc.2".</summary>
        public string Version { get; }

        /// <summary>"release" or "demo".</summary>
        public string Flavor { get; }

        /// <summary>C API generation, "v0".</summary>
        public string CApi { get; }
    }
}
