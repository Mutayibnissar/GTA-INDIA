using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.World
{
    public class BuildingDoor : WorldInteractable
    {
        [SerializeField] private Transform destination;
        [SerializeField] private string prompt = "Enter building";
        public override string Prompt => prompt;

        public void Configure(Transform target, string interactionPrompt)
        {
            destination = target;
            prompt = interactionPrompt;
        }

        public override void Interact(GameObject actor)
        {
            if (destination == null || actor == null) return;
            CharacterController controller = actor.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            actor.transform.SetPositionAndRotation(destination.position, destination.rotation);
            if (controller != null) controller.enabled = true;
            DialogueUI.Instance?.Show("Location", prompt.ToLower().StartsWith("enter") ? "You entered the building." : "You stepped outside.");
        }
    }
}
