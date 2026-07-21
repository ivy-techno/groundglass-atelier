using System;
using System.IO;
using GroundglassAtelier.Adapters.Persistence;
using GroundglassAtelier.Core.Application.Demo;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Murals;
using GroundglassAtelier.Core.Domain.Studies;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class DemoAndPersistenceTests
    {
        [Test]
        public void DemoResetIsIdempotentAndPreservesOnlyValidatedMatchingCalibration()
        {
            var template = StudyFixtures.Complete();
            var calibration = StudyFixtures.Calibration(template.StudyId);
            var first = DemoResetPlanner.Reset(template, calibration);
            var second = DemoResetPlanner.Reset(first.WorkingStudy, first.PreservedCalibration);
            Assert.That(first.WorkingStudy.Study.Layers.Count, Is.EqualTo(second.WorkingStudy.Study.Layers.Count));
            for (var i = 0; i < second.WorkingStudy.Study.Layers.Count; i++)
                Assert.That(second.WorkingStudy.Study.Layers[i].Enabled, Is.False);
            Assert.That(second.Runtime.ClearViewLatched, Is.True);
            Assert.That(second.Runtime.PassthroughRequested, Is.True);
            Assert.That(second.PreservedCalibration, Is.SameAs(calibration));

            var wrongStudy = StudyFixtures.Calibration("other-study");
            Assert.That(DemoResetPlanner.Reset(template, wrongStudy).PreservedCalibration, Is.Null);
        }

        [Test]
        public void UnityJsonCodecRoundTripsCompleteStudy()
        {
            var source = StudyFixtures.Complete();
            var codec = new UnityJsonStudyCodec();
            var json = codec.Serialize(source);
            StringAssert.DoesNotContain("\"valueSteps\": 0", json);
            var restored = codec.Deserialize(json);
            Assert.That(restored.StudyId, Is.EqualTo(source.StudyId));
            Assert.That(restored.Revision, Is.EqualTo(4L));
            Assert.That(restored.Study.Reference.AssetId, Is.EqualTo("demo-reference"));
            Assert.That(restored.Study.Layers.Count, Is.EqualTo(3));
            Assert.That(restored.Study.Layers[0].Lucida, Is.Not.Null);
            Assert.That(restored.Study.Layers[0].Obscura, Is.Null);
            Assert.That(restored.Study.Layers[0].Claude, Is.Null);
            Assert.That(restored.Study.Layers[1].Lucida, Is.Null);
            Assert.That(restored.Study.Layers[1].Obscura, Is.Not.Null);
            Assert.That(restored.Study.Layers[1].Claude, Is.Null);
            Assert.That(restored.Study.Layers[2].Lucida, Is.Null);
            Assert.That(restored.Study.Layers[2].Obscura, Is.Null);
            Assert.That(restored.Study.Layers[2].Claude.ValueSteps, Is.EqualTo(5));
            Assert.That(restored.Study.Mural.GetSectionBounds(new MuralSectionCoordinate(1, 1)).Width, Is.EqualTo(0.6d).Within(1e-9));
            Assert.That(restored.Study.Notes[0].Text, Is.EqualTo(source.Study.Notes[0].Text));
            Assert.That(restored.Study.GuideHistory[0].LocalFallback, Is.True);
            var mapped = restored.Study.Registration.MapReferenceUvToGround(new Vec2(0.5d, 0.5d));
            Assert.That(mapped.X, Is.EqualTo(0.9d).Within(1e-8));
            Assert.That(mapped.Y, Is.EqualTo(0.6d).Within(1e-8));
        }

        [Test]
        public void AtomicRepositoryWritesAndLoadsCurrentStudy()
        {
            var root = Path.Combine(Path.GetTempPath(), "groundglass-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                var repository = new AtomicStudyFileRepository(root, new UnityJsonStudyCodec());
                var study = StudyFixtures.Complete();
                repository.Save(study);
                Assert.That(repository.Exists(study.StudyId), Is.True);
                Assert.That(repository.Load(study.StudyId).Study.Title, Is.EqualTo("Competition Study"));
                Assert.That(Directory.GetFiles(root, "*.tmp").Length, Is.Zero);
                Assert.That(repository.Delete(study.StudyId), Is.True);
                Assert.That(repository.Exists(study.StudyId), Is.False);
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void RepositoryRejectsIdsThatCouldEscapeStorageRoot()
        {
            var root = Path.Combine(Path.GetTempPath(), "groundglass-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                var original = StudyFixtures.Complete();
                var unsafeStudy = new StudyEnvelope(original.SchemaVersion, "../escape", original.Revision, original.CreatedUtc, original.UpdatedUtc, original.Study);
                var repository = new AtomicStudyFileRepository(root, new UnityJsonStudyCodec());
                Assert.Throws<ArgumentException>(() => repository.Save(unsafeStudy));
            }
            finally
            {
                if (Directory.Exists(root)) Directory.Delete(root, true);
            }
        }

        [Test]
        public void CalibrationJsonRoundTripsDeviceLocalTransform()
        {
            var source = StudyFixtures.Calibration("study_fixture");
            var codec = new UnityJsonCalibrationCodec();
            var restored = codec.Deserialize(codec.Serialize(source));
            Assert.That(restored.StudyId, Is.EqualTo(source.StudyId));
            Assert.That(restored.InstrumentId, Is.EqualTo(source.InstrumentId));
            Assert.That(restored.GroundToTracking.Position.X, Is.EqualTo(1d).Within(1e-9));
            Assert.That(restored.MeasuredCorners.Count, Is.EqualTo(4));
            Assert.That(restored.IsValidated, Is.True);
        }
    }
}
