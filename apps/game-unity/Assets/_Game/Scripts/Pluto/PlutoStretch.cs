using System.Collections;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// After the switch is flipped, Pluto stretches across the cable gap when it gets close:
    /// move, stretch, the cable joins, CircuitClosed, then back to following.
    /// </summary>
    public class PlutoStretch : MonoBehaviour
    {
        [SerializeField] GameEvents events;
        [SerializeField] PlutoFollower follower;
        [SerializeField] Transform cableGap;
        [SerializeField] LineRenderer gapSegment;
        [SerializeField] float triggerRange = 2.0f;
        [SerializeField] float moveTime = 0.4f;
        [SerializeField] float stretchTime = 0.8f;
        [SerializeField] float gapLength = 1.0f;
        [SerializeField] float hover = 0.15f;
        [Tooltip("Sofi must be this close to the gap (horizontal metres) so she is there to see the bridge.")]
        [SerializeField] float watchRange = 3.0f;
        [Tooltip("And facing it: max angle between Sofi's forward and the gap.")]
        [SerializeField] float watchAngle = 60f;

        public GameEvents Events { get => events; set => events = value; }
        public PlutoFollower Follower { get => follower; set => follower = value; }
        public Transform CableGap { get => cableGap; set => cableGap = value; }
        public LineRenderer GapSegment { get => gapSegment; set => gapSegment = value; }
        public bool Armed { get; private set; }
        public bool Bridged { get; private set; }

        bool running;

        void OnEnable()
        {
            if (events != null) events.SwitchFlipped += Arm;
        }

        void OnDisable()
        {
            if (events != null) events.SwitchFlipped -= Arm;
        }

        public void Arm() => Armed = true;

        void Update()
        {
            if (!Armed || Bridged || running || cableGap == null || follower == null) return;
            if (follower.Paused || !follower.isNear(cableGap, triggerRange)) return;
            if (!SofiWatchesGap()) return;
            StartCoroutine(Bridge());
        }

        /// <summary>True when Sofi stands near the gap and faces it, so the bridge happens in front of her.</summary>
        public bool SofiWatchesGap()
        {
            var sofi = follower.Sofi;
            if (sofi == null) return false;   // no Sofi, nobody to see the bridge: never bridge unseen
            var toGap = cableGap.position - sofi.position;
            toGap.y = 0;
            if (toGap.magnitude > watchRange) return false;
            if (toGap.sqrMagnitude < 1e-4f) return true;   // exactly on top: any facing sees it at her feet
            var forward = sofi.forward;
            forward.y = 0;
            return Vector3.Angle(forward, toGap) <= watchAngle;
        }

        IEnumerator Bridge()
        {
            running = true;
            follower.Paused = true;
            var start = transform.position;
            var restScale = transform.localScale;
            var over = cableGap.position + Vector3.up * hover;
            for (float t = 0; t < moveTime; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(start, over, Mathf.SmoothStep(0, 1, t / moveTime));
                yield return null;
            }
            transform.position = over;

            // Stretch along the cable (x axis) until the sphere spans the gap.
            var stretched = new Vector3(gapLength + restScale.x * 0.2f, restScale.y * 0.6f, restScale.z * 0.6f);
            for (float t = 0; t < stretchTime; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(restScale, stretched, Mathf.SmoothStep(0, 1, t / stretchTime));
                yield return null;
            }
            transform.localScale = stretched;

            if (gapSegment != null) gapSegment.enabled = true;
            Bridged = true;
            if (events != null) events.RaiseCircuitClosed();

            for (float t = 0; t < 0.3f; t += Time.deltaTime)
            {
                transform.localScale = Vector3.Lerp(stretched, restScale, t / 0.3f);
                yield return null;
            }
            transform.localScale = restScale;
            follower.Paused = false;
            running = false;
        }
    }
}
