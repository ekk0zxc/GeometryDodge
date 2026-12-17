using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>
    /// Decorative animation behind the menus: blue dots sliding back and forth
    /// and a little red square dodging between them.
    /// </summary>
    public class MenuBackdrop : MonoBehaviour
    {
        class Dot
        {
            public RectTransform rect;
            public float y, speed, offset;
        }

        readonly List<Dot> dots = new List<Dot>();
        RectTransform area;
        RectTransform square;

        public void Build(int dotCount)
        {
            area = (RectTransform)transform;
            for (int i = 0; i < dotCount; i++)
            {
                Image img = UIFactory.CreateImage(transform, "Dot", new Color(ColorPalette.Enemy.r, ColorPalette.Enemy.g, ColorPalette.Enemy.b, 0.22f), SpriteFactory.Circle);
                img.raycastTarget = false;
                UIFactory.Place(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f));
                dots.Add(new Dot
                {
                    rect = img.rectTransform,
                    y = -470f + i * (940f / Mathf.Max(1, dotCount - 1)),
                    speed = 160f + (i % 3) * 70f,
                    offset = i * 377f
                });
            }

            Image sq = UIFactory.CreateImage(transform, "Square", new Color(ColorPalette.Player.r, ColorPalette.Player.g, ColorPalette.Player.b, 0.35f));
            sq.raycastTarget = false;
            square = sq.rectTransform;
            UIFactory.Place(square, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(54f, 54f));
        }

        void Update()
        {
            float t = Time.unscaledTime;
            float width = Mathf.Max(area.rect.width, 1f);
            foreach (Dot d in dots)
            {
                float x = Mathf.PingPong(t * d.speed + d.offset, width) - width / 2f;
                d.rect.anchoredPosition = new Vector2(x, d.y);
            }
            square.anchoredPosition = new Vector2(Mathf.Sin(t * 0.4f) * width * 0.38f, Mathf.Sin(t * 0.9f) * 380f);
        }
    }
}
