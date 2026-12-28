using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.Gameplay
{
    [Serializable]
    public class GameSaveData
    {
        public float x, y, z;
        public int cash;
        public List<InventoryEntry> inventory = new List<InventoryEntry>();
        public List<MissionState> missions = new List<MissionState>();
    }

    public class SaveSystem : MonoBehaviour
    {
        [SerializeField] private Transform player;
        private const string SaveKey = "GTAIndia_Save_v1";

        public void Configure(Transform playerTransform) { player = playerTransform; }

        public void Save()
        {
            if (player == null) return;
            Wallet wallet = GetComponent<Wallet>();
            Inventory inventory = GetComponent<Inventory>();
            MissionManager missions = GetComponent<MissionManager>();
            GameSaveData data = new GameSaveData
            {
                x = player.position.x, y = player.position.y, z = player.position.z,
                cash = wallet != null ? wallet.Cash : 0,
                inventory = inventory != null ? new List<InventoryEntry>(inventory.Entries) : new List<InventoryEntry>(),
                missions = missions != null ? missions.ExportStates() : new List<MissionState>()
            };
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
            Debug.Log("[GTA-INDIA] Game saved.");
        }

        public bool Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey) || player == null) return false;
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(PlayerPrefs.GetString(SaveKey));
            if (data == null) return false;
            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            player.position = new Vector3(data.x, data.y, data.z);
            if (controller != null) controller.enabled = true;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.SetCash(data.cash);
            Inventory inventory = GetComponent<Inventory>();
            if (inventory != null) inventory.ReplaceContents(data.inventory);
            MissionManager missions = GetComponent<MissionManager>();
            if (missions != null) missions.ImportStates(data.missions);
            return true;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5)) Save();
            if (Input.GetKeyDown(KeyCode.F9) && !Load()) Debug.Log("[GTA-INDIA] No save found.");
        }
    }
}
