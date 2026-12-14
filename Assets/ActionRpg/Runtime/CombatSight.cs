using UnityEngine;

namespace ActionRpg
{
    internal sealed class CombatSight
    {
        private readonly RaycastHit[] hitBuffer = new RaycastHit[16];

        public bool IsClear(Vector3 origin, Vector3 destination, Transform observer, Transform target,
            LayerMask layers, bool ignorePracticeTargets = false)
        {
            Vector3 offset = destination - origin;
            float length = offset.magnitude;
            if (length <= 0.001f)
                return true;

            Vector3 direction = offset / length;
            int count = Physics.RaycastNonAlloc(origin, direction, hitBuffer, length, layers,
                QueryTriggerInteraction.Ignore);
            RaycastHit[] hits = hitBuffer;
            if (count == hitBuffer.Length)
            {
                hits = Physics.RaycastAll(origin, direction, length, layers, QueryTriggerInteraction.Ignore);
                count = hits.Length;
            }

            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i].collider;
                if (hit == null || hit.transform.IsChildOf(observer) || hit.transform.IsChildOf(target))
                    continue;
                if (ignorePracticeTargets && hit.GetComponentInParent<PracticeTarget>() != null)
                    continue;

                return false;
            }

            return true;
        }
    }
}
