using UnityEngine;

namespace GMPM.Player
{
    public class FirstPersonLook : MonoBehaviour
    {
        [Tooltip("Tilted up/down. Usually an empty at eye height with the camera as its child.")]
        [SerializeField] private Transform cameraRoot;
        [SerializeField, Range(-90f, 0f)] private float minPitch = -85f;
        [SerializeField, Range(0f, 90f)] private float maxPitch = 85f;

        private float pitch;

        public Transform CameraRoot => cameraRoot;
        public float Pitch => pitch;

        private void Reset()
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
                cameraRoot = cam.transform;
        }

        private void Awake()
        {
            if (cameraRoot == null)
                Debug.LogError($"{name}: FirstPersonLook has no camera root assigned.", this);
        }

        public void Rotate(float yawDegrees, float pitchDegrees)
        {
            transform.Rotate(0f, yawDegrees, 0f);

            pitch = Mathf.Clamp(pitch + pitchDegrees, minPitch, maxPitch);
            if (cameraRoot != null)
                cameraRoot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}

