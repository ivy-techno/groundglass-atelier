using GroundglassAtelier.Ports.Input;
using UnityEngine;

namespace GroundglassAtelier.Presentation.Runtime
{
    public enum InstrumentChoice
    {
        DirectView,
        SetGround,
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
            "Set My Ground - A2 portrait",
            "Camera Lucida - pinned placement",
            "Camera Obscura - frame and divisions",
            "Claude Glass - Frozen reference",
            "Combined optics - restrained",
            "Mural mapping fixture - grid only"
        };

        private static readonly string[] TitleLabels =
        {
            "Direct View",
            "Set Ground",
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
        private int selection;

        public bool IsVisible { get; private set; }
        public int Selection => selection;
        public string AdjustableLayerId { get; private set; } = string.Empty;
        public InstrumentChoice CurrentChoice { get; private set; } = InstrumentChoice.DirectView;

        public void Initialize(
            GroundglassAppController controller,
            IAtelierCommandSink sink,
            MinimalStatusView view,
            FourCornerCaptureController captureController = null)
        {
            app = controller;
            commandSink = sink ?? controller;
            statusView = view;
            groundCapture = captureController;
            if (app != null) app.ClearViewChanged += OnClearViewChanged;
            statusView?.SetInstrumentMenu(false, selection, Labels);
        }

        public void Toggle()
        {
            IsVisible = !IsVisible;
            statusView?.SetInstrumentMenu(IsVisible, selection, Labels);
        }

        public void Close()
        {
            IsVisible = false;
            statusView?.SetInstrumentMenu(false, selection, Labels);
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
            if (!IsVisible || Labels.Length == 0 || delta == 0) return;
            selection = (selection + delta + Labels.Length) % Labels.Length;
            statusView?.SetInstrumentMenu(true, selection, Labels);
        }

        public void Choose()
        {
            if (!IsVisible || app == null) return;

            CurrentChoice = (InstrumentChoice)selection;
            app.ResetToDirectView();
            app.ConfigureVeil(0.25f, 10f, 2f);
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
                case InstrumentChoice.CameraLucida:
                    AdjustableLayerId = "lucida";
                    app.SetLayerState("lucida", true, 0.30f);
                    RestoreStudy();
                    break;
                case InstrumentChoice.CameraObscura:
                    AdjustableLayerId = "obscura";
                    app.SetLayerState("obscura", true, 0.56f);
                    RestoreStudy();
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
                    break;
            }

            IsVisible = false;
            statusView?.SetCurrentInstrument(TitleLabels[selection]);
            statusView?.SetInstrumentMenu(false, selection, Labels);
        }

        private void RestoreStudy()
        {
            var result = commandSink.Execute(new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "instrument-choice",
                durationSeconds: 0.12d));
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
