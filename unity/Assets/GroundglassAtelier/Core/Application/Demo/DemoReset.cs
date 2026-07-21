using System;
using GroundglassAtelier.Core.Domain.Studies;

namespace GroundglassAtelier.Core.Application.Demo
{
    public sealed class DemoRuntimeState
    {
        public DemoRuntimeState(
            int stepIndex,
            bool paused,
            bool guideSilent,
            bool controllerInputEnabled,
            string activeMuralSection,
            bool passthroughRequested,
            bool clearViewLatched)
        {
            StepIndex = Math.Max(0, stepIndex);
            Paused = paused;
            GuideSilent = guideSilent;
            ControllerInputEnabled = controllerInputEnabled;
            ActiveMuralSection = activeMuralSection ?? string.Empty;
            PassthroughRequested = passthroughRequested;
            ClearViewLatched = clearViewLatched;
        }

        public int StepIndex { get; private set; }
        public bool Paused { get; private set; }
        public bool GuideSilent { get; private set; }
        public bool ControllerInputEnabled { get; private set; }
        public string ActiveMuralSection { get; private set; }
        public bool PassthroughRequested { get; private set; }
        public bool ClearViewLatched { get; private set; }

        public static DemoRuntimeState Baseline()
        {
            return new DemoRuntimeState(0, false, true, true, string.Empty, true, true);
        }
    }

    public sealed class DemoResetResult
    {
        public DemoResetResult(StudyEnvelope workingStudy, DeviceCalibration preservedCalibration, DemoRuntimeState runtime)
        {
            WorkingStudy = workingStudy ?? throw new ArgumentNullException("workingStudy");
            PreservedCalibration = preservedCalibration;
            Runtime = runtime ?? throw new ArgumentNullException("runtime");
        }
        public StudyEnvelope WorkingStudy { get; private set; }
        public DeviceCalibration PreservedCalibration { get; private set; }
        public DemoRuntimeState Runtime { get; private set; }
    }

    public static class DemoResetPlanner
    {
        public static DemoResetResult Reset(StudyEnvelope immutableTemplate, DeviceCalibration calibration)
        {
            if (immutableTemplate == null) throw new ArgumentNullException("immutableTemplate");
            var sourceLayers = immutableTemplate.Study.Layers;
            var resetLayers = new OpticalLayerState[sourceLayers.Count];
            for (var i = 0; i < sourceLayers.Count; i++)
                resetLayers[i] = sourceLayers[i].WithVisibility(false, sourceLayers[i].Opacity);

            var resetState = immutableTemplate.Study.WithLayers(resetLayers);
            var working = new StudyEnvelope(
                immutableTemplate.SchemaVersion,
                immutableTemplate.StudyId,
                immutableTemplate.Revision,
                immutableTemplate.CreatedUtc,
                immutableTemplate.UpdatedUtc,
                resetState);

            var preserve = calibration != null &&
                           calibration.IsValidated &&
                           string.Equals(calibration.StudyId, immutableTemplate.StudyId, StringComparison.Ordinal)
                ? calibration
                : null;
            return new DemoResetResult(working, preserve, DemoRuntimeState.Baseline());
        }
    }
}
