using UnityEngine;
using GTAIndia.CameraSystem;
using GTAIndia.Player;
using GTAIndia.Vehicles;
using GTAIndia.Interaction;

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
        private CharacterController playerCharacterController;
        private PlayerInteractor playerInteractor;
        private Renderer[] playerRenderers;
        private int lastToggleFrame = -1;

        public bool IsInVehicle => currentVehicle != null;
        public VehicleController CurrentVehicleController => currentVehicle != null ? currentVehicle.Controller : null;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            CachePlayerComponents();
        }

        private void CachePlayerComponents()
        {
            if (playerRoot == null) return;
            if (playerCharacterController == null) playerCharacterController = playerRoot.GetComponent<CharacterController>();
            if (playerInteractor == null) playerInteractor = playerRoot.GetComponent<PlayerInteractor>();
            if (playerRenderers == null) playerRenderers = playerRoot.GetComponentsInChildren<Renderer>(true);
        }

        public void TryToggleVehicle(VehicleInteractable vehicle)
        {
            // Several nearby vehicles may receive the same key press in one frame.
            if (lastToggleFrame == Time.frameCount) return;
            lastToggleFrame = Time.frameCount;

            if (currentVehicle != null)
            {
                ExitVehicle();
                return;
            }

            if (vehicle == null || playerRoot == null || playerMotor == null) return;
            CachePlayerComponents();
            if (Vector3.Distance(playerRoot.position, vehicle.transform.position) > 3.5f) return;
            if (vehicle.DriverSeat == null || vehicle.Controller == null) return;

            currentVehicle = vehicle;
            playerMotor.SetControlEnabled(false);
            if (playerCharacterController != null) playerCharacterController.enabled = false;
            if (playerInteractor != null) playerInteractor.enabled = false;
            if (playerRenderers != null) foreach (Renderer renderer in playerRenderers) renderer.enabled = false;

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

            playerRoot.SetPositionAndRotation(exitPosition, vehicle.transform.rotation);
            if (playerRenderers != null) foreach (Renderer renderer in playerRenderers) renderer.enabled = true;
            if (playerCharacterController != null) playerCharacterController.enabled = true;
            if (playerInteractor != null) playerInteractor.enabled = true;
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
