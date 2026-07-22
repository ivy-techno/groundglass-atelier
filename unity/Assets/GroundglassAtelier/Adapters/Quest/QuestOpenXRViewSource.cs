using System;
using GroundglassAtelier.Core.Domain.Capabilities;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Ports.View;
using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Adapters.Quest
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)]
    public sealed class QuestOpenXRViewSource : MonoBehaviour, IViewSource
    {
        private static readonly TrackedSurface[] NoSurfaces = new TrackedSurface[0];

        [SerializeField] private Camera xrCamera;
        [SerializeField] private Transform trackingOrigin;
        [SerializeField, Range(0.05f, 0.09f)] private float fallbackInterPupillaryDistanceMeters = 0.064f;

        private ViewSourceCapabilities _capabilities;
        private ViewSample _latestSample;
        private TrackingStatus _lastPublishedTracking;

        public event Action<ViewSourceCapabilities> CapabilitiesChanged;
        public event Action<TrackingStatus> TrackingChanged;

        public string SourceId { get { return "quest-openxr-wearer-eye"; } }

        public ViewSourceCapabilities Capabilities
        {
            get
            {
                if (_capabilities == null)
                    _capabilities = BuildCapabilities();
                return _capabilities;
            }
        }

        private void Reset()
        {
            xrCamera = GetComponent<Camera>();
            if (xrCamera != null && xrCamera.transform.parent != null)
                trackingOrigin = xrCamera.transform.parent;
        }

        private void Awake()
        {
            if (xrCamera == null)
                xrCamera = GetComponent<Camera>();
            if (trackingOrigin == null && xrCamera != null)
                trackingOrigin = xrCamera.transform.parent;
            _capabilities = BuildCapabilities();
        }

        private void LateUpdate()
        {
            CaptureSample();
        }

        public bool TryGetLatestSample(out ViewSample sample)
        {
            if (_latestSample == null)
                CaptureSample();

            sample = _latestSample;
            return sample != null;
        }

        public void RefreshCapabilities()
        {
            _capabilities = BuildCapabilities();
            var handler = CapabilitiesChanged;
            if (handler != null)
                handler(_capabilities);
        }

        private ViewSourceCapabilities BuildCapabilities()
        {
            return new ViewSourceCapabilities(
                PrototypeCapabilityProfiles.Quest3(DateTimeOffset.UtcNow),
                providesStereoEyes: true,
                providesCameraFrames: false,
                providesSurfaces: false,
                providesControllers: true,
                providesHands: false);
        }

        private void CaptureSample()
        {
            if (xrCamera == null)
            {
                PublishTracking(new TrackingStatus(
                    TrackingState.Unavailable,
                    0d,
                    "No XR camera is assigned to the Quest view source."));
                _latestSample = null;
                return;
            }

            var headPose = UnityGeometryConversions.ToDomain(
                new Pose(xrCamera.transform.position, xrCamera.transform.rotation));
            var tracking = ReadHeadTracking();
            var leftEye = ReadEyeView(Camera.StereoscopicEye.Left, XRNode.LeftEye, headPose, -0.5f);
            var rightEye = ReadEyeView(Camera.StereoscopicEye.Right, XRNode.RightEye, headPose, 0.5f);

            _latestSample = new ViewSample(
                Time.realtimeSinceStartupAsDouble,
                headPose,
                leftEye,
                rightEye,
                tracking,
                ReadController(XRNode.LeftHand),
                ReadController(XRNode.RightHand),
                OptionalPose.Unavailable,
                OptionalPose.Unavailable,
                estimatedCaptureLatencyMs: 0d,
                cameraFrame: null,
                surfaces: NoSurfaces);

            PublishTracking(tracking);
        }

        private TrackingStatus ReadHeadTracking()
        {
            string runtimeName;
            string failureReason;
            if (!OpenXrRuntimeReadiness.TryDescribe(out runtimeName, out failureReason))
                return new TrackingStatus(TrackingState.Initializing, 0d, failureReason);

            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            if (!head.isValid)
                return new TrackingStatus(TrackingState.Initializing, 0.1d, "OpenXR is running but the head device is not ready.");

            if (head.TryGetFeatureValue(CommonUsages.isTracked, out var isTracked) && !isTracked)
                return new TrackingStatus(TrackingState.Lost, 0d, "OpenXR reports that head tracking is lost.");

            var hasTrackingState = head.TryGetFeatureValue(CommonUsages.trackingState, out var state);
            if (!hasTrackingState)
            {
                var hasPosition = head.TryGetFeatureValue(CommonUsages.devicePosition, out _);
                var hasRotation = head.TryGetFeatureValue(CommonUsages.deviceRotation, out _);
                state = (hasPosition ? InputTrackingState.Position : InputTrackingState.None) |
                        (hasRotation ? InputTrackingState.Rotation : InputTrackingState.None);
            }

            if (QuestXrPoseReader.IsFullyTracked(state))
                return new TrackingStatus(TrackingState.Tracking, 1d, "Head position and rotation are tracked.");

            if ((state & (InputTrackingState.Position | InputTrackingState.Rotation)) != 0)
                return new TrackingStatus(TrackingState.Limited, 0.45d, "Head tracking is incomplete; precise overlays are hidden.");

            return new TrackingStatus(TrackingState.Lost, 0d, "No current head pose is available.");
        }

        private EyeView ReadEyeView(
            Camera.StereoscopicEye eye,
            XRNode eyeNode,
            Pose3 headPose,
            float fallbackIpdMultiplier)
        {
            var projectionMatrix = xrCamera.stereoEnabled
                ? xrCamera.GetStereoProjectionMatrix(eye)
                : xrCamera.projectionMatrix;
            var projection = ProjectionToFrustum(projectionMatrix, xrCamera.nearClipPlane, xrCamera.farClipPlane);

            Pose eyeWorldPose;
            InputTrackingState ignoredTrackingState;
            Pose3 eyeFromHead;
            if (QuestXrPoseReader.TryReadWorldPose(eyeNode, trackingOrigin, out eyeWorldPose, out ignoredTrackingState))
            {
                eyeFromHead = Pose3.Compose(headPose.Inverse, UnityGeometryConversions.ToDomain(eyeWorldPose));
            }
            else
            {
                eyeFromHead = new Pose3(
                    new Vec3(fallbackInterPupillaryDistanceMeters * fallbackIpdMultiplier, 0d, 0d),
                    Quat.Identity);
            }

            return new EyeView(eyeFromHead, projection);
        }

        private static FrustumTangents ProjectionToFrustum(Matrix4x4 projection, float near, float far)
        {
            var safeNear = Math.Max(0.001d, near);
            var safeFar = Math.Max(safeNear + 0.001d, far);
            var inverseHorizontalScale = Math.Abs(projection.m00) < 1e-6f ? 1d : 1d / projection.m00;
            var inverseVerticalScale = Math.Abs(projection.m11) < 1e-6f ? 1d : 1d / projection.m11;
            return new FrustumTangents(
                (projection.m02 - 1d) * inverseHorizontalScale,
                (projection.m02 + 1d) * inverseHorizontalScale,
                (projection.m12 + 1d) * inverseVerticalScale,
                (projection.m12 - 1d) * inverseVerticalScale,
                safeNear,
                safeFar);
        }

        private OptionalPose ReadController(XRNode node)
        {
            Pose worldPose;
            InputTrackingState trackingState;
            if (!QuestXrPoseReader.TryReadWorldPose(
                    node,
                    trackingOrigin,
                    InputDeviceCharacteristics.Controller,
                    out worldPose,
                    out trackingState))
            {
                return OptionalPose.Unavailable;
            }

            var confidence = QuestXrPoseReader.IsFullyTracked(trackingState) ? 1d : 0.5d;
            return new OptionalPose(true, UnityGeometryConversions.ToDomain(worldPose), confidence);
        }

        private void PublishTracking(TrackingStatus tracking)
        {
            if (_lastPublishedTracking != null &&
                _lastPublishedTracking.State == tracking.State &&
                Math.Abs(_lastPublishedTracking.Confidence - tracking.Confidence) < 0.01d &&
                string.Equals(_lastPublishedTracking.Reason, tracking.Reason, StringComparison.Ordinal))
            {
                return;
            }

            _lastPublishedTracking = tracking;
            var handler = TrackingChanged;
            if (handler != null)
                handler(tracking);
        }
    }
}
