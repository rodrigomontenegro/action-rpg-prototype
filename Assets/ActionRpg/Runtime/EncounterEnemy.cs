using UnityEngine;

namespace ActionRpg
{
    [DefaultExecutionOrder(20)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(PracticeTarget))]
    public sealed class EncounterEnemy : MonoBehaviour
    {
        [SerializeField] private PlayerHealth player;
        [SerializeField] private Transform telegraph;
        [SerializeField] private GameObject stunIndicator;

        [Header("Detection and movement")]
        [SerializeField, Min(0.1f)] private float detectionRange = 8f;
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField, Min(0.1f)] private float attackDistance = 1.6f;
        [SerializeField] private LayerMask obstructionLayers = Physics.DefaultRaycastLayers;

        [Header("Attack")]
        [SerializeField, Min(0.01f)] private float windup = 0.65f;
        [SerializeField, Min(0f)] private float recovery = 0.8f;
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField, Min(0.01f)] private float reach = 2.2f;
        [SerializeField, Min(0.01f)] private float width = 1.6f;
        [SerializeField, Min(0.01f)] private float height = 1.4f;
        [SerializeField, Min(0f)] private float finisherStunDuration = 0.50f;

        private enum Phase
        {
            Ready,
            Windup,
            Recovery,
            Stunned
        }

        private readonly CombatSight sight = new CombatSight();
        private readonly Collider[] hitBuffer = new Collider[16];
        private CharacterController controller;
        private PracticeTarget health;
        private Phase phase;
        private double phaseEndsAt;
        private float verticalSpeed;

        public PlayerHealth Player
        {
            get => player;
            set => player = value;
        }

        public Transform Telegraph
        {
            get => telegraph;
            set => telegraph = value;
        }

        public GameObject StunIndicator
        {
            get => stunIndicator;
            set => stunIndicator = value;
        }

        private bool CanAct => health.IsAlive && controller.enabled && player != null && player.IsAlive;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<PracticeTarget>();

            TintIndicator(telegraph != null ? telegraph.gameObject : null, new Color(1f, 0.25f, 0.08f));
            TintIndicator(stunIndicator, new Color(0.2f, 0.85f, 1f));
        }

        private void OnEnable()
        {
            phase = Phase.Ready;
            verticalSpeed = 0f;
            health.Interrupted += Interrupt;
            SetTelegraph(false);
            SetStunIndicator(false);
        }

        private void OnDisable()
        {
            if (health != null)
                health.Interrupted -= Interrupt;
            SetTelegraph(false);
            SetStunIndicator(false);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            if (!CanAct || deltaTime <= 0f)
                return;

            double now = Time.timeAsDouble;
            if ((phase == Phase.Recovery || phase == Phase.Stunned) && now >= phaseEndsAt)
            {
                SetStunIndicator(false);
                phase = Phase.Ready;
            }

            Vector3 horizontalStep = phase == Phase.Ready ? GetApproachStep(deltaTime, now) : Vector3.zero;
            verticalSpeed = controller.isGrounded ? -2f : Mathf.Max(-24f, verticalSpeed - 24f * deltaTime);
            controller.Move(horizontalStep + Vector3.up * (verticalSpeed * deltaTime));
        }

        private void LateUpdate()
        {
            // Resolve after the player attack, which can defeat or interrupt this windup.
            if (!CanAct)
            {
                if (phase == Phase.Windup || phase == Phase.Stunned)
                {
                    phase = Phase.Ready;
                    SetTelegraph(false);
                    SetStunIndicator(false);
                }

                return;
            }

            double now = Time.timeAsDouble;
            if (phase != Phase.Windup || now < phaseEndsAt)
                return;

            phase = Phase.Recovery;
            phaseEndsAt = now + recovery;
            SetTelegraph(false);
            if (HasLineOfSight() && PlayerOverlapsStrike())
                player.TakeHit(damage, transform.position);
        }

        private void Interrupt()
        {
            if (!CanAct)
                return;

            phase = Phase.Stunned;
            phaseEndsAt = Time.timeAsDouble + finisherStunDuration;
            SetTelegraph(false);
            SetStunIndicator(finisherStunDuration > 0f);
        }

        private Vector3 GetApproachStep(float deltaTime, double now)
        {
            Vector3 offset = player.transform.position - transform.position;
            if (offset.sqrMagnitude > detectionRange * detectionRange || !HasLineOfSight())
                return Vector3.zero;

            Vector3 planarOffset = Vector3.ProjectOnPlane(offset, Vector3.up);
            float distance = planarOffset.magnitude;
            if (distance > 0.001f)
                transform.rotation = Quaternion.LookRotation(planarOffset, Vector3.up);

            float stopDistance = Mathf.Min(attackDistance, reach);
            if (distance <= stopDistance + 0.02f)
            {
                if (controller.isGrounded && Mathf.Abs(offset.y) <= height)
                {
                    phase = Phase.Windup;
                    phaseEndsAt = now + windup;
                    SetTelegraph(true);
                }

                return Vector3.zero;
            }

            float step = Mathf.Min(moveSpeed * deltaTime, distance - stopDistance);
            return planarOffset * (step / distance);
        }

        private bool HasLineOfSight()
        {
            Vector3 origin = transform.TransformPoint(controller.center);
            return sight.IsClear(origin, player.AimPoint, transform, player.transform, obstructionLayers);
        }

        private bool PlayerOverlapsStrike()
        {
            Vector3 center = transform.position + Vector3.up * (height * 0.5f) + transform.forward * (reach * 0.5f);
            Vector3 halfExtents = new Vector3(width, height, reach) * 0.5f;
            int count = Physics.OverlapBoxNonAlloc(center, halfExtents, hitBuffer, transform.rotation,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Collider[] hits = hitBuffer;
            if (count == hitBuffer.Length)
            {
                hits = Physics.OverlapBox(center, halfExtents, transform.rotation, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            for (int i = 0; i < count; i++)
            {
                if (hits[i] == player.Hurtbox)
                    return true;
            }

            return false;
        }

        private void SetTelegraph(bool visible)
        {
            if (telegraph == null)
                return;

            if (visible)
            {
                telegraph.localPosition = new Vector3(0f, 0.09f, reach * 0.5f);
                telegraph.localScale = new Vector3(width, 0.025f, reach);
            }

            telegraph.gameObject.SetActive(visible);
        }

        private void SetStunIndicator(bool visible)
        {
            if (stunIndicator != null)
                stunIndicator.SetActive(visible);
        }

        private static void TintIndicator(GameObject indicator, Color color)
        {
            if (indicator == null || !indicator.TryGetComponent(out Renderer indicatorRenderer))
                return;

            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", color);
            indicatorRenderer.SetPropertyBlock(properties);
        }
    }
}
