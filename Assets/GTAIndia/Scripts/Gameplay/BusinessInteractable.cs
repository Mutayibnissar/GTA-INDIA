using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    public class BusinessInteractable : WorldInteractable
    {
        [SerializeField] private string businessId;
        public override string Prompt => "Manage business";

        public void Configure(string id) { businessId = id; }

        public override void Interact(GameObject actor)
        {
            BusinessManager manager = actor.GetComponent<BusinessManager>();
            BusinessDefinition definition = manager != null ? manager.GetDefinition(businessId) : null;
            if (manager == null || definition == null)
            {
                DialogueUI.Instance?.Show("Business", "Business management is unavailable.");
                return;
            }

            if (!manager.IsOwned(businessId))
            {
                Wallet wallet = actor.GetComponent<Wallet>();
                int cash = wallet != null ? wallet.Cash : 0;
                DialogueUI.Instance?.Show(definition.displayName,
                    "Purchase this business for ₹" + definition.purchasePrice +
                    ". It generates up to ₹" + definition.maximumStoredIncome +
                    " in stored revenue. Your cash: ₹" + cash,
                    "Purchase business", () =>
                    {
                        bool purchased = manager.Purchase(businessId);
                        DialogueUI.Instance?.Show(definition.displayName, purchased
                            ? "Business acquired. Revenue will accumulate over time."
                            : "Purchase failed. Check your cash balance and ownership status.");
                    });
                return;
            }

            int available = manager.GetStoredIncome(businessId);
            DialogueUI.Instance?.Show(definition.displayName,
                "Business owned. Available revenue: ₹" + available +
                "\nHourly income rate: ₹" + definition.incomePerHour,
                "Collect revenue", () =>
                {
                    int collected = manager.Collect(businessId);
                    DialogueUI.Instance?.Show(definition.displayName,
                        collected > 0 ? "Collected ₹" + collected + " in business revenue."
                                      : "No revenue is ready to collect yet.");
                });
        }
    }
}