using UnityEngine;
using GTAIndia.Gameplay;

namespace GTAIndia.UI
{
    /// <summary>Simple in-game mission journal showing available, active and completed tasks.</summary>
    public class MissionJournal : MonoBehaviour
    {
        [SerializeField] private KeyCode toggleKey = KeyCode.J;
        [SerializeField] private bool visible;
        [SerializeField] private float panelWidth = 430f;
        [SerializeField] private float panelHeight = 360f;
        private MissionManager missions;
        private Vector2 scroll;

        private void Awake()
        {
            missions = GetComponent<MissionManager>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
                visible = !visible;
        }

        private void OnGUI()
        {
            if (!visible) return;
            if (missions == null) missions = GetComponent<MissionManager>();

            float width = Mathf.Min(panelWidth, Screen.width - 32f);
            float height = Mathf.Min(panelHeight, Screen.height - 32f);
            Rect panel = new Rect((Screen.width - width) * 0.5f,
                (Screen.height - height) * 0.5f, width, height);
            GUI.Box(panel, "MISSION JOURNAL  |  J TO CLOSE");

            GUILayout.BeginArea(new Rect(panel.x + 16f, panel.y + 32f, panel.width - 32f, panel.height - 48f));
            scroll = GUILayout.BeginScrollView(scroll);
            if (missions == null || missions.Missions.Count == 0)
            {
                GUILayout.Label("No missions are available.");
            }
            else
            {
                foreach (MissionState mission in missions.Missions)
                {
                    if (mission == null) continue;
                    bool locked = !mission.completed && !mission.accepted && !missions.ArePrerequisitesComplete(mission);
                    string state = mission.completed ? "COMPLETED" :
                        mission.failed ? "FAILED" : mission.accepted ? "IN PROGRESS" : locked ? "LOCKED" : "AVAILABLE";
                    GUILayout.Space(8f);
                    GUILayout.Label(mission.title + "   [" + state + "]");
                    GUILayout.Label(mission.description);
                    GUILayout.Label("Objective: " + mission.objective);
                    if (locked) GUILayout.Label("Unlock: " + missions.GetLockedReason(mission));
                    if (mission.failed && !string.IsNullOrEmpty(mission.failureReason))
                        GUILayout.Label("Last attempt: " + mission.failureReason);
                    if (mission.failed && !mission.completed && GUILayout.Button("Retry mission"))
                        missions.RetryMission(mission.id);
                    GUILayout.Label("Reward: ₹" + mission.reward);
                    GUILayout.Box("", GUILayout.Height(1f), GUILayout.ExpandWidth(true));
                }
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}