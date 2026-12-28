using UnityEngine;
using GTAIndia.Gameplay;
using GTAIndia.Core;
using GTAIndia.Interaction;

namespace GTAIndia.City
{
    /// <summary>Prototype police response with vehicle-aware pursuit, obstacle steering and arrest range.</summary>
    public class PoliceResponseAI : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float patrolSpeed = 4f;
        [SerializeField] private float pursuitSpeed = 9.5f;
        [SerializeField] private float turnSpeed = 3.2f;
        [SerializeField] private float acceleration = 4f;
        [SerializeField] private float arrestDistance = 3.4f;
        [SerializeField] private float obstacleCheckDistance = 4.5f;
        [SerializeField] private float lostTargetGrace = 7f;
        [SerializeField] private float arrestCooldown = 8f;

        private WantedSystem wanted;
        private Light[] emergencyLights;
        private float currentSpeed;
        private float lostTimer;
        private float arrestTimer;
        private Vector3 lastKnownPosition;
        private bool hasLastKnownPosition;
        private float lightTimer;
        private int lightPhase;

        public void Configure(Transform target)
        {
            player = target;
            if (target != null) wanted = target.GetComponent<WantedSystem>();
            emergencyLights = GetComponentsInChildren<Light>(true);
        }

        private void Update()
        {
            if (player == null || wanted == null) return;
            arrestTimer = Mathf.Max(0f, arrestTimer - Time.deltaTime);
            UpdateEmergencyLights();

            if (wanted.WantedLevel <= 0)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, acceleration * Time.deltaTime);
                lostTimer = 0f;
                hasLastKnownPosition = false;
                return;
            }

            Transform target = GetTargetTransform();
            Vector3 targetPosition = target != null ? target.position : player.position;
            targetPosition.y = transform.position.y;
            lastKnownPosition = targetPosition;
            hasLastKnownPosition = true;
            lostTimer = 0f;

            Vector3 toTarget = targetPosition - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance <= arrestDistance && arrestTimer <= 0f)
            {
                wanted.ClearWantedLevel();
                arrestTimer = arrestCooldown;
                currentSpeed = 0f;
                if (DialogueUI.Instance != null)
                    DialogueUI.Instance.Show("Police", "You have been stopped. Your wanted level has been cleared.");
                return;
            }

            float targetSpeed = pursuitSpeed + Mathf.Clamp(wanted.WantedLevel - 1, 0, 4) * 0.8f;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
            if (toTarget.sqrMagnitude < 0.01f) return;

            Vector3 desired = toTarget.normalized;
            Vector3 origin = transform.position + Vector3.up * 0.8f;
            if (Physics.SphereCast(origin, 0.55f, desired, out RaycastHit hit,
                obstacleCheckDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider.transform != transform && !hit.collider.transform.IsChildOf(transform) &&
                    hit.collider.GetComponentInParent<PlayerHealth>() == null)
                {
                    Vector3 side = Vector3.Cross(Vector3.up, hit.normal).normalized;
                    if (Vector3.Dot(side, desired) < 0f) side = -side;
                    desired = (desired * 0.35f + side * 0.65f).normalized;
                }
            }

            Quaternion look = Quaternion.LookRotation(desired, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            transform.position += transform.forward * currentSpeed * Time.deltaTime;
        }

        private Transform GetTargetTransform()
        {
            if (GameSession.Instance != null && GameSession.Instance.IsInVehicle &&
                GameSession.Instance.CurrentVehicleController != null)
                return GameSession.Instance.CurrentVehicleController.transform;
            return player;
        }

        private void UpdateEmergencyLights()
        {
            if (emergencyLights == null || emergencyLights.Length == 0) return;
            lightTimer += Time.deltaTime;
            if (lightTimer >= 0.22f)
            {
                lightTimer = 0f;
                lightPhase = 1 - lightPhase;
            }
            bool active = wanted != null && wanted.WantedLevel > 0 && lightPhase == 0;
            foreach (Light emergencyLight in emergencyLights)
                if (emergencyLight != null) emergencyLight.enabled = active;
        }
    }
}