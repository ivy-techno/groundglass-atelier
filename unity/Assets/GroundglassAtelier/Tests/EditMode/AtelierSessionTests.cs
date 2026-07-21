using System;
using GroundglassAtelier.Core.Application.Session;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class AtelierSessionTests
    {
        [Test]
        public void CompleteMvpJourneyReachesQuietWorkingView()
        {
            var session = AtelierSession.AtThreshold()
                .EnterAtelier()
                .ChooseStudy("owner-landscape-demo")
                .FixPosition()
                .ClearView();

            Assert.That(session.InterfaceState, Is.EqualTo(AtelierInterfaceState.WorkingView));
            Assert.That(session.ActiveStudyId, Is.EqualTo("owner-landscape-demo"));
            Assert.That(session.HasFixedPlacement, Is.True);
            Assert.That(session.ControlsVisible, Is.False);

            var restored = session.RestoreControls();
            Assert.That(restored.ControlsVisible, Is.True);
            Assert.That(restored.HasFixedPlacement, Is.True);
        }

        [Test]
        public void CancellingPlacementEditRestoresFixedWorkingState()
        {
            var fixedSession = AtelierSession.AtThreshold()
                .EnterAtelier()
                .ChooseStudy("owner-landscape-demo")
                .FixPosition();

            var editing = fixedSession.EditPlacement();
            Assert.That(editing.InterfaceState, Is.EqualTo(AtelierInterfaceState.Placement));
            Assert.That(editing.EditingFixedPlacement, Is.True);
            Assert.That(editing.HasFixedPlacement, Is.True);

            var cancelled = editing.CancelPlacement();
            Assert.That(cancelled.InterfaceState, Is.EqualTo(AtelierInterfaceState.WorkingView));
            Assert.That(cancelled.HasFixedPlacement, Is.True);
            Assert.That(cancelled.ActiveStudyId, Is.EqualTo("owner-landscape-demo"));
        }

        [Test]
        public void BeginAgainDiscardsFixedPlacementButRetainsStudy()
        {
            var editing = AtelierSession.AtThreshold()
                .EnterAtelier()
                .ChooseStudy("owner-landscape-demo")
                .FixPosition()
                .EditPlacement();

            var restarted = editing.BeginAgain();
            Assert.That(restarted.InterfaceState, Is.EqualTo(AtelierInterfaceState.Placement));
            Assert.That(restarted.ActiveStudyId, Is.EqualTo("owner-landscape-demo"));
            Assert.That(restarted.HasFixedPlacement, Is.False);
            Assert.That(restarted.EditingFixedPlacement, Is.False);
        }

        [Test]
        public void TrackingInterruptionPreservesSessionAndPlacement()
        {
            var working = AtelierSession.AtThreshold()
                .EnterAtelier()
                .ChooseStudy("owner-landscape-demo")
                .FixPosition()
                .ClearView();

            var interrupted = working.InterruptTracking();
            Assert.That(interrupted.TrackingInterrupted, Is.True);
            Assert.That(interrupted.InterfaceState, Is.EqualTo(AtelierInterfaceState.WorkingView));
            Assert.That(interrupted.HasFixedPlacement, Is.True);
            Assert.That(interrupted.ControlsVisible, Is.False);

            Assert.That(interrupted.RestoreTracking().TrackingInterrupted, Is.False);
        }

        [Test]
        public void InvalidTransitionsAreRejected()
        {
            var threshold = AtelierSession.AtThreshold();
            Assert.Throws<InvalidOperationException>(() => threshold.FixPosition());
            Assert.Throws<InvalidOperationException>(() => threshold.ClearView());
            Assert.Throws<ArgumentException>(() => threshold.EnterAtelier().ChooseStudy(" "));
        }
    }
}
