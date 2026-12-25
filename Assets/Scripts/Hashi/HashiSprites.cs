using UnityEngine;

namespace Puentes.Hashi
{
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class HashiSprites
    {
        private static Sprite _circle;
        private static Sprite _ring;
        private static Sprite _roundedRect;

        public static Sprite Circle
        {
            get
            {
                if (_circle == null)
                    _circle = CreateCircleSprite(128, 0f);
                return _circle;
            }
        }

        public static Sprite Ring
        {
            get
            {
                if (_ring == null)
                    _ring = CreateCircleSprite(128, 0.80f);
                return _ring;
            }
        }

        public static Sprite RoundedRect
        {
            get
            {
                if (_roundedRect == null)
                    _roundedRect = CreateRoundedRectSprite(64, 14f);
                return _roundedRect;
            }
        }

        private static Sprite CreateCircleSprite(int size, float innerRadiusRatio)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            float outer = half - 1.5f;
            float inner = outer * innerRadiusRatio;

            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    float alpha = Mathf.Clamp01(outer - dist + 1f);
                    if (innerRadiusRatio > 0f)
                        alpha *= Mathf.Clamp01(dist - inner + 1f);

                    byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite CreateRoundedRectSprite(int size, float radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            var pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = Mathf.Abs(x - half) - (half - radius - 1f);
                    float py = Mathf.Abs(y - half) - (half - radius - 1f);
                    float outside = new Vector2(Mathf.Max(px, 0f), Mathf.Max(py, 0f)).magnitude;
                    float inside = Mathf.Min(Mathf.Max(px, py), 0f);
                    float dist = outside + inside - radius;

                    float alpha = Mathf.Clamp01(-dist + 1f);
                    byte a = (byte)Mathf.RoundToInt(alpha * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, a);
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply();
            float border = radius + 2f;
            return Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(border, border, border, border));
        }

        public static Font GetBuiltinFont()
        {
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null) return font;
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font != null) return font;
            return Font.CreateDynamicFontFromOSFont(new[] { "DejaVu Sans", "Liberation Sans", "Ubuntu", "Arial" }, 24);
        }
    }
}
