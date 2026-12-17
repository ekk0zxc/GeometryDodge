using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// A checkpoint area. Touching it moves the respawn point here and
    /// secures every coin collected so far.
    /// </summary>
    public class Checkpoint : MonoBehaviour
    {
        public Vector2 RespawnPoint { get; private set; }
        public bool IsActive { get; private set; }

        SpriteRenderer highlight;
        LevelManager owner;

        public void Setup(Vector2 respawnPoint, SpriteRenderer highlightRenderer)
        {
            RespawnPoint = respawnPoint;
            highlight = highlightRenderer;
            if (highlight != null) highlight.color = new Color(1f, 1f, 1f, 0f);
        }

        void Start()
        {
            owner = GetComponentInParent<LevelManager>();
        }

        void Update()
        {
            if (IsActive && highlight != null)
                highlight.color = new Color(1f, 1f, 1f, 0.12f + Mathf.Sin(Time.time * 3f) * 0.06f);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (owner == null) return;
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null || player.IsDead) return;
            owner.OnCheckpointReached(this);
        }

        public void SetCurrent(bool active)
        {
            IsActive = active;
            if (!active && highlight != null) highlight.color = new Color(1f, 1f, 1f, 0f);
        }
    }
}
