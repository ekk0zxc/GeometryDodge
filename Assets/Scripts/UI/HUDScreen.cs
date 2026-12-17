using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>
    /// In-game bar at the top of the screen: difficulty, coins, deaths,
    /// time and a pause button. Also shows short center messages.
    /// </summary>
    public class HUDScreen : UIScreen
    {
        public const float BarHeight = 84f;

        Text difficultyText, coinsText, deathsText, timeText, messageText;
        float messageUntil;

        protected override void OnBuild()
        {
            Image bar = UIFactory.CreateImage(transform, "Top Bar", ColorPalette.HudBar);
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(0f, BarHeight);

            difficultyText = CreateBarText(bar.transform, 0.02f, 300f, TextAnchor.MiddleLeft, 40);
            difficultyText.fontStyle = FontStyle.Bold;

            // Coin icon + count
            Image coinIcon = UIFactory.CreateImage(bar.transform, "Coin Icon", ColorPalette.Coin, SpriteFactory.Circle);
            UIFactory.Place(coinIcon.rectTransform, new Vector2(0.3f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(34f, 34f));
            coinsText = CreateBarText(bar.transform, 0.3f, 220f, TextAnchor.MiddleLeft, 36);

            deathsText = CreateBarText(bar.transform, 0.47f, 300f, TextAnchor.MiddleLeft, 36);
            timeText = CreateBarText(bar.transform, 0.66f, 320f, TextAnchor.MiddleLeft, 36);

            Button pause = UIFactory.CreateButton(bar.transform, "II  PAUSE", ColorPalette.ButtonGray, () => Game.TogglePause(), 28);
            UIFactory.Place((RectTransform)pause.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-20f, 0f), new Vector2(210f, 60f));

            messageText = UIFactory.CreateText(transform, "", 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(messageText, 3f);
            UIFactory.Place(messageText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -BarHeight - 50f), new Vector2(1400f, 60f));
        }

        static Text CreateBarText(Transform parent, float anchorX, float width, TextAnchor alignment, int size)
        {
            Text t = UIFactory.CreateText(parent, "", size, Color.white, alignment);
            UIFactory.Place(t.rectTransform, new Vector2(anchorX, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(width, 70f));
            return t;
        }

        protected override void OnShow()
        {
            messageText.text = "";
            messageUntil = 0f;
        }

        void Update()
        {
            LevelManager level = LevelManager.Current;
            if (level != null)
            {
                difficultyText.text = level.Data.name.ToUpper();
                difficultyText.color = level.Data.accent;
                coinsText.text = level.CoinsCollected + " / " + level.TotalCoins;
                deathsText.text = "DEATHS  " + level.Deaths;
                timeText.text = "TIME  " + ProgressManager.FormatTime(level.ElapsedTime);
            }

            // Fade the message out (uses real time so it also works while paused).
            float remaining = messageUntil - Time.unscaledTime;
            Color c = messageText.color;
            c.a = Mathf.Clamp01(remaining / 0.4f);
            messageText.color = c;
        }

        public void ShowMessage(string text)
        {
            messageText.text = text;
            messageUntil = Time.unscaledTime + 2.2f;
        }
    }
}
