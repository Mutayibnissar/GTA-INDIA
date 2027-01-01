using UnityEngine;
using GTAIndia.Gameplay;
using GTAIndia.Interaction;

namespace GTAIndia.World
{
    [RequireComponent(typeof(Collider))]
    public class MissionObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private string missionId;
        [SerializeField] private string completionMessage = "Objective reached.";
        [SerializeField] private string requiredItemId;
        [SerializeField] private string missingItemMessage = "You need to collect the required item first.";
        [SerializeField] private bool consumeRequiredItem = true;
        [SerializeField] private bool completesMission = true;
        [SerializeField] private string nextObjective;
        private bool completed;

        public void Configure(string id, string message, string requiredItem = "", bool consumeItem = true, string missingMessage = "You need to collect the required item first.")
        {
            missionId = id;
            completionMessage = message;
            requiredItemId = requiredItem;
            consumeRequiredItem = consumeItem;
            missingItemMessage = missingMessage;
            completesMission = true;
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }


        public void ConfigureStage(string id, string objective, string message = "Objective updated.")
        {
            missionId = id;
            nextObjective = objective;
            completionMessage = message;
            requiredItemId = string.Empty;
            consumeRequiredItem = false;
            completesMission = false;
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (completed || !other.CompareTag("Player")) return;
            MissionManager manager = other.GetComponent<MissionManager>();
            if (manager == null || manager.ActiveMission == null || manager.ActiveMission.id != missionId) return;

            Inventory inventory = other.GetComponent<Inventory>();
            if (!string.IsNullOrEmpty(requiredItemId))
            {
                if (inventory == null || inventory.Count(requiredItemId) < 1)
                {
                    DialogueUI.Instance?.Show("Objective", missingItemMessage);
                    return;
                }
                if (consumeRequiredItem) inventory.Remove(requiredItemId);
            }

            if (!completesMission)
            {
                if (!manager.SetActiveObjective(missionId, nextObjective)) return;
                completed = true;
                DialogueUI.Instance?.Show("Mission updated", completionMessage);
                return;
            }

            completed = true;
            manager.CompleteMission(missionId);
            Debug.Log("[GTA-INDIA] " + completionMessage);
        }
    }
}
