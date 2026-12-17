using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Starts the game automatically when any scene loads, so the scene
    /// only needs a camera. Everything else is created by GameManager.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateGameManager()
        {
            if (GameManager.Instance != null) return;
            new GameObject("GameManager").AddComponent<GameManager>();
        }
    }
}
