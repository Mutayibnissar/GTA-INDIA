using GTAIndia.Interaction;
using UnityEngine;

namespace GTAIndia.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class JobCompletionTrigger : MonoBehaviour
    {
        [SerializeField] private string jobId;
        [SerializeField] private string completionText = "Contract completed.";
        private void Awake() { GetComponent<Collider>().isTrigger = true; }
        public void Configure(string id, string message = "Contract completed.")
        {
            jobId = id;
            completionText = message;
            GetComponent<Collider>().isTrigger = true;
        }
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            JobManager manager = other.GetComponent<JobManager>();
            if (manager != null && manager.Complete(jobId))
                DialogueUI.Instance?.Show("Job complete", completionText);
        }
    }
}