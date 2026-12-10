using GMPM.Audio;
using UnityEngine;

namespace GMPM.Interaction
{
    /// <summary>Plays an FMOD event when the player interacts with this object.</summary>
    public class InteractSound : MonoBehaviour, IInteractable
    {
        [SerializeField] private FmodSound sound;

        public void Interact(GameObject interactor)
        {
            sound.PlayOneShot(gameObject);
        }
    }
}
