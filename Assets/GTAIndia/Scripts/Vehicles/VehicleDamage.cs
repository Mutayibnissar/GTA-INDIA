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
        [SerializeField, Min(1f)] private float maxHealth = 500f;
        [SerializeField, Min(0f)] private float impactThreshold = 5f;
        [SerializeField, Min(0f)] private float damagePerSpeedUnit = 2.4f;
        [SerializeField, Min(0f)] private float impactCooldown = 0.65f;
        [SerializeField, Min(0f)] private float playerImpactThreshold = 9f;

        private float health;
        private float lastImpactTime = -10f;
        private VehicleController controller;

        public float Health => health;
        public float MaxHealth => maxHealth;
        public float Condition => maxHealth <= 0f ? 0f : Mathf.Clamp01(health / maxHealth);

        private void Awake()
        {
            ClampSettings();
            health = maxHealth;
            controller = GetComponent<VehicleController>();
            RefreshVehiclePerformance();
        }

        private void OnValidate() { ClampSettings(); }

        private void ClampSettings()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            impactThreshold = Mathf.Max(0f, impactThreshold);
            damagePerSpeedUnit = Mathf.Max(0f, damagePerSpeedUnit);
            impactCooldown = Mathf.Max(0f, impactCooldown);
            playerImpactThreshold = Mathf.Max(impactThreshold, playerImpactThreshold);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || Time.time - lastImpactTime < impactCooldown) return;
            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < impactThreshold) return;
            lastImpactTime = Time.time;

            float damage = Mathf.Max(0f, impactSpeed - impactThreshold) * damagePerSpeedUnit;
            health = Mathf.Clamp(health - damage, 0f, maxHealth);
            RefreshVehiclePerformance();

            Collider hitCollider = collision.collider;
            PedestrianWalker pedestrian = hitCollider != null
                ? hitCollider.GetComponentInParent<PedestrianWalker>() : null;
            if (pedestrian != null) pedestrian.ReactToVehicleImpact(transform.position);

            PlayerHealth hitPlayer = hitCollider != null
                ? hitCollider.GetComponentInParent<PlayerHealth>() : null;
            if (hitPlayer != null && impactSpeed >= playerImpactThreshold)
            {
                hitPlayer.TakeDamage(Mathf.Clamp(
                    (impactSpeed - playerImpactThreshold) * 1.6f, 1f, 35f));
            }
            else if (GameSession.Instance != null && GameSession.Instance.IsInVehicle &&
                controller != null && GameSession.Instance.CurrentVehicleController == controller &&
                impactSpeed >= playerImpactThreshold)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                PlayerHealth playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
                if (playerHealth != null)
                    playerHealth.TakeDamage(Mathf.Clamp(
                        (impactSpeed - playerImpactThreshold) * 1.6f, 1f, 35f));
            }
        }

        private void RefreshVehiclePerformance()
        {
            if (controller != null)
                controller.SetDamageMultiplier(Mathf.Lerp(0.2f, 1f, Condition));
        }

        public void Repair(float amount)
        {
            if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            health = Mathf.Clamp(health + amount, 0f, maxHealth);
            RefreshVehiclePerformance();
        }

        public void RepairFully()
        {
            health = maxHealth;
            RefreshVehiclePerformance();
        }
    }
}