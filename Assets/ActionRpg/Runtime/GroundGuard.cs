using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class GroundGuard : MonoBehaviour
    {
        [SerializeField] private bool skillUnlocked;
        [SerializeField, Range(1f, 180f)] private float coverageAngle = 120f;

        private bool blocking;

        public bool SkillUnlocked
        {
            get => skillUnlocked;
            set => skillUnlocked = value;
        }

        internal bool IsBlocking => isActiveAndEnabled && skillUnlocked && blocking;

        internal void StartIfUnlocked()
        {
            if (isActiveAndEnabled && skillUnlocked)
                blocking = true;
        }

        internal void Stop()
        {
            blocking = false;
        }

        internal bool BlocksHitFrom(Vector3 source)
        {
            if (!IsBlocking)
                return false;

            Vector3 direction = Vector3.ProjectOnPlane(source - transform.position, Vector3.up);
            if (direction.sqrMagnitude <= 0.0001f)
                return false;

            return Vector3.Dot(transform.forward, direction.normalized) >=
                Mathf.Cos(coverageAngle * 0.5f * Mathf.Deg2Rad);
        }

        private void OnDisable()
        {
            Stop();
        }
    }
}
