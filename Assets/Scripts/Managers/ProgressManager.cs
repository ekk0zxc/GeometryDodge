using UnityEngine;

namespace GeometryDodge
{
    /// <summary>Result of finishing a level, shown on the Level Completed screen.</summary>
    public struct LevelResult
    {
        public int levelIndex;
        public float time;
        public int deaths;
        public bool isNewBestTime;
        public bool isFirstCompletion;
    }

    /// <summary>
    /// Saves which levels are completed (and best scores) with PlayerPrefs,
    /// Unity's simple persistent local storage. On Windows this lives in the registry.
    /// </summary>
    public static class ProgressManager
    {
        const string Prefix = "GeometryDodge_";

        static string CompletedKey(int i) { return Prefix + "completed_" + i; }
        static string BestTimeKey(int i) { return Prefix + "bestTime_" + i; }
        static string BestDeathsKey(int i) { return Prefix + "bestDeaths_" + i; }

        public static bool IsCompleted(int levelIndex)
        {
            return PlayerPrefs.GetInt(CompletedKey(levelIndex), 0) == 1;
        }

        /// <summary>Easy is always unlocked; every other level needs the previous one completed.</summary>
        public static bool IsUnlocked(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= LevelDatabase.Levels.Length) return false;
            return levelIndex == 0 || IsCompleted(levelIndex - 1);
        }

        public static float BestTime(int levelIndex)
        {
            return PlayerPrefs.GetFloat(BestTimeKey(levelIndex), -1f);
        }

        public static int BestDeaths(int levelIndex)
        {
            return PlayerPrefs.GetInt(BestDeathsKey(levelIndex), -1);
        }

        public static LevelResult RecordCompletion(int levelIndex, float time, int deaths)
        {
            var result = new LevelResult
            {
                levelIndex = levelIndex,
                time = time,
                deaths = deaths,
                isFirstCompletion = !IsCompleted(levelIndex)
            };

            float best = BestTime(levelIndex);
            if (best < 0f || time < best)
            {
                PlayerPrefs.SetFloat(BestTimeKey(levelIndex), time);
                result.isNewBestTime = best >= 0f; // "new best" only makes sense after the first clear
            }

            int bestDeaths = BestDeaths(levelIndex);
            if (bestDeaths < 0 || deaths < bestDeaths)
                PlayerPrefs.SetInt(BestDeathsKey(levelIndex), deaths);

            PlayerPrefs.SetInt(CompletedKey(levelIndex), 1);
            PlayerPrefs.Save();
            return result;
        }

        public static void ResetAll()
        {
            for (int i = 0; i < LevelDatabase.Levels.Length; i++)
            {
                PlayerPrefs.DeleteKey(CompletedKey(i));
                PlayerPrefs.DeleteKey(BestTimeKey(i));
                PlayerPrefs.DeleteKey(BestDeathsKey(i));
            }
            PlayerPrefs.Save();
        }

        /// <summary>Formats seconds as m:ss.cc, e.g. 1:05.42</summary>
        public static string FormatTime(float seconds)
        {
            if (seconds < 0f) return "--:--";
            int minutes = (int)(seconds / 60f);
            float rest = seconds - minutes * 60f;
            return minutes + ":" + rest.ToString("00.00", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
