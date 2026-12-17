using UnityEngine;

namespace GeometryDodge
{
    /// <summary>
    /// Keeps the whole level visible for any window size and leaves room at
    /// the top of the screen for the HUD bar.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFitter : MonoBehaviour
    {
        [Tooltip("Part of the screen height covered by the HUD bar.")]
        public float topReservedFraction = 0.1f;
        [Tooltip("Empty space around the level, in world units.")]
        public float padding = 0.5f;

        Camera cam;
        Rect target;
        bool hasTarget;
        float lastAspect;

        void Awake()
        {
            cam = GetComponent<Camera>();
        }

        public void FitTo(Rect worldBounds)
        {
            target = worldBounds;
            hasTarget = true;
            Apply();
        }

        public void Clear()
        {
            hasTarget = false;
        }

        void LateUpdate()
        {
            if (hasTarget && !Mathf.Approximately(cam.aspect, lastAspect)) Apply();
        }

        void Apply()
        {
            if (cam == null) cam = GetComponent<Camera>();
            float aspect = cam.aspect;
            lastAspect = aspect;

            float width = target.width + padding * 2f;
            float height = target.height + padding * 2f;

            // The level must fit in the part of the screen below the HUD.
            float sizeForHeight = height / (2f * (1f - topReservedFraction));
            float sizeForWidth = width / (2f * aspect);
            float size = Mathf.Max(sizeForHeight, sizeForWidth);
            cam.orthographicSize = size;

            // Shift the camera up so the level sits in the middle of the free area.
            float visibleHeight = size * 2f;
            Vector2 c = target.center;
            transform.position = new Vector3(c.x, c.y + visibleHeight * topReservedFraction / 2f, -10f);
        }
    }
}
