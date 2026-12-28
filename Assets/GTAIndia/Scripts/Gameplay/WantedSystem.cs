using UnityEngine;

namespace GTAIndia.Gameplay
{
    public class WantedSystem : MonoBehaviour
    {
        [SerializeField, Range(0, 5)] private int wantedLevel;
        [SerializeField] private float quietTimeToDecay = 45f;
        private float quietTimer;
        public int WantedLevel => wantedLevel;

        public void AddWantedLevel(int amount = 1)
        {
            wantedLevel = Mathf.Clamp(wantedLevel + Mathf.Max(0, amount), 0, 5);
            quietTimer = 0f;
        }

        public void ClearWantedLevel() { wantedLevel = 0; quietTimer = 0f; }
        public void SetWantedLevel(int level) { wantedLevel = Mathf.Clamp(level, 0, 5); quietTimer = 0f; }

        private void Update()
        {
            if (wantedLevel <= 0) return;
            quietTimer += Time.deltaTime;
            if (quietTimer >= quietTimeToDecay)
            {
                wantedLevel--;
                quietTimer = 0f;
            }
        }

        private void OnGUI()
        {
            if (wantedLevel > 0) GUI.Box(new Rect(Screen.width - 150f, 16f, 132f, 34f), "WANTED  " + new string('★', wantedLevel));
        }
    }
}
