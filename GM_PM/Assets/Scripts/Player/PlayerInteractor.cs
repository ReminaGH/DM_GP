using System.Collections.Generic;
using UnityEngine;
using GMPM.Interaction;

namespace GMPM.Player
{
   
    [RequireComponent(typeof(FirstPersonLook))]
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float range = 2.5f;
        [Tooltip("Layers the trace can hit. Leave out the player's own layer.")]
        [SerializeField] private LayerMask layers = ~0;

        private FirstPersonLook look;
        private readonly List<IInteractable>         interactables = new List<IInteractable>();
        private readonly List<IInteractionCondition> conditions = new List<IInteractionCondition>();

        private void Awake()
        {
            look = GetComponent<FirstPersonLook>();
        }

        public bool TryGetTarget(out GameObject target)
        {
            target = null;

            Transform eye = GetCameraRootTransform();
            if (!Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, range, layers))
                return false;

            IInteractable firstHit = hit.collider.GetComponentInParent<IInteractable>();
            if (firstHit == null)
                return false;

            target = ((Component)firstHit).gameObject;
            return true;
        }

        public bool CanInteractWith(GameObject target)
        {
            target.GetComponents(conditions);
            foreach(IInteractionCondition condition in conditions)
            {
                if (IsActive(condition) && !condition.CanInteract(gameObject))
                    return false;
            }

            return true;
        }

        public bool TryInteract()
        {
            if (!TryGetTarget(out GameObject target))
            {
                Debug.Log("Interact Missed.");
                return false;
            }

            if (!CanInteractWith(target))
            {
                Debug.Log("Interact Hit: Interaction blocked.");
                return false;
            }

            target.GetComponents(interactables);
            foreach (IInteractable interactable in interactables)
            {
                if (IsActive(interactable))
                    interactable.Interact(gameObject);
            }

            return true;
        }

        private static bool IsActive(object component)
        {
            return !(component is Behaviour behaviour) || behaviour.isActiveAndEnabled;
        }

        private Transform GetCameraRootTransform()
        {
            FirstPersonLook l = look != null ? look : GetComponent<FirstPersonLook>();
            return l != null && l.CameraRoot != null ? l.CameraRoot : transform;
        }

        private void OnDrawGizmosSelected()
        {
            Transform eye = GetCameraRootTransform();
            Gizmos.color = Color.yellow;
            Gizmos.DrawRay(eye.position, eye.forward * range);
        }
    }
}
