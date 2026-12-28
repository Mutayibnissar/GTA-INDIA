using UnityEngine;
using GTAIndia.Core;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    /// <summary>One-shot restricted-area trigger used to test wanted and police response gameplay.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class WantedLevelTrigger : MonoBehaviour
    {
        [SerializeField, Range(1, 5)] private int wantedIncrease = 1;
        [SerializeField] private string alertMessage = "You entered a restricted area. Police have been alerted.";
        private bool triggered;

        private void Awake()
        {
            BoxCollider trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
        }

        public void Configure(int levelIncrease, string message)
        {
            wantedIncrease = Mathf.Clamp(levelIncrease, 1, 5);
            alertMessage = message;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered || other == null) return;
            GameObject player = null;
            if (other.CompareTag("Player") || other.GetComponentInParent<PlayerHealth>() != null)
                player = other.GetComponentInParent<PlayerHealth>() != null
                    ? other.GetComponentInParent<PlayerHealth>().gameObject : other.gameObject;

            if (player == null && GameSession.Instance != null && GameSession.Instance.IsInVehicle &&
                GameSession.Instance.CurrentVehicleController != null)
            {
                Rigidbody vehicleBody = GameSession.Instance.CurrentVehicleController.GetComponent<Rigidbody>();
                if (other.attachedRigidbody == vehicleBody)
                    player = GameObject.FindGameObjectWithTag("Player");
            }

            if (player == null) return;
            WantedSystem wanted = player.GetComponent<WantedSystem>();
            if (wanted == null) return;
            wanted.AddWantedLevel(wantedIncrease);
            triggered = true;
            if (DialogueUI.Instance != null) DialogueUI.Instance.Show("Police Alert", alertMessage);
        }
    }
}