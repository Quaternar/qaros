using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Quaternar.Qaros.Interop;

namespace Quaternar.Qaros
{
    /// <summary>
    /// Status codes the C API exposes (QarStatusCode), with the same values.
    /// Any internal code outside this set reaches callers as
    /// <see cref="Unclassified"/>.
    /// </summary>
    public enum StatusCode
    {
        Success = 0,
        Unclassified = 1,
        NotImplemented = 4,
        ArgumentNotSupported = 5,
        Timeout = 6,
        /// <summary>
        /// A programming error, such as an invalid handle or a missing required argument; the
        /// binding also reports a native call that succeeded without its output this way.
        /// </summary>
        LogicError = 7,
        GuiPanelChangeNotPermitted = 304,
        GuiPanelInvalidId = 305,
        /// <summary>
        /// A GUI panel display name was refused: more than 64 characters (Unicode code points),
        /// not valid UTF-8, or holding a control or bidirectional formatting character. The panel
        /// keeps its previous name.
        /// </summary>
        GuiPanelDisplayNameInvalid = 306,
        /// <summary>A content bundle name was refused: 1 to 64 characters of A-Z, a-z, 0-9, '.', '_' and '-', not starting with '.'.</summary>
        PanelContentBundleRefused = 340,
        /// <summary>A bundle path was refused: not relative, holding '..', a backslash, ':', '%' or a control character, or a link in a published folder.</summary>
        PanelContentPathRefused = 341,
        /// <summary>A bundle file's extension is not served, or its declared MIME type does not match it.</summary>
        PanelContentMimeRefused = 342,
        /// <summary>A bundle file is larger than 16 MiB, the bundle larger than 64 MiB, or it holds no file or more than 1024.</summary>
        PanelContentSizeRefused = 343,
        /// <summary>The bundle was published by another session; only its publisher may assign, remove or message it.</summary>
        PanelContentNotPublisher = 344,
        /// <summary>This session publishes no bundle of that name, or the folder to publish does not exist.</summary>
        PanelContentNotFound = 345,
        /// <summary>A panel message is not one JSON value or is larger than 64 KiB.</summary>
        PanelContentMessageRefused = 346,
        AppVolumeInvalidId = 325,
        /// <summary>
        /// A gesture configuration was refused because a rule in it could never
        /// work. The volume keeps its previous configuration; the message names
        /// the rule.
        /// </summary>
        AppVolumeGestureConfigurationInvalid = 326,
        /// <summary>A gesture mode was named that the volume does not define. Nothing was changed.</summary>
        AppVolumeGestureModeUnknown = 327,
        /// <summary>
        /// The sender answered a stream request with a transfer this runtime no longer has (the
        /// removed GStreamer WebRTC transfer), so no receiver was created. Final: asking again gets
        /// the same answer. Update the sending application's QAROS to a release with the RTP
        /// transfer.
        /// </summary>
        BackendTransferTypeRemoved = 511,
        /// <summary>The receiver paused this stream (its display is not visible); keep the sender and try again later.</summary>
        MediaStreamingStreamIsPaused = 602,
        MediaStreamingStreamIsReconnecting = 603,
        MediaStreamingNoActiveTransfers = 604,
        MediaStreamingDestinationReservationFailed = 605,
        MediaStreamingSendPipelineFailed = 606,
        MediaStreamingLayoutChangeFailed = 607,
        /// <summary>
        /// The application's own graphics device (<see cref="StreamParamsVulkan"/>, or the D3D11
        /// device it handed a sender or receiver) is on another GPU than the session's. Nothing was
        /// created; the message names both adapters. Create the device on the adapter
        /// <see cref="Session.GetGraphicsDeviceId"/> reports.
        /// </summary>
        MediaStreamingDeviceOnAnotherAdapter = 609,
        /// <summary>
        /// The session was created without a graphics device
        /// (<see cref="OnboardOptions.WithoutGraphicsDevice"/>), so it streams no media and
        /// reports no adapter. Nothing was created. Onboard without the option to stream.
        /// </summary>
        GraphicsDeviceNotInitialized = 610,
        /// <summary>
        /// The receiver's request names a layout the sender cannot deliver: no layout at all, or
        /// views of a format or kind the stream is not delivered as (for example NV12 or a depth
        /// view from a camera stream delivered as RGBA only). Final: the receiver does not retry,
        /// and the message carries the sender's reason. Create the receiver again with a layout the
        /// stream offers.
        /// </summary>
        MediaStreamingRequestLayoutNotSupported = 612,
        /// <summary>
        /// No head pose has arrived from the viewer yet, so there is no pose to render with.
        /// Recoverable: <see cref="RenderSender.NextRenderPose"/> succeeds once the viewer's first
        /// pose is in.
        /// </summary>
        RenderingProducerMissingPoseData = 801,
        RenderingProducerUnableToDoBeginFrame = 803,
        RenderingProducerStreamIsClosed = 804,
        /// <summary>
        /// The render sender's app volume does not resolve - it is not known to
        /// this session yet, or it was removed - so app content space is undefined
        /// and no frame was begun. Nothing is handed out in room space instead.
        /// Recoverable: keep calling begin-frame, it succeeds once the volume
        /// resolves. A volume that was removed never does; recreate it.
        /// </summary>
        RenderingProducerAppVolumeUnresolved = 805,
        /// <summary>A render sender's depth format is not one its graphics API accepts. Nothing was created; the message lists the accepted formats.</summary>
        RenderingProducerDepthFormatNotSupported = 806,
        /// <summary>The device in a Vulkan render sender's <see cref="StreamParamsVulkan"/> was created without the external memory and semaphore extensions sharing its images needs. Nothing was created; the message names what is missing.</summary>
        RenderingProducerExternalDeviceNotSupported = 807,
        /// <summary>Code-based onboarding handshake rejected, expired or timed out: a wrong, spent or expired code, or a code that is no device pairing code (a hub join code). Retry with a fresh code.</summary>
        PakeError = 1600,
        /// <summary>No persisted state for the onboarding id; fall back to a full onboard.</summary>
        OnboardingSessionNotFound = 1800,
        /// <summary>Generic onboarding failure; the message has details.</summary>
        OnboardingFailed = 1801,
        /// <summary>Discovery could not reach a hub; verify the hub is running (and the host/port) and retry.</summary>
        OnboardingHubUnreachable = 1802,
        /// <summary>Forget was called while the slot still has an active session; dispose the session first.</summary>
        OnboardingSessionStillActive = 1803,
        /// <summary>Local app onboarding: the user denied the app in the QAROS hub, or revoked its approval. Stop and tell the user.</summary>
        OnboardingApprovalDenied = 1805,
        /// <summary>Local app onboarding: nobody answered the approval prompt in time. Offer a retry.</summary>
        OnboardingApprovalTimeout = 1806,
        /// <summary>Local app onboarding: the process serving the enrollment pipe is not the installed QAROS hub. Stop; do not retry silently.</summary>
        OnboardingHubNotAuthentic = 1807,
        /// <summary>Local app onboarding: the app no longer matches what the user approved (moved, re-signed, tampered). Ask the user to re-approve it.</summary>
        OnboardingAppIdentityMismatch = 1808,
        /// <summary>The device's certificate expired or its hub no longer renews it, and the pairing credential did not replace it. Ask the user to pair the device again with a new code.</summary>
        OnboardingRePairRequired = 1809,
        /// <summary>The hub refused to renew the certificate: the renewal did not prove it holds the key of the certificate it renews. This SDK makes the proof itself, so the stored identity is damaged: pair the device again. An SDK older than the hub cannot renew there; update the app or device, pairing again is not enough.</summary>
        OnboardingRenewalPossessionUnproven = 1810,
        /// <summary>The hub refused <c>Session.RequestOnboardingInvite</c>: it mints a co-process invite only for a local app it enrolled on its own PC or a process its launcher started. A device, or an app that joined with a code or an invite, gets none. Final; nothing was minted.</summary>
        OnboardingInviteRefused = 1812,
        /// <summary>
        /// The hub has no target app it can launch for the device family the connection string
        /// names. Nothing was invited; which devices can be invited is the hub's decision.
        /// </summary>
        HubTargetAppDeviceNotInvitable = 3100,
        /// <summary>
        /// A <see cref="PeerDeviceIdentity"/> declared a category an application may not claim. An
        /// application is always a source and may describe itself only as
        /// <see cref="DeviceCategory.DesktopPC"/>, <see cref="DeviceCategory.Server"/> or
        /// <see cref="DeviceCategory.Camera"/>. Nothing was changed.
        /// </summary>
        PeerDeviceCategoryNotAllowed = 3101,
        /// <summary>
        /// A request to stop or remove a target app reached the hub on this machine, but that hub
        /// did not start it or issue its certificate: it belongs to another hub, or is already
        /// gone. Nothing was changed.
        /// </summary>
        HubTargetAppNotHosted = 3103,
        /// <summary>The hub is in the middle of another session-wide operation (a session rotation, a member join, a leave). Retry once it has finished.</summary>
        HubLifecycleOperationRunning = 3300,
        /// <summary>Member join: the primary hub has the join request and waits for its operator to allow it. Not a failure; ask again later.</summary>
        MemberJoinPending = 3400,
        /// <summary>Member join: the primary hub's operator denied the join request.</summary>
        MemberJoinDenied = 3401,
        /// <summary>Member join: the primary hub refused the join request outright, for example because the joining hub hosts members of its own. The message names the reason.</summary>
        MemberJoinRefused = 3402,
        /// <summary>Member join: the asked hub is itself a member of another hub; ask that primary hub instead.</summary>
        MemberJoinRedirected = 3403,
        /// <summary>Member join: the primary hub removed this member hub; it has to join again.</summary>
        MemberRemoved = 3404,
        /// <summary>A member hub could not reach its primary hub.</summary>
        PrimaryUnreachable = 3405,
        /// <summary>A session-wide action was asked of a member hub; only the primary hub performs it.</summary>
        SessionWideActionOnMember = 3406,
        /// <summary>Member-hub invitation: the app's approval on the primary hub does not allow it to bring in member hubs.</summary>
        MemberSponsorNotAllowed = 3407,
        /// <summary>Member-hub invitation: the app's approval has used its quota of member hubs.</summary>
        MemberSponsorQuotaExceeded = 3408,
        /// <summary>A hub's audit log does not verify: a record was edited, dropped or reordered.</summary>
        AuditLogCorrupt = 3409,
        /// <summary>Secure storage: the encrypted store failed for a reason the codes below do not name.</summary>
        SecureStorageError = 3500,
        /// <summary>Secure storage: the value asked for is not stored.</summary>
        SecureStorageNotFound = 3501,
        /// <summary>Secure storage: a stored value does not authenticate; it was edited, moved or replaced by an older copy.</summary>
        SecureStorageTampered = 3502,
        /// <summary>Secure storage: the data is protected by a key this machine, user or install does not have. Onboard again.</summary>
        SecureStorageProtectorMismatch = 3503,
        /// <summary>Secure storage: the protecting key exists but cannot be used now (TPM cleared or locked out, keyring locked).</summary>
        SecureStorageProtectorUnavailable = 3504,
        /// <summary>Secure storage: an invalid storage key (an internal error).</summary>
        SecureStorageInvalidKey = 3505,
        /// <summary>Secure storage: another process held the store's lock too long. Retrying may succeed.</summary>
        SecureStorageLocked = 3506,
        /// <summary>Member-hub invitation: it does not parse, its signature, kind or version is wrong, or the primary hub does not know it or judged its proof invalid.</summary>
        MemberInvitationInvalid = 3600,
        /// <summary>Member-hub invitation: it has expired. Ask for a new one.</summary>
        MemberInvitationExpired = 3601,
        /// <summary>Member-hub invitation: it was used as often as it allows.</summary>
        MemberInvitationUsedUp = 3602,
        /// <summary>Member-hub invitation: the primary hub's operator revoked it.</summary>
        MemberInvitationRevoked = 3603,
        /// <summary>Member-hub invitation: this PC does not trust its primary hub (not in the administrator's allow-list, or not the primary this PC's hub joined first).</summary>
        MemberInvitationPrimaryNotAllowed = 3604,
        /// <summary>Member-hub invitation: this PC's member-invitation policy can be written by a non-administrator, so every invitation is refused.</summary>
        MemberInvitationPolicyNotProtected = 3605
    }

    /// <summary>
    /// The outcome of a native call: a <see cref="StatusCode"/> and a diagnostic message.
    /// </summary>
    /// <remarks>
    /// Some failures are expected control flow rather than errors, for example
    /// <see cref="StatusCode.OnboardingSessionNotFound"/> from a rejoin. Equality compares
    /// <see cref="StatusCode"/> only; the message and <see cref="ErrorHandle"/> are ignored.
    /// </remarks>
    public readonly struct ResultInfo : IEquatable<ResultInfo>
    {
        private readonly string? _message;

        private readonly Lazy<string>? _lazyMessage;

        public ResultInfo(StatusCode statusCode, uint errorHandle, string message)
        {
            StatusCode = statusCode;
            ErrorHandle = errorHandle;
            _message = message ?? string.Empty;
            _lazyMessage = null;
        }

        internal ResultInfo(StatusCode statusCode, uint errorHandle, Func<string> messageFactory)
        {
            StatusCode = statusCode;
            ErrorHandle = errorHandle;
            _message = null;
            _lazyMessage = new Lazy<string>(() => messageFactory() ?? string.Empty, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        public StatusCode StatusCode { get; }

        /// <summary>The native diagnostic object behind a failure; 0 on success.</summary>
        public uint ErrorHandle { get; }

        public string Message { get { return _message ?? (_lazyMessage == null ? string.Empty : _lazyMessage.Value); } }

        public bool IsSuccess { get { return StatusCode == StatusCode.Success; } }

        /// <exception cref="NativeCallException">The result is a failure.</exception>
        public void EnsureSuccess()
        {
            if (!IsSuccess)
                throw new NativeCallException(this);
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(Message) ? StatusCode.ToString() : StatusCode + ": " + Message;
        }

        public bool Equals(ResultInfo other)
        {
            return StatusCode == other.StatusCode;
        }

        public override bool Equals(object? obj)
        {
            return obj is ResultInfo other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = 17;
                hash = (hash * 31) + (int)StatusCode;
                return hash;
            }
        }

        public static bool operator ==(ResultInfo left, ResultInfo right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ResultInfo left, ResultInfo right)
        {
            return !left.Equals(right);
        }
    }

    /// <summary>The value of a <see cref="Result{T}"/> whose operation returns nothing.</summary>
    public readonly struct Unit
    {
        public static readonly Unit Value = new Unit();
    }

    /// <summary>
    /// A value or a failure. A native failure is returned, never thrown: check
    /// <see cref="IsSuccess"/>, or opt into an exception with <see cref="ValueOrThrow"/> or
    /// <see cref="EnsureSuccess"/>.
    /// </summary>
    /// <remarks>
    /// The binding throws only for managed misuse: a null argument, or an
    /// <see cref="ObjectDisposedException"/> for an object already disposed. An async method
    /// completes its task with a failed result on a native failure; only managed cancellation
    /// cancels the task.
    /// </remarks>
    public readonly struct Result<T>
    {
        private readonly T _value;

        private Result(ResultInfo info, T value)
        {
            Info = info;
            _value = value;
        }

        public ResultInfo Info { get; }

        /// <exception cref="InvalidOperationException">The result is a failure.</exception>
        public T Value
        {
            get
            {
                if (!IsSuccess)
                    throw new InvalidOperationException("A failed QAR result has no value.");
                return _value;
            }
        }

        public bool IsSuccess { get { return Info.IsSuccess; } }

        public static Result<T> Success(ResultInfo info, T value)
        {
            return new Result<T>(info, value);
        }

        public static Result<T> Failure(ResultInfo info)
        {
            return new Result<T>(info, default(T)!);
        }

        /// <exception cref="NativeCallException">The result is a failure.</exception>
        public void EnsureSuccess()
        {
            Info.EnsureSuccess();
        }

        /// <exception cref="NativeCallException">The result is a failure.</exception>
        public T ValueOrThrow()
        {
            if (!IsSuccess)
                throw new NativeCallException(Info);
            return _value;
        }
    }

    /// <summary>
    /// A native failure turned into an exception on request, by <see cref="Result{T}.ValueOrThrow"/>
    /// or <c>EnsureSuccess</c>. <see cref="Result"/> carries the status code.
    /// </summary>
    public sealed class NativeCallException : Exception
    {
        public NativeCallException(ResultInfo result)

            : base(result.ToString())
        {
            Result = result;
        }

        public ResultInfo Result { get; }
    }
}
