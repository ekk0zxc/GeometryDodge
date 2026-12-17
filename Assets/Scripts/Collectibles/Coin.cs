using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// A yellow coin. All coins must be collected before the finish counts.
    /// Coins collected after the last checkpoint come back if the player dies;
    /// coins saved by a checkpoint ("secured") stay collected.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class Coin : MonoBehaviour
    {
        public bool IsCollected { get; private set; }
        public bool IsSecured { get; private set; }

        Transform visual;
        CircleCollider2D trigger;
        LevelManager owner;
        float phase;

        void Awake()
        {
            trigger = GetComponent<CircleCollider2D>();
            phase = Random.value * 10f;
        }

        void Start()
        {
            owner = GetComponentInParent<LevelManager>();
            visual = transform.Find("Visual");
        }

        void Update()
        {
            // Gentle pulse so coins catch the eye.
            if (visual != null && !IsCollected)
            {
                float s = 1f + Mathf.Sin(Time.time * 4f + phase) * 0.08f;
                visual.localScale = new Vector3(s, s, 1f);
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (IsCollected || owner == null) return;
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null || player.IsDead) return;

            IsCollected = true;
            SetVisible(false);
            owner.OnCoinCollected(this);
        }

        /// <summary>Called when the player reaches a checkpoint.</summary>
        public void Secure()
        {
            if (IsCollected) IsSecured = true;
        }

        /// <summary>Called when the player dies: unsaved coins reappear.</summary>
        public void ResetIfNotSecured()
        {
            if (!IsCollected || IsSecured) return;
            IsCollected = false;
            SetVisible(true);
        }

        void SetVisible(bool visible)
        {
            trigger.enabled = visible;
            foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>(true))
                sr.enabled = visible;
        }
    }
}
