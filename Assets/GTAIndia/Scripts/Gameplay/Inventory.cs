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
        public IReadOnlyList<InventoryEntry> Entries => entries ?? (entries = new List<InventoryEntry>());

        public void Add(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return;
            EnsureEntries();

            InventoryEntry entry = entries.Find(x => x != null && x.itemId == itemId);
            if (entry == null)
            {
                entry = new InventoryEntry { itemId = itemId, quantity = 0 };
                entries.Add(entry);
            }

            entry.quantity = entry.quantity > int.MaxValue - quantity
                ? int.MaxValue
                : entry.quantity + quantity;
        }

        public int Count(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return 0;
            EnsureEntries();
            InventoryEntry entry = entries.Find(x => x != null && x.itemId == itemId);
            return entry == null ? 0 : Mathf.Max(0, entry.quantity);
        }

        public bool Remove(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0) return false;
            EnsureEntries();

            InventoryEntry entry = entries.Find(x => x != null && x.itemId == itemId);
            if (entry == null || entry.quantity < quantity) return false;

            entry.quantity -= quantity;
            if (entry.quantity == 0) entries.Remove(entry);
            return true;
        }

        public void ReplaceContents(List<InventoryEntry> saved)
        {
            entries = new List<InventoryEntry>();
            if (saved == null) return;

            foreach (InventoryEntry item in saved)
            {
                if (item == null || string.IsNullOrWhiteSpace(item.itemId) || item.quantity <= 0)
                    continue;

                InventoryEntry existing = entries.Find(x => x.itemId == item.itemId);
                if (existing == null)
                {
                    entries.Add(new InventoryEntry { itemId = item.itemId, quantity = item.quantity });
                }
                else
                {
                    existing.quantity = existing.quantity > int.MaxValue - item.quantity
                        ? int.MaxValue
                        : existing.quantity + item.quantity;
                }
            }
        }

        private void EnsureEntries()
        {
            if (entries == null) entries = new List<InventoryEntry>();
            entries.RemoveAll(x => x == null || string.IsNullOrWhiteSpace(x.itemId) || x.quantity <= 0);
        }
    }
}