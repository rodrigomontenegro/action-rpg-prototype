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
        [SerializeField, Min(0f)] private float coverSampleOffset = 0.25f;
        [SerializeField, Min(0f)] private float markerOffset = 0.65f;
        [SerializeField, Min(8f)] private float markerSize = 24f;

        private readonly CombatSight sight = new CombatSight();
        private LocomotionInput input;
        private PracticeTarget selected;
        private PracticeTarget markedTarget;
        private Rect markerRect;
        private bool markerIsLocked;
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
            markedTarget = null;
        }

        private void Update()
        {
            if (view == null || !view.isActiveAndEnabled || !Application.isFocused || Time.deltaTime <= 0f ||
                !input.LockOnPressedThisFrame())
                return;

            if (CurrentTarget != null)
            {
                ClearTarget();
                return;
            }

            // The camera can already have turned this frame. Use the last visible yellow marker,
            // and recheck that its target has not died, left range, or become obstructed.
            if (!markerIsLocked && IsCandidate(markedTarget) && HasClearView(markedTarget))
            {
                selected = markedTarget;
                occludedSince = null;
            }
        }

        private void LateUpdate()
        {
            ValidateTarget();
            RefreshMarker();
        }

        private void RefreshMarker()
        {
            markedTarget = null;
            if (view == null || !view.isActiveAndEnabled || !Application.isFocused || Time.deltaTime <= 0f)
                return;

            // Sample the final camera pose once, for both the marker and the next button press.
            PracticeTarget locked = CurrentTarget;
            markerIsLocked = locked != null;
            if (markerIsLocked)
                markedTarget = TryGetSelectableViewport(locked, out _) ? locked : null;
            else
                markedTarget = FindTarget();

            if (markedTarget != null)
                markerRect = GetMarkerRect(markedTarget);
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
            if (!IsCandidate(candidate))
                return false;

            viewport = view.WorldToViewportPoint(candidate.AimPoint);
            return IsInViewport(viewport) && HasClearView(candidate);
        }

        private bool IsInViewport(Vector3 viewport)
        {
            return viewport.z > view.nearClipPlane && viewport.z < view.farClipPlane &&
                viewport.x >= 0f && viewport.x <= 1f && viewport.y >= 0f && viewport.y <= 1f;
        }

        private bool IsCandidate(PracticeTarget candidate)
        {
            return candidate != null && candidate.IsAlive && candidate.gameObject.scene == gameObject.scene &&
                IsInRange(candidate);
        }

        private bool HasClearView(PracticeTarget candidate)
        {
            return HasLineOfSight(SightOrigin, candidate) && HasLineOfSight(view.transform.position, candidate);
        }

        private bool IsInRange(PracticeTarget target)
        {
            return (target.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        private bool HasLineOfSight(Vector3 origin, PracticeTarget target)
        {
            Vector3 center = target.AimPoint;
            if (IsSampleVisible(origin, center, target))
                return true;
            if (coverSampleOffset <= 0f)
                return false;

            // A narrow obstruction can hide the center while leaving the target visible around it.
            Vector3 side = Vector3.Cross(Vector3.up, center - origin).normalized * coverSampleOffset;
            Vector3 up = Vector3.up * coverSampleOffset;
            return IsSampleVisible(origin, center + side, target) ||
                IsSampleVisible(origin, center - side, target) ||
                IsSampleVisible(origin, center + up, target) ||
                IsSampleVisible(origin, center - up, target);
        }

        private bool IsSampleVisible(Vector3 origin, Vector3 sample, PracticeTarget target)
        {
            return sight.IsClear(origin, sample, transform, target.transform, obstructionLayers,
                ignorePracticeTargets: true);
        }

        private Rect GetMarkerRect(PracticeTarget target)
        {
            Vector3 anchor = target.AimPoint + Vector3.up * markerOffset;
            if (!IsInViewport(view.WorldToViewportPoint(anchor)))
                anchor = target.AimPoint;

            Vector3 screenPoint = view.WorldToScreenPoint(anchor);
            float halfSize = markerSize * 0.5f;
            Rect viewport = view.pixelRect;
            float x = Mathf.Clamp(screenPoint.x, viewport.xMin + halfSize, viewport.xMax - halfSize);
            float y = Mathf.Clamp(screenPoint.y, viewport.yMin + halfSize, viewport.yMax - halfSize);
            return new Rect(x - halfSize, Screen.height - y - halfSize, markerSize, markerSize);
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !IsCandidate(markedTarget))
                return;

            Color previousColor = GUI.color;
            GUI.color = Color.black;
            DrawFrame(markerRect, 4f);
            GUI.color = markerIsLocked ? new Color(0.2f, 0.65f, 1f) : new Color(1f, 0.8f, 0.2f);
            DrawFrame(new Rect(markerRect.x + 1f, markerRect.y + 1f, markerRect.width - 2f, markerRect.height - 2f), 2f);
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
