using System;
using GroundglassAtelier.Core.Domain.Veil;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Presentation.Rendering;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Runtime
{
    public enum GroundRegistrationState
    {
        None,
        PreparedFixture,
        CapturedUnverified,
        Verified,
        Invalidated
    }

    [DisallowMultipleComponent]
    public sealed class GroundglassAppController : MonoBehaviour, IAtelierCommandSink
    {
        private const float PreparedFixtureDistanceMetres = 1.45f;
        private const float PreparedFixtureVerticalOffsetMetres = -0.05f;

        [SerializeField] private RegisteredGroundVisual registeredGround;
        [SerializeField] private ObscuraGuideVisual obscuraGuides;
        [SerializeField] private MuralSectionVisual muralSections;
        [SerializeField] private Transform head;

        private VeilController veil;
        private readonly ReturnToMarkGuide returnToMark = new ReturnToMarkGuide();
        private bool lucidaEnabled;
        private bool obscuraEnabled;
        private bool claudeEnabled;
        private bool muralEnabled;
        private int activeMuralSection = -1;
        private int muralColumns = 2;
        private int muralRows = 3;
        private float lucidaOpacity = 0.28f;
        private float obscuraOpacity = 0.55f;
        private float claudeOpacity = 0.32f;
        private float nominatedOpacity;
        private float fadeDurationSeconds = 10f;
        private float pulseDurationSeconds = 2f;
        private bool preciseOverlayAllowed;
        private bool trackingAllowsPreciseOverlay;
        private string trackingStateLabel = "Unknown";
        private bool userClearViewLatched;
        private GroundRegistrationState registrationState = GroundRegistrationState.None;
        private bool registrationRequiresRecapture;
        private bool hasPreparedFixture;
        private Vector2 preparedFixtureDimensions;
        private Texture ownedDemoTexture;
        private string referenceSourceLabel = "neutral Demo reference";

        public event Action<string> StatusChanged;
        public event Action<bool, string> ClearViewChanged;

        public float EffectiveVeilOpacity => veil == null ? 0f : (float)veil.Snapshot.EffectiveOpacity;
        public float NominatedOpacity => nominatedOpacity;
        public float FadeDurationSeconds => fadeDurationSeconds;
        public float PulseDurationSeconds => pulseDurationSeconds;
        public bool IsVeilPaused => veil != null && veil.Snapshot.State == VeilState.Paused;
        public bool IsVeilFading => veil != null && veil.Snapshot.State == VeilState.Fading;
        public int ActiveMuralSection => activeMuralSection;
        public int MuralColumns => muralColumns;
        public int MuralRows => muralRows;
        public bool PreciseOverlayAllowed => preciseOverlayAllowed;
        public bool IsClearViewLatched => userClearViewLatched || !preciseOverlayAllowed;
        public string TrackingStateLabel => trackingStateLabel;
        public bool HasViewpointMark => returnToMark.HasMark;
        public GroundRegistrationState RegistrationState => registrationState;
        public string ReferenceSourceLabel => referenceSourceLabel;
        public bool RegistrationAllowsOverlay =>
            registrationState == GroundRegistrationState.PreparedFixture ||
            registrationState == GroundRegistrationState.Verified;
        public Transform GroundTransform => registeredGround == null
            ? transform
            : (registeredGround.transform.parent != null ? registeredGround.transform.parent : registeredGround.transform);

        private void Awake()
        {
            EnsureVeil();
        }

        private void Update()
        {
            if (veil == null) return;
            veil.Advance(Now);
            ApplyVisualState();
        }

        public void Initialize(
            RegisteredGroundVisual ground,
            ObscuraGuideVisual guides,
            MuralSectionVisual mural,
            Transform headTransform)
        {
            registeredGround = ground;
            obscuraGuides = guides;
            muralSections = mural;
            head = headTransform;
            EnsureVeil();
            ApplyVisualState();
        }

        public void LoadDemoReference(
            Texture texture,
            bool ownsTexture,
            string sourceLabel = "neutral Demo reference",
            int quarterTurnsClockwise = 0)
        {
            if (ownedDemoTexture != null && ownedDemoTexture != texture)
                Destroy(ownedDemoTexture);
            ownedDemoTexture = ownsTexture ? texture : null;
            referenceSourceLabel = string.IsNullOrWhiteSpace(sourceLabel)
                ? "neutral Demo reference"
                : sourceLabel.Trim();
            registeredGround?.SetReferenceOrientation(quarterTurnsClockwise);
            registeredGround?.SetReference(texture);
            Publish(referenceSourceLabel + " loaded.");
        }

        public void SetPreparedGround(Vector3 centre, Quaternion orientation, Vector2 dimensions)
        {
            ApplyGround(centre, orientation, dimensions);
            registrationState = GroundRegistrationState.PreparedFixture;
            registrationRequiresRecapture = false;
            hasPreparedFixture = true;
            preparedFixtureDimensions = dimensions;
            Publish("Prepared rehearsal ground loaded - not physical registration evidence.");
        }

        private void ApplyGround(Vector3 centre, Quaternion orientation, Vector2 dimensions)
        {
            if (registeredGround == null) return;
            var groundRoot = registeredGround.transform.parent != null
                ? registeredGround.transform.parent
                : registeredGround.transform;
            groundRoot.SetPositionAndRotation(centre, orientation);
            registeredGround.SetDimensions(dimensions);
            obscuraGuides?.Configure(dimensions, 0.5f, 3, 3, true, true, true, true);
            var muralGrid = MuralSectionVisual.CalculateBalancedGrid(dimensions);
            muralColumns = muralGrid.x;
            muralRows = muralGrid.y;
            muralSections?.Configure(dimensions, muralColumns, muralRows);
        }

        public bool TrySetGroundFromCorners(Vector3[] corners, Vector2 declaredDimensions, out string failure)
        {
            return TrySetGroundFromCorners(corners, declaredDimensions, out _, out failure);
        }

        public bool BeginPhysicalGroundCapture()
        {
            if (!trackingAllowsPreciseOverlay)
            {
                Publish("Full tracking is required before starting physical Set Ground.");
                return false;
            }

            registrationState = GroundRegistrationState.Invalidated;
            registrationRequiresRecapture = true;
            preciseOverlayAllowed = false;
            userClearViewLatched = true;
            EnsureVeil();
            veil.ClearView(Now);
            returnToMark.ClearMark();
            NotifyClearView(true, "Physical Set Ground capture started; old registration is invalid.");
            Publish("Physical Set Ground started. Previous alignment cannot be restored.");
            ApplyVisualState();
            return true;
        }

        public bool RestorePreparedFixtureAfterCancelledCapture()
        {
            if (!hasPreparedFixture || !trackingAllowsPreciseOverlay) return false;
            RestagePreparedFixture();
            registrationState = GroundRegistrationState.PreparedFixture;
            registrationRequiresRecapture = false;
            preciseOverlayAllowed = true;
            Publish("Physical capture cancelled. Prepared rehearsal fixture restaged; no physical evidence claimed.");
            ApplyVisualState();
            return true;
        }

        public bool TrySetGroundFromCorners(
            Vector3[] corners,
            Vector2 declaredDimensions,
            out GroundCalibrationResult solved,
            out string failure)
        {
            if (!FourCornerGroundCalibration.TrySolve(corners, declaredDimensions, out solved, out failure))
                return false;

            ApplyGround(solved.Centre, solved.Orientation, solved.AppliedDimensions);
            registrationState = GroundRegistrationState.CapturedUnverified;
            registrationRequiresRecapture = false;
            preciseOverlayAllowed = false;
            userClearViewLatched = true;
            EnsureVeil();
            veil.ClearView(Now);
            returnToMark.ClearMark();
            var widthResidual = declaredDimensions.x > 0f
                ? Mathf.Abs(solved.MeasuredDimensions.x - declaredDimensions.x) * 1000f
                : 0f;
            var heightResidual = declaredDimensions.y > 0f
                ? Mathf.Abs(solved.MeasuredDimensions.y - declaredDimensions.y) * 1000f
                : 0f;
            NotifyClearView(true, "Verify the four physical marks before restoring.");
            Publish($"Ground captured, verification required. Plane {solved.PlanarityErrorMetres * 1000f:0.0} mm; dimensions {widthResidual:0.0}/{heightResidual:0.0} mm residual.");
            ApplyVisualState();
            return true;
        }

        public void SetLayerState(string layerId, bool enabled, float opacity)
        {
            switch ((layerId ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "lucida":
                    lucidaEnabled = enabled;
                    lucidaOpacity = Mathf.Clamp01(opacity);
                    break;
                case "obscura":
                    obscuraEnabled = enabled;
                    obscuraOpacity = Mathf.Clamp01(opacity);
                    break;
                case "claude":
                    claudeEnabled = enabled;
                    claudeOpacity = Mathf.Clamp01(opacity);
                    break;
                default:
                    Publish($"Unknown optical layer: {layerId}");
                    return;
            }
            ApplyVisualState();
        }

        public float GetLayerOpacity(string layerId)
        {
            switch ((layerId ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "lucida": return lucidaOpacity;
                case "obscura": return obscuraOpacity;
                case "claude": return claudeOpacity;
                default: return 0f;
            }
        }

        public string[] GetActiveLayerIds()
        {
            var count = (lucidaEnabled ? 1 : 0) + (obscuraEnabled ? 1 : 0) + (claudeEnabled ? 1 : 0);
            var layers = new string[count];
            var index = 0;
            if (lucidaEnabled) layers[index++] = "CameraLucida";
            if (obscuraEnabled) layers[index++] = "CameraObscura";
            if (claudeEnabled) layers[index] = "ClaudeGlassFrozen";
            return layers;
        }

        public void SetMuralState(bool enabled, int activeSection)
        {
            muralEnabled = enabled;
            activeMuralSection = enabled
                ? Mathf.Clamp(activeSection, -1, muralColumns * muralRows - 1)
                : -1;
            muralSections?.SetActiveSection(activeMuralSection);
            ApplyVisualState();
        }

        public void ConfigureVeil(float nominated, float fadeSeconds, float pulseSeconds)
        {
            EnsureVeil();
            nominatedOpacity = Mathf.Clamp01(nominated);
            fadeDurationSeconds = Mathf.Max(0f, fadeSeconds);
            pulseDurationSeconds = Mathf.Max(0f, pulseSeconds);
            veil?.SetNominatedOpacity(nominatedOpacity);
        }

        public void SetTrackingSafety(bool allowsPreciseOverlay, string reason)
        {
            EnsureVeil();
            trackingAllowsPreciseOverlay = allowsPreciseOverlay;
            trackingStateLabel = allowsPreciseOverlay ? "Tracking" : "Unsafe";
            if (!allowsPreciseOverlay)
            {
                preciseOverlayAllowed = false;
                userClearViewLatched = true;
                veil.ClearView(Now);
                Publish(string.IsNullOrWhiteSpace(reason)
                    ? "Tracking lost — precise guidance hidden."
                    : $"Tracking lost — guidance hidden. {reason}");
            }
            else if (!preciseOverlayAllowed)
            {
                Publish("Tracking recovered. Verify alignment before restoring the Study.");
            }
            NotifyClearView(IsClearViewLatched, reason);
            ApplyVisualState();
        }

        public bool ConfirmRegistrationAfterTracking()
        {
            if (!trackingAllowsPreciseOverlay)
            {
                Publish("Alignment cannot be verified until precise tracking is available.");
                return false;
            }

            if (registrationState == GroundRegistrationState.Invalidated &&
                hasPreparedFixture && !registrationRequiresRecapture)
            {
                RestagePreparedFixture();
                registrationState = GroundRegistrationState.PreparedFixture;
            }

            if (registrationRequiresRecapture ||
                registrationState == GroundRegistrationState.None ||
                registrationState == GroundRegistrationState.Invalidated)
            {
                Publish("Registration cannot be verified from state alone. Capture the four physical marks again.");
                return false;
            }

            if (registrationState == GroundRegistrationState.CapturedUnverified)
                registrationState = GroundRegistrationState.Verified;
            else if (registrationState == GroundRegistrationState.PreparedFixture)
                RestagePreparedFixture();
            preciseOverlayAllowed = true;
            Publish(registrationState == GroundRegistrationState.PreparedFixture
                ? "Prepared rehearsal alignment acknowledged; this is not physical evidence."
                : "Physical marks verified. Precise guidance may be restored.");
            NotifyClearView(userClearViewLatched, "Use Restore View to leave Clear View.");
            ApplyVisualState();
            return true;
        }

        public void InvalidateRegistration(string reason, bool requiresRecapture)
        {
            EnsureVeil();
            var wasPreparedFixture = registrationState == GroundRegistrationState.PreparedFixture;
            var wasInvalidatedPreparedFixture =
                registrationState == GroundRegistrationState.Invalidated &&
                hasPreparedFixture &&
                !registrationRequiresRecapture;
            if (wasPreparedFixture ||
                registrationState == GroundRegistrationState.Verified ||
                registrationState == GroundRegistrationState.CapturedUnverified ||
                registrationState == GroundRegistrationState.Invalidated)
            {
                registrationState = GroundRegistrationState.Invalidated;
                registrationRequiresRecapture = registrationRequiresRecapture ||
                    (requiresRecapture && !wasPreparedFixture && !wasInvalidatedPreparedFixture);
            }

            preciseOverlayAllowed = false;
            userClearViewLatched = true;
            veil.ClearView(Now);
            returnToMark.ClearMark();
            NotifyClearView(true, reason);
            Publish(string.IsNullOrWhiteSpace(reason)
                ? "Registration invalidated. Assistance hidden."
                : reason);
            ApplyVisualState();
        }

        private void RestagePreparedFixture()
        {
            if (head == null || !hasPreparedFixture) return;
            var forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;
            forward.Normalize();
            var centre =
                head.position +
                forward * PreparedFixtureDistanceMetres +
                Vector3.up * PreparedFixtureVerticalOffsetMetres;
            var orientation = Quaternion.LookRotation(forward, Vector3.up);
            ApplyGround(centre, orientation, preparedFixtureDimensions);
        }

        public void SetViewpointMark()
        {
            if (head == null || GroundTransform == null) return;
            returnToMark.SetMark(GroundTransform, head);
            Publish("Viewpoint mark saved for this ground.");
        }

        public string EvaluateReturnToMark()
        {
            if (head == null || GroundTransform == null) return "Head pose is unavailable.";
            var guidance = returnToMark.Evaluate(GroundTransform, head);
            Publish(guidance);
            return guidance;
        }

        public void ResetToDirectView()
        {
            lucidaEnabled = false;
            obscuraEnabled = false;
            claudeEnabled = false;
            muralEnabled = false;
            activeMuralSection = -1;
            muralSections?.SetActiveSection(-1);
            returnToMark.ClearMark();
            preciseOverlayAllowed = preciseOverlayAllowed && trackingAllowsPreciseOverlay && RegistrationAllowsOverlay;
            nominatedOpacity = 0f;
            veil = new VeilController(0d, 0d, Now);
            if (userClearViewLatched || !preciseOverlayAllowed) veil.ClearView(Now);
            ApplyVisualState();
            NotifyClearView(userClearViewLatched || !preciseOverlayAllowed, "Demo reset preserves Clear View.");
            Publish("Direct view — Demo Mode reset.");
        }

        public CommandResult Execute(AtelierCommand command)
        {
            if (command == null) return CommandResult.Reject("A command is required.");
            EnsureVeil();

            switch (command.Kind)
            {
                case AtelierCommandKind.ClearView:
                    userClearViewLatched = true;
                    NotifyClearView(true, "Explicit Restore View is required.");
                    veil.ClearView(Now);
                    Publish("Clear View — assistance hidden.");
                    break;
                case AtelierCommandKind.RestoreView:
                    if (!preciseOverlayAllowed || !RegistrationAllowsOverlay)
                        return CommandResult.Reject("Verify tracking and registration before restoring the Study.");
                    if (userClearViewLatched && !string.Equals(command.TargetId, "explicit-user", StringComparison.Ordinal))
                        return CommandResult.Reject("Clear View is latched. Use the explicit Restore View control.");
                    userClearViewLatched = false;
                    NotifyClearView(false, "Study restored.");
                    veil.RestoreLastVisible(command.HasDuration ? command.DurationSeconds : fadeDurationSeconds, Now);
                    Publish("Previous visible Study restored.");
                    break;
                case AtelierCommandKind.ShowStudyBegin:
                    if (userClearViewLatched)
                        return CommandResult.Reject("Clear View is latched. Use Restore View first.");
                    if (!preciseOverlayAllowed || !RegistrationAllowsOverlay)
                        return CommandResult.Reject("Show Study is unavailable until alignment is verified.");
                    veil.BeginShowStudy(1d, Now);
                    Publish("Show Study.");
                    break;
                case AtelierCommandKind.ShowStudyEnd:
                    veil.EndShowStudy(command.HasDuration ? command.DurationSeconds : 0.18d, Now);
                    Publish("Returning to the nominated Veil.");
                    break;
                case AtelierCommandKind.PulseStudy:
                    if (userClearViewLatched)
                        return CommandResult.Reject("Clear View is latched. Use Restore View first.");
                    if (!preciseOverlayAllowed || !RegistrationAllowsOverlay)
                        return CommandResult.Reject("Pulse is unavailable until alignment is verified.");
                    veil.Pulse(1d, command.HasDuration ? command.DurationSeconds : pulseDurationSeconds, Now);
                    Publish("Reference pulse.");
                    break;
                case AtelierCommandKind.StartVeil:
                    if (userClearViewLatched)
                        return CommandResult.Reject("Clear View is latched. Use Restore View first.");
                    if (!preciseOverlayAllowed || !RegistrationAllowsOverlay)
                        return CommandResult.Reject("Veil is unavailable until ground registration is verified.");
                    veil.FadeToNominated(
                        command.HasDuration ? command.DurationSeconds : fadeDurationSeconds,
                        Now);
                    Publish("Veil started.");
                    break;
                case AtelierCommandKind.PauseVeil:
                    veil.Pause(Now);
                    Publish("Veil paused.");
                    break;
                case AtelierCommandKind.ResumeVeil:
                    veil.Resume(Now);
                    Publish("Veil resumed.");
                    break;
                case AtelierCommandKind.ReverseVeil:
                    veil.Reverse(Now);
                    Publish("Veil reversed.");
                    break;
                case AtelierCommandKind.SetNominatedOpacity:
                    nominatedOpacity = Mathf.Clamp01((float)command.Value);
                    veil.SetNominatedOpacity(nominatedOpacity);
                    veil.RetargetActiveFade(nominatedOpacity, Now);
                    Publish($"Nominated Veil: {nominatedOpacity:P0}.");
                    break;
                case AtelierCommandKind.SetFadeDuration:
                    fadeDurationSeconds = Mathf.Max(0f, (float)(command.HasDuration
                        ? command.DurationSeconds
                        : command.Value));
                    veil.RetimeActiveFade(fadeDurationSeconds, Now);
                    Publish($"Veil fade/remaining duration: {fadeDurationSeconds:0.0} seconds.");
                    break;
                case AtelierCommandKind.SetPulseDuration:
                    pulseDurationSeconds = Mathf.Max(0f, (float)(command.HasDuration
                        ? command.DurationSeconds
                        : command.Value));
                    Publish($"Study pulse duration: {pulseDurationSeconds:0.0} seconds.");
                    break;
                case AtelierCommandKind.ResetDemo:
                    ResetToDirectView();
                    break;
                case AtelierCommandKind.SetLayerOpacity:
                    SetLayerState(command.TargetId, true, (float)command.Value);
                    break;
                case AtelierCommandKind.ToggleLayer:
                    ToggleLayer(command.TargetId);
                    break;
                case AtelierCommandKind.SelectMuralSection:
                    SetMuralState(true, Mathf.RoundToInt((float)command.Value));
                    break;
                case AtelierCommandKind.ReturnToMark:
                    EvaluateReturnToMark();
                    break;
                default:
                    return CommandResult.Reject($"Command {command.Kind} is not implemented.");
            }

            ApplyVisualState();
            return CommandResult.Accept();
        }

        private void ToggleLayer(string layerId)
        {
            switch ((layerId ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "lucida": SetLayerState("lucida", !lucidaEnabled, lucidaOpacity); break;
                case "obscura": SetLayerState("obscura", !obscuraEnabled, obscuraOpacity); break;
                case "claude": SetLayerState("claude", !claudeEnabled, claudeOpacity); break;
                default: Publish($"Unknown optical layer: {layerId}"); break;
            }
        }

        private void ApplyVisualState()
        {
            if (veil == null) return;
            var veilOpacity = preciseOverlayAllowed && RegistrationAllowsOverlay
                ? (float)veil.Snapshot.EffectiveOpacity
                : 0f;

            var lucida = lucidaEnabled ? lucidaOpacity : 0f;
            var claude = claudeEnabled ? claudeOpacity : 0f;

            var contour = lucidaEnabled ? (claudeEnabled ? 0.55f : 0.2f) * lucida : 0f;
            registeredGround?.SetLucida(lucida, contour);
            registeredGround?.SetClaude(claude, 5, 0.45f, 0.25f, 0f);
            registeredGround?.SetGlobalOpacity(veilOpacity);
            obscuraGuides?.SetOpacity(obscuraEnabled ? obscuraOpacity : 0f, veilOpacity);
            muralSections?.SetOpacity(muralEnabled ? veilOpacity : 0f);
        }

        private void Publish(string message)
        {
            var handler = StatusChanged;
            if (handler != null) handler(message);
        }

        private void NotifyClearView(bool active, string reason)
        {
            var handler = ClearViewChanged;
            if (handler != null) handler(active, reason ?? string.Empty);
        }

        private void EnsureVeil()
        {
            if (veil == null)
                veil = new VeilController(0d, nominatedOpacity, Now);
        }

        private double Now => Time.realtimeSinceStartupAsDouble;

        private void OnDestroy()
        {
            if (ownedDemoTexture != null) Destroy(ownedDemoTexture);
        }
    }
}
