using System;
using GroundglassAtelier.Ports.Input;
using NUnit.Framework;

namespace GroundglassAtelier.Tests.EditMode
{
    public sealed class CommandContractTests
    {
        [Test]
        public void ExplicitZeroDurationMeansImmediateAndOmittedDurationUsesPreference()
        {
            var immediate = new AtelierCommand(AtelierCommandKind.StartVeil, durationSeconds: 0d);
            var omitted = new AtelierCommand(AtelierCommandKind.StartVeil);
            Assert.That(immediate.HasDuration, Is.True);
            Assert.That(immediate.DurationSeconds, Is.Zero);
            Assert.That(omitted.HasDuration, Is.False);
        }

        [Test]
        public void CommandsRejectNonFiniteNumericPayloads()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new AtelierCommand(AtelierCommandKind.SetLayerOpacity, value: double.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => new AtelierCommand(AtelierCommandKind.StartVeil, durationSeconds: double.PositiveInfinity));
        }
    }
}
