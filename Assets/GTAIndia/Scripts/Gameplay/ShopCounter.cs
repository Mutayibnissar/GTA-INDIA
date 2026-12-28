using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    public class ShopCounter : WorldInteractable
    {
        [SerializeField] private string shopName = "Corner Shop";
        [SerializeField] private string itemId = "KashmiriTea";
        [SerializeField] private string itemName = "Kashmiri tea";
        [SerializeField] private int price = 40;
        public override string Prompt => "Browse " + shopName;

        public void Configure(string name, string id, string displayName, int cost)
        {
            shopName = name; itemId = id; itemName = displayName; price = Mathf.Max(0, cost);
        }

        public override void Interact(GameObject actor)
        {
            Wallet wallet = actor.GetComponent<Wallet>();
            Inventory inventory = actor.GetComponent<Inventory>();
            if (wallet == null || inventory == null) return;
            DialogueUI.Instance?.Show(shopName, itemName + " costs ₹" + price + ". Your cash: ₹" + wallet.Cash,
                "Buy " + itemName, () =>
                {
                    if (wallet.TrySpend(price))
                    {
                        inventory.Add(itemId);
                        DialogueUI.Instance?.Show(shopName, "Purchased " + itemName + ". Remaining cash: ₹" + wallet.Cash);
                    }
                    else DialogueUI.Instance?.Show(shopName, "You do not have enough cash.");
                });
        }
    }
}
