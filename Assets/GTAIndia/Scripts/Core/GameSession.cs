using UnityEngine;
using GTAIndia.CameraSystem;
using GTAIndia.Player;
using GTAIndia.Vehicles;

namespace GTAIndia.Core
{
    public class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        [SerializeField] private Transform playerRoot;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private ThirdPersonCamera thirdPersonCamera;
        [SerializeField] private Camera mainCamera;

        private VehicleInteractable currentVehicle;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void TryToggleVehicle(VehicleInteractable vehicle)
        {
            if (currentVehicle != null)
            {
                ExitVehicle();
                return;
            }

            if (vehicle == null || playerRoot == null || playerMotor == null) return;
            if (Vector3.Distance(playerRoot.position, vehicle.transform.position) > 3.5f) return;
            if (vehicle.DriverSeat == null || vehicle.Controller == null) return;

            currentVehicle = vehicle;
            playerMotor.SetControlEnabled(false);
            playerRoot.gameObject.SetActive(false);

            playerRoot.SetPositionAndRotation(vehicle.DriverSeat.position, vehicle.DriverSeat.rotation);
            if (mainCamera != null) mainCamera.transform.SetParent(null);
            if (thirdPersonCamera != null) thirdPersonCamera.Target = vehicle.transform;
            vehicle.Controller.SetPlayerInControl(true);
        }

        public void ExitVehicle()
        {
            if (currentVehicle == null || playerRoot == null || playerMotor == null) return;

            VehicleInteractable vehicle = currentVehicle;
            vehicle.Controller.SetPlayerInControl(false);

            Vector3 exitPosition = vehicle.ExitPoint != null
                ? vehicle.ExitPoint.position
                : vehicle.transform.position + vehicle.transform.right * 2f;

            playerRoot.gameObject.SetActive(true);
            playerRoot.SetPositionAndRotation(exitPosition, vehicle.transform.rotation);
            playerMotor.SetControlEnabled(true);

            if (thirdPersonCamera != null)
                thirdPersonCamera.Target = playerMotor.CameraTarget != null ? playerMotor.CameraTarget : playerRoot;

            currentVehicle = null;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }
    }
}
