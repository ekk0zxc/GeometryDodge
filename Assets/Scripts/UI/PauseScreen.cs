using UnityEngine;
using UnityEngine.UI;

namespace GeometryDodge
{
    /// <summary>Pause menu shown over the level (Esc / P or the HUD button).</summary>
    public class PauseScreen : UIScreen
    {
        protected override void OnBuild()
        {
            UIFactory.CreateOverlay(transform);
            RectTransform card = UIFactory.CreateCard(transform, 560f, 680f);

            Text title = UIFactory.CreateText(card, "PAUSED", 72, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddShadow(title, 4f);
            UIFactory.SetSize(title, 460f, 100f);

            UIFactory.SetSize(UIFactory.CreateButton(card, "RESUME", ColorPalette.ButtonGreen, () => Game.TogglePause()), 400f, 76f);
            UIFactory.SetSize(UIFactory.CreateButton(card, "RESTART LEVEL", ColorPalette.ButtonYellow, () => Game.RestartLevel()), 400f, 76f);
            UIFactory.SetSize(UIFactory.CreateButton(card, "SETTINGS", ColorPalette.ButtonBlue, () => ui.ShowSettings(true)), 400f, 76f);
            UIFactory.SetSize(UIFactory.CreateButton(card, "LEVEL SELECT", ColorPalette.ButtonGray, () => Game.ShowLevelSelect()), 400f, 76f);
            UIFactory.SetSize(UIFactory.CreateButton(card, "MAIN MENU", ColorPalette.ButtonRed, () => Game.ShowMainMenu()), 400f, 76f);
        }
    }
}
