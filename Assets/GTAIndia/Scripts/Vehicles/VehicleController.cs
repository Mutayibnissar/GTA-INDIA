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

        [Header("Power and speed")]
        [SerializeField] private float motorTorque = 1800f;
        [SerializeField] private float maxForwardSpeedKph = 115f;
        [SerializeField] private float maxReverseSpeedKph = 28f;
        [SerializeField] private float serviceBrakeTorque = 3600f;
        [SerializeField] private float handbrakeTorque = 6000f;

        [Header("Steering")]
        [SerializeField] private float steeringAngleAtLowSpeed = 30f;
        [SerializeField] private float steeringAngleAtHighSpeed = 10f;
        [SerializeField] private float highSpeedSteeringStartKph = 45f;
        [SerializeField] private float steeringResponse = 5f;

        [Header("Stability")]
        [SerializeField] private float centreOfMassDrop = 0.55f;
        [SerializeField] private float downforce = 35f;
        [SerializeField] private float antiRollForce = 4500f;
        [SerializeField] private float tractionSlipLimit = 0.42f;
        [SerializeField] private float tractionTorqueScale = 0.55f;

        private Rigidbody body;
        private bool playerInControl;
        private float smoothedSteering;
        private float damageMultiplier = 1f;

        public float SpeedKph => body != null ? body.linearVelocity.magnitude * 3.6f : 0f;
        public float SignedSpeedKph => body != null ? Vector3.Dot(body.linearVelocity, transform.forward) * 3.6f : 0f;
        public bool PlayerInControl => playerInControl;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -centreOfMassDrop, 0f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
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
            if (!playerInControl)
            {
                ApplyMotorTorque(0f);
                ApplyBrakes(80f, 80f);
                return;
            }

            float throttle = Input.GetAxis("Vertical");
            float steering = Input.GetAxis("Horizontal");
            bool handbrake = Input.GetKey(KeyCode.Space);
            float signedSpeed = SignedSpeedKph;
            float absSpeed = Mathf.Abs(signedSpeed);

            // Opposite input first brakes; reverse engages only after the vehicle nearly stops.
            float driveInput = throttle;
            if (Mathf.Abs(throttle) > 0.05f && Mathf.Abs(signedSpeed) > 3f &&
                Mathf.Sign(throttle) != Mathf.Sign(signedSpeed))
            {
                driveInput = 0f;
            }

            float speedLimit = driveInput >= 0f ? maxForwardSpeedKph : maxReverseSpeedKph;
            float torque = absSpeed < speedLimit ? driveInput * motorTorque : 0f;
            if (absSpeed >= speedLimit && Mathf.Sign(driveInput) == Mathf.Sign(signedSpeed)) torque = 0f;

            smoothedSteering = Mathf.MoveTowards(smoothedSteering, steering, steeringResponse * Time.fixedDeltaTime);
            float speedFactor = Mathf.InverseLerp(highSpeedSteeringStartKph, maxForwardSpeedKph, absSpeed);
            float steerLimit = Mathf.Lerp(steeringAngleAtLowSpeed, steeringAngleAtHighSpeed, speedFactor);
            float steerAngle = smoothedSteering * steerLimit;

            if (frontLeft != null) frontLeft.steerAngle = steerAngle;
            if (frontRight != null) frontRight.steerAngle = steerAngle;

            float brake = 0f;
            if (Mathf.Abs(throttle) < 0.05f && absSpeed > 1.5f) brake = 45f;
            if (Mathf.Abs(throttle) > 0.05f && driveInput == 0f) brake = serviceBrakeTorque * 0.55f;
            ApplyBrakes(brake, handbrake ? handbrakeTorque : brake);

            float tractionScale = GetTractionScale();
            ApplyMotorTorque(torque * tractionScale * damageMultiplier);

            body.AddForce(-transform.up * (downforce * body.linearVelocity.magnitude), ForceMode.Force);
            ApplyAntiRoll(frontLeft, frontRight);
            ApplyAntiRoll(rearLeft, rearRight);
        }

        private float GetTractionScale()
        {
            float worstSlip = 0f;
            bool foundGround = false;
            AccumulateWheelSlip(rearLeft, ref foundGround, ref worstSlip);
            AccumulateWheelSlip(rearRight, ref foundGround, ref worstSlip);

            if (!foundGround || worstSlip <= tractionSlipLimit) return 1f;
            float excess = Mathf.Clamp01((worstSlip - tractionSlipLimit) / Mathf.Max(0.01f, tractionSlipLimit));
            return Mathf.Lerp(1f, tractionTorqueScale, excess);
        }

        private static void AccumulateWheelSlip(WheelCollider wheel, ref bool foundGround, ref float worstSlip)
        {
            if (wheel == null || !wheel.GetGroundHit(out WheelHit hit)) return;
            foundGround = true;
            worstSlip = Mathf.Max(worstSlip, Mathf.Abs(hit.forwardSlip));
        }

        private void ApplyAntiRoll(WheelCollider left, WheelCollider right)
        {
            if (left == null || right == null) return;
            bool groundedLeft = left.GetGroundHit(out WheelHit hitLeft);
            bool groundedRight = right.GetGroundHit(out WheelHit hitRight);
            float travelLeft = groundedLeft ? (-left.transform.InverseTransformPoint(hitLeft.point).y - left.radius) / left.suspensionDistance : 1f;
            float travelRight = groundedRight ? (-right.transform.InverseTransformPoint(hitRight.point).y - right.radius) / right.suspensionDistance : 1f;
            float force = (travelLeft - travelRight) * antiRollForce;
            if (groundedLeft) body.AddForceAtPosition(left.transform.up * -force, left.transform.position);
            if (groundedRight) body.AddForceAtPosition(right.transform.up * force, right.transform.position);
        }

        private void ApplyMotorTorque(float torque)
        {
            if (rearLeft != null) rearLeft.motorTorque = torque;
            if (rearRight != null) rearRight.motorTorque = torque;
        }

        private void ApplyBrakes(float frontBrake, float rearBrake)
        {
            if (frontLeft != null) frontLeft.brakeTorque = frontBrake;
            if (frontRight != null) frontRight.brakeTorque = frontBrake;
            if (rearLeft != null) rearLeft.brakeTorque = rearBrake;
            if (rearRight != null) rearRight.brakeTorque = rearBrake;
        }

        public void SetDamageMultiplier(float multiplier)
        {
            damageMultiplier = Mathf.Clamp(multiplier, 0.2f, 1f);
        }

        public void SetPlayerInControl(bool inControl)
        {
            playerInControl = inControl;
            if (!inControl)
            {
                ApplyMotorTorque(0f);
                ApplyBrakes(120f, 120f);
                smoothedSteering = 0f;
            }
        }

        private static void UpdateWheelVisual(WheelCollider wheel, Transform mesh)
        {
            if (wheel == null || mesh == null) return;
            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            mesh.SetPositionAndRotation(position, rotation);
        }
    }
}