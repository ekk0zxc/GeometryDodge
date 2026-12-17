using UnityEngine;
using UnityEngine.EventSystems;

namespace GeometryDodge
{
    /// <summary>
    /// Creates the UI canvas and all screens, and decides which ones are visible.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public MainMenuScreen MainMenu { get; private set; }
        public LevelSelectScreen LevelSelect { get; private set; }
        public HUDScreen Hud { get; private set; }
        public PauseScreen Pause { get; private set; }
        public LevelCompleteScreen LevelComplete { get; private set; }
        public VictoryScreen Victory { get; private set; }
        public SettingsScreen Settings { get; private set; }

        public bool SettingsOpen { get { return Settings != null && Settings.IsVisible; } }

        RectTransform root;
        bool settingsFromPause;

        public void Build()
        {
            EnsureEventSystem();
            Canvas canvas = UIFactory.CreateCanvas("UI Canvas", transform, 10);
            root = (RectTransform)canvas.transform;

            // Order matters: later screens are drawn on top.
            MainMenu = CreateScreen<MainMenuScreen>("Main Menu");
            LevelSelect = CreateScreen<LevelSelectScreen>("Level Select");
            Hud = CreateScreen<HUDScreen>("HUD");
            Pause = CreateScreen<PauseScreen>("Pause Menu");
            LevelComplete = CreateScreen<LevelCompleteScreen>("Level Complete");
            Victory = CreateScreen<VictoryScreen>("Victory");
            Settings = CreateScreen<SettingsScreen>("Settings");
        }

        void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem");
            go.transform.SetParent(transform, false);
            go.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<StandaloneInputModule>();
#elif ENABLE_INPUT_SYSTEM
            var module = go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            module.AssignDefaultActions();
#endif
        }

        T CreateScreen<T>(string name) where T : UIScreen
        {
            RectTransform rt = UIFactory.CreateRect(name, root);
            UIFactory.Stretch(rt);
            T screen = rt.gameObject.AddComponent<T>();
            screen.Build(this);
            rt.gameObject.SetActive(false);
            return screen;
        }

        void HideAll()
        {
            MainMenu.Hide();
            LevelSelect.Hide();
            Hud.Hide();
            Pause.Hide();
            LevelComplete.Hide();
            Victory.Hide();
            Settings.Hide();
        }

        public void ShowMainMenu() { HideAll(); MainMenu.Show(); }
        public void ShowLevelSelect() { HideAll(); LevelSelect.Show(); }
        public void ShowHUD() { HideAll(); Hud.Show(); }

        public void ShowPause(bool show)
        {
            if (show) Pause.Show();
            else { Pause.Hide(); Settings.Hide(); }
        }

        public void ShowLevelComplete(LevelResult result)
        {
            Pause.Hide();
            LevelComplete.Show(result);
        }

        public void ShowVictory(LevelResult result)
        {
            Pause.Hide();
            Victory.Show(result);
        }

        /// <summary>Opens settings from the main menu or from the pause menu.</summary>
        public void ShowSettings(bool fromPause)
        {
            settingsFromPause = fromPause;
            if (fromPause) Pause.Hide();
            else HideAll();
            Settings.Show();
        }

        public void CloseSettings()
        {
            Settings.Hide();
            if (settingsFromPause) Pause.Show();
            else MainMenu.Show();
        }
    }
}
