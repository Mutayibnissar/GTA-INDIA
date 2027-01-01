using UnityEngine;

namespace GTAIndia.Gameplay
{
    /// <summary>Shows a floating world marker only while its matching job contract is active.</summary>
    public class JobDestinationMarker : MonoBehaviour
    {
        [SerializeField] private string jobId;
        [SerializeField] private GameObject markerVisual;
        private JobManager manager;
        private bool markerVisible;
        private bool initialized;

        public void Configure(string id, GameObject visual)
        {
            jobId = id;
            markerVisual = visual;
            Refresh();
        }

        private void Update()
        {
            if (manager == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) manager = player.GetComponent<JobManager>();
            }
            Refresh();
        }

        private void Refresh()
        {
            bool shouldShow = manager != null && !string.IsNullOrEmpty(jobId) &&
                string.Equals(manager.ActiveJobId, jobId, System.StringComparison.Ordinal);
            if (initialized && markerVisible == shouldShow) return;
            initialized = true;
            markerVisible = shouldShow;
            if (markerVisual != null) markerVisual.SetActive(shouldShow);
        }
    }
}