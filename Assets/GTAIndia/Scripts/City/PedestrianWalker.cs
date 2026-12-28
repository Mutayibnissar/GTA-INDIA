using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Lightweight waypoint pedestrian for early greybox testing; no NavMesh required.</summary>
    public class PedestrianWalker : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private float walkSpeed = 1.35f;
        [SerializeField] private float turnSpeed = 5f;
        [SerializeField] private float arrivalDistance = 0.35f;
        [SerializeField] private int startIndex;

        private int targetIndex;

        private void Start()
        {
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

            Vector3 direction = offset.normalized;
            transform.position += direction * walkSpeed * Time.deltaTime;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnSpeed * Time.deltaTime);
            }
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
