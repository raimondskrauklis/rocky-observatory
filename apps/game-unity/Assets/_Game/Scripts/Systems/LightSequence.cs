using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>On CircuitClosed, turns its lights on one by one, then raises StairLightsOn.</summary>
    public class LightSequence : MonoBehaviour
    {
        [SerializeField] GameEvents events;
        [SerializeField] List<Light> lights = new List<Light>();
        [SerializeField] float delay = 0.5f;

        public GameEvents Events { get => events; set => events = value; }
        public List<Light> Lights => lights;
        public float Delay { get => delay; set => delay = value; }

        Coroutine running;

        void OnEnable()
        {
            if (events != null) events.CircuitClosed += PlaySequence;
        }

        void OnDisable()
        {
            if (events != null) events.CircuitClosed -= PlaySequence;
            running = null;
        }

        public void PlaySequence()
        {
            if (running == null) running = StartCoroutine(Play());
        }

        IEnumerator Play()
        {
            for (int i = 0; i < lights.Count; i++)
            {
                if (i > 0) yield return new WaitForSeconds(delay);
                if (lights[i] != null) lights[i].enabled = true;
            }
            running = null;
            if (events != null) events.RaiseStairLightsOn();
        }
    }
}
