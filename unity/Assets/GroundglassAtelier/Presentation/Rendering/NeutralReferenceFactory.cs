using UnityEngine;

namespace GroundglassAtelier.Presentation.Rendering
{
    public static class NeutralReferenceFactory
    {
        public static Texture2D CreateCalibrationFixture(int width = 512, int height = 362)
        {
            width = Mathf.Max(64, width);
            height = Mathf.Max(64, height);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, true, false)
            {
                name = "Demo calibration fixture — not artwork",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            var pixels = new Color32[width * height];
            var aspect = width / (float)height;
            for (var y = 0; y < height; y++)
            {
                var normalizedY = y / (float)(height - 1);
                for (var x = 0; x < width; x++)
                {
                    var normalizedX = x / (float)(width - 1);
                    var colour = Background(normalizedX, normalizedY);

                    if (InsideCircle(normalizedX, normalizedY, 0.25f, 0.58f, 0.13f, aspect))
                    {
                        colour = GroundglassTheme.Slate;
                    }
                    else if (normalizedX > 0.47f && normalizedX < 0.73f && normalizedY > 0.36f && normalizedY < 0.66f)
                    {
                        colour = GroundglassTheme.RawUmber;
                    }
                    else if (InsideTriangle(
                        new Vector2(normalizedX, normalizedY),
                        new Vector2(0.68f, 0.18f),
                        new Vector2(0.91f, 0.18f),
                        new Vector2(0.84f, 0.48f)))
                    {
                        colour = GroundglassTheme.RedChalk;
                    }

                    if (Mathf.Abs(normalizedY - 0.72f) < 0.0035f)
                    {
                        colour = GroundglassTheme.Graphite;
                    }

                    if (normalizedY < 0.12f)
                    {
                        var step = Mathf.Clamp(Mathf.FloorToInt(normalizedX * 7f), 0, 6);
                        var value = step / 6f;
                        colour = new Color(value, value, value, 1f);
                    }

                    pixels[y * width + x] = colour;
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return texture;
        }

        private static Color Background(float x, float y)
        {
            var paper = GroundglassTheme.WarmPaper;
            var linen = GroundglassTheme.PreparedLinen;
            var horizontal = Mathf.Lerp(0.92f, 1.05f, x);
            var vertical = Mathf.Lerp(0.8f, 1f, y);
            return Color.Lerp(linen, paper, 0.55f) * (horizontal * vertical);
        }

        private static bool InsideCircle(
            float x,
            float y,
            float centreX,
            float centreY,
            float radius,
            float aspect)
        {
            var offsetX = (x - centreX) * aspect;
            var offsetY = y - centreY;
            return offsetX * offsetX + offsetY * offsetY <= radius * radius;
        }

        private static bool InsideTriangle(Vector2 point, Vector2 a, Vector2 b, Vector2 c)
        {
            var first = Sign(point, a, b);
            var second = Sign(point, b, c);
            var third = Sign(point, c, a);
            var hasNegative = first < 0f || second < 0f || third < 0f;
            var hasPositive = first > 0f || second > 0f || third > 0f;
            return !(hasNegative && hasPositive);
        }

        private static float Sign(Vector2 first, Vector2 second, Vector2 third)
        {
            return (first.x - third.x) * (second.y - third.y)
                - (second.x - third.x) * (first.y - third.y);
        }
    }
}
