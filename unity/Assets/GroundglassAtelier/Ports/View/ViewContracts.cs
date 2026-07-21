using System;
using System.Collections.Generic;
using GroundglassAtelier.Core.Domain.Capabilities;
using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Ports.View
{
    public enum TrackingState { Initializing, Tracking, Limited, Lost, Unavailable }

    [Serializable]
    public sealed class TrackingStatus
    {
        public TrackingStatus(TrackingState state, double confidence, string reason)
        {
            State = state;
            Confidence = Numeric.Clamp01(confidence);
            Reason = reason ?? string.Empty;
        }
        public TrackingState State { get; private set; }
        public double Confidence { get; private set; }
        public string Reason { get; private set; }
        public bool AllowsPreciseOverlay { get { return State == TrackingState.Tracking && Confidence >= 0.7d; } }
    }

    [Serializable]
    public struct FrustumTangents
    {
        public readonly double Left;
        public readonly double Right;
        public readonly double Up;
        public readonly double Down;
        public readonly double Near;
        public readonly double Far;

        public FrustumTangents(double left, double right, double up, double down, double near, double far)
        {
            Numeric.RequireFinite(left, "left"); Numeric.RequireFinite(right, "right");
            Numeric.RequireFinite(up, "up"); Numeric.RequireFinite(down, "down");
            Numeric.RequireFinite(near, "near"); Numeric.RequireFinite(far, "far");
            if (near <= 0d || far <= near) throw new ArgumentOutOfRangeException("Projection distances are invalid.");
            Left = left; Right = right; Up = up; Down = down; Near = near; Far = far;
        }
    }

    [Serializable]
    public struct EyeView
    {
        public readonly Pose3 EyeFromHead;
        public readonly FrustumTangents Projection;

        public EyeView(Pose3 eyeFromHead, FrustumTangents projection)
        {
            EyeFromHead = eyeFromHead;
            Projection = projection;
        }
    }

    [Serializable]
    public struct OptionalPose
    {
        public readonly bool IsAvailable;
        public readonly Pose3 Pose;
        public readonly double Confidence;

        public OptionalPose(bool isAvailable, Pose3 pose, double confidence)
        {
            IsAvailable = isAvailable;
            Pose = pose;
            Confidence = Numeric.Clamp01(confidence);
        }
        public static OptionalPose Unavailable { get { return new OptionalPose(false, Pose3.Identity, 0d); } }
    }

    [Serializable]
    public sealed class TrackedSurface
    {
        public TrackedSurface(string id, Pose3 pose, Vec2 extentsMeters, double confidence)
        {
            Id = id ?? string.Empty;
            Pose = pose;
            ExtentsMeters = extentsMeters;
            Confidence = Numeric.Clamp01(confidence);
        }
        public string Id { get; private set; }
        public Pose3 Pose { get; private set; }
        public Vec2 ExtentsMeters { get; private set; }
        public double Confidence { get; private set; }
    }

    public interface ICameraFrameHandle : IDisposable
    {
        long FrameId { get; }
        int Width { get; }
        int Height { get; }
        string PixelFormat { get; }
        object NativeHandle { get; }
    }

    [Serializable]
    public sealed class ViewSourceCapabilities
    {
        public ViewSourceCapabilities(
            CapabilityReport report,
            bool providesStereoEyes,
            bool providesCameraFrames,
            bool providesSurfaces,
            bool providesControllers,
            bool providesHands)
        {
            Report = report ?? throw new ArgumentNullException("report");
            ProvidesStereoEyes = providesStereoEyes;
            ProvidesCameraFrames = providesCameraFrames;
            ProvidesSurfaces = providesSurfaces;
            ProvidesControllers = providesControllers;
            ProvidesHands = providesHands;
        }
        public CapabilityReport Report { get; private set; }
        public bool ProvidesStereoEyes { get; private set; }
        public bool ProvidesCameraFrames { get; private set; }
        public bool ProvidesSurfaces { get; private set; }
        public bool ProvidesControllers { get; private set; }
        public bool ProvidesHands { get; private set; }
    }

    public sealed class ViewSample
    {
        private readonly TrackedSurface[] _surfaces;

        public ViewSample(
            double timestampSeconds,
            Pose3 headPose,
            EyeView leftEye,
            EyeView rightEye,
            TrackingStatus tracking,
            OptionalPose leftController,
            OptionalPose rightController,
            OptionalPose leftHand,
            OptionalPose rightHand,
            double estimatedCaptureLatencyMs,
            ICameraFrameHandle cameraFrame,
            IEnumerable<TrackedSurface> surfaces)
        {
            Numeric.RequireFinite(timestampSeconds, "timestampSeconds");
            Numeric.RequireFinite(estimatedCaptureLatencyMs, "estimatedCaptureLatencyMs");
            if (timestampSeconds < 0d) throw new ArgumentOutOfRangeException("timestampSeconds");
            TimestampSeconds = timestampSeconds;
            HeadPose = headPose;
            LeftEye = leftEye;
            RightEye = rightEye;
            Tracking = tracking ?? throw new ArgumentNullException("tracking");
            LeftController = leftController;
            RightController = rightController;
            LeftHand = leftHand;
            RightHand = rightHand;
            EstimatedCaptureLatencyMs = Math.Max(0d, estimatedCaptureLatencyMs);
            CameraFrame = cameraFrame;
            _surfaces = surfaces == null ? new TrackedSurface[0] : new List<TrackedSurface>(surfaces).ToArray();
        }

        public double TimestampSeconds { get; private set; }
        public Pose3 HeadPose { get; private set; }
        public EyeView LeftEye { get; private set; }
        public EyeView RightEye { get; private set; }
        public TrackingStatus Tracking { get; private set; }
        public OptionalPose LeftController { get; private set; }
        public OptionalPose RightController { get; private set; }
        public OptionalPose LeftHand { get; private set; }
        public OptionalPose RightHand { get; private set; }
        public double EstimatedCaptureLatencyMs { get; private set; }
        public ICameraFrameHandle CameraFrame { get; private set; }
        public IReadOnlyList<TrackedSurface> Surfaces { get { return _surfaces; } }
    }

    public interface IViewSource
    {
        string SourceId { get; }
        ViewSourceCapabilities Capabilities { get; }
        bool TryGetLatestSample(out ViewSample sample);
        event Action<ViewSourceCapabilities> CapabilitiesChanged;
        event Action<TrackingStatus> TrackingChanged;
    }

    public enum PassthroughState { Unavailable, Disabled, Enabling, Enabled, Faulted }

    [Serializable]
    public sealed class PassthroughStatus
    {
        public PassthroughStatus(PassthroughState state, string reason)
        {
            State = state;
            Reason = reason ?? string.Empty;
        }
        public PassthroughState State { get; private set; }
        public string Reason { get; private set; }
        public bool IsEnvironmentVisible { get { return State == PassthroughState.Enabled; } }
    }

    public interface IPassthroughService
    {
        PassthroughStatus Status { get; }
        bool TrySetEnabled(bool enabled, out string failureReason);
        event Action<PassthroughStatus> StatusChanged;
    }
}
