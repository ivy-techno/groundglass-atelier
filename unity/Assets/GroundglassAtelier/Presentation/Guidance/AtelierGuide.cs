using System;

namespace GroundglassAtelier.Presentation.Guidance
{
    [Serializable]
    public sealed class GuideContext
    {
        public string studyTitle;
        public string referenceStatus;
        public string[] activeLayers;
        public float veilOpacity;
        public float horizonOffset;
        public float viewpointOffset;
        public string trackingState;
        public string activeMuralSection;
        public string artistNote;
    }

    [Serializable]
    public sealed class GuideRequest
    {
        public string question;
        public GuideContext context;
    }

    [Serializable]
    public sealed class GuideReply
    {
        public string source;
        public string model;
        public string observation;
        public string suggestedAction;
        public bool shouldInterrupt;
    }

    public interface IAtelierGuide
    {
        GuideReply Observe(GuideContext context);
    }

    public sealed class LocalAtelierGuide : IAtelierGuide
    {
        public GuideReply Observe(GuideContext context)
        {
            context = context ?? new GuideContext();
            if (!string.Equals(context.trackingState, "Tracking", StringComparison.OrdinalIgnoreCase))
            {
                return Reply(
                    "Tracking confidence is low. Clear View and verify the ground?",
                    "Clear View",
                    true);
            }

            if (Math.Abs(context.viewpointOffset) > 0.04f)
                return Reply("The viewpoint has shifted. Return to your mark?", "Return to Mark", true);

            if (Math.Abs(context.horizonOffset) > 0.03f)
                return Reply("Would you like to compare the horizon with the saved view?", "Show Study", false);

            if (context.veilOpacity > 0.5f)
                return Reply("Can you identify the largest connected value mass with less assistance?", "Reduce Veil", false);

            if (!string.IsNullOrWhiteSpace(context.activeMuralSection))
                return Reply("Can you locate this section from its neighbouring register marks?", null, false);

            return Reply("Where is the largest connected dark mass?", null, false);
        }

        private static GuideReply Reply(string observation, string action, bool interrupt)
        {
            return new GuideReply
            {
                source = "Local observational fallback",
                model = "rules-v1",
                observation = observation,
                suggestedAction = action,
                shouldInterrupt = interrupt
            };
        }
    }
}

