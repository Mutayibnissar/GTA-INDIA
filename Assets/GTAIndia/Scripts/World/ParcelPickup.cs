using UnityEngine;
using GTAIndia.Gameplay;
using GTAIndia.Interaction;

namespace GTAIndia.World
{
    public class ParcelPickup : WorldInteractable
    {
        [SerializeField] private string missionId = "market_delivery";
        [SerializeField] private string itemId = "MarketParcel";
        [SerializeField] private string displayName = "Sealed delivery parcel";
        [SerializeField] private string nextObjective = "Deliver the sealed parcel to the residential courtyard.";
        [SerializeField] private string missionLabel = "Delivery parcel";
        private bool collected;

        public override string Prompt => "Collect " + displayName;

        public void Configure(string mission, string item, string label, string objective = "Deliver the sealed parcel to the residential courtyard.", string promptLabel = "Delivery parcel")
        {
            missionId = mission;
            itemId = item;
            displayName = label;
            nextObjective = objective;
            missionLabel = promptLabel;
        }

        private Inventory playerInventory;

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            playerInventory = player != null ? player.GetComponent<Inventory>() : null;
            ReconcileWithInventory();
        }

        private void Update()
        {
            // Save loading can replace inventory after scene startup.
            ReconcileWithInventory();
        }

        private void ReconcileWithInventory()
        {
            if (collected || playerInventory == null) return;
            if (playerInventory.Count(itemId) > 0)
            {
                collected = true;
                gameObject.SetActive(false);
            }
        }

        public override void Interact(GameObject actor)
        {
            MissionManager missions = actor.GetComponent<MissionManager>();
            Inventory inventory = actor.GetComponent<Inventory>();
            if (missions == null || inventory == null) return;
            if (missions.ActiveMission == null || missions.ActiveMission.id != missionId)
            {
                DialogueUI.Instance?.Show(missionLabel, "Speak to the person who offered this task and accept the mission first.");
                return;
            }
            if (inventory.Count(itemId) > 0)
            {
                collected = true;
                gameObject.SetActive(false);
                return;
            }

            inventory.Add(itemId);
            collected = true;
            missions.SetActiveObjective(missionId, nextObjective);
            gameObject.SetActive(false);
            DialogueUI.Instance?.Show(displayName + " collected", "Added to your inventory. " + nextObjective);
        }
    }
}