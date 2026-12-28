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
        [SerializeField] private bool consumeRequiredItem = true;
        private bool completed;

        public void Configure(string id, string message, string requiredItem = "", bool consumeItem = true)
        {
            missionId = id;
            completionMessage = message;
            requiredItemId = requiredItem;
            consumeRequiredItem = consumeItem;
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
                    DialogueUI.Instance?.Show("Delivery", "You need to collect the parcel from the market before delivering it.");
                    return;
                }
                if (consumeRequiredItem) inventory.Remove(requiredItemId);
            }

            completed = true;
            manager.CompleteMission(missionId);
            Debug.Log("[GTA-INDIA] " + completionMessage);
        }
    }
}
