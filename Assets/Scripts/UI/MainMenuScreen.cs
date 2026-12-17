using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>Title screen with Play, Settings and Exit.</summary>
    public class MainMenuScreen : UIScreen
    {
        protected override void OnBuild()
        {
            Image bg = UIFactory.CreateImage(transform, "Background", ColorPalette.Background);
            UIFactory.Stretch(bg.rectTransform);

            RectTransform backdrop = UIFactory.CreateRect("Backdrop", transform);
            UIFactory.Stretch(backdrop);
            backdrop.gameObject.AddComponent<MenuBackdrop>().Build(9);

            // Title block
            RectTransform column = UIFactory.CreateRect("Column", transform);
            UIFactory.Place(column, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(900f, 820f));
            UIFactory.AddVerticalLayout(column.gameObject, 22f, TextAnchor.MiddleCenter);

            // Little logo: red square between two blue dots
            RectTransform logo = UIFactory.CreateRect("Logo", column);
            UIFactory.AddHorizontalLayout(logo.gameObject, 26f, TextAnchor.MiddleCenter);
            UIFactory.SetSize(logo, 400f, 70f);
            UIFactory.SetSize(UIFactory.CreateImage(logo, "Dot", ColorPalette.Enemy, SpriteFactory.Circle), 44f, 44f);
            UIFactory.SetSize(UIFactory.CreateImage(logo, "Square", ColorPalette.Player), 56f, 56f);
            UIFactory.SetSize(UIFactory.CreateImage(logo, "Dot", ColorPalette.Enemy, SpriteFactory.Circle), 44f, 44f);

            Text title = UIFactory.CreateText(column, "GEOMETRY DODGE", 120, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.horizontalOverflow = HorizontalWrapMode.Overflow; // keep the title on one line
            UIFactory.AddShadow(title, 6f);
            UIFactory.SetSize(title, 900f, 150f);

            Text subtitle = UIFactory.CreateText(column, "Grab the coins. Dodge the dots. Reach the green.", 32, ColorPalette.TextDim);
            UIFactory.SetSize(subtitle, 900f, 50f);

            UIFactory.SetSize(UIFactory.CreateRect("Spacer", column), 10f, 30f);

            UIFactory.SetSize(UIFactory.CreateButton(column, "PLAY", ColorPalette.ButtonGreen, () => Game.ShowLevelSelect(), 44), 420f, 96f);
            UIFactory.SetSize(UIFactory.CreateButton(column, "SETTINGS", ColorPalette.ButtonBlue, () => ui.ShowSettings(false)), 420f, 80f);
            UIFactory.SetSize(UIFactory.CreateButton(column, "EXIT", ColorPalette.ButtonRed, () => Game.QuitGame()), 420f, 80f);

            Text footer = UIFactory.CreateText(transform, "Move: WASD / Arrow keys     Pause: Esc / P     Restart: R", 26, ColorPalette.TextDim);
            UIFactory.Place(footer.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(1400f, 40f));
        }
    }
}
