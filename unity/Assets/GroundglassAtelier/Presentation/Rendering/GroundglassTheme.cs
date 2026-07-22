using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    public static class GroundglassTheme
    {
        public static readonly Color WarmIvory = FromHex("F1E8D8");
        public static readonly Color Charcoal = FromHex("282520");
        public static readonly Color PaynesGrey = FromHex("46515A");
        public static readonly Color RawUmber = FromHex("735C45");
        public static readonly Color RedOchre = FromHex("A45A42");
        public static readonly Color SoftChalk = FromHex("F4EFE4");
        public static readonly Color TransparentSmoke = FromHex("242321");

        // Compatibility names retained while the older runtime visuals are
        // incrementally moved onto the atelier design tokens.
        public static readonly Color WarmPaper = WarmIvory;
        public static readonly Color PreparedLinen = SoftChalk;
        public static readonly Color BoneBlack = Charcoal;
        public static readonly Color Graphite = PaynesGrey;
        public static readonly Color RedChalk = RedOchre;
        public static readonly Color Slate = PaynesGrey;

        private static Color FromHex(string value)
        {
            return ColorUtility.TryParseHtmlString($"#{value}", out var colour)
                ? colour
                : Color.white;
        }
    }
}
