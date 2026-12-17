using UnityEngine;

namespace GeometryDodge
{
    public enum GameState { Menu, Playing, Paused, LevelComplete }

    /// <summary>
    /// The heart of the game. Creates the managers and UI, switches between
    /// menus and levels, and handles pause / restart / level progression.
    /// Created automatically by GameBootstrap.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; }
        public UIManager UI { get; private set; }
        public CameraFitter CameraFitter { get; private set; }
        public int CurrentLevelIndex { get; private set; }

        LevelManager currentLevel;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 144;

            SetupCamera();
            SettingsManager.Load();
            gameObject.AddComponent<AudioManager>();
            UI = gameObject.AddComponent<UIManager>();
            UI.Build();
        }

        void Start()
        {
            AudioManager.Instance.PlayMusic();
            ShowMainMenu();
        }

        void Update()
        {
            if (State == GameState.Playing || State == GameState.Paused)
            {
                if (InputHelper.PausePressed())
                {
                    if (UI.SettingsOpen) UI.CloseSettings();
                    else TogglePause();
                }
                else if (State == GameState.Playing && InputHelper.RestartPressed())
                {
                    RestartLevel();
                }
            }
            else if (State == GameState.Menu && UI.SettingsOpen && InputHelper.PausePressed())
            {
                UI.CloseSettings();
            }
        }

        void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ColorPalette.Background;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            CameraFitter = cam.GetComponent<CameraFitter>();
            if (CameraFitter == null) CameraFitter = cam.gameObject.AddComponent<CameraFitter>();
        }

        // ---------- Menus ----------

        public void ShowMainMenu()
        {
            UnloadLevel();
            State = GameState.Menu;
            UI.ShowMainMenu();
        }

        public void ShowLevelSelect()
        {
            UnloadLevel();
            State = GameState.Menu;
            UI.ShowLevelSelect();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ---------- Levels ----------

        public void StartLevel(int levelIndex)
        {
            if (!ProgressManager.IsUnlocked(levelIndex)) return;

            UnloadLevel();
            CurrentLevelIndex = levelIndex;
            LevelData data = LevelDatabase.Levels[levelIndex];

            var go = new GameObject("Level - " + data.name);
            currentLevel = go.AddComponent<LevelManager>();
            currentLevel.Init(data, levelIndex);

            State = GameState.Playing;
            UI.ShowHUD();
        }

        public void RestartLevel()
        {
            StartLevel(CurrentLevelIndex);
        }

        public void NextLevel()
        {
            if (CurrentLevelIndex + 1 < LevelDatabase.Levels.Length) StartLevel(CurrentLevelIndex + 1);
            else ShowLevelSelect();
        }

        void UnloadLevel()
        {
            Time.timeScale = 1f;
            if (currentLevel != null) Destroy(currentLevel.gameObject);
            currentLevel = null;
            if (CameraFitter != null) CameraFitter.Clear();
        }

        public void TogglePause()
        {
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
                UI.ShowPause(true);
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
                UI.ShowPause(false);
            }
        }

        /// <summary>Called by LevelManager when the player reaches the finish with all coins.</summary>
        public void OnLevelCompleted(int levelIndex, float time, int deaths)
        {
            LevelResult result = ProgressManager.RecordCompletion(levelIndex, time, deaths);
            State = GameState.LevelComplete;
            Time.timeScale = 0f;
            AudioManager.Instance.PlayLevelComplete();

            bool lastLevel = levelIndex == LevelDatabase.Levels.Length - 1;
            if (lastLevel) UI.ShowVictory(result);
            else UI.ShowLevelComplete(result);
        }
    }
}
