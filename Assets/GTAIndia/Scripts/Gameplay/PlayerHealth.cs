using UnityEngine;

namespace GTAIndia.Gameplay
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        private float health;
        public float Health => health;
        public float MaxHealth => maxHealth;

        private void Awake() { health = maxHealth; }

        public void TakeDamage(float amount)
        {
            if (amount <= 0f || health <= 0f) return;
            health = Mathf.Max(0f, health - amount);
            if (health <= 0f)
            {
                CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
                if (checkpoints != null) checkpoints.Respawn();
                health = maxHealth;
                DialogueUIMessage("You were taken out and returned to your last checkpoint.");
            }
        }

        public void Heal(float amount) { if (amount > 0f) health = Mathf.Min(maxHealth, health + amount); }
        public void SetHealth(float value) { health = Mathf.Clamp(value, 0f, maxHealth); }

        private void OnGUI()
        {
            GUI.Box(new Rect(16f, Screen.height - 48f, 170f, 30f), "HEALTH  " + Mathf.CeilToInt(health) + " / " + Mathf.CeilToInt(maxHealth));
        }

        private static void DialogueUIMessage(string message)
        {
            if (GTAIndia.Interaction.DialogueUI.Instance != null)
                GTAIndia.Interaction.DialogueUI.Instance.Show("Respawn", message);
        }
    }
}
