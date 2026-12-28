using UnityEngine;

namespace GTAIndia.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float interactionRadius = 2.6f;
        [SerializeField] private float forwardBias = 0.7f;
        private WorldInteractable current;

        private void Update()
        {
            current = FindClosest();
            if (current != null && Input.GetKeyDown(KeyCode.F))
                current.Interact(gameObject);
        }

        private WorldInteractable FindClosest()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up, interactionRadius);
            WorldInteractable best = null;
            float bestScore = float.MaxValue;
            foreach (Collider hit in hits)
            {
                WorldInteractable candidate = hit.GetComponentInParent<WorldInteractable>();
                if (candidate == null || !candidate.isActiveAndEnabled) continue;
                Vector3 to = candidate.transform.position - transform.position;
                float distance = to.magnitude;
                float facingPenalty = 1f - Mathf.Clamp01(Vector3.Dot(transform.forward, to.normalized) + forwardBias);
                float score = distance + facingPenalty * 1.5f;
                if (score < bestScore) { bestScore = score; best = candidate; }
            }
            return best;
        }

        private void OnGUI()
        {
            if (current == null) return;
            GUI.Box(new Rect(Screen.width * 0.5f - 125f, Screen.height - 90f, 250f, 36f), "F  " + current.Prompt);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + Vector3.up, interactionRadius);
        }
    }
}
