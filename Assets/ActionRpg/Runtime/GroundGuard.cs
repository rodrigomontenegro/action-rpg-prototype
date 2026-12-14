using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class GroundGuard : MonoBehaviour
    {
        [SerializeField] private bool skillUnlocked;
        [SerializeField, Min(0.01f)] private float duration = 1.2f;
        [SerializeField, Min(0f)] private float blockStart = 0.10f;
        [SerializeField, Min(0f)] private float blockEnd = 0.62f;
        [SerializeField, Min(0.01f)] private float recoilDuration = 0.30f;
        [SerializeField, Range(1f, 180f)] private float coverageAngle = 120f;
        [SerializeField] private Transform visual;

        private Quaternion raisedRotation;
        private double startedAt;
        private double endsAt;
        private double blocksFrom;
        private double blocksUntil;
        private bool recoiling;

        public bool SkillUnlocked
        {
            get => skillUnlocked;
            set => skillUnlocked = value;
        }

        public Transform Visual
        {
            get => visual;
            set => visual = value;
        }

        internal bool IsGuarding => isActiveAndEnabled && skillUnlocked && Time.timeAsDouble < endsAt;
        internal bool HasBlockWindow
        {
            get
            {
                double now = Time.timeAsDouble;
                return IsGuarding && now >= blocksFrom && now < blocksUntil;
            }
        }

        private void Awake()
        {
            if (visual == null)
                return;

            raisedRotation = visual.localRotation;
            if (visual.TryGetComponent(out Renderer visualRenderer))
            {
                var properties = new MaterialPropertyBlock();
                properties.SetColor("_BaseColor", new Color(0.25f, 0.75f, 1f));
                visualRenderer.SetPropertyBlock(properties);
            }
        }

        internal void StartIfUnlocked()
        {
            if (!isActiveAndEnabled || !skillUnlocked || IsGuarding)
                return;

            recoiling = false;
            startedAt = Time.timeAsDouble;
            endsAt = startedAt + duration;
            float start = Mathf.Clamp(blockStart, 0f, duration);
            blocksFrom = startedAt + start;
            blocksUntil = startedAt + Mathf.Clamp(blockEnd, start, duration);
        }

        internal void Stop()
        {
            endsAt = 0d;
            SetVisualActive(false);
        }

        internal bool TryBlockHitFrom(Vector3 source)
        {
            if (!HasBlockWindow)
                return false;

            Vector3 direction = Vector3.ProjectOnPlane(source - transform.position, Vector3.up);
            if (direction.sqrMagnitude <= 0.0001f)
                return false;

            float angle = recoiling ? 180f : coverageAngle;
            if (Vector3.Dot(transform.forward, direction.normalized) < Mathf.Cos(angle * 0.5f * Mathf.Deg2Rad))
                return false;

            if (!recoiling)
            {
                recoiling = true;
                startedAt = Time.timeAsDouble;
                endsAt = startedAt + recoilDuration;
                blocksFrom = startedAt;
                blocksUntil = endsAt;
            }

            return true;
        }

        private void OnDisable()
        {
            Stop();
        }

        private void LateUpdate()
        {
            if (visual == null)
                return;

            if (!IsGuarding)
            {
                SetVisualActive(false);
                return;
            }

            double now = Time.timeAsDouble;
            float tilt;
            if (recoiling)
            {
                float elapsed = Mathf.InverseLerp(0f, (float)(endsAt - startedAt), (float)(now - startedAt));
                tilt = Mathf.Lerp(-35f, 65f, Mathf.SmoothStep(0f, 1f, elapsed));
            }
            else
            {
                float lift = now < blocksFrom
                    ? Mathf.InverseLerp(0f, (float)(blocksFrom - startedAt), (float)(now - startedAt))
                    : 1f - Mathf.InverseLerp(0f, (float)(endsAt - blocksUntil), (float)(now - blocksUntil));
                tilt = 65f * (1f - Mathf.SmoothStep(0f, 1f, lift));
            }

            visual.localRotation = raisedRotation * Quaternion.Euler(tilt, 0f, 0f);
            SetVisualActive(true);
        }

        private void SetVisualActive(bool visible)
        {
            if (visual != null && visual.gameObject.activeSelf != visible)
                visual.gameObject.SetActive(visible);
        }
    }
}
