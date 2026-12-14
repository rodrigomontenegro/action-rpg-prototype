using UnityEngine;

namespace ActionRpg
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float focusHeight = 1.2f;
        [SerializeField] private Vector3 worldOffset = new Vector3(5f, 6f, -8f);
        [SerializeField, Min(0f)] private float followSharpness = 10f;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        private void OnEnable()
        {
            SnapToTarget();
        }

        private void LateUpdate()
        {
            if (target == null)
                return;

            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            ApplyPose(blend);
        }

        public void SnapToTarget()
        {
            if (target != null)
                ApplyPose(1f);
        }

        private void ApplyPose(float blend)
        {
            Vector3 focus = target.position + Vector3.up * focusHeight;
            Vector3 position = Vector3.Lerp(transform.position, focus + worldOffset, blend);
            Quaternion rotation = worldOffset.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(-worldOffset, Vector3.up)
                : transform.rotation;
            transform.SetPositionAndRotation(position, rotation);
        }
    }
}
