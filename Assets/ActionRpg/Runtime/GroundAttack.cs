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

        [Header("Combo")]
        [SerializeField, Min(0f)] private float secondWindup = 0.13f;
        [SerializeField, Min(0f)] private float secondRecovery = 0.30f;
        [SerializeField, Min(1)] private int secondDamage = 1;
        [SerializeField, Min(0f)] private float finisherWindup = 0.21f;
        [SerializeField, Min(0f)] private float finisherRecovery = 0.48f;
        [SerializeField, Min(1)] private int finisherDamage = 2;
        [SerializeField, Min(0f)] private float linkWindow = 0.22f;
        [SerializeField, Min(0f)] private float linkDelay = 0.12f;

        [Header("Air combo")]
        [SerializeField, Min(0f)] private float airFirstWindup = 0.12f;
        [SerializeField, Min(0f)] private float airFirstRecovery = 0.25f;
        [SerializeField, Min(0f)] private float airSecondWindup = 0.16f;
        [SerializeField, Min(0f)] private float airSecondRecovery = 0.30f;
        [SerializeField, Min(1)] private int airDamage = 1;
        [SerializeField, Min(0f)] private float airLinkWindow = 0.20f;
        [SerializeField, Min(0f)] private float airLinkDelay = 0.08f;

        [Header("Sandbox")]
        [SerializeField] private bool showComboStatus;

        private enum Strike
        {
            None,
            First,
            Second,
            Finisher,
            AirFirst,
            AirSecond
        }

        private readonly Collider[] overlapBuffer = new Collider[16];
        private readonly HashSet<PracticeTarget> hitTargets = new HashSet<PracticeTarget>();
        private CharacterController controller;
        private LocomotionInput input;
        private TargetLock targetLock;
        private GroundDodge dodge;
        private GroundGuard guard;
        private PlayerHealth playerHealth;
        private Strike strike;
        private Strike linkedStrike;
        private Quaternion attackHeading;
        private bool impactPending;
        private bool canLink;
        private bool nextStrikeQueued;
        private bool airComboUsed;
        private int strikeDamage;
        private float strikeRecovery;
        private double impactAt;
        private double readyAt;
        private double linkReadyAt;
        private double linkClosesAt;

        internal bool IsBusy => isActiveAndEnabled &&
            (impactPending || nextStrikeQueued || Time.timeAsDouble < readyAt);

        public bool ShowComboStatus
        {
            get => showComboStatus;
            set => showComboStatus = value;
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<LocomotionInput>();
            targetLock = GetComponent<TargetLock>();
            dodge = GetComponent<GroundDodge>();
            guard = GetComponent<GroundGuard>();
            playerHealth = GetComponent<PlayerHealth>();
        }

        private void OnEnable()
        {
            Interrupt();
        }

        internal void Interrupt()
        {
            strike = Strike.None;
            impactPending = false;
            canLink = false;
            nextStrikeQueued = false;
            readyAt = 0d;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f)
                return;

            if (!controller.enabled)
            {
                Interrupt();
                return;
            }

            // The motor has already moved. Landing takes precedence over a pending aerial impact.
            bool grounded = controller.isGrounded;
            if (grounded)
            {
                airComboUsed = false;
                if (IsAirStrike(strike))
                {
                    Interrupt();
                    return;
                }
            }

            if (playerHealth != null && playerHealth.IsStunned)
                return;

            double now = Time.timeAsDouble;
            bool pressed = input.AttackPressedThisFrame();
            bool canAttack = (dodge == null || !dodge.IsBusy) && (guard == null || !guard.IsGuarding);

            if (!IsBusy)
            {
                strike = Strike.None;
                if (pressed && canAttack && (grounded || !airComboUsed))
                    StartStrike(grounded ? Strike.First : Strike.AirFirst, now);
                return;
            }

            if (!canAttack || (!grounded && !IsAirStrike(strike)))
            {
                canLink = false;
                nextStrikeQueued = false;
            }

            if (impactPending)
            {
                if (now < impactAt)
                    return;
                ResolveImpact(now);
            }

            if (!canLink)
                return;

            if (pressed && now < linkClosesAt)
                nextStrikeQueued = true;

            if (nextStrikeQueued && now >= linkReadyAt)
                StartStrike(linkedStrike, now);
        }

        private void StartStrike(Strike nextStrike, double now)
        {
            strike = nextStrike;
            attackHeading = GetFacing();
            canLink = true;
            nextStrikeQueued = false;
            if (IsAirStrike(strike))
                airComboUsed = true;
            float anticipation;
            (anticipation, strikeRecovery, strikeDamage) = strike switch
            {
                Strike.Second => (secondWindup, secondRecovery, secondDamage),
                Strike.Finisher => (finisherWindup, finisherRecovery, finisherDamage),
                Strike.AirFirst => (airFirstWindup, airFirstRecovery, airDamage),
                Strike.AirSecond => (airSecondWindup, airSecondRecovery, airDamage),
                _ => (windup, recovery, damage)
            };
            impactAt = now + anticipation;
            impactPending = true;
            if (impactAt <= now)
                ResolveImpact(now);
        }

        private void ResolveImpact(double now)
        {
            impactPending = false;
            readyAt = now + strikeRecovery;
            bool aerial = IsAirStrike(strike);
            float window = Mathf.Min(aerial ? airLinkWindow : linkWindow, strikeRecovery);
            linkClosesAt = now + window;
            linkReadyAt = now + Mathf.Min(aerial ? airLinkDelay : linkDelay, window);
            bool connected = ApplyImpact();
            linkedStrike = strike switch
            {
                Strike.AirFirst => Strike.AirSecond,
                Strike.First or Strike.Second or Strike.Finisher when !connected => strike,
                Strike.First => Strike.Second,
                Strike.Second => Strike.Finisher,
                _ => Strike.None
            };
            canLink &= linkedStrike != Strike.None;
        }

        private static bool IsAirStrike(Strike value)
        {
            return value is Strike.AirFirst or Strike.AirSecond;
        }

        private bool ApplyImpact()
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
            bool connected = false;
            for (int i = 0; i < count; i++)
            {
                PracticeTarget target = overlaps[i].GetComponentInParent<PracticeTarget>();
                if (target != null && hitTargets.Add(target))
                    connected |= target.TryTakeHit(strikeDamage, interrupts: strike == Strike.Finisher);
            }

            return connected;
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
            bool attacking = Application.isPlaying && IsBusy;
            Quaternion heading = attacking ? attackHeading : GetFacing();

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;
            Gizmos.matrix = Matrix4x4.TRS(GetHitCenter(heading), heading, Vector3.one);
            Gizmos.color = attacking ? Color.yellow : Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero, GetHitSize());
            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !showComboStatus || !IsBusy)
                return;

            string phase = "Recuperación";
            if (impactPending)
                phase = "Anticipación";
            else if (nextStrikeQueued)
                phase = "Enlace preparado";
            else if (canLink && Time.timeAsDouble < linkClosesAt)
                phase = "Enlace abierto";

            string label = strike switch
            {
                Strike.AirFirst => "Aéreo 1/2",
                Strike.AirSecond => "Aéreo 2/2",
                _ => $"Golpe {(int)strike}/3"
            };
            GUI.Box(new Rect(16f, 82f, 244f, 30f), $"{label} · {phase}");
        }
    }
}
