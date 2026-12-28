using UnityEngine;

namespace GTAIndia.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Wheel colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Wheel visuals (optional)")]
        [SerializeField] private Transform frontLeftMesh;
        [SerializeField] private Transform frontRightMesh;
        [SerializeField] private Transform rearLeftMesh;
        [SerializeField] private Transform rearRightMesh;

        [Header("Handling")]
        [SerializeField] private float motorTorque = 1500f;
        [SerializeField] private float steeringAngle = 28f;
        [SerializeField] private float brakeTorque = 3000f;
        [SerializeField] private float maxSpeedKph = 120f;

        private Rigidbody body;
        private bool playerInControl;
        public float SpeedKph => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.45f, 0f);
        }

        private void Update()
        {
            UpdateWheelVisual(frontLeft, frontLeftMesh);
            UpdateWheelVisual(frontRight, frontRightMesh);
            UpdateWheelVisual(rearLeft, rearLeftMesh);
            UpdateWheelVisual(rearRight, rearRightMesh);
        }

        private void FixedUpdate()
        {
            if (!playerInControl) return;

            float throttle = Input.GetAxis("Vertical");
            float steering = Input.GetAxis("Horizontal");
            bool handbrake = Input.GetKey(KeyCode.Space);
            float speedKph = body.linearVelocity.magnitude * 3.6f;

            float torque = speedKph < maxSpeedKph ? throttle * motorTorque : 0f;
            if (rearLeft != null) rearLeft.motorTorque = torque;
            if (rearRight != null) rearRight.motorTorque = torque;

            if (frontLeft != null) frontLeft.steerAngle = steering * steeringAngle;
            if (frontRight != null) frontRight.steerAngle = steering * steeringAngle;

            float brake = handbrake ? brakeTorque : 0f;
            if (frontLeft != null) frontLeft.brakeTorque = brake * 0.5f;
            if (frontRight != null) frontRight.brakeTorque = brake * 0.5f;
            if (rearLeft != null) rearLeft.brakeTorque = brake;
            if (rearRight != null) rearRight.brakeTorque = brake;
        }

        public void SetPlayerInControl(bool inControl)
        {
            playerInControl = inControl;
            if (!inControl) ApplyBrake();
        }

        private void ApplyBrake()
        {
            if (frontLeft != null) frontLeft.motorTorque = 0f;
            if (frontRight != null) frontRight.motorTorque = 0f;
            if (rearLeft != null) rearLeft.motorTorque = 0f;
            if (rearRight != null) rearRight.motorTorque = 0f;
        }

        private static void UpdateWheelVisual(WheelCollider wheel, Transform mesh)
        {
            if (wheel == null || mesh == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }
    }
}
