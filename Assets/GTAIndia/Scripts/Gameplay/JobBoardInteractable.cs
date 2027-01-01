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
            JobDefinition next = null;
            foreach (JobDefinition job in manager.Jobs)
                if (job != null && manager.CanAccept(job.id)) { next = job; break; }
            if (next == null)
            {
                DialogueUI.Instance?.Show(boardName, "There are no available contracts right now.");
                return;
            }
            JobDefinition selected = next;
            DialogueUI.Instance?.Show(selected.title,
                selected.description + "\nLocation: " + selected.location +
                "\nEstimated time: " + selected.durationMinutes + " minutes" +
                "\nPayout: ₹" + selected.reward,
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