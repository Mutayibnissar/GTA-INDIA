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
        private float timer;
        public SignalState State => state;

        private void Update()
        {
            timer += Time.deltaTime;
            float duration = state == SignalState.Green ? greenDuration :
                             state == SignalState.Yellow ? yellowDuration : redDuration;
            if (timer < duration) return;
            timer = 0f;
            state = state == SignalState.Green ? SignalState.Yellow :
                    state == SignalState.Yellow ? SignalState.Red : SignalState.Green;
        }
    }
}
