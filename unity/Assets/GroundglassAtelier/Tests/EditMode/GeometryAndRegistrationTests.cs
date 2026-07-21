using System;
using GroundglassAtelier.Core.Domain.Geometry;
using GroundglassAtelier.Core.Domain.Studies;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class GeometryAndRegistrationTests
    {
        [Test]
        public void QuaternionRotationPreservesVectorMagnitude()
        {
            var rotation = Quat.FromAxisAngle(new Vec3(0d, 0d, 1d), Math.PI * 0.5d);
            var rotated = rotation.Rotate(new Vec3(2d, 0d, 0d));
            Assert.That(rotated.X, Is.EqualTo(0d).Within(1e-8));
            Assert.That(rotated.Y, Is.EqualTo(2d).Within(1e-8));
            Assert.That(rotated.Magnitude, Is.EqualTo(2d).Within(1e-8));
        }

        [Test]
        public void PoseInverseRoundTripsPoint()
        {
            var pose = new Pose3(new Vec3(3d, -2d, 1d), Quat.FromAxisAngle(new Vec3(0d, 1d, 0d), 0.7d));
            var point = new Vec3(0.5d, 0.25d, -4d);
            var restored = pose.Inverse.TransformPoint(pose.TransformPoint(point));
            Assert.That(restored.X, Is.EqualTo(point.X).Within(1e-8));
            Assert.That(restored.Y, Is.EqualTo(point.Y).Within(1e-8));
            Assert.That(restored.Z, Is.EqualTo(point.Z).Within(1e-8));
        }

        [Test]
        public void AffineRegistrationMapsCropToDeclaredGroundSize()
        {
            var crop = new NormalizedRect(0.1d, 0.2d, 0.8d, 0.6d);
            var transform = RegistrationMath.CreateAffineReferenceToGround(crop, new Vec2(1d, 0.5d), new Vec2(2d, 1d), 0d, false);
            var bottomLeft = transform.TransformPoint(new Vec2(0.1d, 0.2d));
            var topRight = transform.TransformPoint(new Vec2(0.9d, 0.8d));
            Assert.That(bottomLeft.X, Is.EqualTo(0d).Within(1e-8));
            Assert.That(bottomLeft.Y, Is.EqualTo(0d).Within(1e-8));
            Assert.That(topRight.X, Is.EqualTo(2d).Within(1e-8));
            Assert.That(topRight.Y, Is.EqualTo(1d).Within(1e-8));
        }

        [Test]
        public void FourCornerWarpMapsAllControlPoints()
        {
            var source = new[] { new Vec2(0d,0d), new Vec2(1d,0d), new Vec2(1d,1d), new Vec2(0d,1d) };
            var destination = new[] { new Vec2(0.1d,0.2d), new Vec2(2d,0d), new Vec2(1.8d,1.2d), new Vec2(0d,1d) };
            Assert.That(RegistrationMath.TryCreateFourCornerWarp(source, destination, out var transform), Is.True);
            for (var i = 0; i < 4; i++)
            {
                var actual = transform.TransformPoint(source[i]);
                Assert.That(actual.X, Is.EqualTo(destination[i].X).Within(1e-7));
                Assert.That(actual.Y, Is.EqualTo(destination[i].Y).Within(1e-7));
            }
        }

        [Test]
        public void DegenerateFourCornerWarpIsRejected()
        {
            var line = new[] { new Vec2(0d,0d), new Vec2(1d,0d), new Vec2(2d,0d), new Vec2(3d,0d) };
            var destination = new[] { new Vec2(0d,0d), new Vec2(1d,0d), new Vec2(1d,1d), new Vec2(0d,1d) };
            Assert.That(RegistrationMath.TryCreateFourCornerWarp(line, destination, out _), Is.False);
        }

        [Test]
        public void FourCornerWarpRejectsCrossedAndReversedDestinationOrder()
        {
            var source = new[] { new Vec2(0d,0d), new Vec2(1d,0d), new Vec2(1d,1d), new Vec2(0d,1d) };
            var crossed = new[] { new Vec2(0d,0d), new Vec2(1d,1d), new Vec2(1d,0d), new Vec2(0d,1d) };
            var reversed = new[] { new Vec2(0d,0d), new Vec2(0d,1d), new Vec2(1d,1d), new Vec2(1d,0d) };
            Assert.That(RegistrationMath.TryCreateFourCornerWarp(source, crossed, out _), Is.False);
            Assert.That(RegistrationMath.TryCreateFourCornerWarp(source, reversed, out _), Is.False);
        }

        [Test]
        public void RegistrationGeometryRejectsNonFiniteCoordinatesAtTheBoundary()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Vec2(double.NaN, 0d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Vec3(0d, double.PositiveInfinity, 0d));
            Assert.Throws<ArgumentOutOfRangeException>(() => new Matrix3x3(1d,0d,0d,0d,1d,0d,0d,double.NaN,1d));
        }

        [Test]
        public void FourCornerGroundFitProducesDeviceLocalPose()
        {
            var corners = new[]
            {
                new Vec3(1d,2d,3d), new Vec3(2.8d,2d,3d),
                new Vec3(2.8d,3.2d,3d), new Vec3(1d,3.2d,3d)
            };
            Assert.That(RegistrationMath.TryFitFourCornerGround(corners, 0.005d, out var fit, out var failure), Is.True, failure);
            Assert.That(fit.MeasuredWidth, Is.EqualTo(1.8d).Within(1e-8));
            Assert.That(fit.MeasuredHeight, Is.EqualTo(1.2d).Within(1e-8));
            var mapped = fit.GroundToTracking.TransformPoint(new Vec3(1.8d, 1.2d, 0d));
            Assert.That(mapped.X, Is.EqualTo(corners[2].X).Within(1e-8));
            Assert.That(mapped.Y, Is.EqualTo(corners[2].Y).Within(1e-8));
            Assert.That(mapped.Z, Is.EqualTo(corners[2].Z).Within(1e-8));
        }

        [Test]
        public void FourCornerGroundFitRejectsCrossedAndNonPlanarCorners()
        {
            var crossed = new[]
            {
                new Vec3(0d,0d,0d), new Vec3(1d,1d,0d), new Vec3(1d,0d,0d), new Vec3(0d,1d,0d)
            };
            Assert.That(RegistrationMath.TryFitFourCornerGround(crossed, 0.005d, out _, out _), Is.False);

            var warped = new[]
            {
                new Vec3(0d,0d,0d), new Vec3(1d,0d,0d), new Vec3(1d,1d,0.1d), new Vec3(0d,1d,0d)
            };
            Assert.That(RegistrationMath.TryFitFourCornerGround(warped, 0.005d, out _, out _), Is.False);
        }
    }
}
