using UnityEngine;

namespace GTAIndia.City
{
    public class TrafficSignal : MonoBehaviour
    {
        public enum SignalState { Green, Yellow, Red }
        [SerializeField] private SignalState state = SignalState.Green;
        [SerializeField] private float greenDuration = 16f;
        [SerializeField] private float yellowDuration = 3f;
        [SerializeField] private float redDuration = 14f;
        [SerializeField] private Renderer signalRenderer;

        private float timer;
        private MaterialPropertyBlock properties;
        public SignalState State => state;
        public float RemainingSeconds
        {
            get
            {
                float duration = state == SignalState.Green ? greenDuration :
                    state == SignalState.Yellow ? yellowDuration : redDuration;
                return Mathf.Max(0f, duration - timer);
            }
        }

        private void Awake()
        {
            if (signalRenderer == null) signalRenderer = GetComponent<Renderer>();
            properties = new MaterialPropertyBlock();
            RefreshVisual();
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < CurrentDuration()) return;
            timer = 0f;
            state = state == SignalState.Green ? SignalState.Yellow :
                    state == SignalState.Yellow ? SignalState.Red : SignalState.Green;
            RefreshVisual();
        }

        private float CurrentDuration()
        {
            return state == SignalState.Green ? greenDuration :
                state == SignalState.Yellow ? yellowDuration : redDuration;
        }

        private void RefreshVisual()
        {
            if (signalRenderer == null) return;
            Color color = state == SignalState.Green ? new Color(0.1f, 0.85f, 0.2f) :
                state == SignalState.Yellow ? new Color(1f, 0.65f, 0.05f) : new Color(0.9f, 0.08f, 0.06f);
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
            string label = state.ToString().ToUpperInvariant() + "  " + Mathf.CeilToInt(RemainingSeconds) + "s";
            GUI.Label(new Rect(screen.x - 45f, Screen.height - screen.y - 24f, 100f, 20f), label);
        }
    }
}