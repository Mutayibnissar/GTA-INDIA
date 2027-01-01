using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTAIndia.Gameplay
{
    public enum JobStatus { Available, Active, Completed, Failed }

    [Serializable]
    public class JobDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        public string location;
        [Min(0)] public int reward = 250;
        [Min(1)] public int durationMinutes = 10;
        [Min(0)] public int requiredReputation;
        [Min(0)] public int cooldownMinutes;
    }

    [Serializable]
    public class JobRecord
    {
        public string id;
        public JobStatus status;
        public int completions;
        public long nextAvailableUtcTicks;
    }

    /// <summary>Data-driven starter job board. Rewards are issued once per active job run.</summary>
    public class JobManager : MonoBehaviour
    {
        [SerializeField] private List<JobDefinition> jobs = new List<JobDefinition>();
        [SerializeField] private List<JobRecord> records = new List<JobRecord>();
        private const string SaveKey = "GTAIndia_Jobs_v1";
        public IReadOnlyList<JobDefinition> Jobs => jobs;

        private void Awake()
        {
            if (jobs == null) jobs = new List<JobDefinition>();
            if (records == null) records = new List<JobRecord>();
            SeedDefaults();
            Load();
        }

        private void SeedDefaults()
        {
            AddDefault("courier_dal", "Dal Lake Courier", "Deliver a parcel to a waterfront business.", "Dal Lake", 300, 12);
            AddDefault("market_runner", "Market Runner", "Collect and deliver a market order.", "Old City Market", 220, 8);
            AddDefault("garage_helper", "Garage Assistant", "Help a local workshop with a service task.", "Workshop District", 400, 15);
            AddDefault("shop_shift", "Shop Assistant", "Complete a short shift at a neighbourhood store.", "Commercial Street", 350, 20);
            AddDefault("driver_hire", "Private Driver", "Complete a local passenger-driving contract.", "City Centre", 500, 18);
        }

        private void AddDefault(string id, string title, string description, string location, int reward, int minutes)
        {
            if (jobs.Exists(j => j != null && j.id == id)) return;
            jobs.Add(new JobDefinition { id = id, title = title, description = description,
                location = location, reward = reward, durationMinutes = minutes });
        }

        public JobRecord GetRecord(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            return records.Find(r => r != null && r.id == id);
        }

        public bool CanAccept(string id)
        {
            JobDefinition job = jobs.Find(j => j != null && j.id == id);
            JobRecord record = GetRecord(id);
            if (job == null || (record != null && record.status == JobStatus.Active)) return false;
            if (record != null && record.nextAvailableUtcTicks > DateTime.UtcNow.Ticks) return false;
            return true;
        }

        public bool Accept(string id)
        {
            if (!CanAccept(id)) return false;
            JobRecord record = GetRecord(id);
            if (record == null) { record = new JobRecord { id = id }; records.Add(record); }
            record.status = JobStatus.Active;
            Save();
            return true;
        }

        public bool Complete(string id)
        {
            JobRecord record = GetRecord(id);
            JobDefinition job = jobs.Find(j => j != null && j.id == id);
            if (record == null || job == null || record.status != JobStatus.Active) return false;
            record.status = JobStatus.Completed;
            record.completions = Mathf.Min(int.MaxValue, record.completions + 1);
            int cooldown = Mathf.Max(0, job.cooldownMinutes);
            record.nextAvailableUtcTicks = DateTime.UtcNow.AddMinutes(cooldown).Ticks;
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.AddCash(Mathf.Max(0, job.reward));
            Save();
            return true;
        }

        public bool Fail(string id)
        {
            JobRecord record = GetRecord(id);
            if (record == null || record.status != JobStatus.Active) return false;
            record.status = JobStatus.Failed;
            Save();
            return true;
        }

        public void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(new JobSaveData { records = records }));
            PlayerPrefs.Save();
        }

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey)) return;
            try
            {
                JobSaveData data = JsonUtility.FromJson<JobSaveData>(PlayerPrefs.GetString(SaveKey));
                if (data == null || data.records == null) return;
                records = new List<JobRecord>();
                HashSet<string> seen = new HashSet<string>();
                foreach (JobRecord record in data.records)
                    if (record != null && !string.IsNullOrWhiteSpace(record.id) && seen.Add(record.id) &&
                        jobs.Exists(j => j != null && j.id == record.id))
                        records.Add(record);
            }
            catch (Exception ex) { Debug.LogWarning("[GTA-INDIA] Job save could not be loaded: " + ex.Message); }
        }

        [Serializable] private class JobSaveData { public List<JobRecord> records = new List<JobRecord>(); }
    }
}