using System;
using System.IO;
using System.Runtime.InteropServices;
using Quaternar.Qaros;
using Xunit;

namespace Quaternar.Qaros.Tests
{
    public sealed class InstalledRuntimeTests
    {
        [Fact]
        public void BinFolderIsNullOrTheInstallBinFolder()
        {
            var folder = InstalledRuntime.TryGetBinFolder();
            if (folder == null)
                return;
            Assert.True(Path.IsPathRooted(folder), folder);
            Assert.Equal("bin", Path.GetFileName(folder));
        }

        // Step 1 wins over the installed QAROS: the test output folder holds the
        // runtime under test, so that is the copy the process runs against.
        [Fact]
        public void TheRuntimeBesideTheBindingIsLoadedFirst()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var beside = Path.Combine(
                Path.GetDirectoryName(typeof(InstalledRuntime).Assembly.Location)!,
                InstalledRuntime.LibraryFileName);
            if (!File.Exists(beside))
                return;
            var loaded = InstalledRuntime.Load();
            Assert.True(loaded.IsSuccess, loaded.Info.Message);
            Assert.Equal(Path.GetFullPath(beside), loaded.Value, StringComparer.OrdinalIgnoreCase);
        }

        [Fact]
        public void TheInstanceEnvironmentVariableIsRead()
        {
            var name = InstalledRuntime.InstanceEnvironmentVariable;
            var previous = Environment.GetEnvironmentVariable(name);
            try
            {
                Environment.SetEnvironmentVariable(name, "dev-0123456789abcdef");
                Assert.Equal("dev-0123456789abcdef", InstalledRuntime.TryGetRequestedInstance());
                Environment.SetEnvironmentVariable(name, null);
                Assert.Null(InstalledRuntime.TryGetRequestedInstance());
            }
            finally
            {
                Environment.SetEnvironmentVariable(name, previous);
            }
        }

        [Fact]
        public void InstanceNamesAreShortPortableTokens()
        {
            Assert.True(InstalledRuntime.IsValidInstanceName("default"));
            Assert.True(InstalledRuntime.IsValidInstanceName("dev-0123456789abcdef"));
            Assert.True(InstalledRuntime.IsValidInstanceName(new string('a', 64)));
            Assert.False(InstalledRuntime.IsValidInstanceName(new string('a', 65)));
            Assert.False(InstalledRuntime.IsValidInstanceName(""));
            Assert.False(InstalledRuntime.IsValidInstanceName("with space"));
            Assert.False(InstalledRuntime.IsValidInstanceName("..\\escape"));
        }

        // The record a development hub writes (HKCU ...\Instances\<name>, value RuntimeFolder) is
        // the folder step 2 loads from. The name is unique to this run and removed afterwards.
        [Fact]
        public void ARecordedInstanceRuntimeFolderIsResolved()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var instance = UniqueInstanceName();
            var folder = Path.Combine(Path.GetTempPath(), "qaros-instance-" + Guid.NewGuid().ToString("N"));
            try
            {
                Assert.Equal(0, TestRegistry.SetRuntimeFolder(instance, folder));

                Assert.Equal(folder, InstalledRuntime.TryGetInstanceRuntimeFolder(instance));
                var library = InstalledRuntime.ResolveInstanceLibrary(instance);
                Assert.True(library.IsSuccess, library.Info.Message);
                Assert.Equal(Path.Combine(folder, InstalledRuntime.LibraryFileName), library.Value, StringComparer.OrdinalIgnoreCase);
            }
            finally
            {
                TestRegistry.DeleteInstance(instance);
            }
        }

        // A relative folder would load against the current directory: it counts as no record.
        [Fact]
        public void ARelativeInstanceRuntimeFolderIsIgnored()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var instance = UniqueInstanceName();
            try
            {
                Assert.Equal(0, TestRegistry.SetRuntimeFolder(instance, "relative\\bin"));

                Assert.Null(InstalledRuntime.TryGetInstanceRuntimeFolder(instance));
                Assert.False(InstalledRuntime.ResolveInstanceLibrary(instance).IsSuccess);
            }
            finally
            {
                TestRegistry.DeleteInstance(instance);
            }
        }

        // A registered named instance (InstallFolder) without a RuntimeFolder resolves to its bin.
        [Fact]
        public void ARegisteredInstanceWithoutRuntimeFolderUsesItsBin()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var instance = UniqueInstanceName();
            var installFolder = Path.Combine(Path.GetTempPath(), "qaros-instance-" + Guid.NewGuid().ToString("N"));
            try
            {
                Assert.Equal(0, TestRegistry.SetValue(instance, "InstallFolder", installFolder));

                Assert.Equal(Path.Combine(installFolder, "bin"), InstalledRuntime.TryGetInstanceRuntimeFolder(instance));
            }
            finally
            {
                TestRegistry.DeleteInstance(instance);
            }
        }

        // An instance nobody recorded is an error naming it, never the installed runtime.
        [Fact]
        public void AnUnknownInstanceIsAnErrorNotTheInstalledRuntime()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var instance = UniqueInstanceName();

            Assert.Null(InstalledRuntime.TryGetInstanceRuntimeFolder(instance));
            var library = InstalledRuntime.ResolveInstanceLibrary(instance);
            Assert.False(library.IsSuccess);
            Assert.Equal(StatusCode.LogicError, library.Info.StatusCode);
            Assert.Contains(instance, library.Info.Message);
        }

        [Fact]
        public void AnInvalidInstanceIsAnError()
        {
            var library = InstalledRuntime.ResolveInstanceLibrary("not a name");
            Assert.False(library.IsSuccess);
            Assert.Null(InstalledRuntime.TryGetInstanceRuntimeFolder("not a name"));
        }

        [Fact]
        public void TheDefaultInstanceIsTheInstalledQaros()
        {
            Assert.Equal(InstalledRuntime.TryGetBinFolder(), InstalledRuntime.TryGetInstanceRuntimeFolder(InstalledRuntime.DefaultInstanceName));
        }

        private static string UniqueInstanceName()
        {
            return "cs-test-" + System.Diagnostics.Process.GetCurrentProcess().Id + "-" + Guid.NewGuid().ToString("N").Substring(0, 12);
        }

        private static class TestRegistry
        {
            private const string InstancesKey = @"SOFTWARE\Quaternar\QAROS\Instances\";
            private static readonly IntPtr CurrentUser = new IntPtr(unchecked((int)0x80000001));
            private const uint RegSz = 1;

            internal static int SetRuntimeFolder(string instance, string folder)
            {
                return SetValue(instance, "RuntimeFolder", folder);
            }

            internal static int SetValue(string instance, string valueName, string value)
            {
                var data = value + "\0";
                return RegSetKeyValueW(CurrentUser, InstancesKey + instance, valueName, RegSz, data, (uint)(data.Length * 2));
            }

            internal static void DeleteInstance(string instance)
            {
                RegDeleteTreeW(CurrentUser, InstancesKey + instance);
            }

            [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern int RegSetKeyValueW(IntPtr key, string subKey, string valueName, uint type, string data, uint dataSize);

            [DllImport("advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
            private static extern int RegDeleteTreeW(IntPtr key, string subKey);
        }

        // ------------------------------------------------------------------------------------
        // Signer check of a runtime from a user-writable folder
        // ------------------------------------------------------------------------------------

        private static readonly string KeyA = new string('a', 64);
        private static readonly string KeyB = new string('b', 64);

        [Fact]
        public void WithoutAnyTrustedKeyThereIsNothingToCheck()
        {
            Assert.Equal(InstalledRuntime.RuntimeTrust.NothingToCheck, InstalledRuntime.DecideRuntimeTrust(null, null, new string[0]));
            Assert.Equal(InstalledRuntime.RuntimeTrust.NothingToCheck, InstalledRuntime.DecideRuntimeTrust(KeyA, "", new string[0]));
        }

        [Fact]
        public void TheInstalledRuntimesKeyOrACompiledInKeyIsTrusted()
        {
            Assert.Equal(InstalledRuntime.RuntimeTrust.Trusted, InstalledRuntime.DecideRuntimeTrust(KeyA, KeyA, new string[0]));
            Assert.Equal(InstalledRuntime.RuntimeTrust.Refused, InstalledRuntime.DecideRuntimeTrust(KeyB, KeyA, new string[0]));
            Assert.Equal(InstalledRuntime.RuntimeTrust.Trusted, InstalledRuntime.DecideRuntimeTrust(KeyB, KeyA, new[] { KeyB.ToUpperInvariant() }));
            Assert.Equal(InstalledRuntime.RuntimeTrust.Refused, InstalledRuntime.DecideRuntimeTrust("aaaa", null, new[] { KeyA }));
        }

        [Fact]
        public void AnUnsignedRuntimeIsRefusedOnceAKeyIsTrusted()
        {
            Assert.Equal(InstalledRuntime.RuntimeTrust.Refused, InstalledRuntime.DecideRuntimeTrust(null, KeyA, new string[0]));
            Assert.Equal(InstalledRuntime.RuntimeTrust.Refused, InstalledRuntime.DecideRuntimeTrust(null, null, new[] { KeyA }));
        }

        [Fact]
        public void CompiledInPinsSplitOnCommasSemicolonsAndSpaces()
        {
            Assert.Empty(InstalledRuntime.ParseSignerPins(null));
            Assert.Equal(new[] { KeyA, KeyB, "c" }, InstalledRuntime.ParseSignerPins(KeyA + ", " + KeyB + ";c"));
        }

#if NET8_0_OR_GREATER
        // The DER walk finds the same SubjectPublicKeyInfo .NET exports, for keys of both kinds.
        [Fact]
        public void TheSubjectPublicKeyInfoIsReadFromTheCertificate()
        {
            using (var rsa = System.Security.Cryptography.RSA.Create(2048))
            using (var ecdsa = System.Security.Cryptography.ECDsa.Create())
            {
                var requests = new[]
                {
                    new System.Security.Cryptography.X509Certificates.CertificateRequest("CN=QAROS test", rsa,
                        System.Security.Cryptography.HashAlgorithmName.SHA256, System.Security.Cryptography.RSASignaturePadding.Pkcs1),
                    new System.Security.Cryptography.X509Certificates.CertificateRequest("CN=QAROS test", ecdsa,
                        System.Security.Cryptography.HashAlgorithmName.SHA256),
                };
                foreach (var request in requests)
                {
                    using (var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddDays(1)))
                    {
                        Assert.Equal(certificate.PublicKey.ExportSubjectPublicKeyInfo(), InstalledRuntime.SubjectPublicKeyInfo(certificate.RawData));
                    }
                }
            }
        }
#endif

        [Fact]
        public void ACertificateThatDoesNotParseHasNoKey()
        {
            Assert.Null(InstalledRuntime.SubjectPublicKeyInfo(new byte[0]));
            Assert.Null(InstalledRuntime.SubjectPublicKeyInfo(new byte[] { 0x30, 0x82, 0xFF }));
        }

        // A file that is no signed PE has no signer key, and is refused once a key is trusted.
        [Fact]
        public void AnUnsignedRuntimeHasNoSignerKeyAndIsRefused()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var folder = Path.Combine(Path.GetTempPath(), "qaros-signer-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, InstalledRuntime.LibraryFileName);
            try
            {
                File.WriteAllText(path, "not a runtime");
                using (var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Assert.Null(InstalledRuntime.SignerKeyOf(file, path));
                    var refusal = InstalledRuntime.CheckRuntimeFile(file, path, KeyA, new string[0]);
                    Assert.True(refusal.HasValue);
                    Assert.False(refusal!.Value.IsSuccess);
                    Assert.Contains("no intact Authenticode signature", refusal.Value.Info.Message);
                    Assert.Null(InstalledRuntime.CheckRuntimeFile(file, path, null, new string[0]));
                }
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }

        // The runtime under test, when signed (a development build signs it), passes with its own key
        // trusted and is refused with another one; a copy altered after signing is refused either way.
        [Fact]
        public void ASignedRuntimePassesOnlyWithItsKeyAndUnaltered()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;
            var runtime = Path.Combine(
                Path.GetDirectoryName(typeof(InstalledRuntime).Assembly.Location)!,
                InstalledRuntime.LibraryFileName);
            if (!File.Exists(runtime))
                return;
            string? key;
            using (var file = new FileStream(runtime, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                key = InstalledRuntime.SignerKeyOf(file, runtime);
                if (key == null)
                    return; // an unsigned build
                Assert.Matches("^[0-9a-f]{64}$", key);
                Assert.Null(InstalledRuntime.CheckRuntimeFile(file, runtime, key, new string[0]));
                Assert.Null(InstalledRuntime.CheckRuntimeFile(file, runtime, KeyA, new[] { key }));
                var refusal = InstalledRuntime.CheckRuntimeFile(file, runtime, KeyA, new string[0]);
                Assert.True(refusal.HasValue);
                Assert.Contains("signed by key " + key, refusal!.Value.Info.Message);
            }

            var folder = Path.Combine(Path.GetTempPath(), "qaros-signer-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var altered = Path.Combine(folder, InstalledRuntime.LibraryFileName);
            try
            {
                File.Copy(runtime, altered);
                using (var writer = new FileStream(altered, FileMode.Open, FileAccess.ReadWrite))
                {
                    // Inside the DOS stub's text: in the signed digest, never executed.
                    writer.Seek(0x4E, SeekOrigin.Begin);
                    writer.WriteByte((byte)'t');
                }
                using (var file = new FileStream(altered, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    Assert.Null(InstalledRuntime.SignerKeyOf(file, altered));
                    Assert.True(InstalledRuntime.CheckRuntimeFile(file, altered, key, new string[0]).HasValue);
                }
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }

        [Fact]
        public void UseLocalAppSelectsLocalAppModeWithDefaults()
        {
            var options = new OnboardOptions().UseLocalApp();
            var mode = Assert.IsType<OnboardLocalApp>(options.Mode);
            Assert.Equal(StructureType.RuntimeOnboardLocalAppExt, mode.Type);
            Assert.Equal(TimeSpan.Zero, mode.ApprovalTimeout);
            Assert.Null(mode.Tag);
        }

        [Fact]
        public void UseLocalAppKeepsCallerSettings()
        {
            var local = new OnboardLocalApp { ApprovalTimeout = TimeSpan.FromSeconds(30) };
            var options = new OnboardOptions().UseLocalApp(local);
            Assert.Same(local, options.Mode);
        }
    }
}
