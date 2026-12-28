using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Kinematic greybox traffic with signal compliance and simple vehicle spacing.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TrafficVehicleAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float cruiseSpeed = 7f;
        [SerializeField] private float turnSpeed = 3f;
        [SerializeField] private float arrivalDistance = 2f;
        [SerializeField] private float signalStopDistance = 13f;
        [SerializeField] private float vehicleLookAhead = 7f;
        [SerializeField] private float vehicleAvoidanceRadius = 0.85f;
        [SerializeField] private float acceleration = 3f;

        private Rigidbody body;
        private int targetIndex;
        private TrafficSignal trafficSignal;
        private float currentSpeed;
        private readonly RaycastHit[] trafficHits = new RaycastHit[8];

        public float CurrentSpeed => currentSpeed;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            Transform target = waypoints[targetIndex];
            if (target == null) { targetIndex = (targetIndex + 1) % waypoints.Length; return; }

            Vector3 offset = target.position - body.position;
            offset.y = 0f;
            if (offset.magnitude <= arrivalDistance)
            {
                targetIndex = (targetIndex + 1) % waypoints.Length;
                return;
            }

            Vector3 direction = offset.normalized;
            bool mustStop = IsSignalStopRequired(direction) || IsVehicleAhead(direction);
            float targetSpeed = mustStop ? 0f : cruiseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

            if (currentSpeed <= 0.03f) return;
            Vector3 nextPosition = body.position + direction * currentSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            body.MoveRotation(Quaternion.Slerp(body.rotation, facing, turnSpeed * Time.fixedDeltaTime));
        }

        private bool IsSignalStopRequired(Vector3 direction)
        {
            if (trafficSignal == null || trafficSignal.State == TrafficSignal.SignalState.Green) return false;
            Vector3 toSignal = trafficSignal.transform.position - body.position;
            toSignal.y = 0f;
            float distance = toSignal.magnitude;
            if (distance > signalStopDistance || distance < 0.1f) return false;
            return Vector3.Dot(direction, toSignal.normalized) > 0.35f;
        }

        private bool IsVehicleAhead(Vector3 direction)
        {
            Vector3 origin = body.position + Vector3.up * 0.65f;
            int hitCount = Physics.SphereCastNonAlloc(origin, vehicleAvoidanceRadius, direction, trafficHits,
                vehicleLookAhead, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = trafficHits[i];
                if (hit.rigidbody == body || hit.collider == null) continue;
                TrafficVehicleAI otherTraffic = hit.collider.GetComponentInParent<TrafficVehicleAI>();
                if (otherTraffic != null && otherTraffic != this) return true;
            }
            return false;
        }

        public void SetTrafficSignal(TrafficSignal signal) { trafficSignal = signal; }

        public void Configure(Transform[] route, int initialIndex, float speed)
        {
            waypoints = route;
            targetIndex = route != null && route.Length > 0 ? Mathf.Clamp(initialIndex, 0, route.Length - 1) : 0;
            cruiseSpeed = Mathf.Max(0f, speed);
            currentSpeed = cruiseSpeed;
        }
    }
}