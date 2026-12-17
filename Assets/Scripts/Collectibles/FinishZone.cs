using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// The green finish area. The level is completed when the player stands
    /// here after collecting every coin.
    /// </summary>
    public class FinishZone : MonoBehaviour
    {
        LevelManager owner;

        void Start()
        {
            owner = GetComponentInParent<LevelManager>();
        }

        // "Stay" instead of "Enter" so it also works if the player is already
        // inside the zone when the last requirement is met.
        void OnTriggerStay2D(Collider2D other)
        {
            if (owner == null) return;
            PlayerController player = other.GetComponent<PlayerController>();
            if (player == null || player.IsDead) return;
            owner.OnPlayerInFinish();
        }
    }
}
