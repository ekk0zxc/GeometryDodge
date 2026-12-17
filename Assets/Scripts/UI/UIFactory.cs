using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>
    /// Small helpers that build Unity UI (uGUI) elements in code:
    /// canvases, panels, text, buttons, sliders and layout groups.
    /// </summary>
    public static class UIFactory
    {
        static Font font;

        public static Font Font
        {
            get
            {
                if (font == null)
                {
#if UNITY_2022_2_OR_NEWER
                    font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
                    font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
                }
                return font;
            }
        }

        // ---------- Basic building blocks ----------

        public static Canvas CreateCanvas(string name, Transform parent, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Makes a RectTransform fill its parent (with optional margins).</summary>
        public static void Stretch(RectTransform rt, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>Places a RectTransform at an anchor point with a fixed size.</summary>
        public static void Place(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
        }

        public static Image CreateImage(Transform parent, string name, Color color, Sprite sprite = null, bool sliced = false)
        {
            RectTransform rt = CreateRect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            if (sliced) img.type = Image.Type.Sliced;
            return img;
        }

        /// <summary>A rounded panel.</summary>
        public static Image CreatePanel(Transform parent, string name, Color color)
        {
            return CreateImage(parent, name, color, SpriteFactory.RoundedRect, true);
        }

        public static Text CreateText(Transform parent, string content, int fontSize, Color color,
                                      TextAnchor alignment = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            RectTransform rt = CreateRect("Text", parent);
            var text = rt.gameObject.AddComponent<Text>();
            text.font = Font;
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.fontStyle = style;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        public static void AddShadow(Graphic graphic, float distance = 3f)
        {
            var shadow = graphic.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(distance, -distance);
        }

        public static Button CreateButton(Transform parent, string label, Color color, UnityAction onClick, int fontSize = 34)
        {
            Image img = CreatePanel(parent, label + " Button", color);
            var button = img.gameObject.AddComponent<Button>();
            button.targetGraphic = img;

            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.highlightedColor = Color.white;
            colors.selectedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            // Keyboard focus stays off buttons so Space / arrows never click them by accident.
            var nav = new Navigation();
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;

            Text text = CreateText(img.transform, label, fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(text.rectTransform);
            AddShadow(text, 2f);

            button.onClick.AddListener(() =>
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            });
            if (onClick != null) button.onClick.AddListener(onClick);
            return button;
        }

        public static Text ButtonLabel(Button button)
        {
            return button.GetComponentInChildren<Text>();
        }

        public static Slider CreateSlider(Transform parent, float value, Color fillColor, UnityAction<float> onChanged)
        {
            RectTransform root = CreateRect("Slider", parent);
            var slider = root.gameObject.AddComponent<Slider>();

            Image background = CreatePanel(root, "Background", new Color(1f, 1f, 1f, 0.12f));
            Stretch(background.rectTransform, 0f, 0f, 8f, 8f);

            RectTransform fillArea = CreateRect("Fill Area", root);
            Stretch(fillArea, 6f, 6f, 8f, 8f);
            Image fill = CreatePanel(fillArea, "Fill", fillColor);
            fill.rectTransform.sizeDelta = Vector2.zero;

            RectTransform handleArea = CreateRect("Handle Area", root);
            Stretch(handleArea, 14f, 14f, 0f, 0f);
            Image handle = CreateImage(handleArea, "Handle", Color.white, SpriteFactory.Circle);
            handle.rectTransform.sizeDelta = new Vector2(30f, 0f);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = value;
            var nav = new Navigation();
            nav.mode = Navigation.Mode.None;
            slider.navigation = nav;
            if (onChanged != null) slider.onValueChanged.AddListener(onChanged);
            return slider;
        }

        // ---------- Layout ----------

        public static VerticalLayoutGroup AddVerticalLayout(GameObject go, float spacing, TextAnchor alignment, RectOffset padding = null)
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            if (padding != null) layout.padding = padding;
            return layout;
        }

        public static HorizontalLayoutGroup AddHorizontalLayout(GameObject go, float spacing, TextAnchor alignment, RectOffset padding = null)
        {
            var layout = go.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            if (padding != null) layout.padding = padding;
            return layout;
        }

        /// <summary>Sets the preferred size used by layout groups.</summary>
        public static LayoutElement SetSize(Component c, float width, float height)
        {
            LayoutElement le = c.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = width;
            le.preferredHeight = height;
            le.minWidth = width;
            le.minHeight = height;
            var rt = c.transform as RectTransform;
            if (rt != null) rt.sizeDelta = new Vector2(width, height);
            return le;
        }

        /// <summary>A horizontal row (e.g. label + control) inside a vertical layout.</summary>
        public static RectTransform CreateRow(Transform parent, float width, float height, float spacing)
        {
            RectTransform row = CreateRect("Row", parent);
            AddHorizontalLayout(row.gameObject, spacing, TextAnchor.MiddleLeft);
            SetSize(row, width, height);
            return row;
        }

        /// <summary>Full-screen darkening layer used behind pop-up windows.</summary>
        public static Image CreateOverlay(Transform parent)
        {
            Image overlay = CreateImage(parent, "Overlay", ColorPalette.Overlay);
            Stretch(overlay.rectTransform);
            return overlay;
        }

        /// <summary>A centered rounded card with a vertical layout, for pop-ups.</summary>
        public static RectTransform CreateCard(Transform parent, float width, float height)
        {
            Image card = CreatePanel(parent, "Card", ColorPalette.Panel);
            Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
            AddVerticalLayout(card.gameObject, 18f, TextAnchor.MiddleCenter, new RectOffset(40, 40, 40, 40));
            return card.rectTransform;
        }
    }
}
