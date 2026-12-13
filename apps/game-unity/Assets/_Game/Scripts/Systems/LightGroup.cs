using System.Collections.Generic;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>Turns its lights on when the switch is flipped. The switch never references a light.</summary>
    public class LightGroup : MonoBehaviour
    {
        [SerializeField] GameEvents events;
        [SerializeField] List<Light> lights = new List<Light>();

        public GameEvents Events { get => events; set => events = value; }
        public List<Light> Lights => lights;

        void OnEnable()
        {
            if (events != null) events.SwitchFlipped += TurnOn;
        }

        void OnDisable()
        {
            if (events != null) events.SwitchFlipped -= TurnOn;
        }

        public void TurnOn()
        {
            foreach (var l in lights) if (l != null) l.enabled = true;
        }

        public void TurnOff()
        {
            foreach (var l in lights) if (l != null) l.enabled = false;
        }
    }
}
