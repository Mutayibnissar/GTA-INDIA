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
        [Min(0)] public int reputationReward;
        [Min(0)] public int cooldownMinutes;
    }

    [Serializable]
    public class JobRecord
    {
        public string id;
        public JobStatus status;
        public int completions;
        public long acceptedUtcTicks;
        public long nextAvailableUtcTicks;
    }

    /// <summary>Single-contract job board with persisted deadlines and exactly-once payouts.</summary>
    public class JobManager : MonoBehaviour
    {
        [SerializeField] private List<JobDefinition> jobs = new List<JobDefinition>();
        [SerializeField] private List<JobRecord> records = new List<JobRecord>();
        [SerializeField] private int playerReputation;
        private const string SaveKey = "GTAIndia_Jobs_v2";
        private const string LegacySaveKey = "GTAIndia_Jobs_v1";
        public IReadOnlyList<JobDefinition> Jobs => jobs;
        public List<JobRecord> ExportRecords()
        {
            List<JobRecord> copy = new List<JobRecord>();
            foreach (JobRecord record in records) if (record != null)
                copy.Add(new JobRecord { id = record.id, status = record.status, completions = record.completions,
                    acceptedUtcTicks = record.acceptedUtcTicks, nextAvailableUtcTicks = record.nextAvailableUtcTicks });
            return copy;
        }
        public void ImportRecords(List<JobRecord> saved, int reputation)
        {
            records = new List<JobRecord>();
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            bool activeKept = false;
            if (saved != null) foreach (JobRecord source in saved)
            {
                if (source == null || string.IsNullOrWhiteSpace(source.id) || !seen.Add(source.id) || GetJob(source.id) == null) continue;
                JobStatus status = Enum.IsDefined(typeof(JobStatus), source.status) ? source.status : JobStatus.Available;
                if (status == JobStatus.Active)
                {
                    if (activeKept) status = JobStatus.Failed;
                    else activeKept = true;
                }
                records.Add(new JobRecord { id = source.id, status = status,
                    completions = Mathf.Max(0, source.completions),
                    acceptedUtcTicks = status == JobStatus.Active
                        ? (source.acceptedUtcTicks > 0 && source.acceptedUtcTicks <= DateTime.UtcNow.Ticks
                            ? source.acceptedUtcTicks : DateTime.UtcNow.Ticks) : 0,
                    nextAvailableUtcTicks = Math.Max(0, source.nextAvailableUtcTicks) });
            }
            playerReputation = Mathf.Max(0, reputation);
            ExpireOverdueJobs(); Save();
        }
        public int PlayerReputation => playerReputation;
        public string ActiveJobId
        {
            get
            {
                JobRecord active = records.Find(r => r != null && r.status == JobStatus.Active);
                return active != null ? active.id : string.Empty;
            }
        }

        private void Awake()
        {
            if (jobs == null) jobs = new List<JobDefinition>();
            if (records == null) records = new List<JobRecord>();
            SeedDefaults();
            Load();
            ExpireOverdueJobs();
        }

        private void Update() => ExpireOverdueJobs();

        private void SeedDefaults()
        {
            AddDefault("courier_dal", "Dal Lake Courier", "Deliver a parcel to a waterfront business.", "Dal Lake", 300, 12, 0, 1, 10);
            AddDefault("market_runner", "Market Runner", "Collect and deliver a market order.", "Old City Market", 220, 8, 0, 1, 10);
            AddDefault("garage_helper", "Garage Assistant", "Help a local workshop with a service task.", "Workshop District", 400, 15, 1, 2, 20);
            AddDefault("shop_shift", "Shop Assistant", "Complete a short shift at a neighbourhood store.", "Commercial Street", 350, 20, 1, 1, 15);
            AddDefault("driver_hire", "Private Driver", "Complete a local passenger-driving contract.", "City Centre", 500, 18, 2, 3, 30);
        }

        private void AddDefault(string id, string title, string description, string location, int reward, int minutes, int requiredReputation, int reputationReward, int cooldownMinutes)
        {
            if (jobs.Exists(j => j != null && j.id == id)) return;
            jobs.Add(new JobDefinition { id = id, title = title, description = description,
                location = location, reward = reward, durationMinutes = minutes,
                requiredReputation = requiredReputation, reputationReward = reputationReward,
                cooldownMinutes = Mathf.Max(0, cooldownMinutes) });
        }

        public JobDefinition GetJob(string id) =>
            string.IsNullOrWhiteSpace(id) ? null : jobs.Find(j => j != null && j.id == id);

        public JobRecord GetRecord(string id) =>
            string.IsNullOrWhiteSpace(id) ? null : records.Find(r => r != null && r.id == id);

        public float GetRemainingSeconds(string id)
        {
            JobDefinition job = GetJob(id);
            JobRecord record = GetRecord(id);
            if (job == null || record == null || record.status != JobStatus.Active ||
                record.acceptedUtcTicks <= 0) return 0f;
            double elapsed = (DateTime.UtcNow.Ticks - record.acceptedUtcTicks) /
                (double)TimeSpan.TicksPerSecond;
            return Mathf.Max(0f, job.durationMinutes * 60f - (float)elapsed);
        }

        public float GetCooldownRemainingSeconds(string id)
        {
            JobRecord record = GetRecord(id);
            if (record == null || record.nextAvailableUtcTicks <= 0) return 0f;
            return Mathf.Max(0f, (float)((record.nextAvailableUtcTicks - DateTime.UtcNow.Ticks) /
                (double)TimeSpan.TicksPerSecond));
        }

        public bool CanAccept(string id)
        {
            JobDefinition job = GetJob(id);
            JobRecord record = GetRecord(id);
            if (job == null || !string.IsNullOrEmpty(ActiveJobId)) return false;
            if (record != null && record.nextAvailableUtcTicks > DateTime.UtcNow.Ticks) return false;
            return playerReputation >= Mathf.Max(0, job.requiredReputation);
        }

        public bool Accept(string id)
        {
            if (!CanAccept(id)) return false;
            JobRecord record = GetRecord(id);
            if (record == null) { record = new JobRecord { id = id }; records.Add(record); }
            record.status = JobStatus.Active;
            record.acceptedUtcTicks = DateTime.UtcNow.Ticks;
            Save();
            return true;
        }

        public bool Complete(string id)
        {
            JobRecord record = GetRecord(id);
            JobDefinition job = GetJob(id);
            if (record == null || job == null || record.status != JobStatus.Active ||
                !string.Equals(ActiveJobId, id, StringComparison.Ordinal)) return false;
            if (IsOverdue(job, record))
            {
                Fail(id);
                return false;
            }

            record.status = JobStatus.Completed;
            record.acceptedUtcTicks = 0;
            if (record.completions < int.MaxValue) record.completions++;
            record.nextAvailableUtcTicks = SafeFutureTicks(Mathf.Max(0, job.cooldownMinutes));
            Wallet wallet = GetComponent<Wallet>();
            if (wallet != null) wallet.AddCash(Mathf.Max(0, job.reward));
            playerReputation = playerReputation > int.MaxValue - Mathf.Max(0, job.reputationReward)
                ? int.MaxValue : playerReputation + Mathf.Max(0, job.reputationReward);
            Save();
            return true;
        }

        public bool Fail(string id)
        {
            JobRecord record = GetRecord(id);
            if (record == null || record.status != JobStatus.Active ||
                !string.Equals(ActiveJobId, id, StringComparison.Ordinal)) return false;
            record.status = JobStatus.Failed;
            record.acceptedUtcTicks = 0;
            JobDefinition job = GetJob(id);
            record.nextAvailableUtcTicks = SafeFutureTicks(job != null ? Mathf.Max(0, job.cooldownMinutes) : 0);
            Save();
            return true;
        }

        public void SetReputation(int value)
        {
            playerReputation = Mathf.Max(0, value);
            Save();
        }

        private void ExpireOverdueJobs()
        {
            string activeId = ActiveJobId;
            if (string.IsNullOrEmpty(activeId)) return;
            JobDefinition job = GetJob(activeId);
            JobRecord record = GetRecord(activeId);
            if (job != null && record != null && IsOverdue(job, record)) Fail(activeId);
        }

        private static bool IsOverdue(JobDefinition job, JobRecord record)
        {
            if (job == null || record == null || record.acceptedUtcTicks <= 0) return false;
            long durationTicks = TimeSpan.FromMinutes(Mathf.Max(1, job.durationMinutes)).Ticks;
            long deadline = record.acceptedUtcTicks > long.MaxValue - durationTicks
                ? long.MaxValue : record.acceptedUtcTicks + durationTicks;
            return DateTime.UtcNow.Ticks > deadline;
        }

        private static long SafeFutureTicks(int minutes)
        {
            long delta = TimeSpan.FromMinutes(minutes).Ticks;
            long now = DateTime.UtcNow.Ticks;
            return now > long.MaxValue - delta ? long.MaxValue : now + delta;
        }

        public void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(new JobSaveData
            {
                records = records, reputation = playerReputation
            }));
            PlayerPrefs.Save();
        }

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SaveKey) && !PlayerPrefs.HasKey(LegacySaveKey)) return;
            string sourceKey = PlayerPrefs.HasKey(SaveKey) ? SaveKey : LegacySaveKey;
            try
            {
                JobSaveData data = JsonUtility.FromJson<JobSaveData>(PlayerPrefs.GetString(sourceKey));
                if (data == null || data.records == null) return;
                records = new List<JobRecord>();
                HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (JobRecord record in data.records)
                {
                    if (record == null || string.IsNullOrWhiteSpace(record.id) ||
                        !seen.Add(record.id) || GetJob(record.id) == null) continue;
                    record.completions = Mathf.Max(0, record.completions);
                    if (!Enum.IsDefined(typeof(JobStatus), record.status)) record.status = JobStatus.Available;
                    if (record.status == JobStatus.Active &&
                        (record.acceptedUtcTicks <= 0 || record.acceptedUtcTicks > DateTime.UtcNow.Ticks))
                        record.acceptedUtcTicks = DateTime.UtcNow.Ticks;
                    if (record.nextAvailableUtcTicks < 0) record.nextAvailableUtcTicks = 0;
                    records.Add(record);
                }
                playerReputation = Mathf.Max(0, data.reputation);
                // Recover at most one active contract from persisted data.
                bool keptActive = false;
                foreach (JobRecord record in records)
                {
                    if (record.status != JobStatus.Active) continue;
                    if (!keptActive) keptActive = true;
                    else { record.status = JobStatus.Failed; record.acceptedUtcTicks = 0; }
                }
                if (sourceKey == LegacySaveKey) Save();
            }
            catch (Exception ex) { Debug.LogWarning("[GTA-INDIA] Job save could not be loaded: " + ex.Message); }
        }

        [Serializable]
        private class JobSaveData
        {
            public List<JobRecord> records = new List<JobRecord>();
            public int reputation;
        }
    }
}