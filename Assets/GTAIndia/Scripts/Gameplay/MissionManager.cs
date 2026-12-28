using System;
using System.Collections.Generic;
using UnityEngine;
using GTAIndia.Interaction;

namespace GTAIndia.Gameplay
{
    [Serializable]
    public class MissionState
    {
        public string id;
        public string title;
        public string description;
        public string objective;
        public int reward;
        public bool accepted;
        public bool completed;
    }

    public class MissionManager : MonoBehaviour
    {
        [SerializeField] private List<MissionState> missions = new List<MissionState>();
        public IReadOnlyList<MissionState> Missions => missions;
        public MissionState ActiveMission { get; private set; }

        public void RegisterMission(string id, string title, string description, string objective, int reward)
        {
            if (missions.Exists(m => m.id == id)) return;
            missions.Add(new MissionState { id = id, title = title, description = description, objective = objective, reward = reward });
        }

        public bool OfferMission(string id)
        {
            MissionState mission = missions.Find(m => m.id == id);
            if (mission == null || mission.accepted || mission.completed) return false;
            DialogueUI.Instance?.Show(mission.title, mission.description + "\nObjective: " + mission.objective + "\nReward: ₹" + mission.reward,
                "Accept mission", () => AcceptMission(id));
            return true;
        }

        public void AcceptMission(string id)
        {
            MissionState mission = missions.Find(m => m.id == id);
            if (mission == null || mission.accepted || mission.completed) return;
            if (ActiveMission != null && !ActiveMission.completed) return;
            mission.accepted = true;
            ActiveMission = mission;
            DialogueUI.Instance?.Show("Mission accepted", mission.title + "\n" + mission.objective);
        }

        public void CompleteActiveMission()
        {
            if (ActiveMission == null || ActiveMission.completed) return;
            ActiveMission.completed = true;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.AddCash(ActiveMission.reward);
            DialogueUI.Instance?.Show("Mission complete", ActiveMission.title + " completed. Reward: ₹" + ActiveMission.reward);
            ActiveMission = null;
        }

        public void CompleteMission(string id)
        {
            if (ActiveMission != null && ActiveMission.id == id) CompleteActiveMission();
        }

        private void OnGUI()
        {
            if (ActiveMission != null)
                GUI.Box(new Rect(16f, 16f, 300f, 76f), "MISSION\n" + ActiveMission.title + "\n" + ActiveMission.objective);
        }

        public List<MissionState> ExportStates() => new List<MissionState>(missions);
        public void ImportStates(List<MissionState> saved)
        {
            if (saved == null) return;
            missions = saved;
            ActiveMission = missions.Find(m => m.accepted && !m.completed);
        }
    }
}
