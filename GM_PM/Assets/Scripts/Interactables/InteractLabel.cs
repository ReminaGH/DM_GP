using UnityEngine;

namespace GMPM.Interaction
{
    public class InteractLabel : MonoBehaviour
    {
        [SerializeField] private string    verb = "Interact";
        [SerializeField] private Transform anchor;
        [Tooltip("Replace the whole prompt with your own text instead of \"Press [key] to [verb]\". The key is not added for you.")]
        [SerializeField] private bool      overrideLabel;
        [Tooltip("The exact text shown in the prompt while Override Label is ticked.")]
        [SerializeField] private string    label = "";

        public string Verb => verb;
        public bool IsOverriden => overrideLabel;
        public string OverridenLabel => label;
        public Vector3 PromptPosition => anchor != null ? anchor.position : transform.position;
    }
}