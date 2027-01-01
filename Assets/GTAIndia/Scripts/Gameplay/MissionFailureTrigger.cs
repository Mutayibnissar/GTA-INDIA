using UnityEngine;

namespace GTAIndia.Gameplay
{
    /// <summary>Fails only the configured active mission when the player enters this zone.</summary>
    [RequireComponent(typeof(Collider))]
    public class MissionFailureTrigger : MonoBehaviour
    {
        [SerializeField] private string missionId;
        [SerializeField] private string failureReason = "The contract was cancelled.";

        public void Configure(string id, string reason)
        {
            missionId = id;
            failureReason = string.IsNullOrWhiteSpace(reason) ? "The contract was cancelled." : reason.Trim();
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            MissionManager manager = other.GetComponentInParent<MissionManager>();
            if (manager == null || manager.ActiveMission == null ||
                !string.Equals(manager.ActiveMission.id, missionId, System.StringComparison.Ordinal)) return;
            manager.FailActiveMission(failureReason);
        }
    }
}