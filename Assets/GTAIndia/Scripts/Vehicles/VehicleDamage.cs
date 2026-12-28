using UnityEngine;
using GTAIndia.Core;
using GTAIndia.Gameplay;
using GTAIndia.City;

namespace GTAIndia.Vehicles
{
    /// <summary>Impact-based vehicle condition prototype. Repairs restore engine output.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleDamage : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 500f;
        [SerializeField] private float impactThreshold = 5f;
        [SerializeField] private float damagePerSpeedUnit = 2.4f;
        [SerializeField] private float impactCooldown = 0.65f;
        [SerializeField] private float playerImpactThreshold = 9f;

        private float health;
        private float lastImpactTime = -10f;
        private VehicleController controller;

        public float Health => health;
        public float MaxHealth => maxHealth;
        public float Condition => maxHealth <= 0f ? 0f : health / maxHealth;

        private void Awake()
        {
            health = maxHealth;
            controller = GetComponent<VehicleController>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (Time.time - lastImpactTime < impactCooldown || collision == null) return;
            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < impactThreshold) return;
            lastImpactTime = Time.time;

            float damage = (impactSpeed - impactThreshold) * damagePerSpeedUnit;
            health = Mathf.Max(0f, health - damage);
            if (controller != null) controller.SetDamageMultiplier(Mathf.Lerp(0.2f, 1f, Condition));

            PedestrianWalker pedestrian = collision.collider != null
                ? collision.collider.GetComponentInParent<PedestrianWalker>() : null;
            if (pedestrian != null) pedestrian.ReactToVehicleImpact(transform.position);

            PlayerHealth hitPlayer = collision.collider != null
                ? collision.collider.GetComponentInParent<PlayerHealth>() : null;
            if (hitPlayer != null && impactSpeed >= impactThreshold)
            {
                hitPlayer.TakeDamage(Mathf.Clamp((impactSpeed - impactThreshold) * 1.6f, 1f, 35f));
            }
            else if (GameSession.Instance != null && GameSession.Instance.IsInVehicle &&
                GameSession.Instance.CurrentVehicleController == controller &&
                impactSpeed >= playerImpactThreshold)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                PlayerHealth playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
                if (playerHealth != null)
                    playerHealth.TakeDamage(Mathf.Clamp((impactSpeed - playerImpactThreshold) * 1.6f, 1f, 35f));
            }
        }

        public void Repair(float amount)
        {
            if (amount <= 0f) return;
            health = Mathf.Min(maxHealth, health + amount);
            if (controller != null) controller.SetDamageMultiplier(Mathf.Lerp(0.2f, 1f, Condition));
        }

        public void RepairFully()
        {
            health = maxHealth;
            if (controller != null) controller.SetDamageMultiplier(1f);
        }
    }
}