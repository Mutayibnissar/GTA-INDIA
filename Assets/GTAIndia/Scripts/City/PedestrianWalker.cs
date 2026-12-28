using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Waypoint pedestrian with simple forward obstacle and nearby-agent avoidance.</summary>
    public class PedestrianWalker : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float walkSpeed = 1.35f;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float arrivalDistance = 0.35f;
        [SerializeField] private float obstacleCheckDistance = 1.8f;
        [SerializeField] private float personalSpaceRadius = 0.85f;
        [SerializeField] private int startIndex;

        private int targetIndex;
        private Collider[] ownColliders;

        private void Start()
        {
            ownColliders = GetComponentsInChildren<Collider>();
            if (waypoints == null || waypoints.Length == 0) { enabled = false; return; }
            targetIndex = Mathf.Clamp(startIndex, 0, waypoints.Length - 1);
        }

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            Transform target = waypoints[targetIndex];
            if (target == null) { Advance(); return; }

            Vector3 offset = target.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude <= arrivalDistance * arrivalDistance)
            {
                Advance();
                return;
            }

            Vector3 desired = offset.normalized;
            Vector3 direction = CalculateAvoidance(desired);
            if (direction.sqrMagnitude < 0.01f) return;

            transform.position += direction * walkSpeed * Time.deltaTime;
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }

        private Vector3 CalculateAvoidance(Vector3 desired)
        {
            Vector3 origin = transform.position + Vector3.up * 0.65f;
            if (Physics.SphereCast(origin, 0.28f, desired, out RaycastHit hit,
                obstacleCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (!IsOwnCollider(hit.collider))
                {
                    Vector3 away = Vector3.Cross(Vector3.up, hit.normal).normalized;
                    if (Vector3.Dot(away, desired) < 0f) away = -away;
                    return (desired * 0.25f + away * 0.75f).normalized;
                }
            }

            Collider[] nearby = Physics.OverlapSphere(transform.position + Vector3.up * 0.6f,
                personalSpaceRadius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Vector3 separation = Vector3.zero;
            foreach (Collider other in nearby)
            {
                if (other == null || IsOwnCollider(other)) continue;
                if (other.GetComponentInParent<PedestrianWalker>() == null) continue;
                Vector3 away = transform.position - other.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.001f) separation += away.normalized / Mathf.Max(0.2f, away.magnitude);
            }

            if (separation.sqrMagnitude < 0.001f) return desired;
            return (desired + separation.normalized * 0.8f).normalized;
        }

        private bool IsOwnCollider(Collider candidate)
        {
            if (candidate == null || ownColliders == null) return false;
            foreach (Collider own in ownColliders) if (own == candidate) return true;
            return false;
        }

        private void Advance()
        {
            targetIndex = (targetIndex + 1) % waypoints.Length;
        }

        public void Configure(Transform[] route, int initialIndex)
        {
            waypoints = route;
            startIndex = initialIndex;
        }
    }
}