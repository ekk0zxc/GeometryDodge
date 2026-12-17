using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Runs one level: builds it, tracks coins / deaths / time, handles
    /// checkpoints and respawning, and reports completion to the GameManager.
    /// A new LevelManager is created every time a level starts.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Current { get; private set; }

        public LevelData Data { get; private set; }
        public int LevelIndex { get; private set; }
        public int Deaths { get; private set; }
        public float ElapsedTime { get; private set; }
        public bool IsFinished { get; private set; }
        public int TotalCoins { get { return coins.Count; } }
        public int CheckpointCount { get { return checkpoints.Count; } }

        public int CoinsCollected
        {
            get
            {
                int count = 0;
                foreach (Coin c in coins) if (c.IsCollected) count++;
                return count;
            }
        }

        PlayerController player;
        List<Coin> coins = new List<Coin>();
        List<Checkpoint> checkpoints = new List<Checkpoint>();
        Vector2 respawnPoint;
        Checkpoint activeCheckpoint;
        float nextHintTime;

        const float DeathFadeTime = 0.3f;
        const float RespawnFadeTime = 0.2f;

        public void Init(LevelData data, int levelIndex)
        {
            Current = this;
            Data = data;
            LevelIndex = levelIndex;

            BuiltLevel built = LevelBuilder.Build(data, transform);
            player = built.player;
            coins = built.coins;
            checkpoints = built.checkpoints;
            respawnPoint = built.spawnPoint;

            CameraFitter fitter = GameManager.Instance != null ? GameManager.Instance.CameraFitter : null;
            if (fitter != null) fitter.FitTo(built.bounds);
        }

        void OnDestroy()
        {
            if (Current == this) Current = null;
        }

        void Update()
        {
            if (!IsFinished) ElapsedTime += Time.deltaTime; // Time.deltaTime is 0 while paused
        }

        // ---------- Called by gameplay objects ----------

        public void KillPlayer()
        {
            if (IsFinished || player == null || player.IsDead) return;
            Deaths++;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayDeath();
            StartCoroutine(DeathRoutine());
        }

        IEnumerator DeathRoutine()
        {
            player.SetDead(true);
            yield return StartCoroutine(player.Fade(1f, 0f, DeathFadeTime));

            // Coins collected since the last checkpoint come back.
            foreach (Coin c in coins) c.ResetIfNotSecured();

            player.Teleport(respawnPoint);
            player.SetDead(false);
            yield return StartCoroutine(player.Fade(0f, 1f, RespawnFadeTime));
        }

        public void OnCoinCollected(Coin coin)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayCoin();
            if (CoinsCollected == TotalCoins) ShowMessage("All coins collected - head to the finish!");
        }

        public void OnCheckpointReached(Checkpoint checkpoint)
        {
            if (IsFinished || checkpoint == activeCheckpoint) return;

            if (activeCheckpoint != null) activeCheckpoint.SetCurrent(false);
            activeCheckpoint = checkpoint;
            checkpoint.SetCurrent(true);
            respawnPoint = checkpoint.RespawnPoint;

            // Coins collected so far are now safe.
            foreach (Coin c in coins) c.Secure();

            if (AudioManager.Instance != null) AudioManager.Instance.PlayCheckpoint();
            ShowMessage("Checkpoint reached!");
        }

        public void OnPlayerInFinish()
        {
            if (IsFinished || player.IsDead) return;

            int missing = TotalCoins - CoinsCollected;
            if (missing > 0)
            {
                if (Time.time >= nextHintTime)
                {
                    ShowMessage("Collect all coins first! (" + missing + " left)");
                    nextHintTime = Time.time + 2f;
                }
                return;
            }

            IsFinished = true;
            player.SetControlsEnabled(false);
            if (GameManager.Instance != null) GameManager.Instance.OnLevelCompleted(LevelIndex, ElapsedTime, Deaths);
        }

        void ShowMessage(string text)
        {
            if (GameManager.Instance != null && GameManager.Instance.UI != null)
                GameManager.Instance.UI.Hud.ShowMessage(text);
        }
    }
}
