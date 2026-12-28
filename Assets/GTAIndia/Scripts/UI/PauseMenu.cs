using UnityEngine;
using GTAIndia.Gameplay;
using GTAIndia.Core;

namespace GTAIndia.UI
{
    /// <summary>
    /// Minimal keyboard-driven pause overlay for the greybox prototype.
    /// Uses unscaled input so the menu remains responsive while gameplay is paused.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        private bool isPaused;
        private float previousTimeScale = 1f;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisibility;

        public bool IsPaused => isPaused;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                if (isPaused) Resume();
                else Pause();
            }
        }

        private void Pause()
        {
            if (isPaused) return;
            previousTimeScale = Time.timeScale;
            previousCursorLock = Cursor.lockState;
            previousCursorVisibility = Cursor.visible;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            isPaused = true;
        }

        private void Resume()
        {
            if (!isPaused) return;
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisibility;
            isPaused = false;
        }

        private void OnGUI()
        {
            if (!isPaused) return;

            float width = 320f;
            float height = 270f;
            Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
            GUI.Box(panel, "PAUSED  |  GTA-INDIA");
            GUI.Label(new Rect(panel.x + 24f, panel.y + 36f, width - 48f, 24f), "Game time is paused.");

            if (GUI.Button(new Rect(panel.x + 24f, panel.y + 70f, width - 48f, 32f), "Resume  [P]"))
                Resume();

            SaveSystem saves = GetComponent<SaveSystem>();
            bool driving = GameSession.Instance != null && GameSession.Instance.IsInVehicle;
            GUI.enabled = saves != null && !driving;
            if (GUI.Button(new Rect(panel.x + 24f, panel.y + 110f, width - 48f, 32f), "Save game  [F5]"))
                saves.Save();
            if (GUI.Button(new Rect(panel.x + 24f, panel.y + 150f, width - 48f, 32f), "Load game  [F9]"))
                saves.Load();

            CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
            GUI.enabled = checkpoints != null && checkpoints.HasCheckpoint && !driving;
            if (GUI.Button(new Rect(panel.x + 24f, panel.y + 190f, width - 48f, 32f), "Respawn at checkpoint"))
                checkpoints.Respawn();
            GUI.enabled = true;

            string note = driving ? "Exit your vehicle to save, load or respawn." : "WASD move/drive  |  F interact  |  M map";
            GUI.Label(new Rect(panel.x + 24f, panel.y + 232f, width - 48f, 24f), note);
        }

        private void OnDisable()
        {
            if (isPaused) Resume();
        }
    }
}