using UnityEngine;

namespace GMPM.Interaction
{
    /// <summary>
    /// Decides whether this object can be interacted with right now (a lock, a cooldown, a required item...).
    /// An object can have several; all of them have to allow it.
    /// </summary>
    public interface IInteractionCondition
    {
        bool CanInteract(GameObject interactor);
    }
}
