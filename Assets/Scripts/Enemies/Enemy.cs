using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// A blue ball. Touching it kills the player.
    /// Movement is handled by EnemyPathMover or OrbitEnemy on the same object.
    /// </summary>
    [RequireComponent(typeof(CircleCollider2D))]
    public class Enemy : MonoBehaviour
    {
        LevelManager owner;

        LevelManager Owner
        {
            get
            {
                if (owner == null) owner = GetComponentInParent<LevelManager>();
                return owner;
            }
        }

        void OnTriggerEnter2D(Collider2D other) { TryKill(other); }
        void OnTriggerStay2D(Collider2D other) { TryKill(other); }

        void TryKill(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() != null && Owner != null)
                Owner.KillPlayer();
        }
    }
}
