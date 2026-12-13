using System.Collections.Generic;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>
    /// Pluto waits at its idle point until Sofi comes close or Call() runs, then floats after her.
    /// It brightens (sheen) near anything it can help with. Kept simple and readable (D-021).
    /// </summary>
    public class PlutoFollower : MonoBehaviour
    {
        [SerializeField] Transform sofi;
        [SerializeField] Transform cableGap;
        [SerializeField] float wakeRange = 2.0f;
        [Tooltip("While Sofi moves: behind her right shoulder, out of the view (right, up, forward).")]
        [SerializeField] Vector3 trailOffset = new Vector3(0.6f, 0.9f, -0.5f);
        [Tooltip("After Sofi stands still: low in the right of her view (right, up, forward).")]
        [SerializeField] Vector3 peekOffset = new Vector3(0.55f, 0.55f, 1.2f);
        [Tooltip("Seconds Sofi must stand still before Pluto drifts into view.")]
        [SerializeField] float settleDelay = 1.5f;
        [Tooltip("Sofi slower than this (m/s) counts as standing still.")]
        [SerializeField] float stillSpeed = 0.15f;
        [Tooltip("Seconds to blend between trail and peek.")]
        [SerializeField] float blendTime = 0.6f;
        [Tooltip("Scale multiplier while peeking, so Pluto sits small at the edge of the view.")]
        [SerializeField] float peekScale = 0.6f;
        [Tooltip("Ellie-style hold: Pluto stays put until its follow point drifts this far away (metres).")]
        [SerializeField] float holdRadius = 0.5f;
        [Tooltip("Once catching up, Pluto keeps moving until this close to its follow point (metres).")]
        [SerializeField] float arriveRadius = 0.1f;
        [SerializeField] float smoothTime = 0.3f;
        [SerializeField] float maxSpeed = 4f;
        [SerializeField] float sheenRange = 2.0f;
        [SerializeField] Color baseColor = new Color(0.55f, 0.6f, 0.7f);
        [SerializeField] Color sheenColor = new Color(0.85f, 0.95f, 1f);

        public Transform Sofi { get => sofi; set => sofi = value; }
        public Transform CableGap { get => cableGap; set => cableGap = value; }
        public bool IsAwake { get; private set; }
        /// <summary>True while PlutoAssist or PlutoStretch moves Pluto itself.</summary>
        public bool Paused { get; set; }
        public float Sheen { get; private set; }
        /// <summary>0 = trailing behind Sofi, 1 = peeking low-right in her view.</summary>
        public float Peek { get; private set; }
        public float SettleDelay => settleDelay;
        public float HoldRadius => holdRadius;
        /// <summary>True while Pluto closes in on its follow point; false while it holds position.</summary>
        public bool CatchingUp { get; private set; }

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        Vector3 velocity;
        Renderer body;
        MaterialPropertyBlock block;
        readonly List<Transform> helpTargets = new List<Transform>();
        Vector3 baseScale;
        Vector3 lastSofiPos;
        float stillTime;
        bool settled;
        Vector3 settledAt;

        public Vector3 FollowPoint => sofi == null
            ? transform.position
            : sofi.position + sofi.rotation * Vector3.Lerp(trailOffset, peekOffset, Mathf.SmoothStep(0, 1, Peek));

        public void Call() => IsAwake = true;

        public bool isNear(Vector3 target, float range) => HorizontalDistance(transform.position, target) <= range;

        public bool isNear(Component target, float range) => target != null && isNear(target.transform.position, range);

        void Start()
        {
            body = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            baseScale = transform.localScale;
            if (sofi != null) lastSofiPos = sofi.position;
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb is IInteractable) helpTargets.Add(mb.transform);
            if (cableGap != null) helpTargets.Add(cableGap);
        }

        void Update()
        {
            if (!IsAwake && sofi != null && HorizontalDistance(sofi.position, transform.position) <= wakeRange)
                IsAwake = true;
            if (IsAwake && !Paused && sofi != null)
            {
                UpdatePeek();
                Follow(FollowPoint);
                transform.localScale = baseScale * Mathf.Lerp(1f, peekScale, Peek);
            }
            else
            {
                velocity = Vector3.zero;
                CatchingUp = false;
            }
            UpdateSheen();
        }

        /// <summary>
        /// Hold radius with hysteresis (Ellie, The Last of Us): ignore small player moves, then close in
        /// fully once Sofi has really moved away. Avoids twitchy micro-adjustments.
        /// </summary>
        void Follow(Vector3 point)
        {
            float distance = Vector3.Distance(transform.position, point);
            if (!CatchingUp && distance > holdRadius) CatchingUp = true;
            else if (CatchingUp && distance <= arriveRadius && velocity.sqrMagnitude < 0.01f) CatchingUp = false;

            if (CatchingUp)
                transform.position = Vector3.SmoothDamp(transform.position, point, ref velocity, smoothTime, maxSpeed);
            else
                velocity = Vector3.zero;
        }

        /// <summary>
        /// Companion blocking: stay out of the view while Sofi walks (behind her right shoulder),
        /// drift small into the low right of her view once she has stood still for a moment.
        /// </summary>
        void UpdatePeek()
        {
            var delta = sofi.position - lastSofiPos;
            delta.y = 0;
            lastSofiPos = sofi.position;
            if (!settled)
            {
                float speed = Time.deltaTime > 0 ? delta.magnitude / Time.deltaTime : 0f;
                stillTime = speed < stillSpeed ? stillTime + Time.deltaTime : 0f;
                if (stillTime >= settleDelay) { settled = true; settledAt = sofi.position; }
            }
            else if (HorizontalDistance(sofi.position, settledAt) > holdRadius)
            {
                // Only a real move ends the peek; a shuffle within the hold radius does not.
                settled = false;
                stillTime = 0f;
            }
            Peek = Mathf.MoveTowards(Peek, settled ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, blendTime));
        }

        void UpdateSheen()
        {
            bool near = false;
            foreach (var t in helpTargets)
                if (t != null && isNear(t.position, sheenRange)) { near = true; break; }
            Sheen = Mathf.MoveTowards(Sheen, near ? 1f : 0f, Time.deltaTime * 3f);
            if (body == null) return;
            // Per-renderer override: never touches the shared grey material.
            var color = Color.Lerp(baseColor, sheenColor, Sheen);
            body.GetPropertyBlock(block);
            block.SetColor(BaseColorId, color);
            block.SetColor(ColorId, color);
            body.SetPropertyBlock(block);
        }

        static float HorizontalDistance(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    }
}
