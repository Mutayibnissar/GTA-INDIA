using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Single-conflict-zone reservation controller for a greybox junction.</summary>
    public class TrafficIntersection : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float conflictRadius = 9f;
        [SerializeField, Min(1f)] private float approachRadius = 18f;
        [SerializeField, Min(0.1f)] private float reservationTimeout = 12f;
        private readonly Queue<TrafficVehicleAI> queue = new Queue<TrafficVehicleAI>();
        private readonly HashSet<TrafficVehicleAI> queued = new HashSet<TrafficVehicleAI>();
        private TrafficVehicleAI owner;
        private float ownerSince;

        public Vector3 Centre => transform.position;
        public float ConflictRadius => conflictRadius;

        private void OnValidate()
        {
            conflictRadius = Mathf.Max(1f, conflictRadius);
            approachRadius = Mathf.Max(conflictRadius, approachRadius);
            reservationTimeout = Mathf.Max(0.1f, reservationTimeout);
        }

        private void Update()
        {
            if (owner == null)
                Release(null);
            else if (Time.time - ownerSince > reservationTimeout)
            {
                // Never revoke a reservation while its vehicle is physically inside the junction.
                if (IsInsideConflictZone(owner.transform.position))
                    ownerSince = Time.time;
                else
                    Release(owner);
            }
            PruneQueue();
        }

        public bool TryReserve(TrafficVehicleAI vehicle)
        {
            if (vehicle == null) return false;
            if (owner == vehicle) return true;
            if (owner == null && queue.Count == 0)
            {
                owner = vehicle;
                ownerSince = Time.time;
                return true;
            }
            if (queued.Add(vehicle)) queue.Enqueue(vehicle);
            return false;
        }

        public void Release(TrafficVehicleAI vehicle)
        {
            if (vehicle == null || owner == vehicle)
            {
                owner = null;
                ownerSince = 0f;
            }
            if (vehicle != null) queued.Remove(vehicle);
            PruneQueue();
            while (owner == null && queue.Count > 0)
            {
                TrafficVehicleAI next = queue.Dequeue();
                queued.Remove(next);
                if (next == null || !next.isActiveAndEnabled) continue;
                owner = next;
                ownerSince = Time.time;
            }
        }

        public bool OwnsReservation(TrafficVehicleAI vehicle) => vehicle != null && owner == vehicle;

        public bool IsInsideConflictZone(Vector3 position)
        {
            Vector3 delta = position - Centre;
            delta.y = 0f;
            return delta.sqrMagnitude <= conflictRadius * conflictRadius;
        }

        public bool IsInApproachRange(Vector3 position)
        {
            Vector3 delta = position - Centre;
            delta.y = 0f;
            return delta.sqrMagnitude <= approachRadius * approachRadius;
        }

        private void PruneQueue()
        {
            int count = queue.Count;
            for (int i = 0; i < count; i++)
            {
                TrafficVehicleAI item = queue.Dequeue();
                if (item != null && item.isActiveAndEnabled && item != owner && queued.Contains(item))
                    queue.Enqueue(item);
                else if (item != null) queued.Remove(item);
            }
        }

        private void OnDisable()
        {
            owner = null;
            queue.Clear();
            queued.Clear();
        }
    }
}