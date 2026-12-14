using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(LocomotionInput))]
    public sealed class CharacterMotor : MonoBehaviour
    {
        [SerializeField] private Transform movementCamera;

        [Header("Ground")]
        [SerializeField, Min(0f)] private float maxSpeed = 6f;
        [SerializeField, Min(0f)] private float groundAcceleration = 36f;
        [SerializeField, Min(0f)] private float groundBraking = 44f;
        [SerializeField, Min(0f)] private float groundTurnSpeed = 720f;
        [SerializeField, Min(0.01f)] private float groundContactSpeed = 2f;

        [Header("Jump and air")]
        [SerializeField, Min(0.01f)] private float jumpHeight = 1.65f;
        [SerializeField, Min(0.01f)] private float gravity = 24f;
        [SerializeField, Min(0.01f)] private float maxFallSpeed = 30f;
        [SerializeField, Min(0f)] private float airAcceleration = 15f;
        [SerializeField, Min(0f)] private float airBraking = 1.5f;
        [SerializeField, Min(0f)] private float airTurnSpeed = 540f;

        private CharacterController controller;
        private LocomotionInput input;
        private TargetLock targetLock;
        private Vector3 planarVelocity;
        private float verticalSpeed;

        public Transform MovementCamera
        {
            get => movementCamera;
            set => movementCamera = value;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<LocomotionInput>();
            targetLock = GetComponent<TargetLock>();
        }

        private void OnEnable()
        {
            planarVelocity = Vector3.zero;
            verticalSpeed = 0f;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || !controller.enabled)
                return;

            bool grounded = controller.isGrounded && verticalSpeed <= 0f;
            bool jumping = grounded && input.JumpPressedThisFrame();
            Vector3? lockDirection = targetLock != null ? targetLock.PlanarDirection : null;
            Vector3 forward = lockDirection ?? GetCameraForward();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector2 move = input.ReadMove();
            Vector3 direction = right * move.x + forward * move.y;
            bool hasMoveInput = direction.sqrMagnitude > 0f;

            // Takeoff uses ground steering for this frame. Once airborne, the air rates take over.
            float acceleration = grounded ? groundAcceleration : airAcceleration;
            float braking = grounded ? groundBraking : airBraking;
            planarVelocity = Vector3.MoveTowards(
                planarVelocity, direction * maxSpeed, (hasMoveInput ? acceleration : braking) * deltaTime);

            Vector3 facingDirection = lockDirection ?? direction;
            if (facingDirection.sqrMagnitude > 0f)
            {
                float turnSpeed = grounded ? groundTurnSpeed : airTurnSpeed;
                Quaternion facing = Quaternion.LookRotation(facingDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, turnSpeed * deltaTime);
            }

            float verticalDisplacement;
            if (grounded && !jumping)
            {
                verticalSpeed = -groundContactSpeed;
                verticalDisplacement = verticalSpeed * deltaTime;
            }
            else
            {
                if (jumping)
                    verticalSpeed = Mathf.Sqrt(2f * gravity * jumpHeight);

                float initialSpeed = verticalSpeed;
                verticalSpeed = Mathf.Max(verticalSpeed - gravity * deltaTime, -maxFallSpeed);
                verticalDisplacement = (initialSpeed + verticalSpeed) * 0.5f * deltaTime;
            }

            Vector3 displacement = planarVelocity * deltaTime + Vector3.up * verticalDisplacement;
            CollisionFlags collisions = controller.Move(displacement);
            if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;
            if ((collisions & CollisionFlags.Below) != 0 && verticalSpeed <= 0f)
                verticalSpeed = -groundContactSpeed;
        }

        private Vector3 GetCameraForward()
        {
            Vector3 forward = Vector3.forward;
            if (movementCamera != null)
            {
                forward = Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up);
                if (forward.sqrMagnitude < 0.0001f)
                    forward = Vector3.Cross(movementCamera.right, Vector3.up);

                forward.Normalize();
            }

            return forward;
        }
    }
}
