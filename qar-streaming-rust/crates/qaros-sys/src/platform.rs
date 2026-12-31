//! What the loader needs from the operating system: opening a library with the runtime's
//! search rules, the module an address belongs to, and the places of the default lookup.

use std::ffi::c_void;
use std::path::{Path, PathBuf};

use crate::lookup::{INSTANCE_VARIABLE, RuntimeLocator, SearchPath};

/// The value of `QAR_INSTANCE`, exactly as set, when it is set and not empty (read lossily when
/// it is not Unicode, which no instance name is). The default lookup reads it on Windows only.
pub fn requested_instance() -> Option<String> {
    std::env::var_os(INSTANCE_VARIABLE)
        .filter(|value| !value.is_empty())
        .map(|value| value.to_string_lossy().into_owned())
}

/// The folder holding the runtime of QAROS instance `instance`, as step 2 of the default lookup
/// picks it: for `default` the installed QAROS's `<InstallFolder>\bin` ([`installed_bin_folder`]);
/// for any other name the fully qualified value `RuntimeFolder` of
/// `HKCU\SOFTWARE\Quaternar\QAROS\Instances\<name>`, which a QAROS development hub writes for
/// the apps it starts, else that record's fully qualified `<InstallFolder>\bin`. `None` when the
/// name is not valid ([`crate::is_valid_instance_name`]), no folder is recorded, or outside
/// Windows, which has no instance records.
pub fn instance_runtime_folder(instance: &str) -> Option<PathBuf> {
    if !cfg!(windows) {
        return None;
    }
    crate::lookup::instance_runtime_folder(&SystemLocator, instance)
}

/// `<InstallFolder>\bin` of the QAROS installed on this PC, read from
/// `HKLM\SOFTWARE\Quaternar\QAROS`. `None` when QAROS is not installed, and always outside
/// Windows.
pub fn installed_bin_folder() -> Option<PathBuf> {
    os::install_folder().map(|folder| folder.join("bin"))
}

/// Opens the library file at `path` the way every QAROS binding does: from its absolute path,
/// with its dependencies resolved from its own folder and System32 only, never from the
/// application's folder or the current directory.
///
/// # Safety
///
/// Opening a library runs its initialization code.
pub(crate) unsafe fn open_library_file(path: &Path) -> Result<libloading::Library, String> {
    let absolute_path = std::path::absolute(path)
        .map_err(|error| format!("cannot make {} absolute: {error}", path.display()))?;
    // SAFETY: forwarded to the caller.
    unsafe { os::open_with_runtime_search_rules(&absolute_path) }
        .map_err(|error| describe_open_error(&error))
}

/// libloading's message for a failed open omits the operating system's reason (for example a
/// missing dependent DLL), which sits in its source.
fn describe_open_error(error: &libloading::Error) -> String {
    match std::error::Error::source(error) {
        Some(reason) => format!("{error}: {reason}"),
        None => error.to_string(),
    }
}

/// The file of the module (executable or library) that contains `address`.
pub(crate) fn module_path_containing(address: *const c_void) -> Option<PathBuf> {
    os::module_path_containing(address)
}

/// The real process, environment and file system.
pub(crate) struct SystemLocator;

impl RuntimeLocator for SystemLocator {
    type Library = libloading::Library;
    type HeldFile = std::fs::File;

    fn hold(&self, path: &Path) -> Result<std::fs::File, String> {
        os::open_sharing_reads_only(path)
            .map_err(|error| format!("cannot open {} to check it: {error}", path.display()))
    }

    fn signer_key(&self, file: &std::fs::File, path: &Path) -> Option<String> {
        os::signer_key(file, path)
    }

    fn compiled_in_signer_pins(&self) -> &str {
        option_env!("QAROS_RUNTIME_SIGNER_PINS").unwrap_or_default()
    }

    fn already_loaded(&self) -> Option<libloading::Library> {
        os::open_already_loaded(crate::LIBRARY_FILE_NAME)
    }

    fn binding_folder(&self) -> Option<PathBuf> {
        let address_in_this_module = module_path_containing as *const c_void;
        module_path_containing(address_in_this_module)?
            .parent()
            .map(Path::to_path_buf)
    }

    fn requested_instance(&self) -> Option<String> {
        // Outside Windows there are no instance records, and the C loader does not read the
        // variable either.
        if cfg!(windows) {
            requested_instance()
        } else {
            None
        }
    }

    fn instance_record_value(&self, instance: &str, value: &str) -> Option<String> {
        os::instance_record_value(instance, value)
    }

    fn installed_bin_folder(&self) -> Option<PathBuf> {
        installed_bin_folder()
    }

    fn search_path(&self) -> SearchPath {
        if cfg!(windows) {
            SearchPath::Folders(
                std::env::var_os("PATH")
                    .map(|path_value| crate::lookup::search_path_folders(&path_value))
                    .unwrap_or_default(),
            )
        } else {
            SearchPath::DynamicLinker
        }
    }

    fn is_file(&self, path: &Path) -> bool {
        path.is_file()
    }

    fn load(&self, path: &Path) -> Result<libloading::Library, String> {
        // SAFETY: the default lookup is `unsafe` for its caller, who accepts that the runtime
        // found runs its initialization code.
        unsafe { open_library_file(path) }
    }

    fn load_by_linker_search(&self, file_name: &str) -> Result<libloading::Library, String> {
        // SAFETY: as `load`.
        unsafe { os::open_by_linker_search(file_name) }
    }
}

#[cfg(windows)]
mod os {
    use std::ffi::{OsStr, OsString, c_void};
    use std::os::windows::ffi::{OsStrExt as _, OsStringExt as _};
    use std::path::{Path, PathBuf};

    use crate::lookup::{INSTALL_FOLDER_VALUE, INSTALL_REGISTRY_KEY, INSTANCES_REGISTRY_KEY};

    type ModuleHandle = *mut c_void;
    type RegistryKey = isize;

    const GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT: u32 = 0x0000_0002;
    const GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS: u32 = 0x0000_0004;
    #[allow(clippy::cast_possible_wrap)]
    const HKEY_CURRENT_USER: RegistryKey = 0x8000_0001_u32 as i32 as RegistryKey;
    #[allow(clippy::cast_possible_wrap)]
    const HKEY_LOCAL_MACHINE: RegistryKey = 0x8000_0002_u32 as i32 as RegistryKey;
    const RRF_RT_REG_SZ: u32 = 0x0000_0002;
    const ERROR_SUCCESS: i32 = 0;
    /// The longest path the wide Windows API accepts.
    const LONGEST_PATH: usize = 32_768;

    #[link(name = "kernel32")]
    unsafe extern "system" {
        fn GetModuleHandleExW(
            flags: u32,
            module_name: *const u16,
            module: *mut ModuleHandle,
        ) -> i32;
        fn GetModuleFileNameW(module: ModuleHandle, file_name: *mut u16, size: u32) -> u32;
    }

    #[link(name = "advapi32")]
    unsafe extern "system" {
        fn RegGetValueW(
            key: RegistryKey,
            sub_key: *const u16,
            value: *const u16,
            flags: u32,
            value_type: *mut u32,
            data: *mut c_void,
            data_size: *mut u32,
        ) -> i32;
    }

    fn wide(text: &str) -> Vec<u16> {
        OsStr::new(text).encode_wide().chain(Some(0)).collect()
    }

    pub(super) unsafe fn open_with_runtime_search_rules(
        absolute_path: &Path,
    ) -> Result<libloading::Library, libloading::Error> {
        use libloading::os::windows::{
            LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR, LOAD_LIBRARY_SEARCH_SYSTEM32,
        };
        // SAFETY: forwarded to the caller.
        let library = unsafe {
            libloading::os::windows::Library::load_with_flags(
                absolute_path,
                LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR | LOAD_LIBRARY_SEARCH_SYSTEM32,
            )
        }?;
        Ok(library.into())
    }

    /// GetModuleHandleExW without flags takes a reference, which keeps unloading balanced.
    pub(super) fn open_already_loaded(file_name: &str) -> Option<libloading::Library> {
        libloading::os::windows::Library::open_already_loaded(file_name)
            .ok()
            .map(Into::into)
    }

    /// Never reached: on Windows step 4 searches the folders on `PATH`.
    pub(super) unsafe fn open_by_linker_search(
        file_name: &str,
    ) -> Result<libloading::Library, String> {
        Err(format!(
            "{file_name}: Windows searches the folders on PATH instead"
        ))
    }

    pub(super) fn module_path_containing(address: *const c_void) -> Option<PathBuf> {
        let mut module: ModuleHandle = std::ptr::null_mut();
        // SAFETY: with FROM_ADDRESS the name argument is an address inside a loaded module;
        // UNCHANGED_REFCOUNT takes no reference, so nothing needs releasing.
        let found = unsafe {
            GetModuleHandleExW(
                GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS
                    | GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                address.cast(),
                &raw mut module,
            )
        };
        if found == 0 {
            return None;
        }
        let mut capacity = 260;
        while capacity <= LONGEST_PATH {
            let mut buffer = vec![0_u16; capacity];
            let capacity_u32 = u32::try_from(capacity).ok()?;
            // SAFETY: the buffer is writable for `capacity` characters.
            let length = unsafe { GetModuleFileNameW(module, buffer.as_mut_ptr(), capacity_u32) };
            if length == 0 {
                return None;
            }
            if length < capacity_u32 {
                buffer.truncate(length as usize);
                return Some(PathBuf::from(OsString::from_wide(&buffer)));
            }
            capacity *= 2;
        }
        None
    }

    /// Opens `path` for reading, sharing reads only: until the file is closed no process can
    /// write, rename or delete it.
    pub(super) fn open_sharing_reads_only(path: &Path) -> std::io::Result<std::fs::File> {
        use std::os::windows::fs::OpenOptionsExt as _;
        const FILE_SHARE_READ: u32 = 0x0000_0001;
        std::fs::OpenOptions::new()
            .read(true)
            .share_mode(FILE_SHARE_READ)
            .open(path)
    }

    /// The signer key (SHA-256 of the leaf signer certificate's DER SubjectPublicKeyInfo,
    /// lower-case hex) of the intact Authenticode signature of the open `file` at `path`. `None`
    /// when it is unsigned, altered, revoked or cannot be read. Revocation is read from the local
    /// cache only; when that cannot answer, the signature is judged without it.
    pub(super) fn signer_key(file: &std::fs::File, path: &Path) -> Option<String> {
        let path = absolute_wide(path)?;
        let (status, key) = trust::verify(file, &path, true);
        if trust::revocation_unknown(status) {
            return trust::verify(file, &path, false).1;
        }
        key
    }

    fn absolute_wide(path: &Path) -> Option<Vec<u16>> {
        let path = std::path::absolute(path).ok()?;
        Some(path.as_os_str().encode_wide().chain(Some(0)).collect())
    }

    /// WinVerifyTrust over an open file, and the key of the leaf signer of a verified state.
    mod trust {
        use std::ffi::{c_char, c_void};
        use std::fmt::Write as _;
        use std::io::{Seek as _, SeekFrom};
        use std::os::windows::io::AsRawHandle as _;

        #[repr(C)]
        struct Guid {
            data1: u32,
            data2: u16,
            data3: u16,
            data4: [u8; 8],
        }

        /// `WINTRUST_FILE_INFO`.
        #[repr(C)]
        struct FileInfo {
            size: u32,
            file_path: *const u16,
            file: *mut c_void,
            known_subject: *const Guid,
        }

        /// `WINTRUST_DATA`.
        #[repr(C)]
        struct TrustData {
            size: u32,
            policy_callback_data: *mut c_void,
            sip_client_data: *mut c_void,
            ui_choice: u32,
            revocation_checks: u32,
            union_choice: u32,
            file: *mut FileInfo,
            state_action: u32,
            state_data: *mut c_void,
            url_reference: *const u16,
            provider_flags: u32,
            ui_context: u32,
            signature_settings: *mut c_void,
        }

        /// The leading fields of `CRYPT_PROVIDER_CERT`; only these are read.
        #[repr(C)]
        struct ProviderCertificate {
            size: u32,
            certificate: *const CertificateContext,
        }

        /// `CERT_CONTEXT`.
        #[repr(C)]
        struct CertificateContext {
            encoding_type: u32,
            encoded: *const u8,
            encoded_length: u32,
            info: *const CertificateInfo,
            store: *mut c_void,
        }

        #[repr(C)]
        struct Blob {
            length: u32,
            data: *mut u8,
        }

        #[repr(C)]
        struct AlgorithmIdentifier {
            object_id: *const c_char,
            parameters: Blob,
        }

        #[repr(C)]
        struct BitBlob {
            length: u32,
            data: *mut u8,
            unused_bits: u32,
        }

        #[repr(C)]
        struct PublicKeyInfo {
            algorithm: AlgorithmIdentifier,
            public_key: BitBlob,
        }

        #[repr(C)]
        struct FileTime {
            low: u32,
            high: u32,
        }

        /// The leading fields of `CERT_INFO`, up to the subject's public key; only that is read.
        #[repr(C)]
        struct CertificateInfo {
            version: u32,
            serial_number: Blob,
            signature_algorithm: AlgorithmIdentifier,
            issuer: Blob,
            not_before: FileTime,
            not_after: FileTime,
            subject: Blob,
            subject_public_key_info: PublicKeyInfo,
        }

        /// `WINTRUST_ACTION_GENERIC_VERIFY_V2`.
        const GENERIC_VERIFY_V2: Guid = Guid {
            data1: 0x00aa_c56b,
            data2: 0xcd44,
            data3: 0x11d0,
            data4: [0x8c, 0xc2, 0x00, 0xc0, 0x4f, 0xc2, 0x95, 0xee],
        };
        const UI_NONE: u32 = 2;
        const REVOKE_NONE: u32 = 0;
        const REVOKE_WHOLE_CHAIN: u32 = 1;
        const CHOICE_FILE: u32 = 1;
        const STATE_ACTION_VERIFY: u32 = 1;
        const STATE_ACTION_CLOSE: u32 = 2;
        const CACHE_ONLY_URL_RETRIEVAL: u32 = 0x0000_1000;
        const REVOCATION_CHECK_NONE: u32 = 0x0000_0010;
        const REVOCATION_CHECK_CHAIN: u32 = 0x0000_0040;
        const X509_ASN_ENCODING: u32 = 1;
        /// `X509_PUBLIC_KEY_INFO`, a predefined structure type passed as an integer pointer.
        const X509_PUBLIC_KEY_INFO: usize = 8;
        const SUCCESS: i32 = 0;
        const SHA256_LENGTH: u32 = 32;
        // The sizes WinVerifyTrust is told; both structures are a few dozen bytes.
        #[allow(clippy::cast_possible_truncation)]
        const FILE_INFO_SIZE: u32 = size_of::<FileInfo>() as u32;
        #[allow(clippy::cast_possible_truncation)]
        const TRUST_DATA_SIZE: u32 = size_of::<TrustData>() as u32;
        #[allow(clippy::cast_possible_wrap)]
        const CERT_E_UNTRUSTEDROOT: i32 = 0x800B_0109_u32 as i32;
        #[allow(clippy::cast_possible_wrap)]
        const CERT_E_CHAINING: i32 = 0x800B_010A_u32 as i32;
        #[allow(clippy::cast_possible_wrap)]
        const CERT_E_REVOCATION_FAILURE: i32 = 0x800B_010E_u32 as i32;
        #[allow(clippy::cast_possible_wrap)]
        const CRYPT_E_REVOCATION_OFFLINE: i32 = 0x8009_2013_u32 as i32;
        #[allow(clippy::cast_possible_wrap)]
        const CRYPT_E_NO_REVOCATION_CHECK: i32 = 0x8009_2012_u32 as i32;

        #[link(name = "wintrust")]
        unsafe extern "system" {
            fn WinVerifyTrust(window: *mut c_void, action: *mut Guid, data: *mut c_void) -> i32;
            fn WTHelperProvDataFromStateData(state_data: *mut c_void) -> *mut c_void;
            fn WTHelperGetProvSignerFromChain(
                provider_data: *mut c_void,
                signer_index: u32,
                counter_signer: i32,
                counter_signer_index: u32,
            ) -> *mut c_void;
            fn WTHelperGetProvCertFromChain(
                signer: *mut c_void,
                certificate_index: u32,
            ) -> *mut ProviderCertificate;
        }

        #[link(name = "crypt32")]
        unsafe extern "system" {
            fn CryptEncodeObjectEx(
                encoding_type: u32,
                structure_type: *const c_char,
                structure: *const c_void,
                flags: u32,
                encode_parameters: *mut c_void,
                encoded: *mut c_void,
                encoded_length: *mut u32,
            ) -> i32;
            fn CryptHashCertificate2(
                algorithm: *const u16,
                flags: u32,
                reserved: *mut c_void,
                data: *const u8,
                data_length: u32,
                hash: *mut u8,
                hash_length: *mut u32,
            ) -> i32;
        }

        pub(super) fn revocation_unknown(status: i32) -> bool {
            matches!(
                status,
                CERT_E_REVOCATION_FAILURE
                    | CRYPT_E_REVOCATION_OFFLINE
                    | CRYPT_E_NO_REVOCATION_CHECK
            )
        }

        /// One WinVerifyTrust pass: its status, and the signer key when the signature is intact
        /// (verified, or verified up to an untrusted root).
        pub(super) fn verify(
            file: &std::fs::File,
            wide_path: &[u16],
            check_revocation: bool,
        ) -> (i32, Option<String>) {
            let mut reader = file;
            if reader.seek(SeekFrom::Start(0)).is_err() {
                return (-1, None);
            }
            let mut file_info = FileInfo {
                size: FILE_INFO_SIZE,
                file_path: wide_path.as_ptr(),
                file: file.as_raw_handle(),
                known_subject: std::ptr::null(),
            };
            let mut data = TrustData {
                size: TRUST_DATA_SIZE,
                policy_callback_data: std::ptr::null_mut(),
                sip_client_data: std::ptr::null_mut(),
                ui_choice: UI_NONE,
                revocation_checks: if check_revocation {
                    REVOKE_WHOLE_CHAIN
                } else {
                    REVOKE_NONE
                },
                union_choice: CHOICE_FILE,
                file: &raw mut file_info,
                state_action: STATE_ACTION_VERIFY,
                state_data: std::ptr::null_mut(),
                url_reference: std::ptr::null(),
                provider_flags: CACHE_ONLY_URL_RETRIEVAL
                    | if check_revocation {
                        REVOCATION_CHECK_CHAIN
                    } else {
                        REVOCATION_CHECK_NONE
                    },
                ui_context: 0,
                signature_settings: std::ptr::null_mut(),
            };
            let mut action = GENERIC_VERIFY_V2;
            // INVALID_HANDLE_VALUE as the window: no UI.
            let no_window = usize::MAX as *mut c_void;
            // SAFETY: `data` and `file_info` are valid WINTRUST structures that outlive both
            // calls; the file handle and the path stay valid for the call.
            let status =
                unsafe { WinVerifyTrust(no_window, &raw mut action, (&raw mut data).cast()) };
            // WinVerifyTrust judges the chain only after the file digest and the signer's
            // signature verified (an altered file is TRUST_E_BAD_DIGEST), so an untrusted root
            // still means an intact signature.
            let key = if matches!(status, SUCCESS | CERT_E_UNTRUSTEDROOT | CERT_E_CHAINING) {
                // SAFETY: the state data comes from the verify call above and is closed below.
                unsafe { leaf_signer_key(data.state_data) }
            } else {
                None
            };
            data.state_action = STATE_ACTION_CLOSE;
            // SAFETY: closes the state the verify call opened.
            unsafe {
                WinVerifyTrust(no_window, &raw mut action, (&raw mut data).cast());
            }
            (status, key)
        }

        /// # Safety
        ///
        /// `state_data` is the open state of a WinVerifyTrust verify call.
        unsafe fn leaf_signer_key(state_data: *mut c_void) -> Option<String> {
            // SAFETY: the helpers accept the open state and return null when a part is missing;
            // every pointer is checked before it is read, and the structures live until the
            // state is closed.
            unsafe {
                let provider = WTHelperProvDataFromStateData(state_data);
                if provider.is_null() {
                    return None;
                }
                let signer = WTHelperGetProvSignerFromChain(provider, 0, 0, 0);
                if signer.is_null() {
                    return None;
                }
                let leaf = WTHelperGetProvCertFromChain(signer, 0);
                if leaf.is_null() || (*leaf).certificate.is_null() {
                    return None;
                }
                let info = (*(*leaf).certificate).info;
                if info.is_null() {
                    return None;
                }
                public_key_sha256(&raw const (*info).subject_public_key_info)
            }
        }

        /// # Safety
        ///
        /// `key_info` points to a valid `CERT_PUBLIC_KEY_INFO`.
        unsafe fn public_key_sha256(key_info: *const PublicKeyInfo) -> Option<String> {
            let structure_type = X509_PUBLIC_KEY_INFO as *const c_char;
            let mut length: u32 = 0;
            // SAFETY: a size query with a valid structure and length out-pointer.
            let sized = unsafe {
                CryptEncodeObjectEx(
                    X509_ASN_ENCODING,
                    structure_type,
                    key_info.cast(),
                    0,
                    std::ptr::null_mut(),
                    std::ptr::null_mut(),
                    &raw mut length,
                )
            };
            if sized == 0 || length == 0 {
                return None;
            }
            let mut encoded = vec![0_u8; length as usize];
            // SAFETY: the buffer holds `length` bytes.
            let written = unsafe {
                CryptEncodeObjectEx(
                    X509_ASN_ENCODING,
                    structure_type,
                    key_info.cast(),
                    0,
                    std::ptr::null_mut(),
                    encoded.as_mut_ptr().cast(),
                    &raw mut length,
                )
            };
            if written == 0 {
                return None;
            }
            let algorithm: Vec<u16> = "SHA256\0".encode_utf16().collect();
            let mut digest = [0_u8; SHA256_LENGTH as usize];
            let mut digest_length = SHA256_LENGTH;
            // SAFETY: the input is `length` encoded bytes; the digest buffer holds 32 bytes.
            let hashed = unsafe {
                CryptHashCertificate2(
                    algorithm.as_ptr(),
                    0,
                    std::ptr::null_mut(),
                    encoded.as_ptr(),
                    length,
                    digest.as_mut_ptr(),
                    &raw mut digest_length,
                )
            };
            if hashed == 0 || digest_length != SHA256_LENGTH {
                return None;
            }
            let mut key = String::with_capacity(64);
            for byte in digest {
                let _ = write!(key, "{byte:02x}");
            }
            Some(key)
        }
    }

    /// `InstallFolder` of the installed QAROS, from `HKLM` only: `HKCU` is writable by every
    /// process of the user.
    pub(super) fn install_folder() -> Option<PathBuf> {
        read_registry_string(
            HKEY_LOCAL_MACHINE,
            INSTALL_REGISTRY_KEY,
            INSTALL_FOLDER_VALUE,
        )
        .map(PathBuf::from)
    }

    /// Value `value` of the per-user record of `instance`, under `HKCU`. The caller passes only
    /// valid instance names, so the key cannot leave the instances key.
    pub(super) fn instance_record_value(instance: &str, value: &str) -> Option<String> {
        let key = format!("{INSTANCES_REGISTRY_KEY}\\{instance}");
        read_registry_string(HKEY_CURRENT_USER, &key, value)
    }

    /// A `REG_SZ` value, as stored; `None` when it is missing, empty or of another type.
    fn read_registry_string(root: RegistryKey, key: &str, value: &str) -> Option<String> {
        let key = wide(key);
        let value = wide(value);
        let mut size_in_bytes: u32 = 0;
        // SAFETY: a size query: no data pointer, a valid size out-pointer.
        let status = unsafe {
            RegGetValueW(
                root,
                key.as_ptr(),
                value.as_ptr(),
                RRF_RT_REG_SZ,
                std::ptr::null_mut(),
                std::ptr::null_mut(),
                &raw mut size_in_bytes,
            )
        };
        if status != ERROR_SUCCESS || size_in_bytes == 0 {
            return None;
        }
        let mut buffer = vec![0_u16; (size_in_bytes as usize).div_ceil(2)];
        // SAFETY: the buffer holds `size_in_bytes` bytes.
        let status = unsafe {
            RegGetValueW(
                root,
                key.as_ptr(),
                value.as_ptr(),
                RRF_RT_REG_SZ,
                std::ptr::null_mut(),
                buffer.as_mut_ptr().cast(),
                &raw mut size_in_bytes,
            )
        };
        if status != ERROR_SUCCESS {
            return None;
        }
        let length = buffer
            .iter()
            .position(|&character| character == 0)
            .unwrap_or(buffer.len());
        (length > 0).then(|| {
            OsString::from_wide(&buffer[..length])
                .to_string_lossy()
                .into_owned()
        })
    }
}

#[cfg(not(windows))]
mod os {
    use std::ffi::{CStr, OsStr, c_char, c_int, c_void};
    use std::os::unix::ffi::OsStrExt as _;
    use std::path::{Path, PathBuf};

    use libloading::os::unix::{RTLD_LOCAL, RTLD_NOW};

    #[cfg(target_os = "macos")]
    const RTLD_NOLOAD: c_int = 0x10;
    #[cfg(not(target_os = "macos"))]
    const RTLD_NOLOAD: c_int = 0x4;

    #[repr(C)]
    struct DynamicLinkInfo {
        file_name: *const c_char,
        base_address: *mut c_void,
        symbol_name: *const c_char,
        symbol_address: *mut c_void,
    }

    unsafe extern "C" {
        fn dladdr(address: *const c_void, info: *mut DynamicLinkInfo) -> c_int;
    }

    pub(super) unsafe fn open_with_runtime_search_rules(
        absolute_path: &Path,
    ) -> Result<libloading::Library, libloading::Error> {
        // SAFETY: forwarded to the caller.
        let library = unsafe {
            libloading::os::unix::Library::open(Some(absolute_path), RTLD_NOW | RTLD_LOCAL)
        }?;
        Ok(library.into())
    }

    pub(super) fn install_folder() -> Option<PathBuf> {
        None
    }

    pub(super) fn open_sharing_reads_only(path: &Path) -> std::io::Result<std::fs::File> {
        std::fs::File::open(path)
    }

    /// Libraries carry no Authenticode signature here.
    pub(super) fn signer_key(_file: &std::fs::File, _path: &Path) -> Option<String> {
        None
    }

    pub(super) fn instance_record_value(_instance: &str, _value: &str) -> Option<String> {
        None
    }

    pub(super) fn open_already_loaded(file_name: &str) -> Option<libloading::Library> {
        // SAFETY: RTLD_NOLOAD opens nothing new; it only takes a reference on a loaded library.
        unsafe {
            libloading::os::unix::Library::open(
                Some(file_name),
                RTLD_NOW | RTLD_NOLOAD | RTLD_LOCAL,
            )
        }
        .ok()
        .map(Into::into)
    }

    pub(super) unsafe fn open_by_linker_search(
        file_name: &str,
    ) -> Result<libloading::Library, String> {
        // SAFETY: forwarded to the caller.
        unsafe { libloading::os::unix::Library::open(Some(file_name), RTLD_NOW | RTLD_LOCAL) }
            .map(Into::into)
            .map_err(|error| error.to_string())
    }

    pub(super) fn module_path_containing(address: *const c_void) -> Option<PathBuf> {
        let mut info = DynamicLinkInfo {
            file_name: std::ptr::null(),
            base_address: std::ptr::null_mut(),
            symbol_name: std::ptr::null(),
            symbol_address: std::ptr::null_mut(),
        };
        // SAFETY: a valid out-pointer; dladdr only reads the address.
        let found = unsafe { dladdr(address, &raw mut info) };
        if found == 0 || info.file_name.is_null() {
            return None;
        }
        // SAFETY: dladdr returned a NUL-terminated name that stays valid while the module is
        // loaded, which it is, since `address` lies in it.
        let file_name = unsafe { CStr::from_ptr(info.file_name) };
        let path = PathBuf::from(OsStr::from_bytes(file_name.to_bytes()));
        // The main executable can be reported by the relative name it was started with.
        if path.is_absolute() {
            Some(path)
        } else {
            std::env::current_exe().ok()
        }
    }
}

#[cfg(all(test, windows))]
mod tests {
    #![allow(clippy::expect_used, clippy::unwrap_used)]

    use std::path::PathBuf;

    use super::*;

    fn scratch(name: &str) -> PathBuf {
        let folder =
            std::env::temp_dir().join(format!("qaros-signer-test-{}-{name}", std::process::id()));
        std::fs::create_dir_all(&folder).unwrap();
        folder.join(crate::LIBRARY_FILE_NAME)
    }

    /// The runtime of `QAROS_NATIVE_BIN`, when the tests run against a native build.
    fn native_runtime() -> Option<PathBuf> {
        let path =
            PathBuf::from(std::env::var_os("QAROS_NATIVE_BIN")?).join(crate::LIBRARY_FILE_NAME);
        path.is_file().then_some(path)
    }

    #[test]
    fn an_unsigned_file_has_no_signer_key() {
        let path = scratch("unsigned");
        std::fs::write(&path, b"MZ not a signed library").unwrap();
        let file = SystemLocator.hold(&path).unwrap();
        assert_eq!(SystemLocator.signer_key(&file, &path), None);
    }

    #[test]
    fn a_held_file_cannot_be_replaced() {
        let path = scratch("held");
        std::fs::write(&path, b"original").unwrap();
        let file = SystemLocator.hold(&path).unwrap();
        assert!(std::fs::write(&path, b"planted").is_err());
        assert!(std::fs::remove_file(&path).is_err());
        drop(file);
        std::fs::remove_file(&path).unwrap();
    }

    #[test]
    fn a_signed_runtime_has_a_key_and_an_altered_copy_has_none() {
        let Some(runtime) = native_runtime() else {
            eprintln!("QAROS_NATIVE_BIN not set: skipped");
            return;
        };
        let file = SystemLocator.hold(&runtime).unwrap();
        let Some(key) = SystemLocator.signer_key(&file, &runtime) else {
            eprintln!("{} is not signed: skipped", runtime.display());
            return;
        };
        drop(file);
        assert_eq!(key.len(), 64, "{key}");
        assert!(
            key.bytes()
                .all(|byte| byte.is_ascii_hexdigit() && !byte.is_ascii_uppercase())
        );

        let altered = scratch("altered");
        let mut bytes = std::fs::read(&runtime).unwrap();
        // A byte of the DOS stub message, which the Authenticode digest covers.
        bytes[0x4E] ^= 0x20;
        std::fs::write(&altered, &bytes).unwrap();
        let file = SystemLocator.hold(&altered).unwrap();
        assert_eq!(SystemLocator.signer_key(&file, &altered), None);
    }
}
