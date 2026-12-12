using UnityEngine;

namespace Observatory.Greybox
{
    /// <summary>Something Sofi can use with the interact key.</summary>
    public interface IInteractable
    {
        void Interact(GameObject actor);
    }
}
