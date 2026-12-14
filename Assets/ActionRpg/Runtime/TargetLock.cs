using UnityEngine;

namespace ActionRpg
{
    [DefaultExecutionOrder(10)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LocomotionInput))]
    public sealed class TargetLock : MonoBehaviour
    {
        [SerializeField] private Camera view;
        [SerializeField, Min(0.01f)] private float range = 12f;
        [SerializeField, Min(0f)] private float occlusionGrace = 0.35f;
        [SerializeField, Min(0f)] private float sightHeight = 1.2f;
        [SerializeField] private LayerMask obstructionLayers = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0f)] private float markerOffset = 0.65f;
        [SerializeField, Min(8f)] private float markerSize = 24f;

        private readonly RaycastHit[] sightHits = new RaycastHit[16];
        private LocomotionInput input;
        private PracticeTarget selected;
        private PracticeTarget preview;
        private double? occludedSince;

        public Camera View
        {
            get => view;
            set => view = value;
        }

        public PracticeTarget CurrentTarget => selected != null && selected.IsAlive ? selected : null;

        public Vector3? PlanarDirection
        {
            get
            {
                PracticeTarget target = CurrentTarget;
                if (target == null)
                    return null;

                Vector3 direction = Vector3.ProjectOnPlane(target.AimPoint - transform.position, Vector3.up);
                return direction.sqrMagnitude > 0.0001f ? direction.normalized : (Vector3?)null;
            }
        }

        private Vector3 SightOrigin => transform.position + Vector3.up * sightHeight;

        private void Awake()
        {
            input = GetComponent<LocomotionInput>();
        }

        private void OnDisable()
        {
            ClearTarget();
            preview = null;
        }

        private void Update()
        {
            if (view == null || !Application.isFocused || Time.deltaTime <= 0f || !input.LockOnPressedThisFrame())
                return;

            if (CurrentTarget != null)
            {
                ClearTarget();
                return;
            }

            // Use the candidate shown in the previous render, even if the camera has just turned.
            if (TryGetSelectableViewport(preview, out _))
            {
                selected = preview;
                occludedSince = null;
            }
        }

        private void LateUpdate()
        {
            ValidateTarget();
            // Sample the final camera pose before drawing the marker for the next press.
            preview = CurrentTarget == null && view != null ? FindTarget() : null;
        }

        private void ValidateTarget()
        {
            PracticeTarget target = CurrentTarget;
            if (target == null || !IsInRange(target))
            {
                ClearTarget();
                return;
            }

            if (HasLineOfSight(SightOrigin, target))
            {
                occludedSince = null;
                return;
            }

            double now = Time.timeAsDouble;
            occludedSince ??= now;
            if (now - occludedSince.Value >= occlusionGrace)
                ClearTarget();
        }

        private void ClearTarget()
        {
            selected = null;
            occludedSince = null;
        }

        private PracticeTarget FindTarget()
        {
            PracticeTarget bestTarget = null;
            float bestScreenDistance = float.PositiveInfinity;
            float bestWorldDistance = float.PositiveInfinity;
            foreach (PracticeTarget candidate in PracticeTarget.ActiveTargets)
            {
                if (!TryGetSelectableViewport(candidate, out Vector3 viewport))
                    continue;

                Vector2 offset = new Vector2((viewport.x - 0.5f) * view.aspect, viewport.y - 0.5f);
                float screenDistance = offset.sqrMagnitude;
                float worldDistance = (candidate.transform.position - transform.position).sqrMagnitude;
                bool tiedOnScreen = Mathf.Approximately(screenDistance, bestScreenDistance);
                if (tiedOnScreen ? worldDistance >= bestWorldDistance : screenDistance >= bestScreenDistance)
                    continue;

                bestTarget = candidate;
                bestScreenDistance = screenDistance;
                bestWorldDistance = worldDistance;
            }

            return bestTarget;
        }

        private bool TryGetSelectableViewport(PracticeTarget candidate, out Vector3 viewport)
        {
            viewport = Vector3.zero;
            if (candidate == null || !candidate.IsAlive || candidate.gameObject.scene != gameObject.scene ||
                !IsInRange(candidate))
                return false;

            viewport = view.WorldToViewportPoint(candidate.AimPoint);
            if (viewport.z <= view.nearClipPlane || viewport.x < 0f || viewport.x > 1f ||
                viewport.y < 0f || viewport.y > 1f)
                return false;

            return HasLineOfSight(SightOrigin, candidate) && HasLineOfSight(view.transform.position, candidate);
        }

        private bool IsInRange(PracticeTarget target)
        {
            return (target.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        private bool HasLineOfSight(Vector3 origin, PracticeTarget target)
        {
            Vector3 offset = target.AimPoint - origin;
            float length = offset.magnitude;
            if (length <= 0.001f)
                return true;

            Vector3 direction = offset / length;
            int count = Physics.RaycastNonAlloc(origin, direction, sightHits, length, obstructionLayers,
                QueryTriggerInteraction.Ignore);
            RaycastHit[] hits = sightHits;
            if (count == sightHits.Length)
            {
                hits = Physics.RaycastAll(origin, direction, length, obstructionLayers, QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i].collider;
                if (hit != null && !hit.transform.IsChildOf(transform) && !hit.transform.IsChildOf(target.transform))
                    return false;
            }

            return true;
        }

        private void OnGUI()
        {
            PracticeTarget locked = CurrentTarget;
            PracticeTarget target = locked != null ? locked : preview;
            if (Event.current.type != EventType.Repaint || view == null || target == null || !target.IsAlive)
                return;

            Vector3 screenPoint = view.WorldToScreenPoint(target.AimPoint + Vector3.up * markerOffset);
            if (screenPoint.z <= view.nearClipPlane)
                return;

            float halfSize = markerSize * 0.5f;
            Rect viewport = view.pixelRect;
            float x = Mathf.Clamp(screenPoint.x, viewport.xMin + halfSize, viewport.xMax - halfSize);
            float y = Mathf.Clamp(screenPoint.y, viewport.yMin + halfSize, viewport.yMax - halfSize);
            Rect marker = new Rect(x - halfSize, Screen.height - y - halfSize, markerSize, markerSize);

            Color previousColor = GUI.color;
            GUI.color = Color.black;
            DrawFrame(marker, 4f);
            GUI.color = locked != null ? new Color(0.2f, 0.65f, 1f) : new Color(1f, 0.8f, 0.2f);
            DrawFrame(new Rect(marker.x + 1f, marker.y + 1f, marker.width - 2f, marker.height - 2f), 2f);
            GUI.color = previousColor;
        }

        private static void DrawFrame(Rect rect, float thickness)
        {
            Texture2D texture = Texture2D.whiteTexture;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), texture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), texture);
            GUI.DrawTexture(new Rect(rect.x, rect.y + thickness, thickness, rect.height - 2f * thickness), texture);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y + thickness, thickness, rect.height - 2f * thickness),
                texture);
        }
    }
}
