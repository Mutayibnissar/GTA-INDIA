using UnityEngine;

namespace GTAIndia.CameraSystem
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 5f;
        [SerializeField] private float height = 1.5f;
        [SerializeField] private float sensitivity = 2.5f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private float smoothSpeed = 12f;

        private float yaw;
        private float pitch = 15f;

        public Transform Target
        {
            get => target;
            set => target = value;
        }

        private void Start()
        {
            if (target != null) yaw = target.eulerAngles.y;
            LockCursor(true);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            if (Input.GetKeyDown(KeyCode.Escape))
                LockCursor(Cursor.lockState != CursorLockMode.Locked);

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                yaw += Input.GetAxis("Mouse X") * sensitivity;
                pitch -= Input.GetAxis("Mouse Y") * sensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * height;
            Vector3 desiredPosition = focus - rotation * Vector3.forward * distance;

            transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, smoothSpeed * Time.deltaTime);
        }

        public void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
