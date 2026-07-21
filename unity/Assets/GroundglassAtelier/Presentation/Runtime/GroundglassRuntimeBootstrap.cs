using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Demo;
using GroundglassAtelier.Ports.View;
using GroundglassAtelier.Presentation.Rendering;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;

namespace GroundglassAtelier.Presentation.Runtime
{
    /// <summary>
    /// Creates the Stage-0 source rehearsal from an intentionally empty scene.
    /// This keeps the reproducible software path independent of hand-authored scene links.
    /// </summary>
    [DefaultExecutionOrder(-10000)]
    public sealed class GroundglassRuntimeBootstrap : MonoBehaviour
    {
        private static bool bootstrapped;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            bootstrapped = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateRuntime()
        {
            if (bootstrapped) return;
            bootstrapped = true;
            var host = new GameObject("Groundglass Atelier Runtime");
            host.AddComponent<GroundglassRuntimeBootstrap>();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            BuildApplication();
        }

        private void BuildApplication()
        {
            var trackingOriginObject = new GameObject("XR Origin");
            var trackingOrigin = trackingOriginObject.transform;
            trackingOrigin.SetParent(transform, false);
            var xrOrigin = trackingOriginObject.AddComponent<XROrigin>();
            var trackingOriginBootstrap = trackingOriginObject.AddComponent<QuestTrackingOriginBootstrap>();

            var cameraOffsetObject = new GameObject("Camera Offset");
            var cameraOffset = cameraOffsetObject.transform;
            cameraOffset.SetParent(trackingOrigin, false);

            var sessionObject = new GameObject("AR Session");
            sessionObject.transform.SetParent(transform, false);
            sessionObject.AddComponent<ARSession>();

            var cameraObject = new GameObject("XR Camera");
            cameraObject.transform.SetParent(cameraOffset, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.04f;
            camera.farClipPlane = 40f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GroundglassTheme.Slate * 0.34f;
            camera.stereoTargetEye = StereoTargetEyeMask.Both;
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<QuestHeadPoseDriver>();

            xrOrigin.Origin = trackingOriginObject;
            xrOrigin.CameraFloorOffsetObject = cameraOffsetObject;
            xrOrigin.Camera = camera;
            xrOrigin.CameraYOffset = 0f;
            xrOrigin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Floor;

            var viewSource = cameraObject.AddComponent<QuestOpenXRViewSource>();
            var cameraManager = cameraObject.AddComponent<ARCameraManager>();
            var cameraBackground = cameraObject.AddComponent<ARCameraBackground>();
            cameraBackground.enabled = false;
            cameraManager.enabled = false;
            cameraObject.AddComponent<QuestCompositorPassthroughDriver>();
            var passthrough = cameraObject.AddComponent<QuestPassthroughService>();

            var groundRoot = new GameObject("Registered Ground").transform;
            groundRoot.SetParent(transform, false);
            var rasterObject = new GameObject("Pinned Optical Reference");
            rasterObject.transform.SetParent(groundRoot, false);
            var registeredGround = rasterObject.AddComponent<RegisteredGroundVisual>();

            var guideObject = new GameObject("Obscura Guides");
            guideObject.transform.SetParent(groundRoot, false);
            var guides = guideObject.AddComponent<ObscuraGuideVisual>();

            var muralObject = new GameObject("Mural Sections");
            muralObject.transform.SetParent(groundRoot, false);
            var mural = muralObject.AddComponent<MuralSectionVisual>();

            var app = gameObject.AddComponent<GroundglassAppController>();
            app.Initialize(registeredGround, guides, mural, cameraObject.transform);
            app.SetPreparedGround(
                new Vector3(0f, 1.55f, 1.45f),
                Quaternion.identity,
                new Vector2(0.42f, 0.594f));
            var bundledReference = Resources.Load<Texture2D>("GroundglassAtelier/DemoReference");
            Texture referenceTexture;
            if (bundledReference != null)
            {
                referenceTexture = bundledReference;
                app.LoadDemoReference(
                    bundledReference,
                    false,
                    "Owner landscape / National Park — Frozen reference",
                    0);
            }
            else
            {
                referenceTexture = NeutralReferenceFactory.CreateCalibrationFixture();
                app.LoadDemoReference(
                    referenceTexture,
                    true,
                    "neutral calibration reference — rights-cleared artist asset pending");
            }

            var safety = cameraObject.AddComponent<QuestTrackingSafetyMonitor>();
            safety.Initialize(viewSource, app);
            if (Application.isEditor)
            {
                // Desktop Play Mode has no OpenXR device; keep command delegation
                // available without simulating a hardware tracking failure.
                safety.enabled = false;
                app.SetTrackingSafety(true, "Desktop rehearsal pose; not device tracking evidence.");
                app.ConfirmRegistrationAfterTracking();
            }
            else
            {
                viewSource.TrackingChanged += tracking =>
                    app.SetTrackingSafety(tracking.AllowsPreciseOverlay, tracking.Reason);
            }

            var registrationSafety = gameObject.AddComponent<QuestRegistrationSafetyBridge>();
            registrationSafety.Initialize(app, trackingOriginBootstrap);

            var onlineGuide = gameObject.AddComponent<GroundglassAtelier.Presentation.Guidance.OnlineAtelierGuideClient>();
            onlineGuide.ConfigureFromResources();
            var demo = gameObject.AddComponent<DemoDirector>();
            demo.Initialize(app, onlineGuide, safety);

            var statusObject = new GameObject("Quiet Status View");
            statusObject.transform.SetParent(transform, false);
            var status = statusObject.AddComponent<MinimalStatusView>();
            status.Initialize(cameraObject.transform, app, demo, passthrough);

            var groundCapture = gameObject.AddComponent<FourCornerCaptureController>();
            groundCapture.Initialize(app, viewSource, status);

            var studyPlacement = gameObject.AddComponent<StudyPlacementRuntimeController>();
            studyPlacement.Initialize(
                app,
                registeredGround,
                status,
                referenceTexture.width,
                referenceTexture.height);

            var chooser = gameObject.AddComponent<InstrumentChooser>();
            chooser.Initialize(app, safety, status, groundCapture, studyPlacement);

            var controls = gameObject.AddComponent<QuestDemoControls>();
            controls.Initialize(app, demo, chooser, status, safety, groundCapture, studyPlacement);

            passthrough.StatusChanged += passthroughStatus =>
            {
                if (passthroughStatus.State == PassthroughState.Unavailable)
                    status.ShowStatus("Passthrough unavailable here; desktop demo background is active.");
            };
        }
    }
}
