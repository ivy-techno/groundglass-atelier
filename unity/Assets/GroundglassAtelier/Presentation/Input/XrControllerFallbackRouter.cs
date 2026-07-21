using GroundglassAtelier.Ports.Input;
using UnityEngine;
using UnityEngine.XR;

namespace GroundglassAtelier.Presentation.Input
{
    /// <summary>
    /// Asset-free controller bindings for the first physical smoke test.
    /// Replace this component with ControllerActionRouter for the rehearsed build.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class XrControllerFallbackRouter : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour commandSinkComponent;
        [SerializeField] private XRNode safetyHand = XRNode.LeftHand;
        [SerializeField] private XRNode actionHand = XRNode.RightHand;
        [SerializeField, Min(0f)] private float showStudyReleaseSeconds = 0.15f;
        [SerializeField, Min(0f)] private float pulseSeconds = 0.75f;
        [SerializeField, Min(0f)] private float veilSeconds = 10f;

        private IAtelierCommandSink _commandSink;
        private bool _clearPressed;
        private bool _showPressed;
        private bool _pulsePressed;
        private bool _veilPressed;
        private bool _missingSinkReported;

        public string BindingSummary
        {
            get
            {
                return "Left Primary: Clear View; Right Primary hold: Show Study; " +
                       "Right Secondary: Pulse; Right thumbstick click: Veil.";
            }
        }

        private void Awake()
        {
            ResolveCommandSink();
        }

        private void Update()
        {
            PollSafetyHand();
            PollActionHand();
        }

        private void OnDisable()
        {
            if (_showPressed)
                Send(new AtelierCommand(AtelierCommandKind.ShowStudyEnd, durationSeconds: showStudyReleaseSeconds));

            _clearPressed = false;
            _showPressed = false;
            _pulsePressed = false;
            _veilPressed = false;
        }

        public void SetCommandSink(IAtelierCommandSink commandSink)
        {
            _commandSink = commandSink;
            _missingSinkReported = false;
        }

        private void PollSafetyHand()
        {
            var device = InputDevices.GetDeviceAtXRNode(safetyHand);
            TryReadButton(device, CommonUsages.primaryButton, out var clearPressed);

            if (clearPressed && !_clearPressed)
                Send(AtelierCommand.ClearView());
            _clearPressed = clearPressed;
        }

        private void PollActionHand()
        {
            var device = InputDevices.GetDeviceAtXRNode(actionHand);
            TryReadButton(device, CommonUsages.primaryButton, out var showPressed);
            TryReadButton(device, CommonUsages.secondaryButton, out var pulsePressed);
            TryReadButton(device, CommonUsages.primary2DAxisClick, out var veilPressed);

            if (showPressed != _showPressed)
            {
                Send(showPressed
                    ? new AtelierCommand(AtelierCommandKind.ShowStudyBegin)
                    : new AtelierCommand(AtelierCommandKind.ShowStudyEnd, durationSeconds: showStudyReleaseSeconds));
            }

            if (pulsePressed && !_pulsePressed)
                Send(new AtelierCommand(AtelierCommandKind.PulseStudy, durationSeconds: pulseSeconds));

            if (veilPressed && !_veilPressed)
                Send(new AtelierCommand(AtelierCommandKind.StartVeil, value: -1d, durationSeconds: veilSeconds));

            _showPressed = showPressed;
            _pulsePressed = pulsePressed;
            _veilPressed = veilPressed;
        }

        private static bool TryReadButton(
            InputDevice device,
            InputFeatureUsage<bool> usage,
            out bool pressed)
        {
            if (!device.isValid)
            {
                pressed = false;
                return false;
            }

            return device.TryGetFeatureValue(usage, out pressed);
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
                    Debug.LogError("Fallback controller input has no IAtelierCommandSink.", this);
                }
                return;
            }

            var result = _commandSink.Execute(command);
            if (result != null && !result.Accepted)
                Debug.LogWarning("Fallback controller command " + command.Kind + " was rejected: " + result.Reason, this);
        }

        private void ResolveCommandSink()
        {
            _commandSink = commandSinkComponent as IAtelierCommandSink;
            if (commandSinkComponent != null && _commandSink == null && !_missingSinkReported)
            {
                _missingSinkReported = true;
                Debug.LogError("The assigned fallback input component does not implement IAtelierCommandSink.", this);
            }
        }
    }
}
