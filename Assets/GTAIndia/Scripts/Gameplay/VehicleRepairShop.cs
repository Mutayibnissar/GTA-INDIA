using UnityEngine;
using GTAIndia.Interaction;
using GTAIndia.Vehicles;

namespace GTAIndia.Gameplay
{
    /// <summary>Repairs the nearest damaged player vehicle for a cash fee.</summary>
    public class VehicleRepairShop : WorldInteractable
    {
        [SerializeField] private string serviceName = "Vehicle Workshop";
        [SerializeField] private int repairPrice = 250;
        [SerializeField] private float vehicleSearchRadius = 6f;

        public override string Prompt => "Repair vehicle (₹" + repairPrice + ")";

        public void Configure(string name, int price, float searchRadius = 6f)
        {
            serviceName = name;
            repairPrice = Mathf.Max(0, price);
            vehicleSearchRadius = Mathf.Max(1f, searchRadius);
        }

        public override void Interact(GameObject actor)
        {
            if (actor == null) return;
            VehicleDamage vehicle = FindNearestVehicle(actor.transform.position);
            if (vehicle == null)
            {
                DialogueUI.Instance?.Show(serviceName, "Bring a vehicle within " +
                    Mathf.RoundToInt(vehicleSearchRadius) + " metres to use this service.");
                return;
            }
            if (vehicle.Condition >= 0.99f)
            {
                DialogueUI.Instance?.Show(serviceName, "This vehicle is already in good condition.");
                return;
            }

            Wallet wallet = actor.GetComponent<Wallet>();
            if (wallet == null) return;
            DialogueUI.Instance?.Show(serviceName,
                "Restore the vehicle to full condition for ₹" + repairPrice + "? Your cash: ₹" + wallet.Cash,
                "Repair vehicle", () =>
                {
                    VehicleDamage nearest = FindNearestVehicle(actor.transform.position);
                    if (nearest == null)
                    {
                        DialogueUI.Instance?.Show(serviceName, "Move the vehicle closer and try again.");
                        return;
                    }
                    if (!wallet.TrySpend(repairPrice))
                    {
                        DialogueUI.Instance?.Show(serviceName, "You do not have enough cash.");
                        return;
                    }
                    nearest.RepairFully();
                    DialogueUI.Instance?.Show(serviceName, "Vehicle repaired. Remaining cash: ₹" + wallet.Cash);
                });
        }

        private VehicleDamage FindNearestVehicle(Vector3 position)
        {
            VehicleDamage[] vehicles = FindObjectsByType<VehicleDamage>(FindObjectsSortMode.None);
            VehicleDamage nearest = null;
            float bestDistance = vehicleSearchRadius;
            foreach (VehicleDamage vehicle in vehicles)
            {
                if (vehicle == null) continue;
                float distance = Vector3.Distance(position, vehicle.transform.position);
                if (distance <= bestDistance)
                {
                    bestDistance = distance;
                    nearest = vehicle;
                }
            }
            return nearest;
        }
    }
}