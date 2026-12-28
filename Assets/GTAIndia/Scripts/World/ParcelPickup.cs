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
        private bool collected;

        public override string Prompt => "Collect " + displayName;

        public void Configure(string mission, string item, string label)
        {
            missionId = mission;
            itemId = item;
            displayName = label;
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
                DialogueUI.Instance?.Show("Delivery parcel", "Speak to the shopkeeper and accept the delivery first.");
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
            missions.SetActiveObjective(missionId, "Deliver the sealed parcel to the residential courtyard.");
            gameObject.SetActive(false);
            DialogueUI.Instance?.Show("Parcel collected", "The sealed parcel is in your inventory. Take it to the residential courtyard.");
        }
    }
}