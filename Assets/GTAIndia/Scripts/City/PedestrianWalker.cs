using System.Collections.Generic;
using UnityEngine;
using GTAIndia.Core;

namespace GTAIndia.City
{
    /// <summary>Lightweight ambient pedestrian route, avoidance and threat-reaction prototype.</summary>
    public class PedestrianWalker : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(0f)] private float walkSpeed = 1.35f;
        [SerializeField, Min(0f)] private float turnSpeed = 5f;
        [SerializeField, Min(0.1f)] private float arrivalDistance = 0.45f;
        [SerializeField, Min(0.1f)] private float obstacleCheckDistance = 1.8f;
        [SerializeField, Min(0.1f)] private float personalSpaceRadius = 0.9f;
        [SerializeField, Min(0f)] private float waypointPauseMin = 0.8f;
        [SerializeField, Min(0f)] private float waypointPauseMax = 2.8f;
        [SerializeField, Min(0f)] private float playerAwarenessRadius = 3.5f;
        [SerializeField, Min(0f)] private float vehicleFearRadius = 7f;
        [SerializeField, Min(1f)] private float fleeSpeedMultiplier = 1.45f;
        [SerializeField] private int startIndex;
        [SerializeField] private PedestrianCrossing crossing;

        private int targetIndex;
        private Collider[] ownColliders;
        private Transform player;
        private float pauseTimer;
        private bool waiting;
        private float reactionTimer;
        private Vector3 reactionDirection;
        private readonly RaycastHit[] obstacleHits = new RaycastHit[8];
        private readonly Collider[] nearbyColliders = new Collider[16];

        public bool HasRoute => waypoints != null && waypoints.Length > 0;
        public int WaypointCount => waypoints == null ? 0 : waypoints.Length;

        private void Awake()
        {
            ownColliders = GetComponentsInChildren<Collider>();
            ClampSettings();
            CleanRoute();
        }

        private void Start()
        {
            CachePlayer();
            if (HasRoute) targetIndex = Mathf.Clamp(startIndex, 0, waypoints.Length - 1);
        }

        private void OnValidate()
        {
            ClampSettings();
        }

        private void Update()
        {
            if (!HasRoute || !CleanRoute()) return;
            if (crossing != null && crossing.ShouldWait(transform.position)) return;

            if (reactionTimer > 0f && reactionDirection.sqrMagnitude > 0.01f)
            {
                reactionTimer = Mathf.Max(0f, reactionTimer - Time.deltaTime);
                MoveInDirection(reactionDirection, walkSpeed * fleeSpeedMultiplier);
                return;
            }

            Vector3 threatPosition;
            if (FindNearbyThreat(out threatPosition))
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
                reactionTimer = Mathf.Max(0f, reactionTimer - Time.deltaTime);
                return;
            }

            if (waiting)
            {
                pauseTimer -= Time.deltaTime;
                if (pauseTimer > 0f) return;
                waiting = false;
            }

            Transform target = waypoints[targetIndex];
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

        private void CachePlayer()
        {
            if (player != null) return;
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null) player = playerObject.transform;
        }

        private bool FindNearbyThreat(out Vector3 threatPosition)
        {
            threatPosition = Vector3.zero;
            CachePlayer();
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
            int hitCount = Physics.SphereCastNonAlloc(origin, 0.28f, desired, obstacleHits,
                obstacleCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = obstacleHits[i];
                if (hit.collider == null || IsOwnCollider(hit.collider)) continue;
                if (hit.collider.GetComponentInParent<PedestrianWalker>() != null) continue;

                Vector3 side = Vector3.Cross(Vector3.up, hit.normal).normalized;
                if (Vector3.Dot(side, desired) < 0f) side = -side;
                return (desired * 0.25f + side * 0.75f).normalized;
            }

            int nearbyCount = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up * 0.6f,
                personalSpaceRadius, nearbyColliders, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            Vector3 separation = Vector3.zero;
            for (int i = 0; i < nearbyCount; i++)
            {
                Collider other = nearbyColliders[i];
                if (other == null || IsOwnCollider(other) ||
                    other.GetComponentInParent<PedestrianWalker>() == null) continue;

                Vector3 away = transform.position - other.transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 0.001f)
                    separation += away.normalized / Mathf.Max(0.2f, away.magnitude);
            }
            return separation.sqrMagnitude < 0.001f
                ? desired
                : (desired + separation.normalized * 0.8f).normalized;
        }

        private void MoveInDirection(Vector3 direction, float speed)
        {
            if (direction.sqrMagnitude < 0.0001f || speed <= 0f) return;
            transform.position += direction * speed * Time.deltaTime;
            Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnSpeed * Time.deltaTime);
        }

        private bool IsOwnCollider(Collider candidate)
        {
            if (candidate == null || ownColliders == null) return false;
            foreach (Collider own in ownColliders)
                if (own == candidate) return true;
            return false;
        }

        private bool CleanRoute()
        {
            if (waypoints == null || waypoints.Length == 0) return false;
            List<Transform> valid = new List<Transform>(waypoints.Length);
            foreach (Transform waypoint in waypoints)
                if (waypoint != null) valid.Add(waypoint);
            if (valid.Count == 0)
            {
                waypoints = new Transform[0];
                targetIndex = 0;
                return false;
            }

            if (valid.Count != waypoints.Length) waypoints = valid.ToArray();
            targetIndex = Mathf.Clamp(targetIndex, 0, waypoints.Length - 1);
            return true;
        }

        private void ClampSettings()
        {
            walkSpeed = Mathf.Max(0f, walkSpeed);
            turnSpeed = Mathf.Max(0f, turnSpeed);
            arrivalDistance = Mathf.Max(0.1f, arrivalDistance);
            obstacleCheckDistance = Mathf.Max(0.1f, obstacleCheckDistance);
            personalSpaceRadius = Mathf.Max(0.1f, personalSpaceRadius);
            waypointPauseMin = Mathf.Max(0f, waypointPauseMin);
            waypointPauseMax = Mathf.Max(waypointPauseMin, waypointPauseMax);
            playerAwarenessRadius = Mathf.Max(0f, playerAwarenessRadius);
            vehicleFearRadius = Mathf.Max(0f, vehicleFearRadius);
            fleeSpeedMultiplier = Mathf.Max(1f, fleeSpeedMultiplier);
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

        private void Advance()
        {
            if (HasRoute) targetIndex = (targetIndex + 1) % waypoints.Length;
        }

        public void SetCrossing(PedestrianCrossing controller) { crossing = controller; }

        public void Configure(Transform[] route, int initialIndex)
        {
            List<Transform> valid = new List<Transform>();
            if (route != null)
                foreach (Transform waypoint in route)
                    if (waypoint != null) valid.Add(waypoint);

            waypoints = valid.ToArray();
            targetIndex = waypoints.Length > 0
                ? Mathf.Clamp(initialIndex, 0, waypoints.Length - 1)
                : 0;
            startIndex = targetIndex;
            if (waypoints.Length > 0) enabled = true;
        }
    }
}