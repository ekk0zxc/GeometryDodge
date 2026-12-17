using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>
    /// Shows the three difficulty categories. Locked ones are greyed out with a
    /// lock icon; completed ones show a check mark and best results.
    /// </summary>
    public class LevelSelectScreen : UIScreen
    {
        class Card
        {
            public Button button;
            public CanvasGroup group;
            public Image icon;
            public Text status;
            public Text best;
        }

        Card[] cards;

        protected override void OnBuild()
        {
            Image bg = UIFactory.CreateImage(transform, "Background", ColorPalette.Background);
            UIFactory.Stretch(bg.rectTransform);

            Text title = UIFactory.CreateText(transform, "SELECT DIFFICULTY", 80, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(title, 5f);
            UIFactory.Place(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1400f, 110f));

            RectTransform row = UIFactory.CreateRect("Cards", transform);
            UIFactory.Place(row, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(1600f, 620f));
            UIFactory.AddHorizontalLayout(row.gameObject, 50f, TextAnchor.MiddleCenter);

            cards = new Card[LevelDatabase.Levels.Length];
            for (int i = 0; i < cards.Length; i++) cards[i] = BuildCard(row, i);

            Button back = UIFactory.CreateButton(transform, "BACK", ColorPalette.ButtonGray, () => Game.ShowMainMenu());
            UIFactory.Place((RectTransform)back.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(320f, 80f));
        }

        Card BuildCard(Transform parent, int index)
        {
            LevelData data = LevelDatabase.Levels[index];
            var card = new Card();

            card.button = UIFactory.CreateButton(parent, "", ColorPalette.PanelLight, () => Game.StartLevel(index));
            Destroy(UIFactory.ButtonLabel(card.button).gameObject); // we build our own content
            UIFactory.SetSize(card.button, 460f, 610f);
            card.group = card.button.gameObject.AddComponent<CanvasGroup>();

            // Colored strip on top
            Image strip = UIFactory.CreatePanel(card.button.transform, "Accent", data.accent);
            UIFactory.Place(strip.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(420f, 18f));
            strip.raycastTarget = false;

            RectTransform column = UIFactory.CreateRect("Content", card.button.transform);
            UIFactory.Stretch(column, 30f, 30f, 60f, 30f);
            UIFactory.AddVerticalLayout(column.gameObject, 14f, TextAnchor.UpperCenter);

            Text name = UIFactory.CreateText(column, data.name.ToUpper(), 70, data.accent, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(name, 4f);
            UIFactory.SetSize(name, 400f, 90f);

            Text level = UIFactory.CreateText(column, "Level " + (index + 1) + " of " + LevelDatabase.Levels.Length, 26, ColorPalette.TextDim);
            UIFactory.SetSize(level, 400f, 34f);

            Text desc = UIFactory.CreateText(column, data.description, 28, Color.white);
            UIFactory.SetSize(desc, 400f, 80f);

            string info = data.CountCoins() + " coins   •   " + data.CountEnemies() + " enemies";
            int cps = data.CountCheckpoints();
            info += "\n" + (cps == 0 ? "no checkpoints" : cps + (cps == 1 ? " checkpoint" : " checkpoints"));
            Text stats = UIFactory.CreateText(column, info, 26, ColorPalette.TextDim);
            UIFactory.SetSize(stats, 400f, 64f);

            card.icon = UIFactory.CreateImage(column, "Status Icon", Color.white, SpriteFactory.LockIcon);
            card.icon.raycastTarget = false;
            UIFactory.SetSize(card.icon, 84f, 84f);

            card.status = UIFactory.CreateText(column, "", 32, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.SetSize(card.status, 400f, 40f);

            card.best = UIFactory.CreateText(column, "", 24, ColorPalette.TextDim);
            UIFactory.SetSize(card.best, 400f, 34f);
            return card;
        }

        protected override void OnShow()
        {
            for (int i = 0; i < cards.Length; i++)
            {
                Card card = cards[i];
                bool unlocked = ProgressManager.IsUnlocked(i);
                bool completed = ProgressManager.IsCompleted(i);

                card.button.interactable = unlocked;
                card.group.alpha = unlocked ? 1f : 0.5f;
                card.icon.enabled = !unlocked || completed;

                if (!unlocked)
                {
                    card.icon.sprite = SpriteFactory.LockIcon;
                    card.icon.color = Color.white;
                    card.status.text = "LOCKED";
                    card.status.color = Color.white;
                    card.best.text = "Complete " + LevelDatabase.Levels[i - 1].name + " to unlock";
                }
                else if (completed)
                {
                    card.icon.sprite = SpriteFactory.CheckIcon;
                    card.icon.color = ColorPalette.Zone;
                    card.status.text = "COMPLETED";
                    card.status.color = ColorPalette.Zone;
                    int bestDeaths = ProgressManager.BestDeaths(i);
                    card.best.text = "Best " + ProgressManager.FormatTime(ProgressManager.BestTime(i)) +
                                     "   •   " + bestDeaths + (bestDeaths == 1 ? " death" : " deaths");
                }
                else
                {
                    card.status.text = "CLICK TO PLAY";
                    card.status.color = Color.white;
                    card.best.text = "Not completed yet";
                }
            }
        }
    }
}
