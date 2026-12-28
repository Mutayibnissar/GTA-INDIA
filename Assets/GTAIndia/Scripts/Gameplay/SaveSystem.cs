using System;
using System.Collections.Generic;
using UnityEngine;
using GTAIndia.World;
using GTAIndia.Core;

namespace GTAIndia.Gameplay
{
    [Serializable]
    public class GameSaveData
    {
        public float x, y, z;
        public float rotX, rotY, rotZ, rotW;
        public int cash;
        public float health;
        public int wantedLevel;
        public float timeOfDay;
        public bool raining;
        public bool hasCheckpoint;
        public float checkpointX, checkpointY, checkpointZ;
        public float checkpointRotX, checkpointRotY, checkpointRotZ, checkpointRotW;
        public List<InventoryEntry> inventory = new List<InventoryEntry>();
        public List<MissionState> missions = new List<MissionState>();
    }

    public class SaveSystem : MonoBehaviour
    {
        [SerializeField] private Transform player;
        private const string SaveKey = "GTAIndia_Save_v2";

        public void Configure(Transform playerTransform) { player = playerTransform; }

        private bool IsDriving => GameSession.Instance != null && GameSession.Instance.IsInVehicle;

        public void Save()
        {
            if (IsDriving) { Debug.LogWarning("[GTA-INDIA] Exit the vehicle before saving."); return; }
            if (player == null) return;
            Wallet wallet = GetComponent<Wallet>();
            Inventory inventory = GetComponent<Inventory>();
            MissionManager missions = GetComponent<MissionManager>();
            WantedSystem wanted = GetComponent<WantedSystem>();
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
            TimeOfDayController clock = FindFirstObjectByType<TimeOfDayController>();
            WeatherController weather = FindFirstObjectByType<WeatherController>();

            Quaternion rotation = player.rotation;
            GameSaveData data = new GameSaveData
            {
                x = player.position.x, y = player.position.y, z = player.position.z,
                rotX = rotation.x, rotY = rotation.y, rotZ = rotation.z, rotW = rotation.w,
                cash = wallet != null ? wallet.Cash : 0,
                health = playerHealth != null ? playerHealth.Health : 100f,
                wantedLevel = wanted != null ? wanted.WantedLevel : 0,
                timeOfDay = clock != null ? clock.NormalizedTime : 0.32f,
                raining = weather != null && weather.IsRaining,
                hasCheckpoint = checkpoints != null && checkpoints.HasCheckpoint,
                inventory = inventory != null ? new List<InventoryEntry>(inventory.Entries) : new List<InventoryEntry>(),
                missions = missions != null ? missions.ExportStates() : new List<MissionState>()
            };

            if (data.hasCheckpoint)
            {
                Vector3 point = checkpoints.CheckpointPosition;
                Quaternion checkpointRotation = checkpoints.CheckpointRotation;
                data.checkpointX = point.x; data.checkpointY = point.y; data.checkpointZ = point.z;
                data.checkpointRotX = checkpointRotation.x; data.checkpointRotY = checkpointRotation.y;
                data.checkpointRotZ = checkpointRotation.z; data.checkpointRotW = checkpointRotation.w;
            }

            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            Debug.Log("[GTA-INDIA] Game saved.");
        }

        public bool Load()
        {
            if (IsDriving) { Debug.LogWarning("[GTA-INDIA] Exit the vehicle before loading."); return false; }
            if (!PlayerPrefs.HasKey(SaveKey) || player == null) return false;
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(PlayerPrefs.GetString(SaveKey));
            if (data == null) return false;

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            Quaternion rotation = new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW);
            if (rotation.sqrMagnitude < 0.0001f) rotation = Quaternion.identity;
            player.SetPositionAndRotation(new Vector3(data.x, data.y, data.z), rotation);
            if (controller != null) controller.enabled = true;

            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.SetCash(data.cash);
            Inventory inventory = GetComponent<Inventory>();
            if (inventory != null) inventory.ReplaceContents(data.inventory);
            MissionManager missions = GetComponent<MissionManager>();
            if (missions != null) missions.ImportStates(data.missions);
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            if (playerHealth != null) playerHealth.SetHealth(data.health);
            WantedSystem wanted = GetComponent<WantedSystem>();
            if (wanted != null) wanted.SetWantedLevel(data.wantedLevel);

            CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
            if (checkpoints != null && data.hasCheckpoint)
            {
                Quaternion checkpointRotation = new Quaternion(data.checkpointRotX, data.checkpointRotY, data.checkpointRotZ, data.checkpointRotW);
                if (checkpointRotation.sqrMagnitude < 0.0001f) checkpointRotation = Quaternion.identity;
                checkpoints.SetCheckpoint(new Vector3(data.checkpointX, data.checkpointY, data.checkpointZ), checkpointRotation);
            }

            TimeOfDayController clock = FindFirstObjectByType<TimeOfDayController>();
            if (clock != null) clock.SetNormalizedTime(data.timeOfDay);
            WeatherController weather = FindFirstObjectByType<WeatherController>();
            if (weather != null) weather.SetRain(data.raining);
            Debug.Log("[GTA-INDIA] Game loaded.");
            return true;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.F9) && !Load() && !IsDriving) Debug.Log("[GTA-INDIA] No save found.");
        }
    }
}
