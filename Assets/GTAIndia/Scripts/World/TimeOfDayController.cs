using UnityEngine;

namespace GTAIndia.World
{
    public class TimeOfDayController : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField] private float fullDaySeconds = 900f;
        [SerializeField, Range(0f, 1f)] private float timeOfDay = 0.32f;
        [SerializeField] private Gradient ambientColor;
        [SerializeField] private AnimationCurve sunIntensity;

        public void Configure(Light directionalLight) { sun = directionalLight; }

        private void Reset()
        {
            ambientColor = new Gradient();
            ambientColor.SetKeys(
                new[] { new GradientColorKey(new Color(0.08f, 0.1f, 0.18f), 0f), new GradientColorKey(new Color(0.75f, 0.82f, 0.95f), 0.5f), new GradientColorKey(new Color(0.08f, 0.1f, 0.18f), 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            sunIntensity = new AnimationCurve(\n                new Keyframe(0f, 0.05f),\n                new Keyframe(0.25f, 0.8f),\n                new Keyframe(0.5f, 1.2f),\n                new Keyframe(0.75f, 0.8f),\n                new Keyframe(1f, 0.05f));
        }

        private void Update()
        {
            timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / Mathf.Max(60f, fullDaySeconds), 1f);
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(timeOfDay * 360f - 90f, 165f, 0f);
                sun.intensity = sunIntensity != null ? Mathf.Max(0.05f, sunIntensity.Evaluate(timeOfDay)) : 1f;
            }
            if (ambientColor != null) RenderSettings.ambientLight = ambientColor.Evaluate(timeOfDay);
        }
    }
}
