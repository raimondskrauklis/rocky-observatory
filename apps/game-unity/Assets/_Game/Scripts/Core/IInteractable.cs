using System.Collections.Generic;
using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>Something Sofi can use with the interact key.</summary>
    public interface IInteractable
    {
        void Interact(GameObject actor);
    }

    /// <summary>
    /// Interactables register themselves while enabled, so Pluto's sheen reads a short list
    /// instead of scanning every MonoBehaviour in the scene.
    /// </summary>
    public static class Interactables
    {
        static readonly List<Transform> all = new List<Transform>();

        public static IReadOnlyList<Transform> All => all;

        public static void Register(Transform t)
        {
            if (t != null && !all.Contains(t)) all.Add(t);
        }

        public static void Unregister(Transform t) => all.Remove(t);
    }
}
