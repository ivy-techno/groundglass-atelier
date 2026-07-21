using System;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Studies;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class StudyPlacementTests
    {
        private static readonly Rect2 A2Portrait = new Rect2(0d, 0d, 0.42d, 0.594d);

        [Test]
        public void LandscapeStudyFitsEntirelyWithinPortraitGround()
        {
            var placement = StudyPlacement.CreateFitted(7360, 4912, A2Portrait);

            Assert.That(placement.AspectRatio, Is.EqualTo(7360d / 4912d).Within(1e-9));
            Assert.That(placement.Size.X, Is.EqualTo(0.42d * 0.84d).Within(1e-9));
            Assert.That(placement.Size.Y, Is.EqualTo(placement.Size.X / placement.AspectRatio).Within(1e-9));
            Assert.That(placement.AxisAlignedBounds.X, Is.GreaterThanOrEqualTo(A2Portrait.X));
            Assert.That(placement.AxisAlignedBounds.Y, Is.GreaterThanOrEqualTo(A2Portrait.Y));
            Assert.That(placement.AxisAlignedBounds.Max.X, Is.LessThanOrEqualTo(A2Portrait.Max.X));
            Assert.That(placement.AxisAlignedBounds.Max.Y, Is.LessThanOrEqualTo(A2Portrait.Max.Y));
        }

        [Test]
        public void MoveScaleAndRotatePreserveAspectRatio()
        {
            var original = StudyPlacement.CreateFitted(7360, 4912, A2Portrait);
            var edited = original
                .MoveBy(new Vec2(0.02d, -0.03d))
                .ScaleBy(1.25d)
                .RotateBy(15d);

            Assert.That(edited.Center.X, Is.EqualTo(original.Center.X + 0.02d).Within(1e-9));
            Assert.That(edited.Center.Y, Is.EqualTo(original.Center.Y - 0.03d).Within(1e-9));
            Assert.That(edited.UniformScale, Is.EqualTo(1.25d).Within(1e-9));
            Assert.That(edited.RotationDegrees, Is.EqualTo(15d).Within(1e-9));
            Assert.That(edited.Size.X / edited.Size.Y, Is.EqualTo(original.AspectRatio).Within(1e-9));
        }

        [Test]
        public void FixedPlacementRejectsAccidentalMovementUntilReopened()
        {
            var fixedPlacement = StudyPlacement.CreateFitted(7360, 4912, A2Portrait).FixPosition();
            Assert.That(fixedPlacement.IsFixed, Is.True);
            Assert.Throws<InvalidOperationException>(() => fixedPlacement.MoveBy(new Vec2(0.01d, 0d)));
            Assert.Throws<InvalidOperationException>(() => fixedPlacement.ScaleBy(1.1d));
            Assert.Throws<InvalidOperationException>(() => fixedPlacement.RotateBy(1d));

            var revised = fixedPlacement.Reopen().MoveBy(new Vec2(0.01d, 0d)).FixPosition();
            Assert.That(revised.IsFixed, Is.True);
            Assert.That(revised.Center.X, Is.EqualTo(fixedPlacement.Center.X + 0.01d).Within(1e-9));
        }

        [Test]
        public void BeginAgainRestoresFittedPlacement()
        {
            var original = StudyPlacement.CreateFitted(7360, 4912, A2Portrait);
            var reset = original
                .MoveBy(new Vec2(0.8d, 0.4d))
                .ScaleBy(2d)
                .RotateBy(95d)
                .FixPosition()
                .BeginAgain();

            Assert.That(reset.State, Is.EqualTo(StudyPlacementState.Editable));
            Assert.That(reset.Center, Is.EqualTo(original.Center));
            Assert.That(reset.UniformScale, Is.EqualTo(1d));
            Assert.That(reset.RotationDegrees, Is.EqualTo(0d));
        }

        [Test]
        public void PlacementOutsideWorkingAreaCanBeRecovered()
        {
            var original = StudyPlacement.CreateFitted(7360, 4912, A2Portrait);
            var lost = original.MoveBy(new Vec2(4d, 0d)).FixPosition();
            Assert.That(lost.NeedsRecovery(A2Portrait), Is.True);

            var recovered = lost.ReturnToWorkingArea();
            Assert.That(recovered.NeedsRecovery(A2Portrait), Is.False);
            Assert.That(recovered.Center, Is.EqualTo(A2Portrait.Center));
            Assert.That(recovered.IsFixed, Is.False);
        }

        [Test]
        public void RotationIsNormalizedAndScaleHasSafeLimits()
        {
            var placement = StudyPlacement.CreateFitted(7360, 4912, A2Portrait)
                .RotateBy(540d)
                .ScaleBy(100d);
            Assert.That(placement.RotationDegrees, Is.EqualTo(-180d));
            Assert.That(placement.UniformScale, Is.EqualTo(StudyPlacement.MaximumScale));

            var minimum = placement.ScaleBy(0.00001d);
            Assert.That(minimum.UniformScale, Is.EqualTo(StudyPlacement.MinimumScale));
        }
    }
}
