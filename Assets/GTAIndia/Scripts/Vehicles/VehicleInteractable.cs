using UnityEngine;
using GTAIndia.Core;

namespace GTAIndia.Vehicles
{
    public class VehicleInteractable : MonoBehaviour
    {
        [SerializeField] private Transform driverSeat;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private VehicleController vehicleController;

        public Transform DriverSeat => driverSeat;
        public Transform ExitPoint => exitPoint;
        public VehicleController Controller => vehicleController;

        private void Reset()
        {
            vehicleController = GetComponent<VehicleController>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E) && GameSession.Instance != null)
                GameSession.Instance.TryToggleVehicle(this);
        }
    }
}
