using UnityEngine;

namespace GTAIndia.Gameplay
{
    /// <summary>
    /// World-space mission checkpoint. Configure one trigger per objective hand-off;
    /// the final trigger completes the active mission and pays its registered reward.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class MissionObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private string missionId;
        [TextArea] [SerializeField] private string nextObjective;
        [SerializeField] private bool completesMission;
        [SerializeField] private bool oneShot = true;
        private bool activated;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            if (trigger != null) trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (activated && oneShot) return;
            MissionManager manager = other.GetComponentInParent<MissionManager>();
            if (manager == null || manager.ActiveMission == null ||
                !string.Equals(manager.ActiveMission.id, missionId, System.StringComparison.Ordinal))
                return;

            bool applied = completesMission
                ? Complete(manager)
                : manager.SetActiveObjective(missionId, nextObjective);
            if (applied) activated = true;
        }

        private bool Complete(MissionManager manager)
        {
            manager.CompleteMission(missionId);
            return manager.ActiveMission == null;
        }
    }
}