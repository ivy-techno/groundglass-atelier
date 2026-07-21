using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    public static class GroundglassTheme
    {
        public static readonly Color WarmPaper = FromHex("E7DDC9");
        public static readonly Color PreparedLinen = FromHex("D5C7AE");
        public static readonly Color BoneBlack = FromHex("211F1B");
        public static readonly Color Graphite = FromHex("4B4741");
        public static readonly Color RawUmber = FromHex("725B45");
        public static readonly Color RedChalk = FromHex("A05C47");
        public static readonly Color Slate = FromHex("414646");

        private static Color FromHex(string value)
        {
            return ColorUtility.TryParseHtmlString($"#{value}", out var colour)
                ? colour
                : Color.white;
        }
    }
}

