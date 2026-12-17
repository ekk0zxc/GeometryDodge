using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Moves an enemy along a list of points at a constant speed.
    /// PingPong: goes to the last point and back again.
    /// Loop: goes around the points and returns to the first one.
    /// Position is a pure function of time, so the patterns are always the same.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyPathMover : MonoBehaviour
    {
        public Vector2[] points;
        public float speed = 3f;
        [Range(0f, 1f)] public float startOffset;
        public bool loop;

        Rigidbody2D body;
        float time;
        float pathLength;

        public void Setup(Vector2[] pathPoints, float moveSpeed, float offset, bool isLoop)
        {
            points = pathPoints;
            speed = moveSpeed;
            startOffset = offset;
            loop = isLoop;
            body = GetComponent<Rigidbody2D>();
            pathLength = ComputeLength();
            transform.position = Evaluate(0f);
        }

        void FixedUpdate()
        {
            if (points == null || points.Length < 2) return;
            time += Time.fixedDeltaTime;
            body.MovePosition(Evaluate(time));
        }

        float ComputeLength()
        {
            float length = 0f;
            for (int i = 0; i < points.Length - 1; i++) length += Vector2.Distance(points[i], points[i + 1]);
            if (loop) length += Vector2.Distance(points[points.Length - 1], points[0]);
            return length;
        }

        /// <summary>Where the enemy is after t seconds.</summary>
        public Vector2 Evaluate(float t)
        {
            if (pathLength <= 0f) return points[0];
            float distance;
            if (loop)
            {
                distance = Mathf.Repeat(t * speed + startOffset * pathLength, pathLength);
            }
            else
            {
                // PingPong: one full cycle = there and back.
                distance = Mathf.Repeat(t * speed + startOffset * 2f * pathLength, 2f * pathLength);
                if (distance > pathLength) distance = 2f * pathLength - distance;
            }
            return PointAtDistance(distance);
        }

        Vector2 PointAtDistance(float distance)
        {
            int segments = loop ? points.Length : points.Length - 1;
            for (int i = 0; i < segments; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Length];
                float segment = Vector2.Distance(a, b);
                if (distance <= segment || i == segments - 1)
                    return segment > 0f ? Vector2.Lerp(a, b, Mathf.Clamp01(distance / segment)) : a;
                distance -= segment;
            }
            return points[0];
        }
    }
}
