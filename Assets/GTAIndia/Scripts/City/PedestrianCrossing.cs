using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Pedestrian crossing gate tied to the associated vehicle signal.</summary>
    public class PedestrianCrossing : MonoBehaviour
    {
        [SerializeField] private TrafficSignal trafficSignal;
        [SerializeField, Min(1f)] private float approachRadius = 4.5f;
        [SerializeField] private bool allowCrossingWhenSignalUnavailable;

        public bool IsPedestrianAllowed
        {
            get
            {
                if (trafficSignal == null) return allowCrossingWhenSignalUnavailable;
                return trafficSignal.State == TrafficSignal.SignalState.Red;
            }
        }

        public bool ShouldWait(Vector3 position)
        {
            Vector3 delta = position - transform.position;
            delta.y = 0f;
            return delta.sqrMagnitude <= approachRadius * approachRadius && !IsPedestrianAllowed;
        }

        public void Configure(TrafficSignal signal, float radius = 4.5f)
        {
            trafficSignal = signal;
            approachRadius = Mathf.Max(1f, radius);
            allowCrossingWhenSignalUnavailable = false;
        }
    }
}