using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class GroundDodge : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float distance = 3f;
        [SerializeField, Min(0.01f)] private float duration = 0.30f;
        [SerializeField, Min(0f)] private float recovery = 0.18f;
        [SerializeField, Min(0f)] private float invulnerabilityStart = 0.06f;
        [SerializeField, Min(0f)] private float invulnerabilityEnd = 0.22f;

        private Vector3 heading;
        private float speed;
        private float activeRecovery;
        private double sampledAt;
        private double endsAt;
        private double readyAt;
        private double protectedFrom;
        private double protectedUntil;
        private bool traveling;

        internal bool IsTraveling => isActiveAndEnabled && traveling;
        internal bool IsBusy => isActiveAndEnabled && (traveling || Time.timeAsDouble < readyAt);
        internal Vector3 Facing { get; private set; }
        internal Vector3 Velocity => heading * speed;

        public bool IsInvulnerable
        {
            get
            {
                double now = Time.timeAsDouble;
                return IsTraveling && now >= protectedFrom && now < protectedUntil;
            }
        }

        private void OnDisable()
        {
            Interrupt();
        }

        internal void Interrupt()
        {
            traveling = false;
            readyAt = 0d;
        }

        internal void StartIfReady(Vector3 direction, Vector3 facing)
        {
            if (!isActiveAndEnabled || IsBusy)
                return;

            double now = Time.timeAsDouble;
            heading = direction.normalized;
            Facing = facing;
            float travelDuration = Mathf.Max(0.01f, duration);
            speed = distance / travelDuration;
            activeRecovery = recovery;
            sampledAt = now;
            endsAt = now + travelDuration;
            readyAt = endsAt + activeRecovery;
            float protectionStart = Mathf.Clamp(invulnerabilityStart, 0f, travelDuration);
            protectedFrom = now + protectionStart;
            protectedUntil = now + Mathf.Clamp(invulnerabilityEnd, protectionStart, travelDuration);
            traveling = true;
        }

        internal bool TryGetDisplacement(out Vector3 displacement)
        {
            displacement = Vector3.zero;
            if (!IsTraveling)
                return false;

            // Clip the final step to the travel deadline so uneven frame times do not add distance.
            double until = System.Math.Min(Time.timeAsDouble, endsAt);
            displacement = Velocity * (float)(until - sampledAt);
            sampledAt = until;
            traveling = until < endsAt;
            return true;
        }

        internal void FinishAtLedge()
        {
            traveling = false;
            readyAt = Time.timeAsDouble + activeRecovery;
        }
    }
}
