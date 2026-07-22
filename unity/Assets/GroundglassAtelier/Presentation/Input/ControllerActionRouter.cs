using System;
using System.Collections.Generic;
using GroundglassAtelier.Ports.Input;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GroundglassAtelier.Presentation.Input
{
    [DisallowMultipleComponent]
    public sealed class ControllerActionRouter : MonoBehaviour
    {
        [Header("Command destination")]
        [SerializeField] private MonoBehaviour commandSinkComponent;

        [Header("Safety and reveal")]
        [SerializeField] private InputActionReference clearViewAction;
        [SerializeField] private InputActionReference restoreViewAction;
        [SerializeField] private InputActionReference showStudyAction;
        [SerializeField] private InputActionReference pulseStudyAction;

        [Header("Veil")]
        [SerializeField] private InputActionReference startVeilAction;
        [SerializeField] private InputActionReference reverseVeilAction;
        [SerializeField] private InputActionReference pauseVeilAction;
        [SerializeField] private InputActionReference resumeVeilAction;
        [SerializeField, Min(0f)] private float restoreDurationSeconds = 0.15f;
        [SerializeField, Min(0f)] private float pulseDurationSeconds = 0.75f;
        [SerializeField, Min(0f)] private float veilDurationSeconds = 10f;

        [Header("Study controls")]
        [SerializeField] private InputActionReference toggleLayerAction;
        [SerializeField] private InputActionReference layerOpacityAction;
        [SerializeField] private string layerTargetId = "lucida";
        [SerializeField] private InputActionReference selectMuralSectionAction;
        [SerializeField] private string muralSectionId = "B2";
        [SerializeField, Min(0)] private int muralSectionIndex = 4;
        [SerializeField] private InputActionReference returnToMarkAction;
        [SerializeField] private InputActionReference resetDemoAction;

        [Header("Lifecycle")]
        [SerializeField] private bool manageActionLifecycle = true;

        private readonly HashSet<InputAction> _managedActions = new HashSet<InputAction>();
        private IAtelierCommandSink _commandSink;
        private bool _showStudyHeld;
        private bool _missingSinkReported;

        public event Action<AtelierCommand, CommandResult> CommandHandled;

        private void Awake()
        {
            ResolveCommandSink();
        }

        private void OnEnable()
        {
            SubscribePerformed(clearViewAction, OnClearView);
            SubscribePerformed(restoreViewAction, OnRestoreView);
            SubscribeHold(showStudyAction, OnShowStudyStarted, OnShowStudyEnded);
            SubscribePerformed(pulseStudyAction, OnPulseStudy);
            SubscribePerformed(startVeilAction, OnStartVeil);
            SubscribePerformed(reverseVeilAction, OnReverseVeil);
            SubscribePerformed(pauseVeilAction, OnPauseVeil);
            SubscribePerformed(resumeVeilAction, OnResumeVeil);
            SubscribePerformed(toggleLayerAction, OnToggleLayer);
            SubscribePerformed(layerOpacityAction, OnLayerOpacity);
            SubscribePerformed(selectMuralSectionAction, OnSelectMuralSection);
            SubscribePerformed(returnToMarkAction, OnReturnToMark);
            SubscribePerformed(resetDemoAction, OnResetDemo);

            if (manageActionLifecycle)
            {
                foreach (var action in _managedActions)
                    action.Enable();
            }
        }

        private void OnDisable()
        {
            if (_showStudyHeld)
            {
                _showStudyHeld = false;
                Send(new AtelierCommand(AtelierCommandKind.ShowStudyEnd, durationSeconds: restoreDurationSeconds));
            }

            UnsubscribePerformed(clearViewAction, OnClearView);
            UnsubscribePerformed(restoreViewAction, OnRestoreView);
            UnsubscribeHold(showStudyAction, OnShowStudyStarted, OnShowStudyEnded);
            UnsubscribePerformed(pulseStudyAction, OnPulseStudy);
            UnsubscribePerformed(startVeilAction, OnStartVeil);
            UnsubscribePerformed(reverseVeilAction, OnReverseVeil);
            UnsubscribePerformed(pauseVeilAction, OnPauseVeil);
            UnsubscribePerformed(resumeVeilAction, OnResumeVeil);
            UnsubscribePerformed(toggleLayerAction, OnToggleLayer);
            UnsubscribePerformed(layerOpacityAction, OnLayerOpacity);
            UnsubscribePerformed(selectMuralSectionAction, OnSelectMuralSection);
            UnsubscribePerformed(returnToMarkAction, OnReturnToMark);
            UnsubscribePerformed(resetDemoAction, OnResetDemo);

            if (manageActionLifecycle)
            {
                foreach (var action in _managedActions)
                    action.Disable();
            }

            _managedActions.Clear();
        }

        public void SetCommandSink(IAtelierCommandSink commandSink)
        {
            _commandSink = commandSink;
            _missingSinkReported = false;
        }

        private void OnClearView(InputAction.CallbackContext context)
        {
            Send(AtelierCommand.ClearView());
        }

        private void OnRestoreView(InputAction.CallbackContext context)
        {
            Send(AtelierCommand.RestoreView(restoreDurationSeconds));
        }

        private void OnShowStudyStarted(InputAction.CallbackContext context)
        {
            if (_showStudyHeld)
                return;

            _showStudyHeld = true;
            Send(new AtelierCommand(AtelierCommandKind.ShowStudyBegin));
        }

        private void OnShowStudyEnded(InputAction.CallbackContext context)
        {
            if (!_showStudyHeld)
                return;

            _showStudyHeld = false;
            Send(new AtelierCommand(AtelierCommandKind.ShowStudyEnd, durationSeconds: restoreDurationSeconds));
        }

        private void OnPulseStudy(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.PulseStudy, durationSeconds: pulseDurationSeconds));
        }

        private void OnStartVeil(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.StartVeil, value: -1d, durationSeconds: veilDurationSeconds));
        }

        private void OnPauseVeil(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.PauseVeil));
        }

        private void OnReverseVeil(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.ReverseVeil));
        }

        private void OnResumeVeil(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.ResumeVeil));
        }

        private void OnToggleLayer(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.ToggleLayer, targetId: layerTargetId));
        }

        private void OnLayerOpacity(InputAction.CallbackContext context)
        {
            var opacity = Mathf.Clamp01(context.ReadValue<float>());
            Send(new AtelierCommand(AtelierCommandKind.SetLayerOpacity, targetId: layerTargetId, value: opacity));
        }

        private void OnSelectMuralSection(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(
                AtelierCommandKind.SelectMuralSection,
                targetId: muralSectionId,
                value: muralSectionIndex));
        }

        private void OnReturnToMark(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.ReturnToMark));
        }

        private void OnResetDemo(InputAction.CallbackContext context)
        {
            Send(new AtelierCommand(AtelierCommandKind.ResetDemo));
        }

        private void Send(AtelierCommand command)
        {
            if (_commandSink == null)
                ResolveCommandSink();

            if (_commandSink == null)
            {
                if (!_missingSinkReported)
                {
                    _missingSinkReported = true;
                    Debug.LogError("Controller input has no component implementing IAtelierCommandSink.", this);
                }
                return;
            }

            var result = _commandSink.Execute(command) ?? CommandResult.Reject("The command sink returned no result.");
            var handler = CommandHandled;
            if (handler != null)
                handler(command, result);

            if (!result.Accepted)
                Debug.LogWarning("Controller command " + command.Kind + " was rejected: " + result.Reason, this);
        }

        private void ResolveCommandSink()
        {
            _commandSink = commandSinkComponent as IAtelierCommandSink;
            if (commandSinkComponent != null && _commandSink == null && !_missingSinkReported)
            {
                _missingSinkReported = true;
                Debug.LogError("The assigned command sink component does not implement IAtelierCommandSink.", this);
            }
        }

        private void SubscribePerformed(
            InputActionReference reference,
            Action<InputAction.CallbackContext> performed)
        {
            var action = reference == null ? null : reference.action;
            if (action == null)
                return;

            action.performed += performed;
            _managedActions.Add(action);
        }

        private void SubscribeHold(
            InputActionReference reference,
            Action<InputAction.CallbackContext> started,
            Action<InputAction.CallbackContext> canceled)
        {
            var action = reference == null ? null : reference.action;
            if (action == null)
                return;

            action.started += started;
            action.canceled += canceled;
            _managedActions.Add(action);
        }

        private static void UnsubscribePerformed(
            InputActionReference reference,
            Action<InputAction.CallbackContext> performed)
        {
            var action = reference == null ? null : reference.action;
            if (action != null)
                action.performed -= performed;
        }

        private static void UnsubscribeHold(
            InputActionReference reference,
            Action<InputAction.CallbackContext> started,
            Action<InputAction.CallbackContext> canceled)
        {
            var action = reference == null ? null : reference.action;
            if (action == null)
                return;

            action.started -= started;
            action.canceled -= canceled;
        }
    }
}
