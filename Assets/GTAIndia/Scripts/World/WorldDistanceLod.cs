using UnityEngine;

namespace GTAIndia.World
{
    /// <summary>Distance-based CPU and renderer LOD for ambient agents; does not unload gameplay-critical objects.</summary>
    public class WorldDistanceLod : MonoBehaviour
    {
        [SerializeField] private Transform observer;
        [SerializeField, Min(10f)] private float disableDistance = 220f;
        [SerializeField, Min(10f)] private float enableDistance = 190f;
        [SerializeField, Min(0.1f)] private float updateInterval = 0.5f;

        private Behaviour[] behaviours;
        private Renderer[] renderers;
        private Collider[] colliders;
        private bool[] originalBehaviourStates;
        private bool[] originalRendererStates;
        private bool[] originalColliderStates;
        private bool farState;
        private float timer;

        private void Awake()
        {
            CacheComponents();
            ClampSettings();
        }

        private void Start()
        {
            // Re-cache after every other component's Awake has built procedural limbs.
            CacheComponents();
        }

        private void CacheComponents()
        {
            behaviours = GetComponents<Behaviour>();
            renderers = GetComponentsInChildren<Renderer>(true);
            colliders = GetComponentsInChildren<Collider>(true);
            originalBehaviourStates = new bool[behaviours.Length];
            originalRendererStates = new bool[renderers.Length];
            originalColliderStates = new bool[colliders.Length];
            for (int i = 0; i < behaviours.Length; i++)
                originalBehaviourStates[i] = behaviours[i] != null && behaviours[i].enabled;
            for (int i = 0; i < renderers.Length; i++)
                originalRendererStates[i] = renderers[i] != null && renderers[i].enabled;
            for (int i = 0; i < colliders.Length; i++)
                originalColliderStates[i] = colliders[i] != null && colliders[i].enabled;
        }

        private void OnValidate() => ClampSettings();

        private void Update()
        {
            if (observer == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null) observer = player.transform;
                if (observer == null) return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = updateInterval;

            Vector3 delta = transform.position - observer.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            if (!farState && distance > disableDistance) SetFar(true);
            else if (farState && distance < enableDistance) SetFar(false);
        }

        public void Configure(Transform target, float disableRange = 220f, float enableRange = 190f)
        {
            observer = target;
            disableDistance = Mathf.Max(10f, disableRange);
            enableDistance = Mathf.Clamp(enableRange, 5f, disableDistance - 1f);
        }

        private void SetFar(bool far)
        {
            farState = far;
            for (int i = 0; i < behaviours.Length; i++)
            {
                Behaviour item = behaviours[i];
                if (item == null || item == this) continue;
                item.enabled = far ? false : originalBehaviourStates[i];
            }
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].enabled = far ? false : originalRendererStates[i];
            for (int i = 0; i < colliders.Length; i++)
                if (colliders[i] != null) colliders[i].enabled = far ? false : originalColliderStates[i];
        }

        private void ClampSettings()
        {
            disableDistance = Mathf.Max(10f, disableDistance);
            enableDistance = Mathf.Clamp(enableDistance, 5f, disableDistance - 1f);
            updateInterval = Mathf.Max(0.1f, updateInterval);
        }

        private void OnDisable()
        {
            if (farState) SetFar(false);
        }
    }
}