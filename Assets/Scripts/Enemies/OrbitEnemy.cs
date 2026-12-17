using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Moves an enemy in a circle around a center point.
    /// Several of these with the same center form a rotating "spinner".
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class OrbitEnemy : MonoBehaviour
    {
        public Vector2 center;
        public float radius = 1f;
        [Tooltip("Degrees per second. Negative values spin clockwise.")]
        public float angularSpeed = 90f;
        public float startAngle;

        Rigidbody2D body;
        float time;

        public void Setup(Vector2 orbitCenter, float orbitRadius, float degreesPerSecond, float angle)
        {
            center = orbitCenter;
            radius = orbitRadius;
            angularSpeed = degreesPerSecond;
            startAngle = angle;
            body = GetComponent<Rigidbody2D>();
            transform.position = Evaluate(0f);
        }

        void FixedUpdate()
        {
            time += Time.fixedDeltaTime;
            body.MovePosition(Evaluate(time));
        }

        public Vector2 Evaluate(float t)
        {
            float radians = (startAngle + angularSpeed * t) * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * radius;
        }
    }
}
