using UnityEngine;

namespace GMPM.Misc
{
    public class CursorLock : MonoBehaviour
    {
        [SerializeField] private bool lockOnEnable = true;

        private void OnEnable()
        {
            if (lockOnEnable)
                SetLocked(true);
        }

        private void OnDisable() => SetLocked(false);

        public void SetLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
