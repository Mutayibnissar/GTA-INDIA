using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>
    /// Simple kinematic waypoint traffic for the greybox. Replace with full traffic physics/AI later.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TrafficVehicleAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float cruiseSpeed = 7f;
        [SerializeField] private float turnSpeed = 3f;
        [SerializeField] private float arrivalDistance = 2f;

        private Rigidbody body;
        private int targetIndex;
        private TrafficSignal trafficSignal;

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

            if (trafficSignal != null && trafficSignal.State == TrafficSignal.SignalState.Red && Vector3.Distance(body.position, trafficSignal.transform.position) < 12f) return;

            Vector3 direction = offset.normalized;
            Vector3 nextPosition = body.position + direction * cruiseSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            body.MoveRotation(Quaternion.Slerp(body.rotation, facing, turnSpeed * Time.fixedDeltaTime));
        }

        public void SetTrafficSignal(TrafficSignal signal) { trafficSignal = signal; }

        public void Configure(Transform[] route, int initialIndex, float speed)
        {
            waypoints = route;
            targetIndex = route != null && route.Length > 0 ? Mathf.Clamp(initialIndex, 0, route.Length - 1) : 0;
            cruiseSpeed = speed;
        }
    }
}
