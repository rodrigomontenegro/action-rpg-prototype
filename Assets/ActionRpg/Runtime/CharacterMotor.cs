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
        private GroundAttack groundAttack;
        private GroundDodge dodge;
        private GroundGuard guard;
        private PlayerHealth playerHealth;
        private Vector3 planarVelocity;
        private PracticeTarget orbitTarget;
        private Vector2 orbitVelocity;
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
            groundAttack = GetComponent<GroundAttack>();
            dodge = GetComponent<GroundDodge>();
            guard = GetComponent<GroundGuard>();
            playerHealth = GetComponent<PlayerHealth>();
        }

        private void OnEnable()
        {
            planarVelocity = Vector3.zero;
            orbitTarget = null;
            verticalSpeed = 0f;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f || !controller.enabled)
                return;

            bool grounded = controller.isGrounded && verticalSpeed <= 0f;
            bool stunned = playerHealth != null && playerHealth.IsStunned;
            if (!grounded && dodge != null && dodge.IsTraveling)
                FinishDodgeAtLedge();

            if (guard != null && (!guard.SkillUnlocked || !grounded))
                guard.Stop();

            bool blocking = guard != null && guard.IsGuarding;
            bool jumping = grounded && !stunned && !blocking && (dodge == null || !dodge.IsTraveling) &&
                input.JumpPressedThisFrame();
            PracticeTarget locked = targetLock != null ? targetLock.CurrentTarget : null;
            Vector3? lockDirection = targetLock != null ? targetLock.PlanarDirection : null;
            Vector3 forward = lockDirection ?? GetCameraForward();
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            Vector2 move = input.ReadMove();
            Vector3 direction = right * move.x + forward * move.y;
            bool hasMoveInput = direction.sqrMagnitude > 0f;

            bool directed = direction.sqrMagnitude > 0.0001f;
            if (grounded && !stunned && !jumping && !blocking && input.DodgePressedThisFrame() &&
                (groundAttack == null || !groundAttack.IsBusy) && (dodge == null || !dodge.IsBusy))
            {
                if (directed && dodge != null)
                    dodge.StartIfReady(direction, lockDirection ?? direction);
                else if (!directed && guard != null)
                    guard.StartIfUnlocked();
            }

            // Takeoff uses ground steering for this frame. Once airborne, the air rates take over.
            float acceleration = grounded ? groundAcceleration : airAcceleration;
            float braking = grounded ? groundBraking : airBraking;
            float steering = (hasMoveInput ? acceleration : braking) * deltaTime;
            Vector3 planarDisplacement = Vector3.zero;
            bool dodging = !stunned && dodge != null && dodge.TryGetDisplacement(out planarDisplacement);
            blocking = guard != null && guard.IsGuarding;
            if (stunned || dodging || blocking)
            {
                orbitTarget = null;
                planarVelocity = Vector3.zero;
            }
            else if (locked != null && lockDirection.HasValue)
            {
                planarDisplacement = GetOrbitDisplacement(locked, move, forward, right, steering, deltaTime);
            }
            else
            {
                orbitTarget = null;
                planarVelocity = Vector3.MoveTowards(planarVelocity, direction * maxSpeed, steering);
                planarDisplacement = planarVelocity * deltaTime;
            }

            Vector3 facingDirection = lockDirection ?? (dodging ? dodge.Facing : direction);
            if (!stunned && !blocking && facingDirection.sqrMagnitude > 0f)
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

            Vector3 displacement = planarDisplacement + Vector3.up * verticalDisplacement;
            CollisionFlags collisions = controller.Move(displacement);
            if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
                verticalSpeed = 0f;
            if ((collisions & CollisionFlags.Below) != 0 && verticalSpeed <= 0f)
                verticalSpeed = -groundContactSpeed;
            if (dodging && !controller.isGrounded)
                FinishDodgeAtLedge();
            if (blocking && !controller.isGrounded)
                guard.Stop();
        }

        private void FinishDodgeAtLedge()
        {
            planarVelocity = Vector3.ClampMagnitude(dodge.Velocity, maxSpeed);
            if (dodge.IsTraveling)
                dodge.FinishAtLedge();
        }

        private Vector3 GetOrbitDisplacement(PracticeTarget locked, Vector2 move, Vector3 forward, Vector3 right,
            float steering, float deltaTime)
        {
            if (orbitTarget != locked)
            {
                orbitTarget = locked;
                orbitVelocity = new Vector2(Vector3.Dot(planarVelocity, right), Vector3.Dot(planarVelocity, forward));
            }

            orbitVelocity = Vector2.MoveTowards(orbitVelocity, move * maxSpeed, steering);
            float radius = Vector3.Dot(locked.AimPoint - transform.position, forward);
            float nextRadius = Mathf.Max(0.01f, radius - orbitVelocity.y * deltaTime);
            float averageRadius = (radius + nextRadius) * 0.5f;
            float angle = orbitVelocity.x * deltaTime / averageRadius;

            // Use the arc endpoint. Integrating a straight tangent each frame increases the radius.
            float sin = Mathf.Sin(angle);
            float cos = Mathf.Cos(angle);
            Vector3 radial = right * sin - forward * cos;
            Vector3 tangent = right * cos + forward * sin;
            planarVelocity = tangent * orbitVelocity.x - radial * orbitVelocity.y;
            return radial * nextRadius + forward * radius;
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
