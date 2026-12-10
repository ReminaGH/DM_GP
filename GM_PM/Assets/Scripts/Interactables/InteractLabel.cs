using UnityEngine;

namespace GMPM.Interaction
{
    public class InteractLabel : MonoBehaviour
    {
        [SerializeField] private string    verb = "Interact";
        [SerializeField] private Transform anchor;
        [SerializeField] private bool      overrideLabel;
        [SerializeField] private string    label = "";

        public string Verb => verb;
        public bool IsOverriden => overrideLabel;
        public string OverridenLabel => label;
        public Vector3 PromptPosition => anchor != null ? anchor.position : transform.position;
    }
}