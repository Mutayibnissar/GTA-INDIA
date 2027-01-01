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
        public string initialObjective;
        public int reward;
        public bool accepted;
        public bool completed;
        public bool failed;
        public string failureReason;
        public List<string> prerequisites = new List<string>();
    }

    public class MissionManager : MonoBehaviour
    {
        [SerializeField] private List<MissionState> missions = new List<MissionState>();
        public IReadOnlyList<MissionState> Missions
        {
            get { EnsureMissionList(); return missions; }
        }
        public MissionState ActiveMission { get; private set; }

        private void Awake()
        {
            EnsureMissionList();
            SanitizeMissionList();
            RecoverActiveMission();
        }

        private void OnValidate()
        {
            EnsureMissionList();
            SanitizeMissionList();
        }

        public MissionState GetMission(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            EnsureMissionList();
            return missions.Find(m => m != null && string.Equals(m.id, id, StringComparison.Ordinal));
        }

        public bool ArePrerequisitesComplete(MissionState mission)
        {
            if (mission == null) return false;
            if (mission.prerequisites == null) return true;
            foreach (string prerequisiteId in mission.prerequisites)
            {
                if (string.IsNullOrWhiteSpace(prerequisiteId)) continue;
                MissionState prerequisite = GetMission(prerequisiteId);
                if (prerequisite == null || !prerequisite.completed) return false;
            }
            return true;
        }

        public string GetLockedReason(MissionState mission)
        {
            if (mission == null || mission.prerequisites == null) return string.Empty;
            foreach (string prerequisiteId in mission.prerequisites)
            {
                if (string.IsNullOrWhiteSpace(prerequisiteId)) continue;
                MissionState prerequisite = GetMission(prerequisiteId);
                if (prerequisite == null || !prerequisite.completed)
                    return prerequisite == null
                        ? "Complete the previous mission first."
                        : "Complete \"" + prerequisite.title + "\" first.";
            }
            return string.Empty;
        }

        public void SetPrerequisites(string missionId, params string[] prerequisiteIds)
        {
            MissionState mission = GetMission(missionId);
            if (mission == null || mission.completed || mission.accepted) return;

            List<string> clean = new List<string>();
            if (prerequisiteIds != null)
            {
                foreach (string id in prerequisiteIds)
                {
                    if (string.IsNullOrWhiteSpace(id) ||
                        string.Equals(id, mission.id, StringComparison.Ordinal) ||
                        clean.Contains(id) || GetMission(id) == null) continue;
                    clean.Add(id);
                }
            }

            foreach (string prerequisiteId in clean)
            {
                if (DependsOn(prerequisiteId, mission.id, new HashSet<string>(StringComparer.Ordinal)))
                {
                    Debug.LogWarning("Mission prerequisite cycle rejected for: " + mission.id, this);
                    return;
                }
            }
            mission.prerequisites = clean;
        }

        public void RegisterMission(string id, string title, string description, string objective, int reward)
        {
            if (string.IsNullOrWhiteSpace(id)) return;
            EnsureMissionList();
            if (GetMission(id) != null) return;
            missions.Add(new MissionState
            {
                id = id.Trim(),
                title = title ?? string.Empty,
                description = description ?? string.Empty,
                objective = objective ?? string.Empty,
                reward = Mathf.Max(0, reward),
                prerequisites = new List<string>()
            });
        }

        public bool OfferMission(string id)
        {
            MissionState mission = GetMission(id);
            if (!CanStart(mission)) return false;
            DialogueUI.Instance?.Show(mission.title,
                mission.description + "\nObjective: " + mission.objective +
                "\nReward: ₹" + mission.reward,
                "Accept mission", () => AcceptMission(id));
            return true;
        }

        public void AcceptMission(string id)
        {
            MissionState mission = GetMission(id);
            if (!CanStart(mission)) return;
            if (mission.failed && !string.IsNullOrEmpty(mission.initialObjective))
                mission.objective = mission.initialObjective;
            mission.accepted = true;
            mission.failed = false;
            mission.failureReason = string.Empty;
            ActiveMission = mission;
            DialogueUI.Instance?.Show("Mission accepted", mission.title + "\n" + mission.objective);
        }

        public bool SetActiveObjective(string id, string objective)
        {
            if (ActiveMission == null || !string.Equals(ActiveMission.id, id, StringComparison.Ordinal) ||
                string.IsNullOrWhiteSpace(objective)) return false;
            ActiveMission.objective = objective.Trim();
            return true;
        }

        public void CompleteActiveMission()
        {
            if (ActiveMission == null || ActiveMission.completed) return;
            MissionState completed = ActiveMission;
            completed.completed = true;
            completed.accepted = false;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.AddCash(completed.reward);
            ActiveMission = null;
            DialogueUI.Instance?.Show("Mission complete",
                completed.title + " completed. Reward: ₹" + completed.reward);
        }

        public bool FailActiveMission(string reason = "Mission failed.")
        {
            if (ActiveMission == null || ActiveMission.completed) return false;
            MissionState failed = ActiveMission;
            failed.accepted = false;
            failed.failed = true;
            failed.failureReason = string.IsNullOrWhiteSpace(reason) ? "Mission failed." : reason.Trim();
            ActiveMission = null;
            DialogueUI.Instance?.Show("Mission failed", failed.title + "\\n" + failed.failureReason + "\\nYou may accept this mission again.");
            return true;
        }

        public bool RetryMission(string id)
        {
            MissionState mission = GetMission(id);
            if (mission == null || !mission.failed || mission.completed || ActiveMission != null ||
                !ArePrerequisitesComplete(mission)) return false;
            mission.failed = false;
            mission.failureReason = string.Empty;
            AcceptMission(id);
            return ActiveMission == mission;
        }

        public void CompleteMission(string id)
        {
            if (ActiveMission != null && string.Equals(ActiveMission.id, id, StringComparison.Ordinal))
                CompleteActiveMission();
        }

        public List<MissionState> ExportStates()
        {
            EnsureMissionList();
            List<MissionState> copy = new List<MissionState>(missions.Count);
            foreach (MissionState mission in missions)
                if (mission != null) copy.Add(CloneMission(mission));
            return copy;
        }

        public void ImportStates(List<MissionState> saved)
        {
            missions = new List<MissionState>();
            if (saved != null)
            {
                HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (MissionState source in saved)
                {
                    if (source == null || string.IsNullOrWhiteSpace(source.id)) continue;
                    string id = source.id.Trim();
                    if (!ids.Add(id)) continue;
                    MissionState clone = CloneMission(source);
                    clone.id = id;
                    missions.Add(clone);
                }
            }
            SanitizeMissionList();
            RecoverActiveMission();
        }

        private bool CanStart(MissionState mission)
        {
            if (mission == null || mission.accepted || mission.completed ||
                !ArePrerequisitesComplete(mission)) return false;
            return ActiveMission == null || ActiveMission.completed;
        }

        private bool DependsOn(string startId, string targetId, HashSet<string> visited)
        {
            if (string.Equals(startId, targetId, StringComparison.Ordinal)) return true;
            if (!visited.Add(startId)) return false;
            MissionState current = GetMission(startId);
            if (current == null || current.prerequisites == null) return false;
            foreach (string prerequisite in current.prerequisites)
                if (!string.IsNullOrWhiteSpace(prerequisite) && DependsOn(prerequisite, targetId, visited))
                    return true;
            return false;
        }

        private void EnsureMissionList()
        {
            if (missions == null) missions = new List<MissionState>();
        }

        private void SanitizeMissionList()
        {
            EnsureMissionList();
            HashSet<string> ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = missions.Count - 1; i >= 0; i--)
            {
                MissionState mission = missions[i];
                if (mission == null || string.IsNullOrWhiteSpace(mission.id))
                {
                    missions.RemoveAt(i);
                    continue;
                }
                mission.id = mission.id.Trim();
                mission.title = mission.title ?? string.Empty;
                mission.description = mission.description ?? string.Empty;
                mission.objective = mission.objective ?? string.Empty;
                mission.reward = Mathf.Max(0, mission.reward);
                mission.failureReason = mission.failureReason ?? string.Empty;
                mission.initialObjective = string.IsNullOrWhiteSpace(mission.initialObjective)
                    ? (mission.objective ?? string.Empty) : mission.initialObjective;
                if (mission.completed) { mission.failed = false; mission.accepted = false; }
                else if (mission.failed) mission.accepted = false;
                if (!ids.Add(mission.id))
                {
                    missions.RemoveAt(i);
                    continue;
                }
                if (mission.prerequisites == null) mission.prerequisites = new List<string>();
                HashSet<string> unique = new HashSet<string>(StringComparer.Ordinal);
                mission.prerequisites.RemoveAll(id =>
                    string.IsNullOrWhiteSpace(id) || id == mission.id || !unique.Add(id));
            }
        }

        private void RecoverActiveMission()
        {
            ActiveMission = null;
            foreach (MissionState mission in missions)
            {
                if (!mission.accepted || mission.completed) continue;
                if (!ArePrerequisitesComplete(mission))
                {
                    mission.accepted = false;
                    continue;
                }
                if (ActiveMission == null) ActiveMission = mission;
                else mission.accepted = false;
            }
        }

        private static MissionState CloneMission(MissionState source)
        {
            return new MissionState
            {
                id = source.id,
                title = source.title,
                description = source.description,
                objective = source.objective,
                initialObjective = source.initialObjective ?? string.Empty,
                reward = source.reward,
                accepted = source.accepted,
                completed = source.completed,
                failed = source.failed,
                failureReason = source.failureReason ?? string.Empty,
                prerequisites = source.prerequisites == null
                    ? new List<string>()
                    : new List<string>(source.prerequisites)
            };
        }
    }
}