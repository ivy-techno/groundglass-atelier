using System;
using GroundglassAtelier.Core.Domain.Veil;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class VeilControllerTests
    {
        [Test]
        public void RetargetingActiveFadePreservesCurrentOpacityAndFinishTime()
        {
            var veil = new VeilController(1d, 0d, 0d);
            veil.FadeToNominated(10d, 0d);
            Assert.That(veil.Advance(4d).EffectiveOpacity, Is.EqualTo(0.6d).Within(0.0001d));

            Assert.That(veil.RetargetActiveFade(0.4d, 4d).EffectiveOpacity, Is.EqualTo(0.6d).Within(0.0001d));
            Assert.That(veil.Advance(10d).EffectiveOpacity, Is.EqualTo(0.4d).Within(0.0001d));
        }

        [Test]
        public void RetimingActiveFadeChangesRemainingDurationWithoutJump()
        {
            var veil = new VeilController(1d, 0d, 0d);
            veil.FadeToNominated(10d, 0d);
            veil.Advance(4d);

            Assert.That(veil.RetimeActiveFade(2d, 4d).EffectiveOpacity, Is.EqualTo(0.6d).Within(0.0001d));
            Assert.That(veil.Advance(5d).EffectiveOpacity, Is.EqualTo(0.3d).Within(0.0001d));
            Assert.That(veil.Advance(6d).EffectiveOpacity, Is.Zero.Within(0.0001d));
        }

        [Test]
        public void ClearViewHidesAssistanceInTheSameEventFrame()
        {
            var veil = new VeilController(1d, 0d);
            veil.FadeTo(0d, 10d, 0d);
            Assert.That(veil.Advance(3d).EffectiveOpacity, Is.EqualTo(0.7d).Within(1e-9));
            var cleared = veil.ClearView(3d);
            Assert.That(cleared.EffectiveOpacity, Is.Zero);
            Assert.That(cleared.State, Is.EqualTo(VeilState.ClearViewLatched));
        }

        [Test]
        public void ReversePreservesApparentSpeed()
        {
            var veil = new VeilController(1d, 0d);
            veil.FadeTo(0d, 10d, 0d);
            veil.Reverse(4d);
            Assert.That(veil.Advance(8d).EffectiveOpacity, Is.EqualTo(1d).Within(1e-9));
            Assert.That(veil.Snapshot.State, Is.EqualTo(VeilState.Visible));
        }

        [Test]
        public void HoldRevealReturnsTowardSuspendedTarget()
        {
            var veil = new VeilController(1d, 0d);
            veil.FadeTo(0d, 10d, 0d);
            veil.BeginShowStudy(1d, 2d);
            Assert.That(veil.Snapshot.State, Is.EqualTo(VeilState.HoldReveal));
            Assert.That(veil.Snapshot.EffectiveOpacity, Is.EqualTo(1d));
            veil.EndShowStudy(2d, 3d);
            Assert.That(veil.Advance(4d).EffectiveOpacity, Is.EqualTo(0.5d).Within(1e-9));
            Assert.That(veil.Advance(5d).EffectiveOpacity, Is.Zero.Within(1e-9));
        }

        [Test]
        public void PulseRestoresUnderlyingOpacityWithoutRecursiveTransition()
        {
            var veil = new VeilController(0.2d, 0.2d);
            veil.Pulse(1d, 2d, 0d);
            Assert.That(veil.Advance(1d).EffectiveOpacity, Is.EqualTo(1d));
            var restored = veil.Advance(2d);
            Assert.That(restored.EffectiveOpacity, Is.EqualTo(0.2d).Within(1e-9));
        }

        [Test]
        public void TimeCannotMoveBackwards()
        {
            var veil = new VeilController(1d, 0d, 10d);
            Assert.Throws<ArgumentOutOfRangeException>(() => veil.Advance(9d));
        }

        [Test]
        public void ClearViewLatchOutranksRevealAndFadeCommands()
        {
            var veil = new VeilController(0.6d, 0d);
            veil.ClearView(1d);
            Assert.That(veil.BeginShowStudy(1d, 1d).State, Is.EqualTo(VeilState.ClearViewLatched));
            Assert.That(veil.Pulse(1d, 2d, 1d).EffectiveOpacity, Is.Zero);
            Assert.That(veil.FadeTo(1d, 1d, 1d).EffectiveOpacity, Is.Zero);

            veil.RestoreLastVisible(0d, 1d);
            Assert.That(veil.Snapshot.State, Is.EqualTo(VeilState.Visible));
            Assert.That(veil.Snapshot.EffectiveOpacity, Is.EqualTo(0.6d).Within(1e-9));
        }

        [Test]
        public void RestoreUsesPreVeilSnapshotRatherThanLastNearZeroFadeSample()
        {
            var veil = new VeilController(1d, 0d);
            veil.FadeTo(0d, 10d, 0d);
            Assert.That(veil.Advance(9.9d).EffectiveOpacity, Is.EqualTo(0.01d).Within(1e-9));
            veil.ClearView(9.9d);
            veil.RestoreLastVisible(0d, 9.9d);
            Assert.That(veil.Snapshot.EffectiveOpacity, Is.EqualTo(1d).Within(1e-9));
        }

        [Test]
        public void NonFiniteOpacityAndTimeAreRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new VeilController(double.NaN, 0d));
            var veil = new VeilController(1d, 0d);
            Assert.Throws<ArgumentOutOfRangeException>(() => veil.FadeTo(double.NaN, 1d, 0d));
            Assert.Throws<ArgumentOutOfRangeException>(() => veil.Advance(double.PositiveInfinity));
        }

        [Test]
        public void RepeatedAndOverlappingRevealCommandsPreserveOriginalFade()
        {
            var veil = new VeilController(1d, 0d);
            veil.FadeTo(0d, 10d, 0d);
            veil.Pulse(1d, 2d, 2d);
            veil.Pulse(0.8d, 2d, 3d);
            veil.BeginShowStudy(1d, 3.5d);
            veil.BeginShowStudy(0.5d, 4d);
            veil.Pulse(0.4d, 2d, 4d);
            Assert.That(veil.Snapshot.State, Is.EqualTo(VeilState.HoldReveal));
            Assert.That(veil.Snapshot.EffectiveOpacity, Is.EqualTo(1d).Within(1e-9));
            veil.EndShowStudy(0d, 5d);
            Assert.That(veil.Advance(13d).EffectiveOpacity, Is.Zero.Within(1e-9));
        }
    }
}
