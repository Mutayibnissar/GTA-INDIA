using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    public class NPCDialogue : WorldInteractable
    {
        [SerializeField] private string characterName = "Local Resident";
        [TextArea(2, 5)] [SerializeField] private string greeting = "Welcome to the neighbourhood.";
        [SerializeField] private string missionId;

        public override string Prompt => "Talk to " + characterName;

        public void Configure(string name, string text, string offeredMission = "")
        {
            characterName = name;
            greeting = text;
            missionId = offeredMission;
        }

        public override void Interact(GameObject actor)
        {
            MissionManager missions = actor.GetComponent<MissionManager>();
            if (!string.IsNullOrEmpty(missionId) && missions != null && missions.OfferMission(missionId)) return;
            DialogueUI.Instance?.Show(characterName, greeting);
        }
    }
}
