using UnityEngine;

namespace GMPM.Interaction
{
    /// <summary>
    /// Something that happens when the player interacts with this object (open a door, play a sound, log...).
    /// An object can have several; they all run.
    /// </summary>
    public interface IInteractable
    {
        void Interact(GameObject interactor);
    }
}
