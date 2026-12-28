using UnityEngine;
using GTAIndia.Gameplay;

namespace GTAIndia.World
{
    [RequireComponent(typeof(Collider))]
    public class MissionObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private string missionId;
        [SerializeField] private string completionMessage = "Objective reached.";
        private bool completed;

        public void Configure(string id, string message)
        {
            missionId = id;
            completionMessage = message;
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (completed || !other.CompareTag("Player")) return;
            MissionManager manager = other.GetComponent<MissionManager>();
            if (manager == null || manager.ActiveMission == null || manager.ActiveMission.id != missionId) return;
            completed = true;
            manager.CompleteMission(missionId);
            Debug.Log("[GTA-INDIA] " + completionMessage);
        }
    }
}
