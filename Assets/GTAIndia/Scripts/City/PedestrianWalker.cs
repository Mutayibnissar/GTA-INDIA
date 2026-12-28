using UnityEngine;
using GTAIndia.Core;

namespace GTAIndia.City
{
    /// <summary>Ambient pedestrian with route pauses, player awareness and simple threat reactions.</summary>
    public class PedestrianWalker : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float walkSpeed = 1.35f;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float arrivalDistance = 0.45f;
        [SerializeField] private float obstacleCheckDistance = 1.8f;
        [SerializeField] private float personalSpaceRadius = 0.9f;
        [SerializeField] private float waypointPauseMin = 0.8f;
        [SerializeField] private float waypointPauseMax = 2.8f;
        [SerializeField] private float playerAwarenessRadius = 3.5f;
        [SerializeField] private float vehicleFearRadius = 7f;
        [SerializeField] private float fleeSpeedMultiplier = 1.45f;
        [SerializeField] private int startIndex;

        private int targetIndex;
        private Collider[] ownColliders;
        private Transform player;
        private float pauseTimer;
        private bool waiting;
        private float reactionTimer;
        private Vector3 reactionDirection;
        private readonly RaycastHit[] obstacleHits = new RaycastHit[8];
        private readonly Collider[] nearbyColliders = new Collider[16];

        private void Start()
        {
            ownColliders = GetComponentsInChildren<Collider>();
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
            if (waypoints == null || waypoints.Length == 0) { enabled = false; return; }
            targetIndex = Mathf.Clamp(startIndex, 0, waypoints.Length - 1);
        }

        private void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            if (reactionTimer > 0f && reactionDirection.sqrMagnitude > 0.01f)
            {
                reactionTimer -= Time.deltaTime;
                MoveInDirection(reactionDirection, walkSpeed * fleeSpeedMultiplier);
                return;
            }
            Vector3 threatPosition;
            bool threatened = FindNearbyThreat(out threatPosition);

            if (threatened)
            {
                waiting = false;
                reactionTimer = 1.1f;
                Vector3 flee = transform.position - threatPosition;
                flee.y = 0f;
                if (flee.sqrMagnitude < 0.01f) flee = -transform.forward;
                reactionDirection = flee.normalized;
                MoveInDirection(reactionDirection, walkSpeed * fleeSpeedMultiplier);
                return;
            }

            if (reactionTimer > 0f)
            {
                reactionTimer -= Time.deltaTime;
                return;
            }

            if (waiting)
            {
                pauseTimer -= Time.deltaTime;
                if (pauseTimer > 0f) return;
                waiting = false;
            }

            Transform target = waypoints[targetIndex];
            if (target == null) { Advance(); return; }
            Vector3 offset = target.position - transform.position;
            offset.y = 0f;
            if (offset.sqrMagnitude <= arrivalDistance * arrivalDistance)
            {
                Advance();
                waiting = true;
                pauseTimer = Random.Range(waypointPauseMin, waypointPauseMax);
                return;
            }

            Vector3 direction = CalculateAvoidance(offset.normalized);
            if (direction.sqrMagnitude > 0.01f) MoveInDirection(direction, walkSpeed);
        }

        private bool FindNearbyThreat(out Vector3 threatPosition)
        {
            threatPosition = Vector3.zero;
            if (player == null) return false;

            Transform threat = player;
            float radius = playerAwarenessRadius;
            if (GameSession.Instance != null && GameSession.Instance.IsInVehicle &&
                GameSession.Instance.CurrentVehicleController != null)
            {
                threat = GameSession.Instance.CurrentVehicleController.transform;
                radius = vehicleFearRadius;
            }

            Vector3 delta = transform.position - threat.position;
            delta.y = 0f;
            if (delta.sqrMagnitude > radius * radius) return false;
            threatPosition = threat.position;
            return true;
        }

        private Vector3 CalculateAvoidance(Vector3 desired)
        {
            Vector3 origin = transform.position + Vector3.up * 0.65f;
            int hitCount = Physics.SphereCastNonAlloc(origin, 0.28f, desired, obstacleHits, obstacleCheckDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = obstacleHits[i];
                if (IsOwnCollider(hit.collider)) continue;
                if (hit.collider.GetComponentInParent<PedestrianWalker>() != null) continue;
                Vector3 side = Vector3.Cross(Vector3.up, hit.normal).normalized;
                if (Vector3.Dot(side, desired) < 0f) side = -side;
                return (desired * 0.25f + side * 0.75f).normalized;
            }

            int nearbyCount = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up * 0.6f,
                personalSpaceRadius, nearbyColliders, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            Vector3 separation = Vector3.zero;
            for (int i = 0; i < nearbyCount; i++)
            {
                Collider other = nearbyColliders[i];
                if (other == null || IsOwnCollider(other) || other.GetComponentInParent<PedestrianWalker>() == null) continue;
                Vector3 away = transform.position - other.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.001f) separation += away.normalized / Mathf.Max(0.2f, away.magnitude);
            }
            return separation.sqrMagnitude < 0.001f ? desired : (desired + separation.normalized * 0.8f).normalized;
        }

        private void MoveInDirection(Vector3 direction, float speed)
        {
            transform.position += direction * speed * Time.deltaTime;
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }

        private bool IsOwnCollider(Collider candidate)
        {
            if (candidate == null || ownColliders == null) return false;
            foreach (Collider own in ownColliders) if (own == candidate) return true;
            return false;
        }

        public void ReactToVehicleImpact(Vector3 impactOrigin)
        {
            Vector3 away = transform.position - impactOrigin;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            reactionDirection = away.normalized;
            reactionTimer = 1.8f;
            waiting = false;
        }

        private void Advance() { targetIndex = (targetIndex + 1) % waypoints.Length; }

        public void Configure(Transform[] route, int initialIndex)
        {
            waypoints = route;
            startIndex = initialIndex;
        }
    }
}