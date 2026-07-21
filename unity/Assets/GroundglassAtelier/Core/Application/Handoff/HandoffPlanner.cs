using System;
using System.Collections.Generic;
using GroundglassAtelier.Core.Domain.Capabilities;
using GroundglassAtelier.Core.Domain.Studies;

namespace GroundglassAtelier.Core.Application.Handoff
{
    public enum HandoffDisposition { Ready, VerifyAlignment, RequiresRegistration, ReferenceOnly, Unavailable }

    public sealed class HandoffPlan
    {
        private readonly string[] _steps;

        public HandoffPlan(HandoffDisposition disposition, string summary, IEnumerable<string> steps, bool mayShowPreciseOverlay)
        {
            Disposition = disposition;
            Summary = summary ?? string.Empty;
            _steps = steps == null ? new string[0] : new List<string>(steps).ToArray();
            MayShowPreciseOverlay = mayShowPreciseOverlay;
        }
        public HandoffDisposition Disposition { get; private set; }
        public string Summary { get; private set; }
        public IReadOnlyList<string> Steps { get { return _steps; } }
        public bool MayShowPreciseOverlay { get; private set; }
    }

    public static class HandoffPlanner
    {
        public static HandoffPlan Plan(
            StudyEnvelope study,
            CapabilityReport receivingInstrument,
            DeviceCalibration localCalibration,
            string currentTrackingSpaceId,
            bool alignmentVerifiedThisSession)
        {
            if (study == null) throw new ArgumentNullException("study");
            if (receivingInstrument == null) throw new ArgumentNullException("receivingInstrument");

            var spatial = receivingInstrument.Get(CapabilityFeature.SpatialRegistration);
            if (spatial.State == CapabilityState.Unavailable)
            {
                return new HandoffPlan(
                    HandoffDisposition.Unavailable,
                    spatial.Reason,
                    new[] { spatial.Fallback },
                    false);
            }
            if (spatial.State == CapabilityState.ReferenceOnly)
            {
                return new HandoffPlan(
                    HandoffDisposition.ReferenceOnly,
                    "Study restored for reference consultation only.",
                    new[] { "Keep spatial overlays hidden.", spatial.Fallback },
                    false);
            }

            var matches = localCalibration != null &&
                          string.Equals(localCalibration.StudyId, study.StudyId, StringComparison.Ordinal) &&
                          string.Equals(localCalibration.InstrumentId, receivingInstrument.InstrumentId, StringComparison.Ordinal) &&
                          string.Equals(localCalibration.TrackingSpaceId, currentTrackingSpaceId ?? string.Empty, StringComparison.Ordinal);
            if (!matches || !localCalibration.IsValidated)
            {
                return new HandoffPlan(
                    HandoffDisposition.RequiresRegistration,
                    "Study restored. Register the ground for this instrument.",
                    new[]
                    {
                        "Keep precise overlays hidden.",
                        "Define or confirm the physical ground.",
                        "Run four-corner Quick Register.",
                        "Confirm alignment before restoring layers."
                    },
                    false);
            }

            if (!alignmentVerifiedThisSession)
            {
                return new HandoffPlan(
                    HandoffDisposition.VerifyAlignment,
                    "A matching local calibration was found; physical verification is still required.",
                    new[] { "Show the ground boundary only.", "Ask the artist to verify the register marks.", "Restore precise layers only after confirmation." },
                    false);
            }

            return new HandoffPlan(
                HandoffDisposition.Ready,
                "Study and local registration are verified for this instrument.",
                new[] { "Restore compatible Study settings.", "Resume at the nominated Veil opacity." },
                true);
        }
    }
}
