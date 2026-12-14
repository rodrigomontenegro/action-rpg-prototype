using UnityEngine;
using UnityEngine.InputSystem;

namespace ActionRpg
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class OrbitCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private LocomotionInput input;

        [Header("Orbit")]
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Min(0f)] private float gamepadTurnSpeed = 160f;
        [SerializeField] private bool lockCursor = true;
        [SerializeField] private float initialYaw = -32f;
        [SerializeField, Range(-85f, 85f)] private float initialPitch = 32f;
        [SerializeField, Range(-85f, 85f)] private float minPitch = -20f;
        [SerializeField, Range(-85f, 85f)] private float maxPitch = 70f;

        [Header("Follow")]
        [SerializeField, Min(0.1f)] private float distance = 11.2f;
        [SerializeField] private float focusHeight = 1.2f;
        [SerializeField, Min(0.01f)] private float followSharpness = 12f;

        [Header("Obstructions")]
        [SerializeField] private LayerMask obstructionLayers = Physics.DefaultRaycastLayers;
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.25f;
        [SerializeField, Min(0f)] private float collisionPadding = 0.05f;
        [SerializeField, Min(0.01f)] private float recoverySharpness = 5f;

        private readonly RaycastHit[] castBuffer = new RaycastHit[16];
        private readonly Collider[] overlapBuffer = new Collider[16];
        private Camera view;
        private Vector3 focus;
        private float currentDistance;
        private float yaw;
        private float pitch;
        private bool ownsCursorLock;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        public LocomotionInput Input
        {
            get => input;
            set => input = value;
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
        }

        private void OnEnable()
        {
            SnapToTarget();
        }

        private void OnDisable()
        {
            ReleaseCursor();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                ReleaseCursor();
        }

        private void OnValidate()
        {
            maxPitch = Mathf.Max(minPitch, maxPitch);
        }

        private void Update()
        {
            if (target == null || input == null || !Application.isFocused)
            {
                ReleaseCursor();
                return;
            }

            bool readMouse = CanReadMouse();
            if (Time.deltaTime <= 0f)
                return;

            Vector2 rotation = input.ReadGamepadLook() * (gamepadTurnSpeed * Time.deltaTime);
            if (readMouse)
                rotation += input.ReadMouseLook() * mouseSensitivity;

            yaw = Mathf.Repeat(yaw + rotation.x, 360f);
            pitch = Mathf.Clamp(pitch - rotation.y, minPitch, maxPitch);

            // The motor reads this heading in Update. Position follows after the motor moves.
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            float deltaTime = Time.deltaTime;
            Vector3 targetFocus = target.position + Vector3.up * focusHeight;
            focus = Vector3.Lerp(focus, targetFocus, 1f - Mathf.Exp(-followSharpness * deltaTime));

            Vector3 direction = -transform.forward;
            float radius = GetProbeRadius();
            float allowedDistance = GetAllowedDistance(targetFocus, direction, radius);

            currentDistance = allowedDistance < currentDistance
                ? allowedDistance
                : Mathf.Lerp(currentDistance, allowedDistance, 1f - Mathf.Exp(-recoverySharpness * deltaTime));

            transform.position = focus + direction * currentDistance;
        }

        public void SnapToTarget()
        {
            if (target == null)
                return;

            yaw = initialYaw;
            pitch = Mathf.Clamp(initialPitch, minPitch, maxPitch);
            focus = target.position + Vector3.up * focusHeight;
            currentDistance = distance;
            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(focus - rotation * Vector3.forward * currentDistance, rotation);
        }

        private float GetProbeRadius()
        {
            Vector3 nearCorner = view.ViewportToWorldPoint(new Vector3(1f, 1f, view.nearClipPlane));
            return Mathf.Max(collisionRadius, Vector3.Distance(transform.position, nearCorner));
        }

        private float GetAllowedDistance(Vector3 targetFocus, Vector3 direction, float radius)
        {
            // A sphere cast skips colliders that already overlap its origin. Drop the follow lag when
            // the smoothed focus crosses a corner, then use the player's current focus for the cast.
            if (OverlapsObstruction(focus, radius))
            {
                focus = targetFocus;
                if (OverlapsObstruction(focus, radius))
                    return 0f;
            }

            int count = Physics.SphereCastNonAlloc(focus, radius, direction, castBuffer, distance, obstructionLayers,
                QueryTriggerInteraction.Ignore);
            RaycastHit[] hits = castBuffer;
            if (count == castBuffer.Length)
            {
                hits = Physics.SphereCastAll(focus, radius, direction, distance, obstructionLayers,
                    QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            float allowedDistance = distance;
            for (int i = 0; i < count; i++)
            {
                if (IsObstruction(hits[i].collider))
                    allowedDistance = Mathf.Min(allowedDistance, Mathf.Max(0f, hits[i].distance - collisionPadding));
            }

            return allowedDistance;
        }

        private bool OverlapsObstruction(Vector3 position, float radius)
        {
            int count = Physics.OverlapSphereNonAlloc(position, radius, overlapBuffer, obstructionLayers,
                QueryTriggerInteraction.Ignore);
            Collider[] overlaps = overlapBuffer;
            if (count == overlapBuffer.Length)
            {
                overlaps = Physics.OverlapSphere(position, radius, obstructionLayers, QueryTriggerInteraction.Ignore);
                count = overlaps.Length;
            }

            for (int i = 0; i < count; i++)
            {
                if (IsObstruction(overlaps[i]))
                    return true;
            }

            return false;
        }

        private bool IsObstruction(Collider candidate)
        {
            return candidate != null && !candidate.transform.IsChildOf(target);
        }

        private bool CanReadMouse()
        {
            if (!lockCursor || Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                ReleaseCursor();
                return !lockCursor;
            }

            if (Cursor.lockState == CursorLockMode.Locked)
                return true;

            ownsCursorLock = false;
            if (Mouse.current?.leftButton.wasPressedThisFrame == true)
            {
                input.ConsumeMouseCaptureClick();
                Cursor.lockState = CursorLockMode.Locked;
                ownsCursorLock = true;
            }

            return false;
        }

        private void ReleaseCursor()
        {
            if (!ownsCursorLock)
                return;

            Cursor.lockState = CursorLockMode.None;
            ownsCursorLock = false;
        }
    }
}
