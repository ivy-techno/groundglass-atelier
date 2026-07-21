using System;
using System.Collections;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Presentation.Guidance;
using GroundglassAtelier.Presentation.Runtime;
using UnityEngine;

namespace GroundglassAtelier.Demo
{
    public enum DemoStep
    {
        UntreatedPassthrough,
        ReferenceLoaded,
        GroundSet,
        Registered,
        CameraLucida,
        CameraObscura,
        ClaudeGlass,
        CombinedLayers,
        VeilFade,
        DirectWork,
        ShowStudyPulse,
        ClearView,
        MuralOverview,
        MuralSection,
        AlignmentGuidance,
        AtelierObservation,
        IndependentWork
    }

    [DisallowMultipleComponent]
    public sealed class DemoDirector : MonoBehaviour
    {
        [SerializeField] private GroundglassAppController app;
        [SerializeField] private OnlineAtelierGuideClient onlineGuide;
        [SerializeField] private bool autoplay;
        [SerializeField, Min(0.25f)] private float secondsPerStep = 3f;

        private Coroutine autoplayRoutine;
        private DemoStep currentStep;
        private readonly LocalAtelierGuide localGuide = new LocalAtelierGuide();
        private IAtelierCommandSink commandSink;
        private bool guideRequestPending;
        private int guideRequestGeneration;

        public event Action<DemoStep, string> StepChanged;
        public event Action<GuideReply> GuideSpoke;

        public DemoStep CurrentStep => currentStep;

        private void Awake()
        {
            if (commandSink == null)
                commandSink = app;
        }

        public void Initialize(
            GroundglassAppController controller,
            OnlineAtelierGuideClient guideClient = null,
            IAtelierCommandSink commands = null)
        {
            app = controller;
            onlineGuide = guideClient;
            commandSink = commands ?? controller;
        }

        private void Start()
        {
            if (commandSink == null)
                commandSink = app;
            ResetDemo();
            if (autoplay) BeginAutoplay();
        }

        public void ResetDemo()
        {
            StopAutoplay();
            onlineGuide?.CancelPending();
            guideRequestPending = false;
            guideRequestGeneration++;
            currentStep = DemoStep.UntreatedPassthrough;
            ApplyStep(currentStep);
        }

        public void Next()
        {
            if (guideRequestPending)
            {
                ForceLocalGuideFallback();
                return;
            }
            if (app != null && app.IsClearViewLatched) return;
            var next = Mathf.Min((int)currentStep + 1, Enum.GetValues(typeof(DemoStep)).Length - 1);
            currentStep = (DemoStep)next;
            ApplyStep(currentStep);
        }

        public void Previous()
        {
            if (app != null && app.IsClearViewLatched) return;
            onlineGuide?.CancelPending();
            guideRequestPending = false;
            guideRequestGeneration++;
            currentStep = (DemoStep)Mathf.Max(0, (int)currentStep - 1);
            ApplyStep(currentStep);
        }

        public void BeginAutoplay()
        {
            StopAutoplay();
            autoplayRoutine = StartCoroutine(Autoplay());
        }

        public void StopAutoplay()
        {
            if (autoplayRoutine == null) return;
            StopCoroutine(autoplayRoutine);
            autoplayRoutine = null;
        }

        private IEnumerator Autoplay()
        {
            while (currentStep != DemoStep.IndependentWork)
            {
                yield return new WaitForSecondsRealtime(secondsPerStep);
                if (app != null && app.IsClearViewLatched)
                {
                    autoplayRoutine = null;
                    yield break;
                }
                Next();
            }
            autoplayRoutine = null;
        }

        private void ApplyStep(DemoStep step)
        {
            if (app == null) return;

            app.ResetToDirectView();
            app.ConfigureVeil(0f, 2f, 2f);
            var label = step.ToString();
            GuideContext guideContext = null;

            switch (step)
            {
                case DemoStep.UntreatedPassthrough:
                    label = "Untreated passthrough — direct view";
                    break;
                case DemoStep.ReferenceLoaded:
                    label = "Pin View — " + app.ReferenceSourceLabel;
                    break;
                case DemoStep.GroundSet:
                    app.SetLayerState("obscura", true, 0.35f);
                    RestoreImmediately();
                    label = "Set Ground — prepared A1 rehearsal surface";
                    break;
                case DemoStep.Registered:
                    app.SetLayerState("lucida", true, 0.18f);
                    RestoreImmediately();
                    label = "Register — prepared fixture aligned; Set My Ground is available in Tools";
                    break;
                case DemoStep.CameraLucida:
                    app.SetLayerState("lucida", true, 0.30f);
                    RestoreImmediately();
                    label = "Camera Lucida — placement and proportion";
                    break;
                case DemoStep.CameraObscura:
                    app.SetLayerState("obscura", true, 0.58f);
                    RestoreImmediately();
                    label = "Camera Obscura — frame, horizon, divisions";
                    break;
                case DemoStep.ClaudeGlass:
                    app.SetLayerState("claude", true, 0.45f);
                    RestoreImmediately();
                    label = "Claude Glass — pinned reference, five values";
                    break;
                case DemoStep.CombinedLayers:
                    SetCombinedLayers();
                    RestoreImmediately();
                    label = "Combined layers — restrained alpha budget";
                    break;
                case DemoStep.VeilFade:
                    SetCombinedLayers();
                    RestoreImmediately();
                    commandSink.Execute(new AtelierCommand(AtelierCommandKind.StartVeil, durationSeconds: 2f));
                    label = "Veil — assistance receding";
                    break;
                case DemoStep.DirectWork:
                    label = "Direct work — registration remains";
                    break;
                case DemoStep.ShowStudyPulse:
                    SetCombinedLayers();
                    commandSink.Execute(new AtelierCommand(AtelierCommandKind.PulseStudy, durationSeconds: 2f));
                    label = "Show Study — two-second reference pulse";
                    break;
                case DemoStep.ClearView:
                    SetCombinedLayers();
                    RestoreImmediately();
                    commandSink.Execute(AtelierCommand.ClearView());
                    label = "Clear View — assistance hidden immediately";
                    break;
                case DemoStep.MuralOverview:
                    app.SetLayerState("lucida", true, 0.18f);
                    app.SetMuralState(true, -1);
                    RestoreImmediately();
                    label = "Mural rehearsal — orientation-balanced six-section grid";
                    break;
                case DemoStep.MuralSection:
                    app.SetLayerState("lucida", true, 0.24f);
                    app.SetMuralState(true, 4);
                    RestoreImmediately();
                    label = "Mural rehearsal — local section cue (grid only)";
                    break;
                case DemoStep.AlignmentGuidance:
                    app.SetViewpointMark();
                    label = "Return to Mark - mark captured; shift safely, then left-stick click to evaluate";
                    break;
                case DemoStep.AtelierObservation:
                    guideContext = CreateGuideContext();
                    label = onlineGuide != null && onlineGuide.IsConfigured
                        ? "Atelier Guide - requesting one GPT-5.6 observation"
                        : "Atelier Guide - local observational fallback";
                    break;
                case DemoStep.IndependentWork:
                    label = "Return to independent work";
                    break;
            }

            var stepHandler = StepChanged;
            if (stepHandler != null) stepHandler(step, label);
            if (guideContext != null) RequestGuideObservation(guideContext);
        }

        private void RequestGuideObservation(GuideContext context)
        {
            guideRequestPending = true;
            var requestGeneration = ++guideRequestGeneration;
            if (onlineGuide == null)
            {
                PublishGuide(requestGeneration, localGuide.Observe(context));
                return;
            }

            onlineGuide.RequestObservation(
                "What is one relationship I could compare before returning to direct observation?",
                context,
                reply => PublishGuide(requestGeneration, reply));
        }

        public void ForceLocalGuideFallback()
        {
            onlineGuide?.CancelPending();
            guideRequestPending = false;
            var requestGeneration = ++guideRequestGeneration;
            PublishGuide(requestGeneration, localGuide.Observe(CreateGuideContext()));
        }

        private GuideContext CreateGuideContext()
        {
            return new GuideContext
            {
                trackingState = app == null ? "Unknown" : app.TrackingStateLabel,
                activeLayers = app == null ? new string[0] : app.GetActiveLayerIds(),
                veilOpacity = app == null ? 0f : app.EffectiveVeilOpacity,
                referenceStatus = "Demo"
            };
        }

        private void PublishGuide(int requestGeneration, GuideReply reply)
        {
            if (requestGeneration != guideRequestGeneration || reply == null) return;
            guideRequestPending = false;
            var guideHandler = GuideSpoke;
            if (guideHandler != null) guideHandler(reply);
            if (currentStep == DemoStep.AtelierObservation)
            {
                var stepHandler = StepChanged;
                if (stepHandler != null)
                    stepHandler(currentStep, reply.source + " - " + reply.observation);
            }
        }

        private void SetCombinedLayers()
        {
            app.SetLayerState("lucida", true, 0.30f);
            app.SetLayerState("obscura", true, 0.40f);
            app.SetLayerState("claude", true, 0.20f);
        }

        private void RestoreImmediately()
        {
            commandSink.Execute(new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "demo-sequence",
                durationSeconds: 0d));
        }

        private void OnDisable()
        {
            onlineGuide?.CancelPending();
            guideRequestPending = false;
            guideRequestGeneration++;
            StopAutoplay();
        }
    }
}
