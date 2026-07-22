using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Ports.Input
{
    public enum AtelierCommandKind
    {
        ClearView,
        RestoreView,
        ShowStudyBegin,
        ShowStudyEnd,
        PulseStudy,
        StartVeil,
        ReverseVeil,
        PauseVeil,
        ResumeVeil,
        SetNominatedOpacity,
        SetFadeDuration,
        SetPulseDuration,
        ResetDemo,
        SetLayerOpacity,
        ToggleLayer,
        SelectMuralSection,
        ReturnToMark
    }

    public sealed class AtelierCommand
    {
        public AtelierCommand(
            AtelierCommandKind kind,
            string targetId = "",
            double value = 0d,
            double durationSeconds = -1d,
            string text = "")
        {
            Numeric.RequireFinite(value, "value");
            Numeric.RequireFinite(durationSeconds, "durationSeconds");
            if (durationSeconds < 0d && durationSeconds != -1d) throw new System.ArgumentOutOfRangeException("durationSeconds");
            Kind = kind;
            TargetId = targetId ?? string.Empty;
            Value = value;
            DurationSeconds = durationSeconds;
            Text = text ?? string.Empty;
        }

        public AtelierCommandKind Kind { get; private set; }
        public string TargetId { get; private set; }
        public double Value { get; private set; }
        public double DurationSeconds { get; private set; }
        public bool HasDuration { get { return DurationSeconds >= 0d; } }
        public string Text { get; private set; }

        public static AtelierCommand ClearView() { return new AtelierCommand(AtelierCommandKind.ClearView); }
        public static AtelierCommand RestoreView(double durationSeconds)
        {
            return new AtelierCommand(
                AtelierCommandKind.RestoreView,
                targetId: "explicit-user",
                durationSeconds: durationSeconds);
        }
    }

    public sealed class CommandResult
    {
        private CommandResult(bool accepted, string reason)
        {
            Accepted = accepted;
            Reason = reason ?? string.Empty;
        }
        public bool Accepted { get; private set; }
        public string Reason { get; private set; }
        public static CommandResult Accept() { return new CommandResult(true, string.Empty); }
        public static CommandResult Reject(string reason) { return new CommandResult(false, reason); }
    }

    public interface IAtelierCommandSink
    {
        CommandResult Execute(AtelierCommand command);
    }
}
