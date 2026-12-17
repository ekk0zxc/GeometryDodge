using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>Final victory screen shown after completing the Hard level.</summary>
    public class VictoryScreen : UIScreen
    {
        Text runText, summaryText;
        LevelResult result;

        protected override void OnBuild()
        {
            UIFactory.CreateOverlay(transform);

            RectTransform backdrop = UIFactory.CreateRect("Backdrop", transform);
            UIFactory.Stretch(backdrop);
            backdrop.gameObject.AddComponent<MenuBackdrop>().Build(7);

            RectTransform card = UIFactory.CreateCard(transform, 1000f, 780f);

            Text title = UIFactory.CreateText(card, "YOU ESCAPED!", 96, ColorPalette.ButtonYellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(title, 6f);
            UIFactory.SetSize(title, 900f, 120f);

            Text sub = UIFactory.CreateText(card, "Easy, Medium and Hard are all complete. Congratulations!", 32, Color.white);
            UIFactory.SetSize(sub, 900f, 50f);

            runText = UIFactory.CreateText(card, "", 36, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.SetSize(runText, 900f, 60f);

            summaryText = UIFactory.CreateText(card, "", 30, ColorPalette.TextDim);
            UIFactory.SetSize(summaryText, 900f, 200f);

            RectTransform buttons = UIFactory.CreateRow(card, 900f, 90f, 24f);
            buttons.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            UIFactory.SetSize(UIFactory.CreateButton(buttons, "PLAY HARD AGAIN", ColorPalette.ButtonYellow, () => Game.RestartLevel()), 320f, 80f);
            UIFactory.SetSize(UIFactory.CreateButton(buttons, "LEVEL SELECT", ColorPalette.ButtonBlue, () => Game.ShowLevelSelect()), 260f, 80f);
            UIFactory.SetSize(UIFactory.CreateButton(buttons, "MAIN MENU", ColorPalette.ButtonGray, () => Game.ShowMainMenu()), 240f, 80f);
        }

        public void Show(LevelResult levelResult)
        {
            result = levelResult;
            Show();
        }

        protected override void OnShow()
        {
            runText.text = "Hard cleared in " + ProgressManager.FormatTime(result.time) + " with " + result.deaths +
                           (result.deaths == 1 ? " death" : " deaths") + (result.isNewBestTime ? "  (new best!)" : "");

            string lines = "BEST RESULTS\n";
            float totalTime = 0f;
            int totalDeaths = 0;
            for (int i = 0; i < LevelDatabase.Levels.Length; i++)
            {
                float t = ProgressManager.BestTime(i);
                int d = ProgressManager.BestDeaths(i);
                totalTime += Mathf.Max(t, 0f);
                totalDeaths += Mathf.Max(d, 0);
                lines += LevelDatabase.Levels[i].name + ":  " + ProgressManager.FormatTime(t) + "   •   " + d + " deaths\n";
            }
            lines += "Total:  " + ProgressManager.FormatTime(totalTime) + "   •   " + totalDeaths + " deaths";
            summaryText.text = lines;
        }
    }
}
