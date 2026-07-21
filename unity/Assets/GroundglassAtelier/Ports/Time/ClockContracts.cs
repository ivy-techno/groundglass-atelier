using System;

namespace GroundglassAtelier.Ports.Time
{
    public interface IMonotonicClock { double NowSeconds { get; } }
    public interface IUtcClock { DateTimeOffset UtcNow { get; } }
}
