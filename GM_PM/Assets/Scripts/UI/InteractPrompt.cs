using TMPro;
using UnityEngine;
using GMPM.Interaction;
using GMPM.Player;

namespace GMPM.UI
{
    public class InteractPrompt : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private TMP_Text label;
        [SerializeField] private bool hideWhenBlocked = true;

        private PlayerInputReader inputReader;
        private GameObject    current;
        private InteractLabel currentLabel;

        private void Awake()
        {
            if (playerCamera == null) playerCamera = Camera.main;
            if (inputReader == null) inputReader = interactor.GetComponent<PlayerInputReader>();
        }

        private void LateUpdate()
        {
            interactor.TryGetTarget(out GameObject target);

            if (target != current)
            {
                current = target;
                currentLabel = target != null ? target.GetComponent<InteractLabel>() : null;
                if (currentLabel != null) label.text = BuildText(currentLabel);
            }

            // No InteractLabel (or a disabled one) means no prompt. The object can still be interacted with.
            bool show = currentLabel != null && currentLabel.isActiveAndEnabled &&
                        (!hideWhenBlocked || interactor.CanInteractWith(current));
            if (!show) { label.gameObject.SetActive(false); return; }

            Vector3 screen = playerCamera.WorldToScreenPoint(currentLabel.PromptPosition);
            if (screen.z < 0f) { label.gameObject.SetActive(false); return; }

            label.gameObject.SetActive(true);
            label.rectTransform.position = screen;
        }

        private string BuildText(InteractLabel interactLabel)
        {
            if (interactLabel.IsOverriden)
                return interactLabel.OverridenLabel;

            string key = inputReader != null ? inputReader.InteractBindingDisplay : "E";
            return $"Press {key} to {interactLabel.Verb}";
        }
    }
}