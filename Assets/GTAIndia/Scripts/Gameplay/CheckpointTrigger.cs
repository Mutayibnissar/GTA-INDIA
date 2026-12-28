using UnityEngine;

namespace GTAIndia.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class CheckpointTrigger : MonoBehaviour
    {
        private void Awake() { GetComponent<Collider>().isTrigger = true; }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            CheckpointSystem checkpoints = other.GetComponent<CheckpointSystem>();
            if (checkpoints != null) checkpoints.SetCheckpoint(new Vector3(transform.position.x, other.transform.position.y, transform.position.z), other.transform.rotation);
        }
    }
}
