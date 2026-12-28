using System;
using UnityEngine;

namespace GTAIndia.Interaction
{
    public class DialogueUI : MonoBehaviour
    {
        public static DialogueUI Instance { get; private set; }
        private string heading;
        private string body;
        private string choice;
        private Action choiceAction;
        private bool visible;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void Show(string title, string message, string choiceLabel = "", Action onChoice = null)
        {
            heading = title;
            body = message;
            choice = choiceLabel;
            choiceAction = onChoice;
            visible = true;
        }

        public void Close() { visible = false; choiceAction = null; }

        private void Update()
        {
            if (!visible) return;
            if (Input.GetKeyDown(KeyCode.Escape)) Close();
            else if (!string.IsNullOrEmpty(choice) && Input.GetKeyDown(KeyCode.Y))
            {
                Action action = choiceAction;
                Close();
                action?.Invoke();
            }
        }

        private void OnGUI()
        {
            if (!visible) return;
            float width = Mathf.Min(560f, Screen.width - 32f);
            Rect panel = new Rect((Screen.width - width) * 0.5f, Screen.height - 220f, width, 180f);
            GUI.Box(panel, "");
            GUI.Label(new Rect(panel.x + 18f, panel.y + 14f, width - 36f, 28f), "<b>" + heading + "</b>");
            GUI.Label(new Rect(panel.x + 18f, panel.y + 48f, width - 36f, 72f), body);
            if (!string.IsNullOrEmpty(choice))
                GUI.Label(new Rect(panel.x + 18f, panel.y + 126f, width - 36f, 24f), "Y  " + choice + "     |     Esc  Close");
            else
                GUI.Label(new Rect(panel.x + 18f, panel.y + 126f, width - 36f, 24f), "Esc  Close");
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
