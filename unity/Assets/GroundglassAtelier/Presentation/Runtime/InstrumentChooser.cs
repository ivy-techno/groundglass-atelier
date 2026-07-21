using GroundglassAtelier.Ports.Input;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Runtime
{
    public enum InstrumentChoice
    {
        DirectView,
        SetGround,
        StudyPlacement,
        CameraLucida,
        CameraObscura,
        ClaudeGlassFrozen,
        CombinedOptics,
        Mural
    }

    [DisallowMultipleComponent]
    public sealed class InstrumentChooser : MonoBehaviour
    {
        private static readonly string[] Labels =
        {
            "Direct View",
            "Set Ground",
            "Place Study",
            "Camera Lucida",
            "Camera Obscura",
            "Claude Glass",
            "Combined Optics",
            "Mural Mapping"
        };

        private static readonly string[] TitleLabels =
        {
            "Direct View",
            "Set Ground",
            "Place Study",
            "Camera Lucida",
            "Camera Obscura",
            "Claude Glass",
            "Combined Optics",
            "Mural"
        };

        private GroundglassAppController app;
        private IAtelierCommandSink commandSink;
        private MinimalStatusView statusView;
        private FourCornerCaptureController groundCapture;
        private StudyPlacementRuntimeController studyPlacement;
        private int selection;

        public bool IsVisible { get; private set; }
        public bool IsShowingNote { get; private set; }
        public int Selection => selection;
        public string AdjustableLayerId { get; private set; } = string.Empty;
        public InstrumentChoice CurrentChoice { get; private set; } = InstrumentChoice.DirectView;

        public void Initialize(
            GroundglassAppController controller,
            IAtelierCommandSink sink,
            MinimalStatusView view,
            FourCornerCaptureController captureController = null,
            StudyPlacementRuntimeController placementController = null)
        {
            app = controller;
            commandSink = sink ?? controller;
            statusView = view;
            groundCapture = captureController;
            studyPlacement = placementController;
            if (app != null) app.ClearViewChanged += OnClearViewChanged;
            statusView?.SetInstrumentMenu(false, selection, Labels);
        }

        public void Toggle()
        {
            IsShowingNote = false;
            IsVisible = !IsVisible;
            statusView?.SetInstrumentMenu(IsVisible, selection, Labels);
        }

        public void Close()
        {
            IsShowingNote = false;
            IsVisible = false;
            statusView?.SetInstrumentMenu(false, selection, Labels);
        }

        public void ToggleNote()
        {
            if (!IsVisible) return;

            if (IsShowingNote)
            {
                IsShowingNote = false;
                statusView?.SetInstrumentMenu(true, selection, Labels);
                return;
            }

            if (!InstrumentNotesCatalog.TryGet((InstrumentChoice)selection, out var note)) return;
            IsShowingNote = true;
            statusView?.ShowInstrumentNote(note);
        }

        public void CycleAdjustableLayer(int direction)
        {
            if (CurrentChoice != InstrumentChoice.CombinedOptics || direction == 0) return;
            var current = AdjustableLayerId == "obscura" ? 1 : (AdjustableLayerId == "claude" ? 2 : 0);
            current = (current + (direction > 0 ? 1 : 2)) % 3;
            AdjustableLayerId = current == 0 ? "lucida" : (current == 1 ? "obscura" : "claude");
            statusView?.ShowStatus("Combined layer focus: " + AdjustableLayerId + ". Right stick vertical adjusts it.");
        }

        public void Move(int delta)
        {
            if (!IsVisible || IsShowingNote || Labels.Length == 0 || delta == 0) return;
            selection = (selection + delta + Labels.Length) % Labels.Length;
            statusView?.SetInstrumentMenu(true, selection, Labels);
        }

        public void Choose()
        {
            if (!IsVisible || app == null) return;
            if (IsShowingNote)
            {
                ToggleNote();
                return;
            }

            CurrentChoice = (InstrumentChoice)selection;
            if (CurrentChoice == InstrumentChoice.StudyPlacement)
            {
                if (studyPlacement == null || !studyPlacement.BeginOrEditPlacement())
                {
                    statusView?.ShowStatus("Study placement could not open. Restore tracking and the drawing surface, then try again.");
                    return;
                }

                AdjustableLayerId = "lucida";
                IsVisible = false;
                statusView?.SetCurrentInstrument(TitleLabels[selection]);
                statusView?.SetInstrumentMenu(false, selection, Labels);
                return;
            }

            app.ResetToDirectView();
            app.ConfigureVeil(0.65f, 10f, 2f);
            switch ((InstrumentChoice)selection)
            {
                case InstrumentChoice.DirectView:
                    AdjustableLayerId = string.Empty;
                    break;
                case InstrumentChoice.SetGround:
                    AdjustableLayerId = string.Empty;
                    if (groundCapture == null || !groundCapture.BeginGuidedCapture())
                        statusView?.ShowStatus("Set Ground could not start. Keep the headset and right controller tracked, then try again.");
                    break;
                case InstrumentChoice.StudyPlacement:
                    break;
                case InstrumentChoice.CameraLucida:
                    AdjustableLayerId = "lucida";
                    app.SetLayerState("lucida", true, 0.65f);
                    RestoreStudy();
                    break;
                case InstrumentChoice.CameraObscura:
                    AdjustableLayerId = "obscura";
                    app.SetLayerState("obscura", true, 0.56f);
                    RestoreStudy();
                    statusView?.ShowStatus(
                        "Camera Obscura: the 3 × 3 guide marks thirds, centre axes and horizon relationships—a measured aid to composition, not a required formula.");
                    break;
                case InstrumentChoice.ClaudeGlassFrozen:
                    AdjustableLayerId = "claude";
                    app.SetLayerState("claude", true, 0.42f);
                    RestoreStudy();
                    break;
                case InstrumentChoice.CombinedOptics:
                    AdjustableLayerId = "lucida";
                    app.SetLayerState("lucida", true, 0.26f);
                    app.SetLayerState("obscura", true, 0.38f);
                    app.SetLayerState("claude", true, 0.20f);
                    RestoreStudy();
                    break;
                case InstrumentChoice.Mural:
                    AdjustableLayerId = "lucida";
                    app.SetLayerState("lucida", true, 0.18f);
                    app.SetMuralState(true, -1);
                    RestoreStudy();
                    statusView?.ShowStatus(
                        $"Mural Mapping: artists have long squared drawings to transfer them section by section. This {app.MuralColumns} × {app.MuralRows} grid keeps the six sections close to square.");
                    break;
            }

            IsVisible = false;
            statusView?.SetCurrentInstrument(TitleLabels[selection]);
            statusView?.SetInstrumentMenu(false, selection, Labels);
        }

        private void RestoreStudy()
        {
            var result = commandSink.Execute(new AtelierCommand(
                AtelierCommandKind.StartVeil,
                targetId: "instrument-choice",
                durationSeconds: 0d));
            if (!result.Accepted) statusView?.ShowStatus(result.Reason);
        }

        private void OnClearViewChanged(bool active, string reason)
        {
            if (active) Close();
        }

        private void OnDestroy()
        {
            if (app != null) app.ClearViewChanged -= OnClearViewChanged;
        }
    }
}
