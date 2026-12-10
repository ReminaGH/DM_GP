using UnityEngine;

namespace GMPM.Interaction
{
    public class InteractLabel : MonoBehaviour
    {
        [SerializeField] private string verb = "Interact";
        [SerializeField] private Transform anchor;

        public string Verb => verb;
        public Vector3 PromptPosition => anchor != null ? anchor.position : transform.position;
    }
}