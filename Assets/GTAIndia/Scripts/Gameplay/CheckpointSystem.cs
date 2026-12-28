using UnityEngine;

namespace GTAIndia.Gameplay
{
    public class CheckpointSystem : MonoBehaviour
    {
        [SerializeField] private Transform player;
        private Vector3 checkpointPosition;
        private Quaternion checkpointRotation;
        private bool hasCheckpoint;
        public Vector3 CheckpointPosition => checkpointPosition;
        public Quaternion CheckpointRotation => checkpointRotation;
        public bool HasCheckpoint => hasCheckpoint;

        public void Configure(Transform target)
        {
            player = target;
            if (player != null) SetCheckpoint(player.position, player.rotation);
        }

        public void SetCheckpoint(Vector3 position, Quaternion rotation)
        {
            checkpointPosition = position;
            checkpointRotation = rotation;
            hasCheckpoint = true;
            Debug.Log("[GTA-INDIA] Checkpoint updated.");
        }

        public void Respawn()
        {
            if (player == null) return;
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            player.SetPositionAndRotation(checkpointPosition, checkpointRotation);
            if (controller != null) controller.enabled = true;
        }
    }
}
