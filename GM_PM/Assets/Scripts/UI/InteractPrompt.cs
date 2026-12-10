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

            bool show = target != null &&
                        (!hideWhenBlocked || interactor.CanInteractWith(target));
            if (!show) { Hide(); return; }

            if (target != current)
            {
                current = target;
                currentLabel = target.GetComponent<InteractLabel>();
                if (currentLabel != null && currentLabel.IsOverriden) label.text = currentLabel.OverridenLabel;
                else
                {
                    string key = inputReader != null ? inputReader.InteractBindingDisplay : "E";
                    string verb = currentLabel != null ? currentLabel.Verb : "Interact";
                    label.text = $"Press {key} to {verb}";
                }
            }

            //If an interactable has no InterfaceLable then it will default to it's transform position and default text.
            Vector3 world = currentLabel != null ? currentLabel.PromptPosition : target.transform.position;
            Vector3 screen = playerCamera.WorldToScreenPoint(world);

            if (screen.z < 0f) { Hide(); return; }

            label.gameObject.SetActive(true);
            label.rectTransform.position = screen;
        }

        private void Hide()
        {
            current = null;
            currentLabel = null;
            label.gameObject.SetActive(false);
        }
    }
}