using System;
using GroundglassAtelier.Core.Domain.Geometry;

namespace GroundglassAtelier.Core.Domain.Veil
{
    public enum VeilState { Visible, Fading, Paused, HoldReveal, Pulse, Veiled, ClearViewLatched }

    [Serializable]
    public sealed class VeilPreferences
    {
        public VeilPreferences(double nominatedOpacity, double fadeDurationSeconds, double pulseDurationSeconds, double revealOpacity = 1d)
        {
            Numeric.RequireFinite(fadeDurationSeconds, "fadeDurationSeconds");
            Numeric.RequireFinite(pulseDurationSeconds, "pulseDurationSeconds");
            if (fadeDurationSeconds < 0d || pulseDurationSeconds < 0d) throw new ArgumentOutOfRangeException("Durations cannot be negative.");
            NominatedOpacity = Numeric.Clamp01(nominatedOpacity);
            FadeDurationSeconds = fadeDurationSeconds;
            PulseDurationSeconds = pulseDurationSeconds;
            RevealOpacity = Numeric.Clamp01(revealOpacity);
        }

        public double NominatedOpacity { get; private set; }
        public double FadeDurationSeconds { get; private set; }
        public double PulseDurationSeconds { get; private set; }
        public double RevealOpacity { get; private set; }
    }

    [Serializable]
    public struct VeilSnapshot
    {
        public readonly VeilState State;
        public readonly double EffectiveOpacity;
        public readonly double TargetOpacity;
        public readonly double NominatedOpacity;

        public VeilSnapshot(VeilState state, double effectiveOpacity, double targetOpacity, double nominatedOpacity)
        {
            State = state;
            EffectiveOpacity = effectiveOpacity;
            TargetOpacity = targetOpacity;
            NominatedOpacity = nominatedOpacity;
        }
    }

    public sealed class VeilController
    {
        private VeilState _state;
        private double _current;
        private double _start;
        private double _target;
        private double _transitionStart;
        private double _transitionDuration;
        private double _lastTime;
        private double _lastVisible;
        private double _nominated;
        private double _pausedRemaining;
        private SuspendedState _suspended;

        private struct SuspendedState
        {
            public bool HasValue;
            public double Current;
            public double Target;
            public double Remaining;
            public VeilState State;
        }

        public VeilController(double initialOpacity, double nominatedOpacity, double initialTimeSeconds = 0d)
        {
            Numeric.RequireFinite(initialTimeSeconds, "initialTimeSeconds");
            if (initialTimeSeconds < 0d) throw new ArgumentOutOfRangeException("initialTimeSeconds");
            _current = Numeric.Clamp01(initialOpacity);
            _start = _current;
            _target = _current;
            _nominated = Numeric.Clamp01(nominatedOpacity);
            _lastVisible = _current > Numeric.Epsilon ? _current : 1d;
            _lastTime = initialTimeSeconds;
            _state = _current > Numeric.Epsilon ? VeilState.Visible : VeilState.Veiled;
        }

        public VeilSnapshot Snapshot { get { return new VeilSnapshot(_state, _current, _target, _nominated); } }

        public VeilSnapshot Advance(double nowSeconds)
        {
            EnsureMonotonic(nowSeconds);
            if (_state == VeilState.Fading)
            {
                var elapsed = nowSeconds - _transitionStart;
                var progress = _transitionDuration <= Numeric.Epsilon ? 1d : Numeric.Clamp01(elapsed / _transitionDuration);
                _current = _start + ((_target - _start) * progress);
                if (progress >= 1d)
                {
                    _state = _current <= Numeric.Epsilon ? VeilState.Veiled : VeilState.Visible;
                    if (_state == VeilState.Visible) RememberVisible(_current);
                }
            }
            else if (_state == VeilState.Pulse && nowSeconds >= _transitionStart + _transitionDuration)
            {
                RestoreSuspended(nowSeconds, 0d);
            }
            _lastTime = nowSeconds;
            return Snapshot;
        }

        public VeilSnapshot FadeTo(double targetOpacity, double durationSeconds, double nowSeconds)
        {
            Numeric.RequireFinite(durationSeconds, "durationSeconds");
            if (durationSeconds < 0d) throw new ArgumentOutOfRangeException("durationSeconds");
            var clampedTarget = Numeric.Clamp01(targetOpacity);
            Advance(nowSeconds);
            if (_state == VeilState.ClearViewLatched) return Snapshot;
            if (_current > Numeric.Epsilon && clampedTarget < _current) RememberVisible(_current);
            _suspended.HasValue = false;
            _state = VeilState.Fading;
            _start = _current;
            _target = clampedTarget;
            _transitionStart = nowSeconds;
            _transitionDuration = durationSeconds;
            if (durationSeconds <= Numeric.Epsilon) return Advance(nowSeconds);
            return Snapshot;
        }

        public VeilSnapshot FadeToNominated(double durationSeconds, double nowSeconds)
        {
            return FadeTo(_nominated, durationSeconds, nowSeconds);
        }

        public void SetNominatedOpacity(double opacity) { _nominated = Numeric.Clamp01(opacity); }

        public VeilSnapshot RetargetActiveFade(double targetOpacity, double nowSeconds)
        {
            var clampedTarget = Numeric.Clamp01(targetOpacity);
            Advance(nowSeconds);
            if (_state == VeilState.Fading)
            {
                var remaining = Math.Max(0d, _transitionDuration - (nowSeconds - _transitionStart));
                _start = _current;
                _target = clampedTarget;
                _transitionStart = nowSeconds;
                _transitionDuration = remaining;
                if (remaining <= Numeric.Epsilon) return Advance(nowSeconds);
            }
            else if (_state == VeilState.Paused)
            {
                _target = clampedTarget;
            }
            return Snapshot;
        }

        public VeilSnapshot RetimeActiveFade(double remainingDurationSeconds, double nowSeconds)
        {
            Numeric.RequireFinite(remainingDurationSeconds, "remainingDurationSeconds");
            if (remainingDurationSeconds < 0d) throw new ArgumentOutOfRangeException("remainingDurationSeconds");
            Advance(nowSeconds);
            if (_state == VeilState.Fading)
            {
                _start = _current;
                _transitionStart = nowSeconds;
                _transitionDuration = remainingDurationSeconds;
                if (remainingDurationSeconds <= Numeric.Epsilon) return Advance(nowSeconds);
            }
            else if (_state == VeilState.Paused)
            {
                _pausedRemaining = remainingDurationSeconds;
            }
            return Snapshot;
        }

        public VeilSnapshot Reverse(double nowSeconds)
        {
            Advance(nowSeconds);
            if (_state != VeilState.Fading) return Snapshot;
            var oldStart = _start;
            var speed = _transitionDuration <= Numeric.Epsilon ? 0d : Math.Abs(_target - oldStart) / _transitionDuration;
            var newTarget = oldStart;
            var distance = Math.Abs(newTarget - _current);
            _start = _current;
            _target = newTarget;
            _transitionStart = nowSeconds;
            _transitionDuration = speed <= Numeric.Epsilon ? 0d : distance / speed;
            if (_transitionDuration <= Numeric.Epsilon) return Advance(nowSeconds);
            return Snapshot;
        }

        public VeilSnapshot Pause(double nowSeconds)
        {
            Advance(nowSeconds);
            if (_state != VeilState.Fading) return Snapshot;
            _pausedRemaining = Math.Max(0d, _transitionDuration - (nowSeconds - _transitionStart));
            _state = VeilState.Paused;
            return Snapshot;
        }

        public VeilSnapshot Resume(double nowSeconds)
        {
            Advance(nowSeconds);
            if (_state != VeilState.Paused) return Snapshot;
            _start = _current;
            _transitionStart = nowSeconds;
            _transitionDuration = _pausedRemaining;
            _state = VeilState.Fading;
            if (_pausedRemaining <= Numeric.Epsilon) return Advance(nowSeconds);
            return Snapshot;
        }

        public VeilSnapshot BeginShowStudy(double revealOpacity, double nowSeconds)
        {
            Advance(nowSeconds);
            if (_state == VeilState.ClearViewLatched) return Snapshot;
            var clampedReveal = Numeric.Clamp01(revealOpacity);
            if (_state == VeilState.HoldReveal) return Snapshot;
            if (_state == VeilState.Pulse)
            {
                _current = clampedReveal;
                _target = _current;
                _state = VeilState.HoldReveal;
                return Snapshot;
            }
            CaptureSuspended(nowSeconds);
            _current = clampedReveal;
            _target = _current;
            _state = VeilState.HoldReveal;
            return Snapshot;
        }

        public VeilSnapshot EndShowStudy(double returnDurationSeconds, double nowSeconds)
        {
            Numeric.RequireFinite(returnDurationSeconds, "returnDurationSeconds");
            if (returnDurationSeconds < 0d) throw new ArgumentOutOfRangeException("returnDurationSeconds");
            Advance(nowSeconds);
            if (_state != VeilState.HoldReveal) return Snapshot;
            return RestoreSuspended(nowSeconds, returnDurationSeconds);
        }

        public VeilSnapshot Pulse(double revealOpacity, double pulseDurationSeconds, double nowSeconds)
        {
            Numeric.RequireFinite(pulseDurationSeconds, "pulseDurationSeconds");
            if (pulseDurationSeconds < 0d) throw new ArgumentOutOfRangeException("pulseDurationSeconds");
            Advance(nowSeconds);
            if (_state == VeilState.ClearViewLatched) return Snapshot;
            if (_state == VeilState.HoldReveal) return Snapshot;
            if (_state != VeilState.Pulse) CaptureSuspended(nowSeconds);
            _current = Numeric.Clamp01(revealOpacity);
            _target = _current;
            _state = VeilState.Pulse;
            _transitionStart = nowSeconds;
            _transitionDuration = pulseDurationSeconds;
            if (pulseDurationSeconds <= Numeric.Epsilon) return Advance(nowSeconds);
            return Snapshot;
        }

        public VeilSnapshot ClearView(double nowSeconds)
        {
            Advance(nowSeconds);
            if (_state == VeilState.Visible) RememberVisible(_current);
            _suspended.HasValue = false;
            _current = 0d;
            _start = 0d;
            _target = 0d;
            _transitionDuration = 0d;
            _state = VeilState.ClearViewLatched;
            return Snapshot;
        }

        public VeilSnapshot RestoreLastVisible(double durationSeconds, double nowSeconds)
        {
            Numeric.RequireFinite(durationSeconds, "durationSeconds");
            if (durationSeconds < 0d) throw new ArgumentOutOfRangeException("durationSeconds");
            if (_state != VeilState.ClearViewLatched) Advance(nowSeconds);
            else
            {
                EnsureMonotonic(nowSeconds);
                _state = VeilState.Veiled;
            }
            return FadeTo(_lastVisible > Numeric.Epsilon ? _lastVisible : 1d, durationSeconds, nowSeconds);
        }

        private void CaptureSuspended(double nowSeconds)
        {
            _suspended.HasValue = true;
            _suspended.Current = _current;
            _suspended.Target = _state == VeilState.Fading || _state == VeilState.Paused ? _target : _nominated;
            _suspended.State = _state;
            _suspended.Remaining = _state == VeilState.Fading
                ? Math.Max(0d, _transitionDuration - (nowSeconds - _transitionStart))
                : (_state == VeilState.Paused ? _pausedRemaining : 0d);
        }

        private VeilSnapshot RestoreSuspended(double nowSeconds, double requestedDuration)
        {
            var target = _suspended.HasValue ? _suspended.Target : _nominated;
            var duration = requestedDuration > Numeric.Epsilon
                ? requestedDuration
                : (_suspended.HasValue ? _suspended.Remaining : 0d);
            _suspended.HasValue = false;
            _state = _current <= Numeric.Epsilon ? VeilState.Veiled : VeilState.Visible;
            var rememberedVisible = _lastVisible;
            var snapshot = FadeTo(target, duration, nowSeconds);
            _lastVisible = rememberedVisible;
            return snapshot;
        }

        private void RememberVisible(double opacity)
        {
            if (opacity > Numeric.Epsilon) _lastVisible = Numeric.Clamp01(opacity);
        }

        private void EnsureMonotonic(double nowSeconds)
        {
            Numeric.RequireFinite(nowSeconds, "nowSeconds");
            if (nowSeconds + Numeric.Epsilon < _lastTime) throw new ArgumentOutOfRangeException("nowSeconds", "Veil time must be monotonic.");
        }
    }
}
