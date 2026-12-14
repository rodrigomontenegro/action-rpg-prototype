using System.Collections.Generic;
using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(LocomotionInput))]
    public sealed class GroundAttack : MonoBehaviour
    {
        [Header("Timing")]
        [SerializeField, Min(0f)] private float windup = 0.12f;
        [SerializeField, Min(0f)] private float recovery = 0.30f;

        [Header("Hit volume")]
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField, Min(0.01f)] private float reach = 2.3f;
        [SerializeField, Min(0.01f)] private float width = 1.8f;
        [SerializeField, Min(0.01f)] private float height = 1.4f;
        [SerializeField] private float centerHeight = 1f;

        private readonly Collider[] overlapBuffer = new Collider[16];
        private readonly HashSet<PracticeTarget> hitTargets = new HashSet<PracticeTarget>();
        private CharacterController controller;
        private LocomotionInput input;
        private TargetLock targetLock;
        private GroundDodge dodge;
        private GroundGuard guard;
        private Quaternion attackHeading;
        private bool impactPending;
        private double impactAt;
        private double readyAt;

        internal bool IsBusy => isActiveAndEnabled && (impactPending || Time.timeAsDouble < readyAt);

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<LocomotionInput>();
            targetLock = GetComponent<TargetLock>();
            dodge = GetComponent<GroundDodge>();
            guard = GetComponent<GroundGuard>();
        }

        private void OnEnable()
        {
            impactPending = false;
            readyAt = 0d;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f)
                return;

            // Movement has already run, so a jump on this frame takes precedence over attack startup.
            double now = Time.timeAsDouble;
            if (!impactPending && now >= readyAt && controller.enabled && controller.isGrounded &&
                (dodge == null || !dodge.IsBusy) && (guard == null || !guard.IsBlocking) &&
                input.AttackPressedThisFrame())
            {
                attackHeading = GetFacing();
                impactAt = now + windup;
                impactPending = true;
            }

            if (!impactPending || now < impactAt)
                return;

            impactPending = false;
            readyAt = now + recovery;
            ApplyImpact();
        }

        private void ApplyImpact()
        {
            Vector3 center = GetHitCenter(attackHeading);
            Vector3 halfExtents = GetHitSize() * 0.5f;
            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, overlapBuffer, attackHeading,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Collider[] overlaps = overlapBuffer;
            if (count == overlapBuffer.Length)
            {
                overlaps = Physics.OverlapBox(center, halfExtents, attackHeading,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                count = overlaps.Length;
            }

            hitTargets.Clear();
            for (int i = 0; i < count; i++)
            {
                PracticeTarget target = overlaps[i].GetComponentInParent<PracticeTarget>();
                if (target != null && hitTargets.Add(target))
                    target.TakeHit(damage);
            }
        }

        private Quaternion GetFacing()
        {
            Vector3? lockDirection = targetLock != null ? targetLock.PlanarDirection : null;
            return lockDirection.HasValue
                ? Quaternion.LookRotation(lockDirection.Value, Vector3.up)
                : Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        }

        private Vector3 GetHitCenter(Quaternion heading)
        {
            return transform.position + Vector3.up * centerHeight + heading * Vector3.forward * (reach * 0.5f);
        }

        private Vector3 GetHitSize()
        {
            return new Vector3(width, height, reach);
        }

        private void OnDrawGizmosSelected()
        {
            bool attacking = Application.isPlaying && isActiveAndEnabled &&
                (impactPending || Time.timeAsDouble < readyAt);
            Quaternion heading = attacking ? attackHeading : GetFacing();

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;
            Gizmos.matrix = Matrix4x4.TRS(GetHitCenter(heading), heading, Vector3.one);
            Gizmos.color = attacking ? Color.yellow : Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero, GetHitSize());
            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}
