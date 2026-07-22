using System;
using GroundglassAtelier.Core.Application.Handoff;
using GroundglassAtelier.Core.Domain.Capabilities;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Murals;
using GroundglassAtelier.Core.Domain.Studies;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class MuralCapabilityAndHandoffTests
    {
        [Test]
        public void MuralPointResolvesToB2AndLocalCoordinates()
        {
            var mural = new MuralPlan("cartoon", 1.8d, 1.2d, 3, 2, null);
            Assert.That(mural.TryGetSectionAt(new Vec2(0.9d, 0.9d), out var section), Is.True);
            Assert.That(section.Label, Is.EqualTo("B2"));
            var local = mural.GroundToSectionLocal(new Vec2(0.9d, 0.9d), section);
            Assert.That(local.X, Is.EqualTo(0.5d).Within(1e-9));
            Assert.That(local.Y, Is.EqualTo(0.5d).Within(1e-9));
        }

        [Test]
        public void CapabilityReportExplainsMissingCapabilities()
        {
            var report = PrototypeCapabilityProfiles.DisplayOnlyGlasses(StudyFixtures.Time);
            var spatial = report.Get(CapabilityFeature.SpatialRegistration);
            Assert.That(spatial.State, Is.EqualTo(CapabilityState.ReferenceOnly));
            Assert.That(spatial.Reason, Is.Not.Empty);
            Assert.That(spatial.Fallback, Is.Not.Empty);
            Assert.That(report.Get(CapabilityFeature.CameraFrames).State, Is.EqualTo(CapabilityState.Unavailable));
        }

        [Test]
        public void HandoffNeverRestoresPreciseOverlayBeforePhysicalVerification()
        {
            var study = StudyFixtures.Complete();
            var capability = PrototypeCapabilityProfiles.Quest3(StudyFixtures.Time);
            var calibration = StudyFixtures.Calibration(study.StudyId);
            var plan = HandoffPlanner.Plan(study, capability, calibration, "room-a", false);
            Assert.That(plan.Disposition, Is.EqualTo(HandoffDisposition.VerifyAlignment));
            Assert.That(plan.MayShowPreciseOverlay, Is.False);
            var verified = HandoffPlanner.Plan(study, capability, calibration, "room-a", true);
            Assert.That(verified.Disposition, Is.EqualTo(HandoffDisposition.Ready));
            Assert.That(verified.MayShowPreciseOverlay, Is.True);
        }

        [Test]
        public void HandoffRequiresRegistrationForDifferentTrackingSpace()
        {
            var study = StudyFixtures.Complete();
            var plan = HandoffPlanner.Plan(
                study,
                PrototypeCapabilityProfiles.Quest3(StudyFixtures.Time),
                StudyFixtures.Calibration(study.StudyId),
                "another-room",
                true);
            Assert.That(plan.Disposition, Is.EqualTo(HandoffDisposition.RequiresRegistration));
            Assert.That(plan.MayShowPreciseOverlay, Is.False);
        }

        [Test]
        public void CalibrationCannotBeTrustedWithoutIdentityAndFourValidCorners()
        {
            var invalid = new DeviceCalibration(
                "study_fixture", "meta-quest-3", string.Empty,
                Pose3.Identity, CalibrationState.Valid, 1d, StudyFixtures.Time, new Vec3[0]);
            Assert.That(invalid.IsValidated, Is.False);
            var plan = HandoffPlanner.Plan(
                StudyFixtures.Complete(),
                PrototypeCapabilityProfiles.Quest3(StudyFixtures.Time),
                invalid,
                string.Empty,
                true);
            Assert.That(plan.Disposition, Is.EqualTo(HandoffDisposition.RequiresRegistration));

            var badPose = new DeviceCalibration(
                "study_fixture", "meta-quest-3", "room-a",
                default(Pose3), CalibrationState.Valid, 1d, StudyFixtures.Time,
                new[] { new Vec3(0d,0d,0d), new Vec3(1d,0d,0d), new Vec3(1d,1d,0d), new Vec3(0d,1d,0d) });
            Assert.That(badPose.IsValidated, Is.False);
        }
    }
}
