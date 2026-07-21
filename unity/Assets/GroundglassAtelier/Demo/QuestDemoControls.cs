using GroundglassAtelier.Adapters.Quest;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Presentation.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using XRCommonUsages = UnityEngine.XR.CommonUsages;
using XRInputDevice = UnityEngine.XR.InputDevice;

namespace GroundglassAtelier.Demo
{
    /// <summary>
    /// Zero-asset controller bindings for the competition build. The dedicated
    /// InputAction router remains available for production-authored action maps.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class QuestDemoControls : MonoBehaviour
    {
        private GroundglassAppController app;
        private DemoDirector demo;
        private InstrumentChooser chooser;
        private MinimalStatusView status;
        private QuestTrackingSafetyMonitor safety;
        private FourCornerCaptureController groundCapture;
        private StudyPlacementRuntimeController studyPlacement;
        private IAtelierCommandSink commandSink;
        private bool previousPrimaryRight;
        private bool previousSecondaryRight;
        private bool previousPrimaryLeft;
        private bool previousSecondaryLeft;
        private bool previousMenu;
        private bool previousTrigger;
        private bool previousGrip;
        private bool previousClearLeft;
        private bool previousRestoreLeft;
        private bool previousRightStickClick;
        private bool previousLeftStickClick;
        private float nextStickMoveTime;
        private float nextRightAdjustmentTime;
        private float nextLeftAdjustmentTime;

        public void Initialize(
            GroundglassAppController controller,
            DemoDirector director,
            InstrumentChooser instrumentChooser,
            MinimalStatusView statusView,
            QuestTrackingSafetyMonitor safetyMonitor,
            FourCornerCaptureController captureController = null,
            StudyPlacementRuntimeController placementController = null)
        {
            app = controller;
            demo = director;
            chooser = instrumentChooser;
            status = statusView;
            safety = safetyMonitor;
            groundCapture = captureController;
            studyPlacement = placementController;
            commandSink = safetyMonitor != null ? (IAtelierCommandSink)safetyMonitor : controller;
        }

        private void Update()
        {
            ReadQuestControllers();
            ReadKeyboard();
        }

        private void ReadQuestControllers()
        {
            var right = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            var left = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

            var primaryRight = ReadButton(right, XRCommonUsages.primaryButton);
            var secondaryRight = ReadButton(right, XRCommonUsages.secondaryButton);
            var primaryLeft = ReadButton(left, XRCommonUsages.primaryButton);
            var secondaryLeft = ReadButton(left, XRCommonUsages.secondaryButton);
            var menu = ReadButton(left, XRCommonUsages.menuButton);
            var trigger = ReadButton(right, XRCommonUsages.triggerButton);
            var grip = ReadButton(right, XRCommonUsages.gripButton);
            var clearLeft = ReadButton(left, XRCommonUsages.gripButton);
            var restoreLeft = ReadButton(left, XRCommonUsages.triggerButton);
            var rightStickClick = ReadButton(right, XRCommonUsages.primary2DAxisClick);
            var leftStickClick = ReadButton(left, XRCommonUsages.primary2DAxisClick);

            var primaryRightPressed = Pressed(primaryRight, ref previousPrimaryRight);
            var secondaryRightPressed = Pressed(secondaryRight, ref previousSecondaryRight);
            var clearLeftPressed = Pressed(clearLeft, ref previousClearLeft);
            var restoreLeftPressed = Pressed(restoreLeft, ref previousRestoreLeft);
            var primaryLeftPressed = Pressed(primaryLeft, ref previousPrimaryLeft);
            var secondaryLeftPressed = Pressed(secondaryLeft, ref previousSecondaryLeft);
            var menuPressed = Pressed(menu, ref previousMenu);
            var gripPressed = Pressed(grip, ref previousGrip);
            var rightStickPressed = Pressed(rightStickClick, ref previousRightStickClick);
            var leftStickPressed = Pressed(leftStickClick, ref previousLeftStickClick);

            var wasClearViewLatched = app != null && app.IsClearViewLatched;
            var clearRequested = secondaryRightPressed || clearLeftPressed;

            if (secondaryRightPressed) Send(AtelierCommand.ClearView());
            if (clearLeftPressed) Send(AtelierCommand.ClearView());
            if (!clearRequested && primaryRightPressed)
            {
                if (groundCapture != null && groundCapture.IsCaptureActive)
                    groundCapture.CaptureNextCorner();
                else if (app != null && app.IsClearViewLatched)
                    TryConfirmAndRestoreFromClearView();
            }
            if (!clearRequested && restoreLeftPressed)
                TryConfirmAndRestoreFromClearView();
            if (primaryLeftPressed && groundCapture != null && groundCapture.IsCaptureActive)
                groundCapture.UndoLastCorner();
            if (menuPressed &&
                ((safety != null && safety.IsSafetyLatched) ||
                 (groundCapture != null && groundCapture.IsCaptureActive)))
                VerifyOrReset();

            if (wasClearViewLatched || (app != null && app.IsClearViewLatched))
            {
                previousTrigger = trigger;
                return;
            }

            if (studyPlacement != null && studyPlacement.IsPlacementActive)
            {
                ReadPlacementControls(
                    right,
                    left,
                    primaryRightPressed,
                    primaryLeftPressed,
                    menuPressed,
                    grip);
                previousTrigger = trigger;
                return;
            }

            if (primaryRightPressed) ChooseOrNext();
            if (primaryLeftPressed) PreviousOrMove(-1);
            if (secondaryLeftPressed) chooser?.Toggle();
            if (menuPressed) VerifyOrReset();
            if (gripPressed) Send(new AtelierCommand(AtelierCommandKind.PulseStudy));
            if (rightStickPressed) StartPauseOrResumeVeil();
            if (leftStickPressed) ReverseVeilOrReturnToMark();

            if (trigger != previousTrigger)
            {
                Send(new AtelierCommand(trigger ? AtelierCommandKind.ShowStudyBegin : AtelierCommandKind.ShowStudyEnd));
                previousTrigger = trigger;
            }

            if (chooser != null && chooser.IsVisible && left.TryGetFeatureValue(XRCommonUsages.primary2DAxis, out var stick) &&
                Mathf.Abs(stick.y) > 0.7f && Time.unscaledTime >= nextStickMoveTime)
            {
                chooser.Move(stick.y > 0f ? -1 : 1);
                nextStickMoveTime = Time.unscaledTime + 0.24f;
            }
            else if (chooser == null || !chooser.IsVisible)
            {
                ReadOpticalAdjustments(right, left);
            }
        }

        private void ReadKeyboard()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                if (groundCapture != null && groundCapture.IsCaptureActive)
                    groundCapture.CaptureNextCorner();
                else
                    ChooseOrNext();
            }
            if (keyboard.backspaceKey.wasPressedThisFrame)
            {
                if (groundCapture != null && groundCapture.IsCaptureActive)
                    groundCapture.UndoLastCorner();
                else
                    PreviousOrMove(-1);
            }
            if (keyboard.cKey.wasPressedThisFrame) Send(AtelierCommand.ClearView());
            if (keyboard.oKey.wasPressedThisFrame) TryConfirmAndRestoreFromClearView();
            if (keyboard.rKey.wasPressedThisFrame &&
                ((safety != null && safety.IsSafetyLatched) ||
                 (groundCapture != null && groundCapture.IsCaptureActive)))
                VerifyOrReset();

            if (app != null && app.IsClearViewLatched) return;

            if (studyPlacement != null && studyPlacement.IsPlacementActive)
            {
                ReadKeyboardPlacement(keyboard);
                return;
            }

            if (keyboard.iKey.wasPressedThisFrame) chooser?.Toggle();
            if (keyboard.enterKey.wasPressedThisFrame && chooser != null && chooser.IsVisible) chooser.Choose();
            if (keyboard.upArrowKey.wasPressedThisFrame) chooser?.Move(-1);
            if (keyboard.downArrowKey.wasPressedThisFrame) chooser?.Move(1);
            if (keyboard.pKey.wasPressedThisFrame) Send(new AtelierCommand(AtelierCommandKind.PulseStudy));
            if (keyboard.vKey.wasPressedThisFrame) Send(new AtelierCommand(AtelierCommandKind.StartVeil));
            if (keyboard.kKey.wasPressedThisFrame) StartPauseOrResumeVeil();
            if (keyboard.lKey.wasPressedThisFrame) Send(new AtelierCommand(AtelierCommandKind.ReverseVeil));
            if (keyboard.mKey.wasPressedThisFrame) Send(new AtelierCommand(AtelierCommandKind.ReturnToMark));
            if (keyboard.tKey.wasPressedThisFrame) chooser?.CycleAdjustableLayer(1);
            if (keyboard.leftBracketKey.wasPressedThisFrame) AdjustLayer(-0.05f);
            if (keyboard.rightBracketKey.wasPressedThisFrame) AdjustLayer(0.05f);
            if (keyboard.minusKey.wasPressedThisFrame) AdjustNominated(-0.05f);
            if (keyboard.equalsKey.wasPressedThisFrame) AdjustNominated(0.05f);
            if (keyboard.commaKey.wasPressedThisFrame) AdjustFadeDuration(-1f);
            if (keyboard.periodKey.wasPressedThisFrame) AdjustFadeDuration(1f);
            if (keyboard.semicolonKey.wasPressedThisFrame) AdjustPulseDuration(-0.5f);
            if (keyboard.quoteKey.wasPressedThisFrame) AdjustPulseDuration(0.5f);
            if (keyboard.rKey.wasPressedThisFrame) VerifyOrReset();

            if (keyboard.sKey.wasPressedThisFrame) Send(new AtelierCommand(AtelierCommandKind.ShowStudyBegin));
            if (keyboard.sKey.wasReleasedThisFrame) Send(new AtelierCommand(AtelierCommandKind.ShowStudyEnd));
        }

        private void ChooseOrNext()
        {
            if (chooser != null && chooser.IsVisible) chooser.Choose();
            else demo?.Next();
        }

        private void PreviousOrMove(int direction)
        {
            if (chooser != null && chooser.IsVisible) chooser.ToggleNote();
            else demo?.Previous();
        }

        private void VerifyOrReset()
        {
            if (groundCapture != null && groundCapture.IsCaptureActive &&
                !groundCapture.IsReviewPending)
            {
                groundCapture.CancelGuidedCapture();
                return;
            }

            if (groundCapture != null && groundCapture.IsReviewPending)
            {
                if (safety != null && safety.IsSafetyLatched && !safety.CanAcknowledgeRegistration)
                {
                    status?.ShowClearCue("Tracking is not precise enough to review the captured ground.");
                    return;
                }

                var accepted = app != null && app.ConfirmRegistrationAfterTracking();
                if (accepted && safety != null && safety.IsSafetyLatched)
                    accepted = safety.AcknowledgeRegistrationVerified();
                groundCapture.CompleteReview(accepted);
                if (accepted)
                {
                    status?.ShowClearCue("Boundary verified. Left trigger explicitly restores the Study.");
                    status?.ShowStatus("Physical boundary verified. Explicit restore is available.");
                }
                else status?.ShowClearCue("Registration was not accepted; recapture the four marks.");
                return;
            }

            if (safety != null && safety.IsSafetyLatched)
            {
                if (safety.CanAcknowledgeRegistration &&
                    app != null && app.ConfirmRegistrationAfterTracking() &&
                    safety.AcknowledgeRegistrationVerified())
                {
                    status?.ShowStatus("Alignment verified. Study restore is available.");
                    status?.ShowClearCue("Alignment verified. Left trigger explicitly restores.");
                }
                else
                {
                    status?.ShowStatus("Tracking is not yet precise enough to verify alignment.");
                    status?.ShowClearCue("Registration is not valid; restore remains blocked.");
                }
                return;
            }

            chooser?.Close();
            groundCapture?.ResetCapture();
            demo?.ResetDemo();
        }

        /// <summary>
        /// Handles the deliberate one-gesture entry from Clear View. The existing
        /// tracking and registration gates remain authoritative; this method only
        /// makes their required sequence discoverable and atomic for controller input.
        /// </summary>
        public bool TryConfirmAndRestoreFromClearView()
        {
            if (app == null)
            {
                ReportClearView("The Groundglass runtime is not ready. Guidance remains hidden.");
                return false;
            }

            if (groundCapture != null && groundCapture.IsReviewPending)
            {
                ReportClearView("Review the four-corner boundary, then press the left Menu button to verify it.");
                return false;
            }

            if (groundCapture != null && groundCapture.IsCaptureActive)
            {
                ReportClearView(groundCapture.IsSampling
                    ? "Set Ground is sampling the controller contact. Hold the red probe still."
                    : $"Set Ground is active. Touch {groundCapture.NextCornerName} with the red probe and press A, or press Menu to cancel.");
                return false;
            }

            if (safety != null && safety.IsSafetyLatched)
            {
                if (!safety.CanAcknowledgeRegistration)
                {
                    ReportClearView("Tracking is not ready. Keep the headset on and controllers visible, then press A again.");
                    return false;
                }

                if (!app.ConfirmRegistrationAfterTracking())
                {
                    ReportClearView("Registration needs attention. Recapture the four physical marks before restoring guidance.");
                    return false;
                }

                if (!safety.AcknowledgeRegistrationVerified())
                {
                    ReportClearView("Tracking changed during verification. Guidance remains hidden; press A when tracking is stable.");
                    return false;
                }
            }
            else if (!app.PreciseOverlayAllowed && !app.ConfirmRegistrationAfterTracking())
            {
                ReportClearView("Tracking or registration is not ready. Guidance remains hidden.");
                return false;
            }

            var restored = Send(AtelierCommand.RestoreView(0.15d));
            if (restored)
            {
                status?.ShowStatus("Tracking confirmed. Press A to step through the Groundglass demonstration.");
                Debug.Log("Groundglass Atelier controller entry accepted: tracking verified and Study restored.", this);
            }
            return restored;
        }

        private void ReportClearView(string message)
        {
            status?.ShowStatus(message);
            status?.ShowClearCue(message);
            Debug.LogWarning("Groundglass Atelier Clear View: " + message, this);
        }

        private void ReadOpticalAdjustments(XRInputDevice right, XRInputDevice left)
        {
            if (right.TryGetFeatureValue(XRCommonUsages.primary2DAxis, out var rightStick) &&
                Time.unscaledTime >= nextRightAdjustmentTime)
            {
                if (Mathf.Abs(rightStick.y) > 0.72f && Mathf.Abs(rightStick.y) >= Mathf.Abs(rightStick.x))
                {
                    if (chooser != null && chooser.CurrentChoice == InstrumentChoice.Mural)
                        AdjustMuralSection(0, rightStick.y > 0f ? -1 : 1);
                    else
                        AdjustLayer(rightStick.y > 0f ? 0.05f : -0.05f);
                    nextRightAdjustmentTime = Time.unscaledTime + 0.22f;
                }
                else if (Mathf.Abs(rightStick.x) > 0.72f)
                {
                    if (chooser != null && chooser.CurrentChoice == InstrumentChoice.Mural)
                        AdjustMuralSection(rightStick.x > 0f ? 1 : -1, 0);
                    else if (chooser != null && chooser.CurrentChoice == InstrumentChoice.CombinedOptics)
                        chooser.CycleAdjustableLayer(rightStick.x > 0f ? 1 : -1);
                    else
                        AdjustNominated(rightStick.x > 0f ? 0.05f : -0.05f);
                    nextRightAdjustmentTime = Time.unscaledTime + 0.35f;
                }
            }

            if (left.TryGetFeatureValue(XRCommonUsages.primary2DAxis, out var leftStick) &&
                Time.unscaledTime >= nextLeftAdjustmentTime)
            {
                if (Mathf.Abs(leftStick.y) > 0.72f && Mathf.Abs(leftStick.y) >= Mathf.Abs(leftStick.x))
                {
                    AdjustPulseDuration(leftStick.y > 0f ? 0.5f : -0.5f);
                    nextLeftAdjustmentTime = Time.unscaledTime + 0.22f;
                }
                else if (Mathf.Abs(leftStick.x) > 0.72f)
                {
                    AdjustFadeDuration(leftStick.x > 0f ? 1f : -1f);
                    nextLeftAdjustmentTime = Time.unscaledTime + 0.22f;
                }
            }
        }

        private void ReadPlacementControls(
            XRInputDevice right,
            XRInputDevice left,
            bool fixPressed,
            bool beginAgainPressed,
            bool cancelPressed,
            bool fineAdjustment)
        {
            if (fixPressed)
            {
                studyPlacement.FixPosition();
                return;
            }
            if (beginAgainPressed) studyPlacement.BeginAgain();
            if (cancelPressed)
            {
                studyPlacement.Cancel();
                return;
            }

            if (right.TryGetFeatureValue(XRCommonUsages.primary2DAxis, out var moveAxis) &&
                moveAxis.sqrMagnitude > 0.30f &&
                Time.unscaledTime >= nextRightAdjustmentTime)
            {
                var step = fineAdjustment ? 0.002f : 0.01f;
                studyPlacement.Move(new Core.Domain.Geometry.Vec2(
                    moveAxis.x * step,
                    moveAxis.y * step));
                nextRightAdjustmentTime = Time.unscaledTime + (fineAdjustment ? 0.10f : 0.08f);
            }

            if (left.TryGetFeatureValue(XRCommonUsages.primary2DAxis, out var shapeAxis) &&
                shapeAxis.sqrMagnitude > 0.30f &&
                Time.unscaledTime >= nextLeftAdjustmentTime)
            {
                if (Mathf.Abs(shapeAxis.y) >= Mathf.Abs(shapeAxis.x))
                {
                    var multiplier = fineAdjustment
                        ? (shapeAxis.y > 0f ? 1.01d : 0.99d)
                        : (shapeAxis.y > 0f ? 1.05d : 0.95d);
                    studyPlacement.Scale(multiplier);
                }
                else
                {
                    var degrees = fineAdjustment ? 0.5d : 2.5d;
                    studyPlacement.Rotate(shapeAxis.x > 0f ? -degrees : degrees);
                }
                nextLeftAdjustmentTime = Time.unscaledTime + (fineAdjustment ? 0.12f : 0.10f);
            }
        }

        private void ReadKeyboardPlacement(Keyboard keyboard)
        {
            if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame)
            {
                studyPlacement.FixPosition();
                return;
            }
            if (keyboard.backspaceKey.wasPressedThisFrame) studyPlacement.BeginAgain();
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                studyPlacement.Cancel();
                return;
            }

            var fine = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            var move = fine ? 0.002d : 0.01d;
            if (keyboard.leftArrowKey.wasPressedThisFrame)
                studyPlacement.Move(new Core.Domain.Geometry.Vec2(-move, 0d));
            if (keyboard.rightArrowKey.wasPressedThisFrame)
                studyPlacement.Move(new Core.Domain.Geometry.Vec2(move, 0d));
            if (keyboard.upArrowKey.wasPressedThisFrame)
                studyPlacement.Move(new Core.Domain.Geometry.Vec2(0d, move));
            if (keyboard.downArrowKey.wasPressedThisFrame)
                studyPlacement.Move(new Core.Domain.Geometry.Vec2(0d, -move));
            if (keyboard.equalsKey.wasPressedThisFrame)
                studyPlacement.Scale(fine ? 1.01d : 1.05d);
            if (keyboard.minusKey.wasPressedThisFrame)
                studyPlacement.Scale(fine ? 0.99d : 0.95d);
            if (keyboard.qKey.wasPressedThisFrame)
                studyPlacement.Rotate(fine ? 0.5d : 2.5d);
            if (keyboard.eKey.wasPressedThisFrame)
                studyPlacement.Rotate(fine ? -0.5d : -2.5d);
        }

        private void AdjustLayer(float delta)
        {
            if (app == null) return;
            var layer = chooser == null ? string.Empty : chooser.AdjustableLayerId;
            if (string.IsNullOrEmpty(layer))
            {
                status?.ShowStatus("Choose an optical tool before adjusting its layer opacity.");
                return;
            }

            var opacity = Mathf.Clamp01(app.GetLayerOpacity(layer) + delta);
            if (Send(new AtelierCommand(AtelierCommandKind.SetLayerOpacity, targetId: layer, value: opacity)))
                status?.ShowStatus($"{layer} opacity: {opacity:P0}.");
        }

        private void AdjustNominated(float delta)
        {
            if (app == null) return;
            var opacity = Mathf.Clamp01(app.NominatedOpacity + delta);
            if (Send(new AtelierCommand(AtelierCommandKind.SetNominatedOpacity, value: opacity)))
                status?.ShowStatus($"Nominated Veil: {opacity:P0}.");
        }

        private void AdjustFadeDuration(float delta)
        {
            if (app == null) return;
            var seconds = Mathf.Clamp(app.FadeDurationSeconds + delta, 0f, 120f);
            if (Send(new AtelierCommand(AtelierCommandKind.SetFadeDuration, value: seconds)))
                status?.ShowStatus($"Veil duration: {seconds:0.0} seconds.");
        }

        private void AdjustPulseDuration(float delta)
        {
            if (app == null) return;
            var seconds = Mathf.Clamp(app.PulseDurationSeconds + delta, 0f, 10f);
            if (Send(new AtelierCommand(AtelierCommandKind.SetPulseDuration, value: seconds)))
                status?.ShowStatus($"Pulse duration: {seconds:0.0} seconds.");
        }

        private void AdjustMuralSection(int columnDelta, int rowDelta)
        {
            if (app == null) return;
            var section = CalculateMuralSection(
                app.ActiveMuralSection,
                columnDelta,
                rowDelta,
                app.MuralColumns,
                app.MuralRows);
            if (Send(new AtelierCommand(AtelierCommandKind.SelectMuralSection, value: section)))
                status?.ShowStatus(
                    $"Mural mapping section {(char)('A' + section / app.MuralColumns)}{section % app.MuralColumns + 1}.");
        }

        public static int CalculateMuralSection(
            int currentSection,
            int columnDelta,
            int rowDelta,
            int columns,
            int rows)
        {
            columns = Mathf.Max(1, columns);
            rows = Mathf.Max(1, rows);
            var current = Mathf.Clamp(currentSection < 0 ? 0 : currentSection, 0, columns * rows - 1);
            var column = Mathf.Clamp(current % columns + columnDelta, 0, columns - 1);
            var row = Mathf.Clamp(current / columns + rowDelta, 0, rows - 1);
            return row * columns + column;
        }

        private void StartPauseOrResumeVeil()
        {
            if (app == null) return;
            if (app.IsVeilPaused)
                Send(new AtelierCommand(AtelierCommandKind.ResumeVeil));
            else if (app.IsVeilFading)
                Send(new AtelierCommand(AtelierCommandKind.PauseVeil));
            else
                Send(new AtelierCommand(AtelierCommandKind.StartVeil));
        }

        private void ReverseVeilOrReturnToMark()
        {
            if (app != null && app.IsVeilFading)
                Send(new AtelierCommand(AtelierCommandKind.ReverseVeil));
            else
                Send(new AtelierCommand(AtelierCommandKind.ReturnToMark));
        }

        private bool Send(AtelierCommand command)
        {
            if (commandSink == null) return false;
            var result = commandSink.Execute(command);
            if (!result.Accepted)
            {
                status?.ShowStatus(result.Reason);
                if (app != null && app.IsClearViewLatched)
                    status?.ShowClearCue(result.Reason);
            }
            return result.Accepted;
        }

        private static bool ReadButton(XRInputDevice device, InputFeatureUsage<bool> usage)
        {
            return device.isValid && device.TryGetFeatureValue(usage, out var value) && value;
        }

        private static bool Pressed(bool current, ref bool previous)
        {
            var pressed = current && !previous;
            previous = current;
            return pressed;
        }
    }
}
