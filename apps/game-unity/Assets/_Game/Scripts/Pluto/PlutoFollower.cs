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
        [SerializeField] Vector3 followOffset = new Vector3(0.5f, 0.8f, 0.9f); // right, up, ahead of Sofi so it stays in view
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

        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        Vector3 velocity;
        Renderer body;
        MaterialPropertyBlock block;
        readonly List<Transform> helpTargets = new List<Transform>();

        public Vector3 FollowPoint => sofi == null ? transform.position : sofi.position + sofi.rotation * followOffset;

        public void Call() => IsAwake = true;

        public bool isNear(Vector3 target, float range) => HorizontalDistance(transform.position, target) <= range;

        public bool isNear(Component target, float range) => target != null && isNear(target.transform.position, range);

        void Start()
        {
            body = GetComponent<Renderer>();
            block = new MaterialPropertyBlock();
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
                if (mb is IInteractable) helpTargets.Add(mb.transform);
            if (cableGap != null) helpTargets.Add(cableGap);
        }

        void Update()
        {
            if (!IsAwake && sofi != null && HorizontalDistance(sofi.position, transform.position) <= wakeRange)
                IsAwake = true;
            if (IsAwake && !Paused && sofi != null)
                transform.position = Vector3.SmoothDamp(transform.position, FollowPoint, ref velocity, smoothTime, maxSpeed);
            else
                velocity = Vector3.zero;
            UpdateSheen();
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
