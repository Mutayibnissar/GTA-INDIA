using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    public class JobBoardInteractable : WorldInteractable
    {
        [SerializeField] private string boardName = "Local Job Board";
        public override string Prompt => "Check " + boardName;

        public override void Interact(GameObject actor)
        {
            JobManager manager = actor.GetComponent<JobManager>();
            if (manager == null)
            {
                DialogueUI.Instance?.Show(boardName, "No job board service is available.");
                return;
            }

            if (!string.IsNullOrEmpty(manager.ActiveJobId))
            {
                JobDefinition active = manager.GetJob(manager.ActiveJobId);
                string activeMessage = active != null
                    ? "Active contract: " + active.title + "\n" + active.description +
                      "\nTime remaining: " + Mathf.CeilToInt(manager.GetRemainingSeconds(active.id) / 60f) + " minutes. Complete its marked destination."
                    : "You already have an active contract. Complete or fail it before accepting another.";
                DialogueUI.Instance?.Show(boardName, activeMessage);
                return;
            }

            JobDefinition next = null;
            int lowestLockedReputation = int.MaxValue;
            foreach (JobDefinition job in manager.Jobs)
            {
                if (job == null) continue;
                if (manager.CanAccept(job.id)) { next = job; break; }
                if (job.requiredReputation > manager.PlayerReputation)
                    lowestLockedReputation = Mathf.Min(lowestLockedReputation, job.requiredReputation);
            }

            if (next == null)
            {
                string message = "There are no available contracts right now.";
                if (lowestLockedReputation != int.MaxValue)
                    message += "\nYour reputation: " + manager.PlayerReputation +
                        ". Earn more reputation to unlock contracts requiring " + lowestLockedReputation + ".";
                DialogueUI.Instance?.Show(boardName, message);
                return;
            }

            JobDefinition selected = next;
            DialogueUI.Instance?.Show(selected.title,
                selected.description + "\nLocation: " + selected.location +
                "\nEstimated time: " + selected.durationMinutes + " minutes" +
                "\nPayout: ₹" + selected.reward +
                "\nReputation reward: +" + selected.reputationReward,
                "Accept contract", () =>
                {
                    bool accepted = manager.Accept(selected.id);
                    DialogueUI.Instance?.Show(boardName, accepted
                        ? "Contract accepted. Complete the marked task to receive payment."
                        : "This contract is no longer available.");
                });
        }
    }
}