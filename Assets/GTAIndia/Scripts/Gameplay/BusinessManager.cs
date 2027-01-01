using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.Gameplay
{
    [Serializable]
    public class BusinessDefinition
    {
        public string id;
        public string displayName;
        [Min(0)] public int purchasePrice;
        [Min(0)] public int incomePerHour;
        [Min(0)] public int maximumStoredIncome;
    }

    [Serializable]
    public class OwnedBusinessRecord
    {
        public string id;
        public bool owned;
        public long lastAccrualUtcTicks;
        public int storedIncome;
        public int totalEarned;
    }

    /// <summary>Small business ownership loop with capped offline accrual and explicit collection.</summary>
    public class BusinessManager : MonoBehaviour
    {
        [SerializeField] private List<BusinessDefinition> businesses = new List<BusinessDefinition>();
        [SerializeField] private List<OwnedBusinessRecord> records = new List<OwnedBusinessRecord>();
        private const string SaveKey = "GTAIndia_Businesses_v1";
        private const double MaximumOfflineHours = 24.0;

        public IReadOnlyList<BusinessDefinition> Businesses => businesses;
        public List<OwnedBusinessRecord> ExportRecords()
        {
            List<OwnedBusinessRecord> copy = new List<OwnedBusinessRecord>();
            foreach (OwnedBusinessRecord record in records)
                if (record != null) copy.Add(new OwnedBusinessRecord { id = record.id, owned = record.owned,
                    lastAccrualUtcTicks = record.lastAccrualUtcTicks, storedIncome = record.storedIncome,
                    totalEarned = record.totalEarned });
            return copy;
        }
        public void ImportRecords(List<OwnedBusinessRecord> saved)
        {
            records = new List<OwnedBusinessRecord>();
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            if (saved != null) foreach (OwnedBusinessRecord source in saved)
            {
                if (source == null || string.IsNullOrWhiteSpace(source.id) || !seen.Add(source.id) ||
                    GetDefinition(source.id) == null) continue;
                records.Add(new OwnedBusinessRecord { id = source.id, owned = source.owned,
                    lastAccrualUtcTicks = source.lastAccrualUtcTicks > 0 ? Math.Min(source.lastAccrualUtcTicks, DateTime.UtcNow.Ticks) : DateTime.UtcNow.Ticks,
                    storedIncome = Mathf.Clamp(source.storedIncome, 0, GetDefinition(source.id).maximumStoredIncome),
                    totalEarned = Mathf.Max(0, source.totalEarned) });
            }
            AccrueAll(); Save();
        }

        private void Awake()
        {
            if (businesses == null) businesses = new List<BusinessDefinition>();
            if (records == null) records = new List<OwnedBusinessRecord>();
            SeedDefaults();
            Load();
            AccrueAll();
        }

        private void Update()
        {
            // Accrual is based on UTC, not frame count, so pauses and low frame rates do not change income.
            AccrueAll();
        }

        private void SeedDefaults()
        {
            AddDefinition("kahwa_stall", "Dal Waterfront Kahwa Stall", 4500, 90, 1800);
            AddDefinition("craft_kiosk", "Old City Craft Kiosk", 9000, 160, 3200);
            AddDefinition("bakery_counter", "Neighbourhood Bakery Counter", 6500, 115, 2300);
            AddDefinition("tea_house", "Jhelum Tea House", 12000, 210, 4200);
        }

        private void AddDefinition(string id, string name, int price, int hourlyIncome, int cap)
        {
            if (businesses.Exists(x => x != null && x.id == id)) return;
            businesses.Add(new BusinessDefinition
            {
                id = id, displayName = name, purchasePrice = Mathf.Max(0, price),
                incomePerHour = Mathf.Max(0, hourlyIncome), maximumStoredIncome = Mathf.Max(0, cap)
            });
        }

        public BusinessDefinition GetDefinition(string id) =>
            string.IsNullOrWhiteSpace(id) ? null : businesses.Find(x => x != null && x.id == id);

        public OwnedBusinessRecord GetRecord(string id) =>
            string.IsNullOrWhiteSpace(id) ? null : records.Find(x => x != null && x.id == id);

        public bool IsOwned(string id)
        {
            OwnedBusinessRecord record = GetRecord(id);
            return record != null && record.owned;
        }

        public bool Purchase(string id)
        {
            BusinessDefinition definition = GetDefinition(id);
            if (definition == null || IsOwned(id)) return false;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet == null || !wallet.TrySpend(definition.purchasePrice)) return false;

            OwnedBusinessRecord record = GetRecord(id);
            if (record == null)
            {
                record = new OwnedBusinessRecord { id = id };
                records.Add(record);
            }
            record.owned = true;
            record.lastAccrualUtcTicks = DateTime.UtcNow.Ticks;
            record.storedIncome = 0;
            Save();
            return true;
        }

        public int Collect(string id)
        {
            Accrue(id);
            OwnedBusinessRecord record = GetRecord(id);
            if (record == null || !record.owned || record.storedIncome <= 0) return 0;
            int amount = record.storedIncome;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet == null) return 0;
            wallet.AddCash(amount);
            record.storedIncome = 0;
            record.totalEarned = record.totalEarned > int.MaxValue - amount
                ? int.MaxValue : record.totalEarned + amount;
            Save();
            return amount;
        }

        public int GetStoredIncome(string id)
        {
            Accrue(id);
            OwnedBusinessRecord record = GetRecord(id);
            return record != null && record.owned ? Mathf.Max(0, record.storedIncome) : 0;
        }

        private void AccrueAll()
        {
            foreach (OwnedBusinessRecord record in records)
                if (record != null && record.owned) Accrue(record.id);
        }

        private void Accrue(string id)
        {
            BusinessDefinition definition = GetDefinition(id);
            OwnedBusinessRecord record = GetRecord(id);
            if (definition == null || record == null || !record.owned) return;

            long now = DateTime.UtcNow.Ticks;
            if (record.lastAccrualUtcTicks <= 0 || record.lastAccrualUtcTicks > now)
            {
                record.lastAccrualUtcTicks = now;
                return;
            }

            int rate = Mathf.Max(0, definition.incomePerHour);
            int cap = Mathf.Max(0, definition.maximumStoredIncome);
            int room = Mathf.Max(0, cap - record.storedIncome);
            if (room == 0 || rate == 0)
            {
                record.lastAccrualUtcTicks = now;
                return;
            }

            long rawElapsed = now - record.lastAccrualUtcTicks;
            long maximumElapsed = TimeSpan.FromHours(MaximumOfflineHours).Ticks;
            long elapsed = Math.Min(rawElapsed, maximumElapsed);
            double exactIncome = elapsed / (double)TimeSpan.TicksPerHour * rate;
            int income = (int)Math.Min(room, Math.Floor(exactIncome));
            if (income > 0)
            {
                record.storedIncome += income;
                if (record.storedIncome >= cap || rawElapsed > maximumElapsed)
                    record.lastAccrualUtcTicks = now;
                else
                {
                    long consumedTicks = (long)(income / (double)rate * TimeSpan.TicksPerHour);
                    record.lastAccrualUtcTicks += Math.Max(1L, consumedTicks);
                }
            }
            else if (rawElapsed > maximumElapsed)
            {
                // Enforce the offline accrual cap even when the hourly rate is very low.
                record.lastAccrualUtcTicks = now;
            }
        }

        private void OnApplicationPause(bool paused) { if (paused) Save(); }
        private void OnApplicationQuit() { Save(); }

        public void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(new BusinessSaveData { records = records }));
            PlayerPrefs.Save();
        }

        private void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;
            try
            {
                BusinessSaveData data = JsonUtility.FromJson<BusinessSaveData>(PlayerPrefs.GetString(SaveKey));
                if (data == null || data.records == null) return;
                records = new List<OwnedBusinessRecord>();
                HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (OwnedBusinessRecord record in data.records)
                {
                    if (record == null || string.IsNullOrWhiteSpace(record.id) ||
                        !seen.Add(record.id) || GetDefinition(record.id) == null) continue;
                    record.storedIncome = Mathf.Max(0, record.storedIncome);
                    record.totalEarned = Mathf.Max(0, record.totalEarned);
                    records.Add(record);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[GTA-INDIA] Business data could not be loaded: " + exception.Message);
            }
        }

        [Serializable]
        private class BusinessSaveData { public List<OwnedBusinessRecord> records = new List<OwnedBusinessRecord>(); }
    }
}