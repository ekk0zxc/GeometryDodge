using System.Collections;
using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Moves the red square with WASD / arrow keys using a Rigidbody2D,
    /// so walls block it through Unity's 2D physics.
    /// Enemies, coins and zones detect the player with their own trigger scripts.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("Movement speed in world units per second.")]
        public float moveSpeed = 4f;

        public bool IsDead { get; private set; }

        Rigidbody2D body;
        SpriteRenderer[] renderers;
        Color[] baseColors;
        Vector2 moveInput;
        bool controlsEnabled = true;

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        void Start()
        {
            renderers = GetComponentsInChildren<SpriteRenderer>();
            baseColors = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++) baseColors[i] = renderers[i].color;
        }

        void Update()
        {
            moveInput = (controlsEnabled && !IsDead) ? InputHelper.GetMove() : Vector2.zero;
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize(); // diagonal is not faster
        }

        void FixedUpdate()
        {
            SetVelocity(moveInput * moveSpeed);
        }

        void SetVelocity(Vector2 v)
        {
#if UNITY_6000_0_OR_NEWER
            body.linearVelocity = v;
#else
            body.velocity = v;
#endif
        }

        public void SetControlsEnabled(bool enabled)
        {
            controlsEnabled = enabled;
            if (!enabled)
            {
                moveInput = Vector2.zero;
                SetVelocity(Vector2.zero);
            }
        }

        public void SetDead(bool dead)
        {
            IsDead = dead;
            if (dead) SetVelocity(Vector2.zero);
        }

        /// <summary>Instantly moves the player (used for respawning).</summary>
        public void Teleport(Vector2 position)
        {
            SetVelocity(Vector2.zero);
            body.position = position;
            transform.position = position;
        }

        public IEnumerator Fade(float from, float to, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                SetAlpha(Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            SetAlpha(to);
        }

        void SetAlpha(float a)
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                Color c = baseColors[i];
                c.a *= a;
                renderers[i].color = c;
            }
        }
    }
}
