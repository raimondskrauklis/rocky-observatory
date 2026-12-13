using UnityEngine;
using UnityEngine.Events;

namespace Observatory.Greybox
{
    /// <summary>
    /// The wall switch. With requiresPluto, it only works when Pluto is near, and Pluto flips it.
    /// It never references a light: onFlipped is wired to GameEvents.RaiseSwitchFlipped.
    /// </summary>
    public class Switch : MonoBehaviour, IInteractable
    {
        [SerializeField] bool requiresPluto = true;
        [SerializeField] float plutoRange = 2.0f;
        [SerializeField] PlutoFollower pluto;
        [SerializeField] PlutoAssist assist;
        [SerializeField] UnityEvent onFlipped = new UnityEvent();

        public bool RequiresPluto { get => requiresPluto; set => requiresPluto = value; }
        public PlutoFollower Pluto { get => pluto; set => pluto = value; }
        public PlutoAssist Assist { get => assist; set => assist = value; }
        public UnityEvent OnFlipped => onFlipped;
        public bool Flipped { get; private set; }

        void OnEnable() => Interactables.Register(transform);
        void OnDisable() => Interactables.Unregister(transform);

        public void Interact(GameObject actor)
        {
            if (Flipped) return;
            if (!requiresPluto)
            {
                Flip();
                return;
            }
            if (pluto == null || !pluto.isNear(this, plutoRange)) return;
            if (assist != null) assist.Assist(this);
            else Flip();
        }

        public void Flip()
        {
            if (Flipped) return;
            Flipped = true;
            transform.localRotation *= Quaternion.Euler(0, 0, 30f);
            onFlipped.Invoke();
        }
    }
}
