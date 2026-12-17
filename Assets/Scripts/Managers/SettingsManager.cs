using System.Collections.Generic;
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Volume, fullscreen and resolution settings, saved with PlayerPrefs.
    /// </summary>
    public static class SettingsManager
    {
        const string MusicKey = "GeometryDodge_musicVolume";
        const string SfxKey = "GeometryDodge_sfxVolume";
        const string FullscreenKey = "GeometryDodge_fullscreen";
        const string WidthKey = "GeometryDodge_resWidth";
        const string HeightKey = "GeometryDodge_resHeight";

        public static float MusicVolume { get; private set; }
        public static float SfxVolume { get; private set; }
        public static bool Fullscreen { get; private set; }
        public static int ResolutionWidth { get; private set; }
        public static int ResolutionHeight { get; private set; }

        public static void Load()
        {
            MusicVolume = PlayerPrefs.GetFloat(MusicKey, 0.5f);
            SfxVolume = PlayerPrefs.GetFloat(SfxKey, 0.8f);
            Fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            ResolutionWidth = PlayerPrefs.GetInt(WidthKey, 0);   // 0 = keep the current size
            ResolutionHeight = PlayerPrefs.GetInt(HeightKey, 0);

            // Only touch the window if the player has changed a display setting before.
            if (PlayerPrefs.HasKey(FullscreenKey) || PlayerPrefs.HasKey(WidthKey)) ApplyDisplay();
        }

        public static void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicKey, MusicVolume);
            PlayerPrefs.Save();
            if (AudioManager.Instance != null) AudioManager.Instance.ApplyVolumes();
        }

        public static void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxKey, SfxVolume);
            PlayerPrefs.Save();
        }

        public static void SetFullscreen(bool on)
        {
            Fullscreen = on;
            PlayerPrefs.SetInt(FullscreenKey, on ? 1 : 0);
            PlayerPrefs.Save();
            ApplyDisplay();
        }

        public static void SetResolution(int width, int height)
        {
            ResolutionWidth = width;
            ResolutionHeight = height;
            PlayerPrefs.SetInt(WidthKey, width);
            PlayerPrefs.SetInt(HeightKey, height);
            PlayerPrefs.Save();
            ApplyDisplay();
        }

        public static void ApplyDisplay()
        {
            FullScreenMode mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (ResolutionWidth > 0 && ResolutionHeight > 0)
                Screen.SetResolution(ResolutionWidth, ResolutionHeight, mode);
            else
                Screen.fullScreenMode = mode;
        }

        /// <summary>Resolutions supported by the monitor (duplicates with other refresh rates removed).</summary>
        public static List<Vector2Int> GetResolutions()
        {
            var list = new List<Vector2Int>();
            foreach (Resolution r in Screen.resolutions)
            {
                var size = new Vector2Int(r.width, r.height);
                if (r.width >= 800 && !list.Contains(size)) list.Add(size);
            }
            if (list.Count <= 1)
            {
                // The editor often reports only one size, so offer common ones.
                Vector2Int[] common =
                {
                    new Vector2Int(1280, 720), new Vector2Int(1366, 768), new Vector2Int(1600, 900),
                    new Vector2Int(1920, 1080), new Vector2Int(2560, 1440)
                };
                foreach (Vector2Int c in common) if (!list.Contains(c)) list.Add(c);
            }
            list.Sort((a, b) => (a.x * a.y).CompareTo(b.x * b.y));
            return list;
        }

        /// <summary>The resolution currently in use (saved one, or the real screen size).</summary>
        public static Vector2Int CurrentResolution()
        {
            if (ResolutionWidth > 0 && ResolutionHeight > 0) return new Vector2Int(ResolutionWidth, ResolutionHeight);
            return new Vector2Int(Screen.width, Screen.height);
        }
    }
}
