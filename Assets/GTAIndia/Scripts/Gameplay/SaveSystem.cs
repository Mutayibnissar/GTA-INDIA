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
        public int schemaVersion;
        public string saveSignature;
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
        public List<JobRecord> jobs = new List<JobRecord>();
        public int jobReputation;
        public List<OwnedBusinessRecord> businesses = new List<OwnedBusinessRecord>();
    }

    public class SaveSystem : MonoBehaviour
    {
        [SerializeField] private Transform player;

        private const int CurrentSchemaVersion = 5;
        private const string SaveKey = "GTAIndia_Save_v5";
        private const string BackupKey = "GTAIndia_Save_v5_Backup";
        private const string LegacySaveKey = "GTAIndia_Save_v4";
        private const string LegacyBackupKey = "GTAIndia_Save_v4_Backup";
        private const string OlderLegacySaveKey = "GTAIndia_Save_v3";

        public void Configure(Transform playerTransform) { player = playerTransform; }

        private bool IsDriving => GameSession.Instance != null && GameSession.Instance.IsInVehicle;

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() { Save(); }

        public void Save()
        {
            if (IsDriving) { Debug.LogWarning("[GTA-INDIA] Exit the vehicle before saving."); return; }
            if (player == null) return;

            Wallet wallet = GetComponent<Wallet>();
            Inventory inventory = GetComponent<Inventory>();
            MissionManager missions = GetComponent<MissionManager>();
            JobManager jobs = GetComponent<JobManager>();
            BusinessManager businesses = GetComponent<BusinessManager>();
            WantedSystem wanted = GetComponent<WantedSystem>();
            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
            TimeOfDayController clock = FindFirstObjectByType<TimeOfDayController>();
            WeatherController weather = FindFirstObjectByType<WeatherController>();

            Quaternion rotation = player.rotation;
            GameSaveData data = new GameSaveData
            {
                schemaVersion = CurrentSchemaVersion,
                saveSignature = "GTAINDIA_SAVE_V5",
                x = player.position.x, y = player.position.y, z = player.position.z,
                rotX = rotation.x, rotY = rotation.y, rotZ = rotation.z, rotW = rotation.w,
                cash = wallet != null ? wallet.Cash : 0,
                health = playerHealth != null ? playerHealth.Health : 100f,
                wantedLevel = wanted != null ? wanted.WantedLevel : 0,
                timeOfDay = clock != null ? clock.NormalizedTime : 0.32f,
                raining = weather != null && weather.IsRaining,
                hasCheckpoint = checkpoints != null && checkpoints.HasCheckpoint,
                inventory = CopyInventory(inventory),
                missions = missions != null ? missions.ExportStates() : new List<MissionState>(),
                jobs = jobs != null ? jobs.ExportRecords() : new List<JobRecord>(),
                jobReputation = jobs != null ? jobs.PlayerReputation : 0,
                businesses = businesses != null ? businesses.ExportRecords() : new List<OwnedBusinessRecord>()
            };

            if (data.hasCheckpoint)
            {
                Vector3 point = checkpoints.CheckpointPosition;
                Quaternion checkpointRotation = checkpoints.CheckpointRotation;
                data.checkpointX = point.x; data.checkpointY = point.y; data.checkpointZ = point.z;
                data.checkpointRotX = checkpointRotation.x; data.checkpointRotY = checkpointRotation.y;
                data.checkpointRotZ = checkpointRotation.z; data.checkpointRotW = checkpointRotation.w;
            }

            if (!IsValid(data))
            {
                Debug.LogError("[GTA-INDIA] Save cancelled: current game state contains invalid numeric data.");
                return;
            }

            string json = JsonUtility.ToJson(data);
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("[GTA-INDIA] Save cancelled: serialization returned empty data.");
                return;
            }

            // Preserve the previous known-good primary save before replacing it.
            GameSaveData previous;
            if (PlayerPrefs.HasKey(SaveKey) &&
                TryDeserialize(PlayerPrefs.GetString(SaveKey), out previous) &&
                IsValid(previous))
            {
                PlayerPrefs.SetString(BackupKey, PlayerPrefs.GetString(SaveKey));
            }
            else if (!IsStoredSaveValid(BackupKey))
            {
                string[] legacyKeys = { LegacySaveKey, LegacyBackupKey, OlderLegacySaveKey };
                foreach (string legacyKey in legacyKeys)
                {
                    if (!PlayerPrefs.HasKey(legacyKey)) continue;
                    GameSaveData legacy;
                    if (!TryDeserialize(PlayerPrefs.GetString(legacyKey), out legacy) || !IsValid(legacy))
                        continue;
                    PlayerPrefs.SetString(BackupKey, PlayerPrefs.GetString(legacyKey));
                    break;
                }
            }

            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();

            GameSaveData verification;
            if (!TryDeserialize(PlayerPrefs.GetString(SaveKey), out verification) || !IsValid(verification))
            {
                Debug.LogError("[GTA-INDIA] Save verification failed. The backup has been retained.");
                return;
            }

            Debug.Log("[GTA-INDIA] Game saved (schema " + CurrentSchemaVersion + ").");
        }

        public bool Load()
        {
            if (IsDriving) { Debug.LogWarning("[GTA-INDIA] Exit the vehicle before loading."); return false; }
            if (player == null) return false;

            GameSaveData data;
            string sourceKey;
            if (!TryGetValidSave(out data, out sourceKey))
            {
                Debug.LogWarning("[GTA-INDIA] No valid save was found. Existing save data was left untouched.");
                return false;
            }

            // Validate the complete payload before changing any live game state.
            Normalize(data);

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            Quaternion rotation = ToRotation(data.rotX, data.rotY, data.rotZ, data.rotW);
            player.SetPositionAndRotation(new Vector3(data.x, data.y, data.z), rotation);

            if (controller != null) controller.enabled = true;

            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.SetCash(data.cash);

            Inventory inventory = GetComponent<Inventory>();
            if (inventory != null) inventory.ReplaceContents(data.inventory);

            MissionManager missions = GetComponent<MissionManager>();
            if (missions != null) missions.ImportStates(data.missions);
            JobManager jobs = GetComponent<JobManager>();
            if (jobs != null && data.jobs != null) jobs.ImportRecords(data.jobs, data.jobReputation);
            BusinessManager businesses = GetComponent<BusinessManager>();
            if (businesses != null && data.businesses != null) businesses.ImportRecords(data.businesses);

            PlayerHealth playerHealth = GetComponent<PlayerHealth>();
            if (playerHealth != null) playerHealth.SetHealth(data.health);

            WantedSystem wanted = GetComponent<WantedSystem>();
            if (wanted != null) wanted.SetWantedLevel(data.wantedLevel);

            CheckpointSystem checkpoints = GetComponent<CheckpointSystem>();
            if (checkpoints != null && data.hasCheckpoint)
            {
                Quaternion checkpointRotation = ToRotation(data.checkpointRotX, data.checkpointRotY,
                    data.checkpointRotZ, data.checkpointRotW);
                checkpoints.SetCheckpoint(new Vector3(data.checkpointX, data.checkpointY, data.checkpointZ),
                    checkpointRotation);
            }

            TimeOfDayController clock = FindFirstObjectByType<TimeOfDayController>();
            if (clock != null) clock.SetNormalizedTime(data.timeOfDay);

            WeatherController weather = FindFirstObjectByType<WeatherController>();
            if (weather != null) weather.SetRain(data.raining);

            Debug.Log("[GTA-INDIA] Game loaded from " + sourceKey + " (schema " +
                      (data.schemaVersion == 0 ? "legacy" : data.schemaVersion.ToString()) + ").");
            return true;
        }

        private bool TryGetValidSave(out GameSaveData data, out string sourceKey)
        {
            if (TryReadKey(SaveKey, out data)) { sourceKey = SaveKey; return true; }
            if (TryReadKey(BackupKey, out data)) { sourceKey = BackupKey; return true; }
            if (TryReadKey(LegacySaveKey, out data)) { sourceKey = LegacySaveKey; return true; }
            if (TryReadKey(LegacyBackupKey, out data)) { sourceKey = LegacyBackupKey; return true; }
            if (TryReadKey(OlderLegacySaveKey, out data)) { sourceKey = OlderLegacySaveKey; return true; }
            data = null;
            sourceKey = string.Empty;
            return false;
        }

        private bool TryReadKey(string key, out GameSaveData data)
        {
            data = null;
            if (!PlayerPrefs.HasKey(key)) return false;
            return TryDeserialize(PlayerPrefs.GetString(key), out data) && IsValid(data);
        }

        private static bool IsStoredSaveValid(string key)
        {
            if (!PlayerPrefs.HasKey(key)) return false;
            GameSaveData stored;
            return TryDeserialize(PlayerPrefs.GetString(key), out stored) && IsValid(stored);
        }

        private static bool TryDeserialize(string json, out GameSaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json)) return false;
            string trimmed = json.Trim();
            if (!trimmed.StartsWith("{", StringComparison.Ordinal) || !trimmed.EndsWith("}", StringComparison.Ordinal)) return false;
            try
            {
                data = JsonUtility.FromJson<GameSaveData>(json);
                return data != null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[GTA-INDIA] Could not parse save data: " + exception.Message);
                data = null;
                return false;
            }
        }

        private static bool IsValid(GameSaveData data)
        {
            if (data == null) return false;
            if (data.schemaVersion != 0 && data.schemaVersion != 4 && data.schemaVersion != CurrentSchemaVersion) return false;
            if (data.schemaVersion == 4 && data.saveSignature != "GTAINDIA_SAVE_V4") return false;
            if (data.schemaVersion == CurrentSchemaVersion && data.saveSignature != "GTAINDIA_SAVE_V5") return false;

            if (!IsFinite(data.x) || !IsFinite(data.y) || !IsFinite(data.z) ||
                !IsFinite(data.rotX) || !IsFinite(data.rotY) || !IsFinite(data.rotZ) || !IsFinite(data.rotW) ||
                !IsFinite(data.health) || !IsFinite(data.timeOfDay))
                return false;

            if (data.hasCheckpoint &&
                (!IsFinite(data.checkpointX) || !IsFinite(data.checkpointY) || !IsFinite(data.checkpointZ) ||
                 !IsFinite(data.checkpointRotX) || !IsFinite(data.checkpointRotY) ||
                 !IsFinite(data.checkpointRotZ) || !IsFinite(data.checkpointRotW)))
                return false;

            return true;
        }

        private static void Normalize(GameSaveData data)
        {
            if (data.inventory == null) data.inventory = new List<InventoryEntry>();
            if (data.missions == null) data.missions = new List<MissionState>();
            if (data.jobs == null) data.jobs = new List<JobRecord>();
            if (data.businesses == null) data.businesses = new List<OwnedBusinessRecord>();
            data.schemaVersion = CurrentSchemaVersion;
            data.saveSignature = "GTAINDIA_SAVE_V5";
            data.cash = Mathf.Max(0, data.cash);
            data.health = Mathf.Max(0f, data.health);
            data.timeOfDay = Mathf.Clamp01(data.timeOfDay);
            data.wantedLevel = Mathf.Max(0, data.wantedLevel);

            Quaternion rotation = ToRotation(data.rotX, data.rotY, data.rotZ, data.rotW);
            data.rotX = rotation.x; data.rotY = rotation.y; data.rotZ = rotation.z; data.rotW = rotation.w;

            if (data.hasCheckpoint)
            {
                Quaternion checkpointRotation = ToRotation(data.checkpointRotX, data.checkpointRotY,
                    data.checkpointRotZ, data.checkpointRotW);
                data.checkpointRotX = checkpointRotation.x;
                data.checkpointRotY = checkpointRotation.y;
                data.checkpointRotZ = checkpointRotation.z;
                data.checkpointRotW = checkpointRotation.w;
            }
        }

        private static Quaternion ToRotation(float x, float y, float z, float w)
        {
            Quaternion rotation = new Quaternion(x, y, z, w);
            return rotation.sqrMagnitude < 0.0001f ? Quaternion.identity : rotation.normalized;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static List<InventoryEntry> CopyInventory(Inventory inventory)
        {
            List<InventoryEntry> copy = new List<InventoryEntry>();
            if (inventory == null || inventory.Entries == null) return copy;

            foreach (InventoryEntry entry in inventory.Entries)
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.itemId) || entry.quantity <= 0)
                    continue;
                copy.Add(new InventoryEntry { itemId = entry.itemId, quantity = entry.quantity });
            }
            return copy;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.F9) && !Load() && !IsDriving)
                Debug.Log("[GTA-INDIA] No valid save found.");
        }
    }
}