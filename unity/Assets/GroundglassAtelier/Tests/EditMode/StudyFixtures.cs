using System;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Murals;
using GroundglassAtelier.Core.Domain.Studies;
using GroundglassAtelier.Core.Domain.Veil;

namespace GroundglassAtelier.Tests.EditMode
{
    internal static class StudyFixtures
    {
        public static readonly DateTimeOffset Time = new DateTimeOffset(2026, 7, 19, 12, 0, 0, TimeSpan.Zero);

        public static StudyEnvelope Complete(string id = "study_fixture")
        {
            var crop = new NormalizedRect(0.1d, 0.2d, 0.8d, 0.6d);
            var mapping = RegistrationMath.CreateAffineReferenceToGround(crop, new Vec2(0.9d, 0.6d), new Vec2(1.8d, 1.2d), 0d, false);
            var registration = new CompositionRegistration(
                crop,
                mapping,
                new Vec2(0.9d, 0.6d),
                new Vec2(1.8d, 1.2d),
                0d,
                false,
                new[] { new RegistrationLandmark("centre", new Vec2(0.5d, 0.5d), new Vec2(0.9d, 0.6d)) });
            var state = new StudyState(
                "Competition Study",
                new ReferenceDefinition("demo-reference", "sha256-demo", ReferenceSourceKind.Frozen, 1600, 1000, crop, 0.45d, 55d, true),
                new GroundDefinition(GroundKind.Mural, "Prepared wall", 1.8d, 1.2d),
                registration,
                new[]
                {
                    OpticalLayerState.LucidaDefault().WithVisibility(true, 0.28d),
                    OpticalLayerState.ObscuraDefault(),
                    OpticalLayerState.ClaudeDefault().WithVisibility(true, 0.35d)
                },
                new VeilPreferences(0d, 10d, 2d, 1d),
                new MuralPlan("demo-reference", 1.8d, 1.2d, 3, 2, new[]
                {
                    new Vec2(0d,0d), new Vec2(1.8d,0d), new Vec2(1.8d,1.2d), new Vec2(0d,1.2d)
                }),
                new[] { new StudyNote("note-1", "Check the horizon against the prepared mark.", Time) },
                new[] { new GuideObservation("guide-1", "relationships", "Compare the two large value masses.", true, Time) });
            return new StudyEnvelope(StudyEnvelope.CurrentSchemaVersion, id, 4L, Time, Time.AddMinutes(3), state);
        }

        public static DeviceCalibration Calibration(string studyId, string instrumentId = "meta-quest-3", string trackingSpace = "room-a", CalibrationState state = CalibrationState.Valid, double confidence = 0.95d)
        {
            return new DeviceCalibration(
                studyId,
                instrumentId,
                trackingSpace,
                new Pose3(new Vec3(1d, 2d, 3d), Quat.FromAxisAngle(new Vec3(0d, 1d, 0d), 0.25d)),
                state,
                confidence,
                Time,
                new[] { new Vec3(0d,0d,0d), new Vec3(1.8d,0d,0d), new Vec3(1.8d,1.2d,0d), new Vec3(0d,1.2d,0d) });
        }
    }
}
