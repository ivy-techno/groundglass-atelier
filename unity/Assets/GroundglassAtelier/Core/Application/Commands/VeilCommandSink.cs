using System;
using GroundglassAtelier.Core.Domain.Veil;
using GroundglassAtelier.Ports.Input;
using GroundglassAtelier.Ports.Time;

namespace GroundglassAtelier.Core.Application.Commands
{
    public sealed class VeilCommandSink : IAtelierCommandSink
    {
        private readonly VeilController _veil;
        private readonly IMonotonicClock _clock;
        private readonly VeilPreferences _preferences;
        private double _fadeDuration;
        private double _pulseDuration;

        public VeilCommandSink(VeilController veil, IMonotonicClock clock, VeilPreferences preferences)
        {
            _veil = veil ?? throw new ArgumentNullException("veil");
            _clock = clock ?? throw new ArgumentNullException("clock");
            _preferences = preferences ?? throw new ArgumentNullException("preferences");
            _fadeDuration = preferences.FadeDurationSeconds;
            _pulseDuration = preferences.PulseDurationSeconds;
        }

        public VeilSnapshot Snapshot { get { return _veil.Advance(_clock.NowSeconds); } }

        public CommandResult Execute(AtelierCommand command)
        {
            if (command == null) return CommandResult.Reject("A command is required.");
            var now = _clock.NowSeconds;
            switch (command.Kind)
            {
                case AtelierCommandKind.ClearView:
                    _veil.ClearView(now);
                    return CommandResult.Accept();
                case AtelierCommandKind.RestoreView:
                    _veil.RestoreLastVisible(DurationOr(command, _fadeDuration), now);
                    return CommandResult.Accept();
                case AtelierCommandKind.ShowStudyBegin:
                    _veil.BeginShowStudy(_preferences.RevealOpacity, now);
                    return CommandResult.Accept();
                case AtelierCommandKind.ShowStudyEnd:
                    _veil.EndShowStudy(DurationOr(command, _fadeDuration), now);
                    return CommandResult.Accept();
                case AtelierCommandKind.PulseStudy:
                    _veil.Pulse(_preferences.RevealOpacity, DurationOr(command, _pulseDuration), now);
                    return CommandResult.Accept();
                case AtelierCommandKind.StartVeil:
                    _veil.FadeToNominated(DurationOr(command, _fadeDuration), now);
                    return CommandResult.Accept();
                case AtelierCommandKind.ReverseVeil:
                    _veil.Reverse(now);
                    return CommandResult.Accept();
                case AtelierCommandKind.PauseVeil:
                    _veil.Pause(now);
                    return CommandResult.Accept();
                case AtelierCommandKind.ResumeVeil:
                    _veil.Resume(now);
                    return CommandResult.Accept();
                case AtelierCommandKind.SetNominatedOpacity:
                    _veil.SetNominatedOpacity(command.Value);
                    return CommandResult.Accept();
                case AtelierCommandKind.SetFadeDuration:
                    if (command.Value < 0d) return CommandResult.Reject("Fade duration cannot be negative.");
                    _fadeDuration = command.Value;
                    return CommandResult.Accept();
                case AtelierCommandKind.SetPulseDuration:
                    if (command.Value < 0d) return CommandResult.Reject("Pulse duration cannot be negative.");
                    _pulseDuration = command.Value;
                    return CommandResult.Accept();
                default:
                    return CommandResult.Reject("This command belongs to another application service.");
            }
        }

        private static double DurationOr(AtelierCommand command, double fallback)
        {
            return command.HasDuration ? command.DurationSeconds : fallback;
        }
    }
}
