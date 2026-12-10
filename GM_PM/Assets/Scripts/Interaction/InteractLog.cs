using UnityEngine;

namespace GMPM.Interaction
{
    public class InteractLog : MonoBehaviour, IInteractable
    {
        public void Interact(GameObject interactor)
        {
            Debug.Log($"Interacted with {gameObject.name}", this);
        }
    }
}
