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
            if (string.IsNullOrWhiteSpace(id) || missions.Exists(m => m.id == id)) return;
            missions.Add(new MissionState { id = id, title = title, description = description, objective = objective, reward = Mathf.Max(0, reward) });
        }

        public bool OfferMission(string id)
        {
            MissionState mission = missions.Find(m => m.id == id);
            if (mission == null || mission.accepted || mission.completed) return false;
            if (ActiveMission != null && !ActiveMission.completed) return false;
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

        public bool SetActiveObjective(string id, string objective)
        {
            if (ActiveMission == null || ActiveMission.id != id || string.IsNullOrWhiteSpace(objective)) return false;
            ActiveMission.objective = objective;
            return true;
        }

        public void CompleteActiveMission()
        {
            if (ActiveMission == null || ActiveMission.completed) return;
            MissionState completed = ActiveMission;
            completed.completed = true;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.AddCash(completed.reward);
            ActiveMission = null;
            DialogueUI.Instance?.Show("Mission complete", completed.title + " completed. Reward: ₹" + completed.reward);
        }

        public void CompleteMission(string id)
        {
            if (ActiveMission != null && ActiveMission.id == id) CompleteActiveMission();
        }

        public List<MissionState> ExportStates() => new List<MissionState>(missions);

        public void ImportStates(List<MissionState> saved)
        {
            if (saved == null) return;
            missions = saved;
            ActiveMission = null;
            // Recover at most one active mission from a save file.
            foreach (MissionState mission in missions)
            {
                if (mission == null || !mission.accepted || mission.completed) continue;
                if (ActiveMission == null) ActiveMission = mission;
                else mission.accepted = false;
            }
        }
    }
}