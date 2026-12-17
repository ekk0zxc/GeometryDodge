using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Creates all sprites in code, so the project needs no image files.
    /// Each sprite is created once and then reused.
    /// </summary>
    public static class SpriteFactory
    {
        static Sprite square, circle, rounded, lockIcon, checkIcon;

        /// <summary>White 1x1 world-unit square.</summary>
        public static Sprite Square { get { if (square == null) square = MakeSquare(); return square; } }

        /// <summary>White circle, 1 world unit wide.</summary>
        public static Sprite Circle { get { if (circle == null) circle = MakeCircle(); return circle; } }

        /// <summary>White rounded rectangle for UI (9-sliced).</summary>
        public static Sprite RoundedRect { get { if (rounded == null) rounded = MakeRounded(); return rounded; } }

        public static Sprite LockIcon { get { if (lockIcon == null) lockIcon = MakeLock(); return lockIcon; } }
        public static Sprite CheckIcon { get { if (checkIcon == null) checkIcon = MakeCheck(); return checkIcon; } }

        static Texture2D NewTexture(int width, int height)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            return tex;
        }

        /// <summary>Builds a white texture whose alpha comes from the given function.</summary>
        static Texture2D AlphaTexture(int size, System.Func<float, float, float> alphaAt)
        {
            Texture2D tex = NewTexture(size, size);
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float a = Mathf.Clamp01(alphaAt(x + 0.5f, y + 0.5f));
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }

        static Sprite MakeSquare()
        {
            Texture2D tex = AlphaTexture(8, (x, y) => 1f);
            tex.filterMode = FilterMode.Point;
            return Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
        }

        static Sprite MakeCircle()
        {
            const int size = 128;
            float radius = size / 2f - 1f;
            Texture2D tex = AlphaTexture(size, (x, y) =>
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f, size / 2f));
                return radius - d + 0.5f;
            });
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        }

        /// <summary>Signed distance from a point to a rounded box (negative = inside).</summary>
        static float RoundedBoxDistance(Vector2 p, Vector2 center, Vector2 halfSize, float radius)
        {
            Vector2 q = new Vector2(Mathf.Abs(p.x - center.x), Mathf.Abs(p.y - center.y)) - (halfSize - Vector2.one * radius);
            Vector2 outside = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f));
            return outside.magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - radius;
        }

        static Sprite MakeRounded()
        {
            const int size = 64;
            Texture2D tex = AlphaTexture(size, (x, y) =>
                0.5f - RoundedBoxDistance(new Vector2(x, y), new Vector2(32f, 32f), new Vector2(31.5f, 31.5f), 14f));
            const float b = 20f;
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(b, b, b, b));
        }

        static Sprite MakeLock()
        {
            const int size = 64;
            Texture2D tex = AlphaTexture(size, (x, y) =>
            {
                Vector2 p = new Vector2(x, y);
                // Body
                float body = 0.5f - RoundedBoxDistance(p, new Vector2(32f, 20f), new Vector2(21f, 17f), 5f);
                // Shackle: a ring (top half) plus two short legs
                float shackle;
                if (y >= 36f)
                    shackle = 0.5f - (Mathf.Abs(Vector2.Distance(p, new Vector2(32f, 36f)) - 13f) - 3.5f);
                else if (y >= 30f)
                    shackle = 0.5f - (Mathf.Abs(Mathf.Abs(x - 32f) - 13f) - 3.5f);
                else
                    shackle = 0f;
                float a = Mathf.Max(Mathf.Clamp01(body), Mathf.Clamp01(shackle));
                // Keyhole
                float hole = 0.5f - (Vector2.Distance(p, new Vector2(32f, 23f)) - 4.5f);
                float slot = (Mathf.Abs(x - 32f) < 2f && y > 11f && y < 23f) ? 1f : 0f;
                return a * (1f - Mathf.Max(Mathf.Clamp01(hole), slot));
            });
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        static Sprite MakeCheck()
        {
            const int size = 64;
            Texture2D tex = AlphaTexture(size, (x, y) =>
            {
                Vector2 p = new Vector2(x, y);
                float d = Mathf.Min(SegmentDistance(p, new Vector2(12f, 33f), new Vector2(26f, 18f)),
                                    SegmentDistance(p, new Vector2(26f, 18f), new Vector2(53f, 47f)));
                return 4.5f - d + 0.5f;
            });
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        /// <summary>Adds a colored sprite as a child object (used for all game visuals).</summary>
        public static SpriteRenderer AddVisual(Transform parent, string name, Sprite sprite, Color color, float scale, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return sr;
        }
    }
}
