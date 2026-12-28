using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.Gameplay
{
    [Serializable]
    public class InventoryEntry
    {
        public string itemId;
        public int quantity;
    }

    public class Inventory : MonoBehaviour
    {
        [SerializeField] private List<InventoryEntry> entries = new List<InventoryEntry>();
        public IReadOnlyList<InventoryEntry> Entries => entries;

        public void Add(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return;
            InventoryEntry entry = entries.Find(x => x.itemId == itemId);
            if (entry == null) { entry = new InventoryEntry { itemId = itemId, quantity = 0 }; entries.Add(entry); }
            entry.quantity += quantity;
        }

        public int Count(string itemId)
        {
            InventoryEntry entry = entries.Find(x => x.itemId == itemId);
            return entry == null ? 0 : entry.quantity;
        }

        public bool Remove(string itemId, int quantity = 1)
        {
            InventoryEntry entry = entries.Find(x => x.itemId == itemId);
            if (entry == null || quantity <= 0 || entry.quantity < quantity) return false;
            entry.quantity -= quantity;
            if (entry.quantity == 0) entries.Remove(entry);
            return true;
        }

        public void ReplaceContents(List<InventoryEntry> saved)
        {
            entries = saved ?? new List<InventoryEntry>();
        }
    }
}
