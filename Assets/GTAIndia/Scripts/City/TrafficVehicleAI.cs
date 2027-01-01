using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Kinematic greybox traffic with signal compliance and simple vehicle spacing.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TrafficVehicleAI : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(0f)] private float cruiseSpeed = 7f;
        [SerializeField, Min(0f)] private float turnSpeed = 3f;
        [SerializeField, Min(0.1f)] private float arrivalDistance = 2f;
        [SerializeField, Min(0.1f)] private float signalStopDistance = 13f;
        [SerializeField, Min(0.1f)] private float vehicleLookAhead = 7f;
        [SerializeField, Min(0.1f)] private float vehicleAvoidanceRadius = 0.85f;
        [SerializeField, Min(0.1f)] private float acceleration = 3f;

        private Rigidbody body;
        private int targetIndex;
        private TrafficSignal trafficSignal;
        private TrafficIntersection intersection;
        private bool hasIntersectionReservation;
        private bool enteredIntersection;
        private float currentSpeed;
        private readonly RaycastHit[] trafficHits = new RaycastHit[8];

        public float CurrentSpeed => currentSpeed;
        public bool HasRoute => waypoints != null && waypoints.Length > 0;
        public int WaypointCount => waypoints == null ? 0 : waypoints.Length;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            ClampSettings();
            SkipNullWaypoints();
        }

        private void OnValidate()
        {
            ClampSettings();
        }

        private void FixedUpdate()
        {
            if (!HasRoute) return;
            if (!SkipNullWaypoints()) { currentSpeed = 0f; return; }

            Transform target = waypoints[targetIndex];
            Vector3 offset = target.position - body.position;
            offset.y = 0f;

            if (offset.magnitude <= arrivalDistance)
            {
                targetIndex = (targetIndex + 1) % waypoints.Length;
                if (!SkipNullWaypoints()) { currentSpeed = 0f; return; }
                target = waypoints[targetIndex];
                offset = target.position - body.position;
                offset.y = 0f;
                if (offset.sqrMagnitude < 0.0001f) return;
            }

            Vector3 direction = offset.normalized;
            bool mustStop = IsSignalStopRequired(direction) || IsIntersectionStopRequired() || IsVehicleAhead(direction);
            float targetSpeed = mustStop ? 0f : cruiseSpeed;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

            if (currentSpeed <= 0.03f) return;

            Vector3 nextPosition = body.position + direction * currentSpeed * Time.fixedDeltaTime;
            body.MovePosition(nextPosition);

            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            body.MoveRotation(Quaternion.Slerp(body.rotation, facing,
                turnSpeed * Time.fixedDeltaTime));
        }

        private bool IsSignalStopRequired(Vector3 direction)
        {
            if (trafficSignal == null || trafficSignal.State == TrafficSignal.SignalState.Green)
                return false;

            Vector3 toSignal = trafficSignal.transform.position - body.position;
            toSignal.y = 0f;
            float distance = toSignal.magnitude;
            if (distance > signalStopDistance || distance < 0.1f) return false;

            return Vector3.Dot(direction, toSignal.normalized) > 0.35f;
        }

        private bool IsIntersectionStopRequired()
        {
            if (intersection == null) return false;
            if (hasIntersectionReservation && !intersection.OwnsReservation(this))
            {
                hasIntersectionReservation = false;
                enteredIntersection = false;
            }
            bool inside = intersection.IsInsideConflictZone(body.position);
            if (hasIntersectionReservation && inside) enteredIntersection = true;
            if (hasIntersectionReservation && enteredIntersection && !inside)
            {
                intersection.Release(this);
                hasIntersectionReservation = false;
                enteredIntersection = false;
            }
            if (hasIntersectionReservation) return false;
            if (!intersection.IsInApproachRange(body.position)) return false;
            hasIntersectionReservation = intersection.TryReserve(this);
            return !hasIntersectionReservation;
        }

        public void SetIntersection(TrafficIntersection controller)
        {
            if (intersection != null && hasIntersectionReservation)
                intersection.Release(this);
            intersection = controller;
            hasIntersectionReservation = false;
            enteredIntersection = false;
        }

        private bool IsVehicleAhead(Vector3 direction)
        {
            Vector3 origin = body.position + Vector3.up * 0.65f;
            int hitCount = Physics.SphereCastNonAlloc(origin, vehicleAvoidanceRadius, direction,
                trafficHits, vehicleLookAhead, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = trafficHits[i];
                if (hit.collider == null || hit.rigidbody == body) continue;

                TrafficVehicleAI otherTraffic = hit.collider.GetComponentInParent<TrafficVehicleAI>();
                if (otherTraffic != null && otherTraffic != this) return true;
            }
            return false;
        }

        private bool SkipNullWaypoints()
        {
            if (waypoints == null || waypoints.Length == 0) return false;

            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[targetIndex] != null) return true;
                targetIndex = (targetIndex + 1) % waypoints.Length;
            }
            return false;
        }

        private void ClampSettings()
        {
            cruiseSpeed = Mathf.Max(0f, cruiseSpeed);
            turnSpeed = Mathf.Max(0f, turnSpeed);
            arrivalDistance = Mathf.Max(0.1f, arrivalDistance);
            signalStopDistance = Mathf.Max(0.1f, signalStopDistance);
            vehicleLookAhead = Mathf.Max(0.1f, vehicleLookAhead);
            vehicleAvoidanceRadius = Mathf.Max(0.1f, vehicleAvoidanceRadius);
            acceleration = Mathf.Max(0.1f, acceleration);
        }

        public void SetTrafficSignal(TrafficSignal signal)
        {
            trafficSignal = signal;
        }

        private void OnDisable()
        {
            if (intersection != null && hasIntersectionReservation)
                intersection.Release(this);
            hasIntersectionReservation = false;
            enteredIntersection = false;
        }


        public void Configure(Transform[] route, int initialIndex, float speed)
        {
            List<Transform> validWaypoints = new List<Transform>();
            if (route != null)
            {
                foreach (Transform waypoint in route)
                    if (waypoint != null) validWaypoints.Add(waypoint);
            }

            waypoints = validWaypoints.ToArray();
            targetIndex = waypoints.Length > 0
                ? Mathf.Clamp(initialIndex, 0, waypoints.Length - 1)
                : 0;
            cruiseSpeed = Mathf.Max(0f, speed);
            currentSpeed = 0f;
        }
    }
}