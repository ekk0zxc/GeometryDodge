using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>Shown after finishing Easy or Medium: time, deaths and what's next.</summary>
    public class LevelCompleteScreen : UIScreen
    {
        Text categoryText, timeText, deathsText, extraText;
        Button nextButton;
        LevelResult result;

        protected override void OnBuild()
        {
            UIFactory.CreateOverlay(transform);
            RectTransform card = UIFactory.CreateCard(transform, 900f, 640f);

            Text title = UIFactory.CreateText(card, "LEVEL COMPLETED!", 76, ColorPalette.Zone, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(title, 5f);
            UIFactory.SetSize(title, 800f, 100f);

            categoryText = UIFactory.CreateText(card, "", 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.SetSize(categoryText, 800f, 56f);

            timeText = UIFactory.CreateText(card, "", 40, Color.white);
            UIFactory.SetSize(timeText, 800f, 52f);

            deathsText = UIFactory.CreateText(card, "", 40, Color.white);
            UIFactory.SetSize(deathsText, 800f, 52f);

            extraText = UIFactory.CreateText(card, "", 30, ColorPalette.ButtonYellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.SetSize(extraText, 800f, 80f);

            RectTransform buttons = UIFactory.CreateRow(card, 800f, 90f, 24f);
            buttons.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleCenter;
            nextButton = UIFactory.CreateButton(buttons, "NEXT LEVEL", ColorPalette.ButtonGreen, () => Game.NextLevel());
            UIFactory.SetSize(nextButton, 260f, 80f);
            UIFactory.SetSize(UIFactory.CreateButton(buttons, "RETRY", ColorPalette.ButtonYellow, () => Game.RestartLevel()), 220f, 80f);
            UIFactory.SetSize(UIFactory.CreateButton(buttons, "MAIN MENU", ColorPalette.ButtonGray, () => Game.ShowMainMenu()), 260f, 80f);
        }

        public void Show(LevelResult levelResult)
        {
            result = levelResult;
            Show();
        }

        protected override void OnShow()
        {
            LevelData data = LevelDatabase.Levels[result.levelIndex];
            categoryText.text = data.name.ToUpper();
            categoryText.color = data.accent;
            timeText.text = "Time:  " + ProgressManager.FormatTime(result.time);
            deathsText.text = "Deaths:  " + result.deaths;

            string extra = "";
            if (result.isNewBestTime) extra += "New best time!\n";
            int next = result.levelIndex + 1;
            if (result.isFirstCompletion && next < LevelDatabase.Levels.Length)
                extra += LevelDatabase.Levels[next].name + " unlocked!";
            extraText.text = extra.TrimEnd('\n');

            nextButton.gameObject.SetActive(next < LevelDatabase.Levels.Length);
        }

        void Update()
        {
            // Enter = next level, for quick keyboard play.
            if (InputHelper.ConfirmPressed() && nextButton.gameObject.activeSelf) Game.NextLevel();
        }
    }
}
