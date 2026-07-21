using System.Collections.Generic;
using System.Reflection;
using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Demo;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Ports.View;
using GroundglassAtelier.Presentation.Rendering;
using GroundglassAtelier.Presentation.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace GroundglassAtelier.Tests.RuntimeEditMode
{
    public sealed class RuntimeSafetyTests
    {
        private readonly List<GameObject> ownedObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            for (var index = ownedObjects.Count - 1; index >= 0; index--)
                if (ownedObjects[index] != null) Object.DestroyImmediate(ownedObjects[index]);
            ownedObjects.Clear();
        }

        [Test]
        public void ClearView_RemainsLatchedAcrossDemoReset_UntilExplicitRestore()
        {
            var app = CreateApp();

            Assert.That(app.Execute(AtelierCommand.ClearView()).Accepted, Is.True);
            app.ResetToDirectView();

            Assert.That(app.IsClearViewLatched, Is.True);
            Assert.That(app.EffectiveVeilOpacity, Is.Zero);
            Assert.That(app.Execute(new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "demo-sequence",
                durationSeconds: 0d)).Accepted, Is.False);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.True);
            Assert.That(app.IsClearViewLatched, Is.False);
        }

        [Test]
        public void TrackingLoss_RequiresRecoveryConfirmationAndExplicitRestore()
        {
            var app = CreateApp();

            app.SetTrackingSafety(false, "test loss");
            Assert.That(app.PreciseOverlayAllowed, Is.False);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.False);

            app.SetTrackingSafety(true, "test recovery");
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.False);
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);
            Assert.That(app.Execute(new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "demo-sequence",
                durationSeconds: 0d)).Accepted, Is.False);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.True);
        }

        [Test]
        public void DemoCannotAdvanceWhileClearViewIsLatched()
        {
            var app = CreateApp();
            var demoObject = Own(new GameObject("Demo"));
            var demo = demoObject.AddComponent<DemoDirector>();
            demo.Initialize(app, null, app);
            demo.ResetDemo();

            app.Execute(AtelierCommand.ClearView());
            demo.Next();
            Assert.That(demo.CurrentStep, Is.EqualTo(DemoStep.UntreatedPassthrough));

            app.Execute(AtelierCommand.RestoreView(0d));
            demo.Next();
            Assert.That(demo.CurrentStep, Is.EqualTo(DemoStep.ReferenceLoaded));
        }

        [Test]
        public void ClearView_HidesMainStatusAndLeavesOnlyRestoreCue()
        {
            var app = CreateApp();
            var head = Own(new GameObject("Head"));
            var demoObject = Own(new GameObject("Demo"));
            var demo = demoObject.AddComponent<DemoDirector>();
            demo.Initialize(app, null, app);
            var statusObject = Own(new GameObject("Status"));
            var status = statusObject.AddComponent<MinimalStatusView>();
            status.Initialize(head.transform, app, demo, null);

            app.Execute(AtelierCommand.ClearView());
            Assert.That(status.IsMainPanelVisible, Is.False);
            Assert.That(status.IsTitleVisible, Is.False);
            Assert.That(status.IsBodyVisible, Is.False);
            Assert.That(status.IsClearCueVisible, Is.True);
            Assert.That(status.IsClearCuePanelVisible, Is.True);
            Assert.That(status.ClearCueText, Does.Contain("Press A"));

            app.Execute(AtelierCommand.RestoreView(0d));
            Assert.That(status.IsMainPanelVisible, Is.True);
            Assert.That(status.IsTitleVisible, Is.True);
            Assert.That(status.IsBodyVisible, Is.True);
            Assert.That(status.IsClearCueVisible, Is.False);
            Assert.That(status.IsClearCuePanelVisible, Is.False);
        }

        [Test]
        public void AtelierPanelUsesTitleCaseAndContextualToolsCopy()
        {
            var app = CreateApp();
            var head = Own(new GameObject("Head"));
            var statusObject = Own(new GameObject("Status"));
            var status = statusObject.AddComponent<MinimalStatusView>();
            status.Initialize(head.transform, app, null, null);

            status.SetCurrentInstrument("Direct View");
            status.SetInstrumentMenu(true, 2, new[]
            {
                "Direct View",
                "Set Ground",
                "Place Study"
            });

            Assert.That(status.TitleText, Is.EqualTo("Groundglass Atelier  /  Tools"));
            Assert.That(status.BodyText, Does.Contain("Place Study  —"));
            Assert.That(status.BodyText, Does.Contain("Move, scale and rotate the Study."));
            Assert.That(status.BodyText, Does.Not.Contain("Touch the red probe"));
            Assert.That(status.BodyText.Split('\n').Length, Is.LessThanOrEqualTo(10));
        }

        [Test]
        public void PreparedFixture_OneExplicitEntryAction_VerifiesSafetyAndRestores()
        {
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.84f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");

            var safety = Own(new GameObject("Safety")).AddComponent<QuestTrackingSafetyMonitor>();
            safety.Initialize(null, app);
            var trackingCallback = typeof(QuestTrackingSafetyMonitor).GetMethod(
                "OnTrackingChanged",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(trackingCallback, Is.Not.Null);
            trackingCallback.Invoke(
                safety,
                new object[] { new TrackingStatus(TrackingState.Tracking, 1d, "test tracking") });

            var controls = Own(new GameObject("Controls")).AddComponent<QuestDemoControls>();
            controls.Initialize(app, null, null, null, safety);

            Assert.That(app.IsClearViewLatched, Is.True);
            Assert.That(safety.IsSafetyLatched, Is.True);
            Assert.That(controls.TryConfirmAndRestoreFromClearView(), Is.True);
            Assert.That(safety.IsSafetyLatched, Is.False);
            Assert.That(app.IsClearViewLatched, Is.False);
        }

        [Test]
        public void ResetClearsReturnToMarkState()
        {
            var app = CreateApp();
            var head = Own(new GameObject("Head"));
            head.transform.position = new Vector3(0f, 1.6f, 0f);
            app.Initialize(null, null, null, head.transform);

            app.SetViewpointMark();
            Assert.That(app.HasViewpointMark, Is.True);
            app.ResetToDirectView();
            Assert.That(app.HasViewpointMark, Is.False);
        }

        [Test]
        public void GroundSolver_RejectsTrapezoid()
        {
            var corners = new[]
            {
                new Vector3(-0.5f, 0.5f, 1f),
                new Vector3(0.5f, 0.5f, 1f),
                new Vector3(0.4f, -0.5f, 1f),
                new Vector3(-0.4f, -0.5f, 1f)
            };

            Assert.That(FourCornerGroundCalibration.TrySolve(
                corners, Vector2.zero, out _, out var failure), Is.False);
            Assert.That(failure, Does.Contain("rectangular").Or.Contain("edges"));
        }

        [Test]
        public void GroundSolver_RejectsDeclaredDimensionMismatch()
        {
            var corners = Rectangle(1f, 1f);

            Assert.That(FourCornerGroundCalibration.TrySolve(
                corners, new Vector2(2f, 1f), out _, out var failure), Is.False);
            Assert.That(failure, Does.Contain("dimension tolerance"));
        }

        [Test]
        public void GroundSolver_AcceptsMeasuredA1Rectangle()
        {
            var corners = Rectangle(0.84f, 0.594f);

            Assert.That(FourCornerGroundCalibration.TrySolve(
                corners, new Vector2(0.84f, 0.594f), out var solved, out var failure), Is.True, failure);
            Assert.That(solved.MeasuredDimensions.x, Is.EqualTo(0.84f).Within(0.001f));
            Assert.That(solved.MeasuredDimensions.y, Is.EqualTo(0.594f).Within(0.001f));
        }

        [Test]
        public void GroundSolver_AcceptsMeasuredA2PortraitRectangle()
        {
            var corners = Rectangle(0.42f, 0.594f);

            Assert.That(FourCornerGroundCalibration.TrySolve(
                corners, new Vector2(0.42f, 0.594f), out var solved, out var failure), Is.True, failure);
            Assert.That(solved.MeasuredDimensions.x, Is.EqualTo(0.42f).Within(0.001f));
            Assert.That(solved.MeasuredDimensions.y, Is.EqualTo(0.594f).Within(0.001f));
        }

        [Test]
        public void StableContactEstimator_AveragesStableSamplesAndRejectsOutlier()
        {
            var samples = new List<Vector3>();
            var centre = new Vector3(0.2f, 1.1f, 0.8f);
            for (var index = 0; index < 9; index++)
            {
                var delta = (index - 4) * 0.0004f;
                samples.Add(centre + new Vector3(delta, -delta * 0.5f, delta * 0.25f));
            }
            samples.Add(centre + new Vector3(0.05f, 0f, 0f));

            Assert.That(StableContactEstimator.TryEstimate(
                samples, 6, 0.008f, out var estimate, out var failure), Is.True, failure);
            Assert.That(estimate.AcceptedSamples, Is.EqualTo(9));
            Assert.That(Vector3.Distance(estimate.Position, centre), Is.LessThan(0.001f));
            Assert.That(estimate.MaximumDeviationMetres, Is.LessThan(0.003f));
        }

        [Test]
        public void StableContactEstimator_RejectsMovingController()
        {
            var samples = new List<Vector3>();
            for (var index = 0; index < 10; index++)
                samples.Add(new Vector3(index * 0.006f, 1f, 1f));

            Assert.That(StableContactEstimator.TryEstimate(
                samples, 6, 0.008f, out _, out var failure), Is.False);
            Assert.That(failure, Does.Contain("moved").Or.Contain("steady"));
        }

        [Test]
        public void GuidedSetGround_BeginsInClearViewAndCanCancelSafely()
        {
            var app = CreateApp();
            var cameraObject = Own(new GameObject("Quest View"));
            cameraObject.AddComponent<Camera>();
            var viewSource = cameraObject.AddComponent<QuestOpenXRViewSource>();
            var capture = Own(new GameObject("Set Ground")).AddComponent<FourCornerCaptureController>();
            capture.Initialize(app, viewSource, null);

            Assert.That(capture.BeginGuidedCapture(), Is.True);
            Assert.That(capture.Stage, Is.EqualTo(GroundCaptureStage.Capturing));
            Assert.That(capture.IsCaptureActive, Is.True);
            Assert.That(capture.NextCornerName, Is.EqualTo("top-left"));
            Assert.That(app.IsClearViewLatched, Is.True);
            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.Invalidated));

            Assert.That(capture.CancelGuidedCapture(), Is.True);
            Assert.That(capture.Stage, Is.EqualTo(GroundCaptureStage.Inactive));
            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.PreparedFixture));
            Assert.That(app.IsClearViewLatched, Is.True);
        }

        [Test]
        public void ReturnToMark_UsesWorldGravityForHorizontalGround()
        {
            var ground = Own(new GameObject("Horizontal Ground"));
            ground.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var head = Own(new GameObject("Head"));
            head.transform.SetPositionAndRotation(new Vector3(0f, 1.6f, -1f), Quaternion.identity);
            var guide = new ReturnToMarkGuide();
            guide.SetMark(ground.transform, head.transform);

            head.transform.position += Vector3.up * 0.10f;
            Assert.That(guide.Evaluate(ground.transform, head.transform), Is.EqualTo("Lower the view."));
        }

        [Test]
        public void ReturnToMark_UsesSavedViewAxesForRotatedGround()
        {
            var ground = Own(new GameObject("Rotated Ground"));
            ground.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            var head = Own(new GameObject("Head"));
            head.transform.SetPositionAndRotation(
                new Vector3(0f, 1.6f, -1f),
                Quaternion.Euler(0f, 45f, 0f));
            var guide = new ReturnToMarkGuide();
            guide.SetMark(ground.transform, head.transform);

            head.transform.position += head.transform.right * 0.10f;
            Assert.That(guide.Evaluate(ground.transform, head.transform), Is.EqualTo("Move left."));
        }

        [Test]
        public void CapturedGroundRejectsRestoreUntilTrackingAndBoundaryAreConfirmed()
        {
            var app = CreateApp();
            Assert.That(app.TrySetGroundFromCorners(
                Rectangle(0.84f, 0.594f),
                new Vector2(0.84f, 0.594f),
                out var failure), Is.True, failure);

            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.CapturedUnverified));
            Assert.That(app.IsClearViewLatched, Is.True);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.False);

            app.SetTrackingSafety(true, "test tracking");
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);
            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.Verified));
            Assert.That(app.Execute(new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "demo-sequence",
                durationSeconds: 0d)).Accepted, Is.False);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.True);
        }

        [Test]
        public void InvalidatedPhysicalRegistrationRequiresRecapture()
        {
            var app = CreateApp();
            Assert.That(app.TrySetGroundFromCorners(
                Rectangle(0.84f, 0.594f),
                new Vector2(0.84f, 0.594f),
                out var failure), Is.True, failure);
            app.SetTrackingSafety(true, "test tracking");
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);

            app.InvalidateRegistration("test recenter", true);
            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.Invalidated));
            Assert.That(app.IsClearViewLatched, Is.True);
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.False);
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.False);
        }

        [Test]
        public void PreparedFixtureSurvivesRepeatedStartupInvalidations()
        {
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.84f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");

            app.InvalidateRegistration("tracking origin initialized", true);
            app.InvalidateRegistration("XR focus returned", true);

            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.Invalidated));
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);
            Assert.That(app.RegistrationState, Is.EqualTo(GroundRegistrationState.PreparedFixture));
            Assert.That(app.Execute(AtelierCommand.RestoreView(0d)).Accepted, Is.True);
        }

        [Test]
        public void PreparedFixtureStagesInFrontOfHeadWhenAlignmentIsConfirmed()
        {
            var ground = Own(new GameObject("Ground Visual")).AddComponent<RegisteredGroundVisual>();
            var head = Own(new GameObject("Head")).transform;
            head.SetPositionAndRotation(
                new Vector3(1f, 1.60f, 2f),
                Quaternion.Euler(0f, 90f, 0f));
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.Initialize(ground, null, null, head);
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.42f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");

            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);
            Assert.That(app.GroundTransform.position.x, Is.EqualTo(2.45f).Within(0.001f));
            Assert.That(app.GroundTransform.position.y, Is.EqualTo(1.34f).Within(0.001f));
            Assert.That(app.GroundTransform.position.z, Is.EqualTo(2f).Within(0.001f));
            Assert.That(Vector3.Dot(app.GroundTransform.forward, Vector3.right), Is.GreaterThan(0.999f));
        }

        [Test]
        public void AspectFillPreservesA1AndCropsMismatchedReferenceWithoutStretching()
        {
            var a1 = RegisteredGroundVisual.CalculateAspectFillUv(new Vector2(0.84f, 0.594f), 512, 362);
            Assert.That(a1.x, Is.GreaterThan(0.999f));
            Assert.That(a1.y, Is.EqualTo(1f).Within(0.001f));

            var square = RegisteredGroundVisual.CalculateAspectFillUv(new Vector2(0.84f, 0.594f), 512, 512);
            Assert.That(square.x, Is.EqualTo(1f).Within(0.001f));
            Assert.That(square.y, Is.EqualTo(0.707f).Within(0.002f));
            Assert.That(square.w, Is.EqualTo((1f - square.y) * 0.5f).Within(0.001f));
        }

        [Test]
        public void OrientedAspectFillUsesDisplayedDimensionsForExifQuarterTurn()
        {
            var oriented = RegisteredGroundVisual.CalculateOrientedAspectFillUv(
                new Vector2(0.594f, 0.84f),
                5712,
                4284,
                1);

            Assert.That(oriented.x, Is.GreaterThan(0.94f));
            Assert.That(oriented.y, Is.EqualTo(1f).Within(0.001f));
        }

        [Test]
        public void ZeroLucidaOpacityAlsoZerosImplicitContour()
        {
            var groundObject = Own(new GameObject("Ground Visual"));
            var ground = groundObject.AddComponent<RegisteredGroundVisual>();
            var app = CreateApp();
            app.Initialize(ground, null, null, null);

            app.SetLayerState("lucida", true, 0f);
            Assert.That(ground.LucidaOpacity, Is.Zero);
            Assert.That(ground.ContourStrength, Is.Zero);
        }

        [Test]
        public void RuntimePlacementFitsLandscapeStudyInsideA2PortraitAndFixesPosition()
        {
            var ground = Own(new GameObject("Ground Visual")).AddComponent<RegisteredGroundVisual>();
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.Initialize(ground, null, null, null);
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.42f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");
            Assert.That(app.ConfirmRegistrationAfterTracking(), Is.True);

            var controller = Own(new GameObject("Placement")).AddComponent<StudyPlacementRuntimeController>();
            controller.Initialize(app, ground, null, 7360, 4912);

            Assert.That(controller.BeginOrEditPlacement(), Is.True);
            Assert.That(controller.IsPlacementActive, Is.True);
            Assert.That(ground.IsStudyPlacementActive, Is.True);
            Assert.That(app.EffectiveVeilOpacity, Is.EqualTo(0.75f).Within(0.001f));
            Assert.That(ground.StudyDimensionsMetres.x, Is.EqualTo(0.42f * 0.84f).Within(0.0001f));
            Assert.That(
                ground.StudyDimensionsMetres.x / ground.StudyDimensionsMetres.y,
                Is.EqualTo(7360f / 4912f).Within(0.0001f));

            Assert.That(controller.Move(new Core.Domain.Geometry.Vec2(0.01d, -0.02d)), Is.True);
            Assert.That(controller.Scale(1.05d), Is.True);
            Assert.That(controller.Rotate(2.5d), Is.True);
            Assert.That(controller.FixPosition(), Is.True);
            Assert.That(controller.IsPlacementActive, Is.False);
            Assert.That(controller.HasFixedPlacement, Is.True);
            Assert.That(controller.Placement.IsFixed, Is.True);
            Assert.That(ground.StudyRotationDegrees, Is.EqualTo(2.5f).Within(0.001f));
        }

        [Test]
        public void CancellingRuntimePlacementEditRestoresFixedTransform()
        {
            var ground = Own(new GameObject("Ground Visual")).AddComponent<RegisteredGroundVisual>();
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.Initialize(ground, null, null, null);
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.42f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");
            app.ConfirmRegistrationAfterTracking();

            var controller = Own(new GameObject("Placement")).AddComponent<StudyPlacementRuntimeController>();
            controller.Initialize(app, ground, null, 7360, 4912);
            controller.BeginOrEditPlacement();
            controller.Move(new Core.Domain.Geometry.Vec2(0.015d, 0.01d));
            controller.FixPosition();
            var fixedCentre = controller.Placement.Center;

            Assert.That(controller.BeginOrEditPlacement(), Is.True);
            controller.Move(new Core.Domain.Geometry.Vec2(-0.03d, 0.02d));
            Assert.That(controller.Cancel(), Is.True);

            Assert.That(controller.IsPlacementActive, Is.False);
            Assert.That(controller.Placement.IsFixed, Is.True);
            Assert.That(controller.Placement.Center, Is.EqualTo(fixedCentre));
            Assert.That(ground.StudyCentreMetres.x, Is.EqualTo((float)fixedCentre.X).Within(0.0001f));
            Assert.That(ground.StudyCentreMetres.y, Is.EqualTo((float)fixedCentre.Y).Within(0.0001f));
        }

        [Test]
        public void RegisteredGroundPlacementPreservesPhysicalGroundTransform()
        {
            var ground = Own(new GameObject("Ground Visual")).AddComponent<RegisteredGroundVisual>();
            ground.SetDimensions(new Vector2(0.42f, 0.594f));
            ground.SetStudyPlacement(
                new Vector2(0.10f, 0.20f),
                new Vector2(0.25f, 0.15f),
                12f);

            Assert.That(ground.transform.localPosition, Is.EqualTo(Vector3.zero));
            Assert.That(ground.transform.localRotation, Is.EqualTo(Quaternion.identity));
            Assert.That(ground.StudyCentreMetres.x, Is.EqualTo(0.10f).Within(0.0001f));
            Assert.That(ground.StudyCentreMetres.y, Is.EqualTo(0.20f).Within(0.0001f));
            Assert.That(ground.StudyRotationDegrees, Is.EqualTo(12f).Within(0.001f));

            ground.ClearStudyPlacement();
            Assert.That(ground.IsStudyPlacementActive, Is.False);
            Assert.That(ground.transform.localPosition, Is.EqualTo(Vector3.zero));
            Assert.That(ground.transform.localRotation, Is.EqualTo(Quaternion.identity));
        }

        private GroundglassAppController CreateApp()
        {
            var app = Own(new GameObject("App")).AddComponent<GroundglassAppController>();
            app.SetPreparedGround(Vector3.zero, Quaternion.identity, new Vector2(0.84f, 0.594f));
            app.SetTrackingSafety(true, "test tracking");
            app.ConfirmRegistrationAfterTracking();
            return app;
        }

        private GameObject Own(GameObject value)
        {
            ownedObjects.Add(value);
            return value;
        }

        private static Vector3[] Rectangle(float width, float height)
        {
            var halfWidth = width * 0.5f;
            var halfHeight = height * 0.5f;
            return new[]
            {
                new Vector3(-halfWidth, halfHeight, 1f),
                new Vector3(halfWidth, halfHeight, 1f),
                new Vector3(halfWidth, -halfHeight, 1f),
                new Vector3(-halfWidth, -halfHeight, 1f)
            };
        }
    }
}
