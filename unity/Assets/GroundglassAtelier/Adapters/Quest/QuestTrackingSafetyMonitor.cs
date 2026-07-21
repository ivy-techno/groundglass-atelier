using System;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Ports.View;
using UnityEngine;

namespace GroundglassAtelier.Adapters.Quest
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-90)]
    public sealed class QuestTrackingSafetyMonitor : MonoBehaviour, IAtelierCommandSink
    {
        [SerializeField] private QuestOpenXRViewSource viewSource;
        [SerializeField] private MonoBehaviour commandSinkComponent;

        private IAtelierCommandSink _commandSink;
        private TrackingStatus _currentTracking;

        public event Action<TrackingStatus> PreciseOverlayRevoked;

        public bool IsSafetyLatched { get; private set; } = true;
        public bool CanAcknowledgeRegistration =>
            _currentTracking != null && _currentTracking.AllowsPreciseOverlay;

        private void Reset()
        {
            viewSource = GetComponent<QuestOpenXRViewSource>();
        }

        private void Awake()
        {
            if (viewSource == null)
                viewSource = GetComponent<QuestOpenXRViewSource>();
            ResolveCommandSink();
        }

        private void OnEnable()
        {
            if (viewSource == null)
                viewSource = GetComponent<QuestOpenXRViewSource>();
            if (viewSource != null)
                viewSource.TrackingChanged += OnTrackingChanged;
        }

        private void OnDisable()
        {
            if (viewSource != null)
                viewSource.TrackingChanged -= OnTrackingChanged;
        }

        public void SetCommandSink(IAtelierCommandSink commandSink)
        {
            if (ReferenceEquals(commandSink, this))
                throw new ArgumentException("The tracking safety monitor cannot delegate commands to itself.", "commandSink");
            _commandSink = commandSink;
        }

        public void SetViewSource(QuestOpenXRViewSource source)
        {
            if (ReferenceEquals(viewSource, source))
                return;

            if (isActiveAndEnabled && viewSource != null)
                viewSource.TrackingChanged -= OnTrackingChanged;

            viewSource = source;

            if (isActiveAndEnabled && viewSource != null)
                viewSource.TrackingChanged += OnTrackingChanged;
        }

        public void Initialize(QuestOpenXRViewSource source, IAtelierCommandSink commandSink)
        {
            SetViewSource(source);
            SetCommandSink(commandSink);
        }

        public CommandResult Execute(AtelierCommand command)
        {
            if (command == null)
                return CommandResult.Reject("A command is required.");

            if (IsSafetyLatched && CanRevealPreciseOverlay(command.Kind))
                return CommandResult.Reject("Tracking and registration must be verified before restoring precise guidance.");

            if (_commandSink == null)
                ResolveCommandSink();
            if (_commandSink == null)
                return CommandResult.Reject("No downstream command sink is assigned.");

            return _commandSink.Execute(command);
        }

        public bool AcknowledgeRegistrationVerified()
        {
            if (_currentTracking == null || !_currentTracking.AllowsPreciseOverlay)
                return false;

            IsSafetyLatched = false;
            return true;
        }

        private void OnTrackingChanged(TrackingStatus tracking)
        {
            _currentTracking = tracking;
            if (tracking.AllowsPreciseOverlay || IsSafetyLatched)
                return;

            IsSafetyLatched = true;
            if (_commandSink == null)
                ResolveCommandSink();

            if (_commandSink != null)
            {
                var result = _commandSink.Execute(AtelierCommand.ClearView());
                if (!result.Accepted)
                    Debug.LogWarning("Clear View was rejected after tracking became unsafe: " + result.Reason, this);
            }
            else
            {
                Debug.LogError("Tracking became unsafe, but no IAtelierCommandSink is assigned for Clear View.", this);
            }

            var handler = PreciseOverlayRevoked;
            if (handler != null)
                handler(tracking);
        }

        private void ResolveCommandSink()
        {
            _commandSink = commandSinkComponent as IAtelierCommandSink;
            if (ReferenceEquals(_commandSink, this))
            {
                _commandSink = null;
                Debug.LogError("The tracking safety monitor cannot delegate commands to itself.", this);
                return;
            }
            if (commandSinkComponent != null && _commandSink == null)
                Debug.LogError("The assigned command sink component does not implement IAtelierCommandSink.", this);
        }

        private static bool CanRevealPreciseOverlay(AtelierCommandKind kind)
        {
            switch (kind)
            {
                case AtelierCommandKind.RestoreView:
                case AtelierCommandKind.ShowStudyBegin:
                case AtelierCommandKind.PulseStudy:
                case AtelierCommandKind.StartVeil:
                case AtelierCommandKind.ReverseVeil:
                case AtelierCommandKind.ResumeVeil:
                    return true;
                default:
                    return false;
            }
        }
    }
}
