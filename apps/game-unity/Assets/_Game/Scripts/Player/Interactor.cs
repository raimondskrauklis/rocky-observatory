using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// On interact, uses the nearest IInteractable within reach of Sofi's feet, at any height up to 2.2 m.
    /// A vertical capsule query, no aiming.
    /// </summary>
    public class Interactor : MonoBehaviour
    {
        [SerializeField] SimpleController controller;
        [SerializeField] float reach = 1.2f;
        [SerializeField] float height = 2.2f;
        [SerializeField] float probeHeight = 1.6f;

        public SimpleController Controller { get => controller; set => controller = value; }
        public float Reach => reach;

        const int MaxHits = 1024;   // growth cap: predictable memory in dense scenes
        Collider[] hits = new Collider[32];
        bool wasPressed;

        // LateUpdate: SimpleController.Update has already produced this frame's Intent.
        void LateUpdate()
        {
            bool pressed = controller != null && controller.Intent.interact;
            if (pressed && !wasPressed) TryInteract();
            wasPressed = pressed;
        }

        public bool TryInteract()
        {
            var target = FindTarget();
            if (target == null) return false;
            target.Interact(gameObject);
            return true;
        }

        public IInteractable FindTarget()
        {
            var feet = transform.position;
            int n = Physics.OverlapCapsuleNonAlloc(feet, feet + Vector3.up * height, reach, hits, ~0, QueryTriggerInteraction.Ignore);
            while (n == hits.Length && hits.Length < MaxHits)
            {
                // Buffer full: results may be truncated, so grow and query again rather than miss a target.
                hits = new Collider[hits.Length * 2];
                n = Physics.OverlapCapsuleNonAlloc(feet, feet + Vector3.up * height, reach, hits, ~0, QueryTriggerInteraction.Ignore);
            }
            IInteractable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                // Never Sofi herself or anything parented under her (camera rig, future props).
                if (hits[i].transform.IsChildOf(transform)) continue;
                var candidate = hits[i].GetComponentInParent<IInteractable>();
                if (candidate == null) continue;
                var point = hits[i].ClosestPoint(feet + Vector3.up * probeHeight);
                float d = HorizontalDistance(point, feet);
                if (d <= reach && d < bestDistance)
                {
                    best = candidate;
                    bestDistance = d;
                }
            }
            return best;
        }

        static float HorizontalDistance(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    }
}
