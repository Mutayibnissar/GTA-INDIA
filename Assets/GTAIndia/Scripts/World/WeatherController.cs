using UnityEngine;

namespace GTAIndia.World
{
    public class WeatherController : MonoBehaviour
    {
        [SerializeField] private ParticleSystem rain;
        [SerializeField] private bool raining;
        public bool IsRaining => raining;

        public void Configure(ParticleSystem rainSystem) { rain = rainSystem; ApplyWeather(); }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F7)) SetRain(!raining);
        }

        public void SetRain(bool enabled)
        {
            raining = enabled;
            ApplyWeather();
        }

        private void ApplyWeather()
        {
            if (rain == null) return;
            var emission = rain.emission;
            emission.enabled = raining;
            if (raining && !rain.isPlaying) rain.Play();
            if (!raining && rain.isPlaying) rain.Stop();
        }
    }
}
