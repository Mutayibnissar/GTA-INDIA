using UnityEngine;

namespace GTAIndia.City
{
    /// <summary>Timed three-phase traffic signal with safe runtime configuration.</summary>
    public class TrafficSignal : MonoBehaviour
    {
        public enum SignalState { Green, Yellow, Red }

        [SerializeField] private SignalState state = SignalState.Green;
        [SerializeField, Min(0.1f)] private float greenDuration = 16f;
        [SerializeField, Min(0.1f)] private float yellowDuration = 3f;
        [SerializeField, Min(0.1f)] private float redDuration = 14f;
        [SerializeField] private Renderer signalRenderer;

        private float timer;
        private MaterialPropertyBlock properties;

        public SignalState State => state;
        public float RemainingSeconds => Mathf.Max(0f, CurrentDuration() - timer);
        public float GreenDuration => greenDuration;
        public float YellowDuration => yellowDuration;
        public float RedDuration => redDuration;

        private void Awake()
        {
            ClampDurations();
            if (signalRenderer == null) signalRenderer = GetComponent<Renderer>();
            properties = new MaterialPropertyBlock();
            RefreshVisual();
        }

        private void OnValidate()
        {
            ClampDurations();
        }

        private void Update()
        {
            timer += Time.deltaTime;
            int transitions = 0;
            while (timer >= CurrentDuration() && transitions < 3)
            {
                timer -= CurrentDuration();
                AdvancePhase();
                transitions++;
            }
            if (transitions > 0) RefreshVisual();
        }

        /// <summary>Sets the signal phase and resets its countdown.</summary>
        public void SetState(SignalState newState)
        {
            state = newState;
            timer = 0f;
            RefreshVisual();
        }

        /// <summary>Changes phase durations without allowing zero/negative phase lengths.</summary>
        public void ConfigureDurations(float green, float yellow, float red)
        {
            greenDuration = Mathf.Max(0.1f, green);
            yellowDuration = Mathf.Max(0.1f, yellow);
            redDuration = Mathf.Max(0.1f, red);
            timer = 0f;
        }

        /// <summary>Advances Green → Yellow → Red → Green.</summary>
        public void AdvancePhase()
        {
            state = state == SignalState.Green ? SignalState.Yellow :
                    state == SignalState.Yellow ? SignalState.Red : SignalState.Green;
            timer = 0f;
            RefreshVisual();
        }

        private void ClampDurations()
        {
            greenDuration = Mathf.Max(0.1f, greenDuration);
            yellowDuration = Mathf.Max(0.1f, yellowDuration);
            redDuration = Mathf.Max(0.1f, redDuration);
        }

        private float CurrentDuration()
        {
            return state == SignalState.Green ? greenDuration :
                state == SignalState.Yellow ? yellowDuration : redDuration;
        }

        private void RefreshVisual()
        {
            if (signalRenderer == null) return;
            if (properties == null) properties = new MaterialPropertyBlock();

            Color color = state == SignalState.Green ? new Color(0.1f, 0.85f, 0.2f) :
                state == SignalState.Yellow ? new Color(1f, 0.65f, 0.05f) :
                new Color(0.9f, 0.08f, 0.06f);

            signalRenderer.GetPropertyBlock(properties);
            properties.SetColor("_BaseColor", color);
            properties.SetColor("_Color", color);
            signalRenderer.SetPropertyBlock(properties);
        }

        private void OnGUI()
        {
            if (Camera.main == null) return;
            Vector3 screen = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 3f);
            if (screen.z < 0f) return;

            string label = state.ToString().ToUpperInvariant() + "  " +
                           Mathf.CeilToInt(RemainingSeconds) + "s";
            GUI.Label(new Rect(screen.x - 45f, Screen.height - screen.y - 24f, 100f, 20f), label);
        }
    }
}