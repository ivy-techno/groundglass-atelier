using System;
using System.Collections.Generic;

namespace GroundglassAtelier.Core.Domain.Capabilities
{
    public enum CapabilityFeature
    {
        Passthrough,
        HeadPose,
        EyeProjection,
        PositionalTracking,
        Controllers,
        HandTracking,
        CameraFrames,
        SurfaceDetection,
        Depth,
        PersistentAnchors,
        SpatialRegistration,
        StudyPersistence,
        NetworkGuide,
        CrossDeviceHandoff
    }

    public enum CapabilityState { Full, Assisted, ReferenceOnly, Unavailable }
    public enum CapabilityEvidence { Planned, Implemented, DeviceTested, DemoAccepted }
    public enum InstrumentKind { MetaQuest3, IPhone, SpatialGlasses, DisplayOnlyGlasses, DirectWork, Unknown }

    [Serializable]
    public sealed class CapabilityResult
    {
        public CapabilityResult(
            CapabilityFeature feature,
            CapabilityState state,
            string reason,
            string fallback,
            DateTimeOffset lastCheckedUtc,
            CapabilityEvidence evidence = CapabilityEvidence.Planned)
        {
            Feature = feature;
            State = state;
            Reason = reason ?? string.Empty;
            Fallback = fallback ?? string.Empty;
            LastCheckedUtc = lastCheckedUtc;
            Evidence = evidence;
        }

        public CapabilityFeature Feature { get; private set; }
        public CapabilityState State { get; private set; }
        public string Reason { get; private set; }
        public string Fallback { get; private set; }
        public DateTimeOffset LastCheckedUtc { get; private set; }
        public CapabilityEvidence Evidence { get; private set; }
        public bool IsUsable { get { return State != CapabilityState.Unavailable; } }
        public bool SupportsSpatialPrecision { get { return State == CapabilityState.Full || State == CapabilityState.Assisted; } }
    }

    [Serializable]
    public sealed class CapabilityReport
    {
        private readonly CapabilityResult[] _results;

        public CapabilityReport(string instrumentId, InstrumentKind instrumentKind, IEnumerable<CapabilityResult> results)
        {
            if (string.IsNullOrWhiteSpace(instrumentId)) throw new ArgumentException("An instrument id is required.", "instrumentId");
            InstrumentId = instrumentId;
            InstrumentKind = instrumentKind;
            _results = results == null ? new CapabilityResult[0] : new List<CapabilityResult>(results).ToArray();
        }

        public string InstrumentId { get; private set; }
        public InstrumentKind InstrumentKind { get; private set; }
        public IReadOnlyList<CapabilityResult> Results { get { return _results; } }

        public CapabilityResult Get(CapabilityFeature feature)
        {
            for (var i = 0; i < _results.Length; i++)
                if (_results[i].Feature == feature) return _results[i];
            return new CapabilityResult(feature, CapabilityState.Unavailable, "This instrument has not reported the capability.", "Choose another instrument or continue without this feature.", DateTimeOffset.MinValue);
        }
    }

    public static class PrototypeCapabilityProfiles
    {
        public static CapabilityReport Quest3(DateTimeOffset checkedUtc)
        {
            return new CapabilityReport("meta-quest-3", InstrumentKind.MetaQuest3, new[]
            {
                Assisted(CapabilityFeature.Passthrough, "The compositor adapter is implemented; current PassthroughStatus must still prove visibility.", "Use the clearly labelled desktop/demo background when unavailable.", checkedUtc),
                Full(CapabilityFeature.HeadPose, "Six-degree-of-freedom head tracking is available.", checkedUtc),
                Full(CapabilityFeature.EyeProjection, "Per-eye projections are supplied by OpenXR.", checkedUtc),
                Full(CapabilityFeature.PositionalTracking, "Room-scale positional tracking is available.", checkedUtc),
                Full(CapabilityFeature.Controllers, "Tracked controllers are the reliable baseline input.", checkedUtc),
                Assisted(CapabilityFeature.HandTracking, "Hand tracking is optional and may be lost near the work surface.", "Use controllers.", checkedUtc),
                new CapabilityResult(CapabilityFeature.CameraFrames, CapabilityState.Unavailable, "Raw camera acquisition is deliberately disabled in the baseline.", "Use a frozen or imported reference over compositor passthrough.", checkedUtc),
                new CapabilityResult(CapabilityFeature.SurfaceDetection, CapabilityState.Unavailable, "No automatic surface provider is wired in the competition source.", "Use the controller-tip four-corner capture flow; physical acceptance is pending.", checkedUtc, CapabilityEvidence.Implemented),
                new CapabilityResult(CapabilityFeature.Depth, CapabilityState.Unavailable, "Production depth occlusion is deferred and is not required for Clear View.", "Use restrained lines and low raster opacity.", checkedUtc),
                new CapabilityResult(CapabilityFeature.PersistentAnchors, CapabilityState.Unavailable, "No persistent-anchor adapter is implemented.", "Re-register the ground in each session.", checkedUtc, CapabilityEvidence.Implemented),
                Assisted(CapabilityFeature.SpatialRegistration, "Controller-tip capture, rectangular solving, and verification are source-wired; the flow still requires Unity and device acceptance.", "Use the prepared demo fixture until physical capture passes Stage 0.", checkedUtc),
                new CapabilityResult(CapabilityFeature.StudyPersistence, CapabilityState.Unavailable, "The codec and atomic repository are implemented but not yet wired into the runtime UI.", "Use the in-memory Demo Study for this source build.", checkedUtc, CapabilityEvidence.Implemented),
                Assisted(CapabilityFeature.NetworkGuide, "The online guide depends on network and explicit invocation.", "Use the labelled local observational fallback.", checkedUtc),
                new CapabilityResult(CapabilityFeature.CrossDeviceHandoff, CapabilityState.Unavailable, "Network handoff is not implemented in this prototype.", "Save the Study and register it independently on the receiving instrument.", checkedUtc)
            });
        }

        public static CapabilityReport PlannedIPhone(DateTimeOffset checkedUtc)
        {
            return new CapabilityReport("planned-iphone", InstrumentKind.IPhone, new[]
            {
                new CapabilityResult(CapabilityFeature.SpatialRegistration, CapabilityState.Assisted, "A future companion can check references but has different eye/camera geometry.", "Register the ground manually on the active instrument.", checkedUtc),
                new CapabilityResult(CapabilityFeature.CrossDeviceHandoff, CapabilityState.Unavailable, "The iPhone companion is planned, not implemented.", "Continue on Quest or direct work.", checkedUtc)
            });
        }

        public static CapabilityReport DisplayOnlyGlasses(DateTimeOffset checkedUtc)
        {
            return new CapabilityReport("display-only-glasses", InstrumentKind.DisplayOnlyGlasses, new[]
            {
                new CapabilityResult(CapabilityFeature.SpatialRegistration, CapabilityState.ReferenceOnly, "The display lacks positional registration at the wearer's eyes.", "Use it only to consult the reference.", checkedUtc),
                new CapabilityResult(CapabilityFeature.PositionalTracking, CapabilityState.Unavailable, "No verified positional tracking is available.", "Use Quest for spatial registration.", checkedUtc)
            });
        }

        public static CapabilityReport PlannedSpatialGlasses(DateTimeOffset checkedUtc)
        {
            return new CapabilityReport("planned-spatial-glasses", InstrumentKind.SpatialGlasses, new[]
            {
                new CapabilityResult(CapabilityFeature.CameraFrames, CapabilityState.Unavailable, "Camera access has not been verified on a supported glasses model.", "Use Quest or consult the Study as a reference.", checkedUtc),
                new CapabilityResult(CapabilityFeature.PositionalTracking, CapabilityState.Unavailable, "Wearer-eye positional tracking and calibration have not been physically tested.", "Use Quest for spatial registration.", checkedUtc),
                new CapabilityResult(CapabilityFeature.SpatialRegistration, CapabilityState.Unavailable, "Spatial glasses support is planned and capability dependent.", "Use display-only Reference mode if available.", checkedUtc)
            });
        }

        public static CapabilityReport DirectWork(DateTimeOffset checkedUtc)
        {
            return new CapabilityReport("direct-work", InstrumentKind.DirectWork, new[]
            {
                new CapabilityResult(CapabilityFeature.SpatialRegistration, CapabilityState.Unavailable, "Direct work has no active overlay.", "The Study remains preserved for later use with another instrument.", checkedUtc),
                Full(CapabilityFeature.StudyPersistence, "The Study can remain saved while all assistance is absent.", checkedUtc)
            });
        }

        private static CapabilityResult Full(CapabilityFeature feature, string reason, DateTimeOffset checkedUtc)
        {
            return new CapabilityResult(feature, CapabilityState.Full, reason, string.Empty, checkedUtc, CapabilityEvidence.Implemented);
        }

        private static CapabilityResult Assisted(CapabilityFeature feature, string reason, string fallback, DateTimeOffset checkedUtc)
        {
            return new CapabilityResult(feature, CapabilityState.Assisted, reason, fallback, checkedUtc, CapabilityEvidence.Implemented);
        }
    }
}
