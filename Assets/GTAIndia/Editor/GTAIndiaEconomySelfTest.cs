#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Reflection;
using GTAIndia.Gameplay;
using GTAIndia.City;
using GTAIndia.Vehicles;
using UnityEditor;
using UnityEngine;

public static class GTAIndiaEconomySelfTest
{
    private const string SaveKey = "GTAIndia_Save_v5";
    private const string BackupKey = "GTAIndia_Save_v5_Backup";
    private const string LegacyKey = "GTAIndia_Save_v3";

    [MenuItem("Tools/GTA India/Run Economy & Save Self-Tests")]
    public static void Run()
    {
        GameObject host = new GameObject("GTAIndia_EconomySelfTest_Temp");
        GameObject playerObject = new GameObject("GTAIndia_SaveTest_Player");
        int passed = 0;

        try
        {
            Wallet wallet = host.AddComponent<Wallet>();
            Inventory inventory = host.AddComponent<Inventory>();

            wallet.SetCash(100);
            Assert(wallet.TrySpend(40), "Wallet should allow spending within balance.");
            Assert(wallet.Cash == 60, "Wallet should subtract a successful spend.");
            Assert(!wallet.TrySpend(0), "Wallet must reject zero-value spending.");
            Assert(!wallet.TrySpend(-5), "Wallet must reject negative spending.");
            Assert(!wallet.TrySpend(61), "Wallet must reject spending beyond balance.");
            Assert(wallet.Cash == 60, "Rejected spending must not change balance.");
            wallet.SetCash(int.MaxValue - 2);
            wallet.AddCash(10);
            Assert(wallet.Cash == int.MaxValue, "Wallet must saturate instead of overflowing.");
            wallet.SetCash(-1);
            Assert(wallet.Cash == 0, "Wallet must clamp negative restored cash to zero.");
            passed += 8;

            inventory.Add("parcel", 2);
            inventory.Add("parcel", 3);
            Assert(inventory.Count("parcel") == 5, "Adding an existing item must accumulate quantity.");
            Assert(!inventory.Remove("parcel", 6), "Inventory must reject removing more than available.");
            Assert(inventory.Count("parcel") == 5, "Failed removal must not mutate quantity.");
            Assert(inventory.Remove("parcel", 5), "Inventory must allow removing the exact quantity.");
            Assert(inventory.Count("parcel") == 0, "Zero-quantity items must be removed.");
            inventory.Add(" ", 5);
            inventory.Add("invalid", 0);
            Assert(inventory.Entries.Count == 0, "Invalid item IDs and quantities must be ignored.");
            passed += 6;

            inventory.ReplaceContents(new List<InventoryEntry>
            {
                new InventoryEntry { itemId = "phone", quantity = 2 },
                null,
                new InventoryEntry { itemId = "", quantity = 8 },
                new InventoryEntry { itemId = "phone", quantity = 4 },
                new InventoryEntry { itemId = "broken", quantity = -1 }
            });
            Assert(inventory.Count("phone") == 6, "Restore must merge duplicate item IDs.");
            Assert(inventory.Entries.Count == 1, "Restore must discard null and invalid entries.");
            inventory.ReplaceContents(null);
            Assert(inventory.Entries.Count == 0, "Restoring null inventory must produce an empty inventory.");
            passed += 3;

            inventory.ReplaceContents(new List<InventoryEntry>
            {
                new InventoryEntry { itemId = "cash_bundle", quantity = int.MaxValue },
                new InventoryEntry { itemId = "cash_bundle", quantity = 1 }
            });
            Assert(inventory.Count("cash_bundle") == int.MaxValue,
                "Restoring duplicate quantities must saturate rather than overflow.");
            passed++;

            // Mission progression: prerequisites, active mission exclusivity and rewards.
            MissionManager missionManager = host.AddComponent<MissionManager>();
            wallet.SetCash(100);
            missionManager.RegisterMission("intro_delivery", "Intro Delivery", "A starter task.", "Deliver the parcel.", 50);
            missionManager.RegisterMission("market_run", "Market Run", "A follow-up task.", "Visit the market.", 25);
            missionManager.SetPrerequisites("market_run", "intro_delivery");
            MissionState followUp = missionManager.GetMission("market_run");
            Assert(!missionManager.ArePrerequisitesComplete(followUp),
                "A mission with an incomplete prerequisite must remain locked.");
            Assert(!missionManager.OfferMission("market_run"),
                "A locked mission must not be offered.");
            missionManager.AcceptMission("intro_delivery");
            Assert(missionManager.ActiveMission != null &&
                missionManager.ActiveMission.id == "intro_delivery",
                "Accepting a valid mission should make it active.");
            Assert(!missionManager.OfferMission("market_run"),
                "A second mission must not be offered while another is active.");
            Assert(missionManager.SetActiveObjective("intro_delivery", "Return to the shop"),
                "The active mission objective should be updateable.");
            missionManager.CompleteMission("intro_delivery");
            Assert(missionManager.GetMission("intro_delivery").completed,
                "Completing the active mission should mark it completed.");
            Assert(wallet.Cash == 150, "Completing a mission should award its cash reward.");
            Assert(missionManager.ArePrerequisitesComplete(followUp),
                "Completing a prerequisite should unlock its follow-up mission.");
            missionManager.AcceptMission("market_run");
            missionManager.CompleteMission("market_run");
            Assert(wallet.Cash == 175, "The follow-up mission should award its configured reward.");
            missionManager.RegisterMission("retry_test", "Retry Test", "", "Reach the marker.", 0);
            missionManager.AcceptMission("retry_test");
            missionManager.SetActiveObjective("retry_test", "A changed stage.");
            Assert(missionManager.FailActiveMission("Test failure."),
                "An active mission should be fail-able.");
            Assert(missionManager.GetMission("retry_test").failed &&
                !missionManager.GetMission("retry_test").accepted,
                "A failed mission should retain its failure state.");
            missionManager.ImportStates(missionManager.ExportStates());
            Assert(missionManager.GetMission("retry_test").initialObjective == "Reach the marker.",
                "Mission export/import must preserve the original objective for retry.");
            Assert(missionManager.RetryMission("retry_test") &&
                missionManager.ActiveMission != null && missionManager.ActiveMission.id == "retry_test",
                "A failed mission should be retryable when prerequisites are complete.");
            Assert(missionManager.ActiveMission.objective == "Reach the marker.",
                "Retrying a mission should reset its objective to the original stage.");
            GameObject missionFailureZone = new GameObject("SelfTest_MissionFailureZone");
            missionFailureZone.AddComponent<BoxCollider>();
            MissionFailureTrigger failureTrigger = missionFailureZone.AddComponent<MissionFailureTrigger>();
            failureTrigger.Configure("retry_test", "Restricted zone entered.");
            SphereCollider actorCollider = host.AddComponent<SphereCollider>();
            typeof(MissionFailureTrigger).GetMethod("OnTriggerEnter", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(failureTrigger, new object[] { actorCollider });
            Assert(missionManager.ActiveMission == null && missionManager.GetMission("retry_test").failed,
                "Entering a configured failure zone should fail only its matching active mission.");
            UnityEngine.Object.DestroyImmediate(missionFailureZone);
            UnityEngine.Object.DestroyImmediate(actorCollider);
            passed += 6;

            passed += 9;

            // Mission graph and save-state sanitisation.
            missionManager.RegisterMission("cycle_a", "Cycle A", "", "", 0);
            missionManager.RegisterMission("cycle_b", "Cycle B", "", "", 0);
            missionManager.SetPrerequisites("cycle_a", "cycle_b");
            missionManager.SetPrerequisites("cycle_b", "cycle_a");
            Assert(missionManager.GetMission("cycle_b").prerequisites.Count == 0,
                "Mission manager must reject prerequisite cycles.");
            Assert(missionManager.GetMission("cycle_a").prerequisites.Count == 1,
                "Rejecting a cycle must preserve the previously valid dependency.");

            missionManager.ImportStates(new List<MissionState>
            {
                null,
                new MissionState { id = " " },
                new MissionState { id = "restore_a", title = "Restore A", accepted = true },
                new MissionState { id = "restore_a", title = "Duplicate", completed = true },
                new MissionState { id = "restore_b", title = "Restore B", accepted = true }
            });
            Assert(missionManager.Missions.Count == 2,
                "Mission import must discard null, blank and duplicate mission records.");
            Assert(missionManager.ActiveMission != null && missionManager.ActiveMission.id == "restore_a",
                "Mission import must recover only the first valid active mission.");
            Assert(!missionManager.GetMission("restore_b").accepted,
                "Mission import must clear additional active mission flags.");
            List<MissionState> exportedMissions = missionManager.ExportStates();
            exportedMissions[0].title = "External mutation";
            Assert(missionManager.GetMission("restore_a").title == "Restore A",
                "Exported mission states must not share mutable mission objects.");

            passed += 6;

            // Vehicle condition and repair inputs remain within safe bounds.
            GameObject damagedVehicleObject = new GameObject("GTAIndia_VehicleDamage_Test");
            damagedVehicleObject.AddComponent<Rigidbody>();
            VehicleDamage vehicleDamage = damagedVehicleObject.AddComponent<VehicleDamage>();
            vehicleDamage.Repair(100000f);
            float repairedHealth = vehicleDamage.Health;
            Assert(repairedHealth <= vehicleDamage.MaxHealth,
                "Vehicle repair must never exceed maximum condition.");
            vehicleDamage.Repair(float.NaN);
            Assert(vehicleDamage.Health == repairedHealth,
                "Non-finite repair amounts must be ignored.");
            UnityEngine.Object.DestroyImmediate(damagedVehicleObject);
            passed += 2;

            // Traffic configuration: phase durations are clamped and phase transitions are deterministic.
            GameObject signalObject = new GameObject("GTAIndia_TrafficSignal_Test");
            TrafficSignal signal = signalObject.AddComponent<TrafficSignal>();
            signal.ConfigureDurations(0f, -2f, 5f);
            Assert(signal.GreenDuration >= 0.1f && signal.YellowDuration >= 0.1f,
                "Traffic signal phases must never have zero or negative duration.");
            signal.SetState(TrafficSignal.SignalState.Red);
            Assert(signal.State == TrafficSignal.SignalState.Red,
                "Traffic signal should accept an explicit phase change.");
            Assert(Mathf.Abs(signal.RemainingSeconds - 5f) < 0.001f,
                "Traffic signal countdown should reset when its phase changes.");
            signal.AdvancePhase();
            Assert(signal.State == TrafficSignal.SignalState.Green,
                "Traffic signal phase order should wrap Red to Green.");
            signal.AdvancePhase();
            Assert(signal.State == TrafficSignal.SignalState.Yellow,
                "Traffic signal phase order should advance Green to Yellow.");
            passed += 5;

            // Traffic routes should discard null waypoints and clamp invalid speed values.
            GameObject trafficObject = new GameObject("GTAIndia_TrafficVehicle_Test");
            trafficObject.AddComponent<Rigidbody>();
            TrafficVehicleAI traffic = trafficObject.AddComponent<TrafficVehicleAI>();
            GameObject waypointObject = new GameObject("GTAIndia_TrafficWaypoint_Test");
            traffic.Configure(new Transform[] { null, waypointObject.transform, null }, 99, -10f);
            Assert(traffic.HasRoute && traffic.WaypointCount == 1,
                "Traffic configuration should filter null route points.");
            Assert(traffic.CurrentSpeed == 0f,
                "Traffic should start from rest after route configuration.");
            traffic.Configure(null, 0, 5f);
            Assert(!traffic.HasRoute && traffic.WaypointCount == 0,
                "Traffic should safely accept an empty route.");
            passed += 3;

            // Intersection reservations must serialize conflicting traffic through a junction.
            GameObject intersectionObject = new GameObject("GTAIndia_Intersection_Test");
            TrafficIntersection intersection = intersectionObject.AddComponent<TrafficIntersection>();
            GameObject firstTrafficObject = new GameObject("GTAIndia_Intersection_Car_A");
            GameObject secondTrafficObject = new GameObject("GTAIndia_Intersection_Car_B");
            TrafficVehicleAI firstTraffic = firstTrafficObject.AddComponent<TrafficVehicleAI>();
            TrafficVehicleAI secondTraffic = secondTrafficObject.AddComponent<TrafficVehicleAI>();
            Assert(intersection.TryReserve(firstTraffic), "The first vehicle should reserve an empty intersection.");
            Assert(intersection.OwnsReservation(firstTraffic), "The first vehicle must be recognised as the reservation owner.");
            Assert(!intersection.TryReserve(secondTraffic), "A conflicting second vehicle must wait.");
            Assert(!intersection.OwnsReservation(secondTraffic), "A queued vehicle must not be treated as the reservation owner.");
            intersection.Release(firstTraffic);
            Assert(intersection.TryReserve(secondTraffic), "The queued vehicle should receive the junction after release.");
            Assert(intersection.OwnsReservation(secondTraffic), "The queued vehicle must own the reservation after hand-off.");
            UnityEngine.Object.DestroyImmediate(firstTrafficObject);
            UnityEngine.Object.DestroyImmediate(secondTrafficObject);
            UnityEngine.Object.DestroyImmediate(intersectionObject);
            passed += 6;

            // Job board acceptance, one-time payout and cooldown state.
            PlayerPrefs.DeleteKey("GTAIndia_Jobs_v1");
            PlayerPrefs.DeleteKey("GTAIndia_Jobs_v2");
            JobManager jobManager = host.AddComponent<JobManager>();
            int cashBeforeJob = wallet.Cash;
            Assert(jobManager.CanAccept("courier_dal"), "Starter courier contract should be available.");
            Assert(jobManager.Accept("courier_dal"), "Available job should be accepted.");
            Assert(jobManager.GetRemainingSeconds("courier_dal") > 0f &&
                jobManager.GetRemainingSeconds("courier_dal") <= 720f,
                "An accepted contract should expose a live deadline countdown.");
            Assert(!jobManager.CanAccept("courier_dal"), "An active job must not be accepted twice.");
            Assert(jobManager.Complete("courier_dal"), "An active job should complete successfully.");
            Assert(wallet.Cash == cashBeforeJob + 300, "Completing a job should pay its configured reward.");
            Assert(jobManager.PlayerReputation == 1, "Completing the courier job should award reputation.");
            Assert(jobManager.GetRemainingSeconds("courier_dal") == 0f,
                "A completed contract should no longer expose an active countdown.");
            Assert(!jobManager.CanAccept("courier_dal"), "A completed contract must respect its cooldown.");
            Assert(!jobManager.CanAccept("driver_hire"), "A reputation-locked job must remain unavailable.");
            Assert(!jobManager.Complete("courier_dal"), "A completed job must never pay twice.");
            passed += 11;
            Assert(jobManager.Accept("market_runner"), "A second available contract should be accepted after completion.");
            JobRecord timedRecord = jobManager.GetRecord("market_runner");
            timedRecord.acceptedUtcTicks = DateTime.UtcNow.Subtract(TimeSpan.FromHours(1)).Ticks;
            typeof(JobManager).GetMethod("ExpireOverdueJobs", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(jobManager, null);
            Assert(timedRecord.status == JobStatus.Failed,
                "An overdue active contract must automatically fail.");
            Assert(!jobManager.Complete("market_runner"),
                "A failed contract must not pay a completion reward.");
            passed += 3;
            PlayerPrefs.DeleteKey("GTAIndia_Jobs_v1");

            // Pedestrian crossing gates must follow the vehicle signal.
            GameObject crossingSignalObject = new GameObject("SelfTest_CrossingSignal");
            TrafficSignal crossingSignal = crossingSignalObject.AddComponent<TrafficSignal>();
            GameObject crossingObject = new GameObject("SelfTest_PedestrianCrossing");
            PedestrianCrossing crossing = crossingObject.AddComponent<PedestrianCrossing>();
            crossing.Configure(crossingSignal, 5f);
            crossingSignal.SetState(TrafficSignal.SignalState.Green);
            Assert(crossing.ShouldWait(Vector3.zero), "Pedestrians must wait while vehicles have a green signal.");
            crossingSignal.SetState(TrafficSignal.SignalState.Red);
            Assert(!crossing.ShouldWait(Vector3.zero), "Pedestrians may cross while the vehicle signal is red.");
            UnityEngine.Object.DestroyImmediate(crossingObject);
            UnityEngine.Object.DestroyImmediate(crossingSignalObject);
            passed += 2;

            // Business ownership, hourly revenue accrual and collection.
            PlayerPrefs.DeleteKey("GTAIndia_Businesses_v1");
            wallet.SetCash(10000);
            BusinessManager businessManager = host.AddComponent<BusinessManager>();
            Assert(businessManager.Purchase("kahwa_stall"), "A business should be purchasable when the wallet covers its price.");
            Assert(businessManager.IsOwned("kahwa_stall"), "A successful purchase must persist ownership in runtime state.");
            Assert(!businessManager.Purchase("kahwa_stall"), "An already-owned business must not be purchased twice.");
            FieldInfo businessRecordsField = typeof(BusinessManager).GetField("records",
                BindingFlags.Instance | BindingFlags.NonPublic);
            List<OwnedBusinessRecord> businessRecords =
                (List<OwnedBusinessRecord>)businessRecordsField.GetValue(businessManager);
            OwnedBusinessRecord kahwaRecord = businessRecords.Find(x => x.id == "kahwa_stall");
            kahwaRecord.lastAccrualUtcTicks = DateTime.UtcNow.Subtract(TimeSpan.FromHours(1)).Ticks;
            Assert(businessManager.GetStoredIncome("kahwa_stall") == 90,
                "One elapsed hour should accrue the configured business income.");
            Assert(businessManager.Collect("kahwa_stall") == 90,
                "Collecting business revenue should return the stored amount.");
            Assert(wallet.Cash == 5590, "Business purchase and revenue collection must update wallet cash correctly.");
            passed += 6;
            PlayerPrefs.DeleteKey("GTAIndia_Businesses_v1");

            // Pedestrian route configuration filters missing waypoints and accepts an empty route.
            GameObject pedestrianObject = new GameObject("GTAIndia_Pedestrian_Test");
            PedestrianWalker pedestrian = pedestrianObject.AddComponent<PedestrianWalker>();
            pedestrian.Configure(new Transform[] { null, waypointObject.transform, null }, 50);
            Assert(pedestrian.HasRoute && pedestrian.WaypointCount == 1,
                "Pedestrian route configuration should filter null waypoints.");
            pedestrian.Configure(null, 0);
            Assert(!pedestrian.HasRoute && pedestrian.WaypointCount == 0,
                "Pedestrian route configuration should safely accept an empty route.");
            UnityEngine.Object.DestroyImmediate(pedestrianObject);
            passed += 2;

            UnityEngine.Object.DestroyImmediate(signalObject);
            UnityEngine.Object.DestroyImmediate(trafficObject);
            UnityEngine.Object.DestroyImmediate(waypointObject);

            // Integration: verify save/load restores player, wallet and inventory.
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BackupKey);
            PlayerPrefs.DeleteKey(LegacyKey);

            SaveSystem saveSystem = host.AddComponent<SaveSystem>();
            Transform player = playerObject.transform;
            saveSystem.Configure(player);
            player.SetPositionAndRotation(new Vector3(12f, 3f, -8f), Quaternion.Euler(0f, 45f, 0f));
            wallet.SetCash(1234);
            inventory.ReplaceContents(new List<InventoryEntry>
            {
                new InventoryEntry { itemId = "parcel", quantity = 7 }
            });
            saveSystem.Save();

            player.position = new Vector3(99f, 99f, 99f);
            wallet.SetCash(5);
            inventory.ReplaceContents(null);
            jobManager.ImportRecords(new List<JobRecord>(), 0);
            businessManager.ImportRecords(new List<OwnedBusinessRecord>());
            Assert(saveSystem.Load(), "A newly written save should load.");
            Assert(Vector3.Distance(player.position, new Vector3(12f, 3f, -8f)) < 0.001f,
                "Save/load must restore player position.");
            Assert(wallet.Cash == 1234, "Save/load must restore wallet cash.");
            Assert(inventory.Count("parcel") == 7, "Save/load must restore inventory.");
            Assert(jobManager.PlayerReputation == 1, "Unified save must restore job reputation.");
            Assert(jobManager.GetRecord("courier_dal") != null && jobManager.GetRecord("courier_dal").status == JobStatus.Completed,
                "Unified save must restore completed job records.");
            Assert(businessManager.IsOwned("kahwa_stall"), "Unified save must restore business ownership.");
            passed += 7;

            // A second save should retain the first valid save as backup.
            wallet.SetCash(2222);
            inventory.Add("new_item", 1);
            saveSystem.Save();
            PlayerPrefs.SetString(SaveKey, "corrupted-json");
            PlayerPrefs.Save();
            Assert(saveSystem.Load(), "A corrupted primary save should fall back to the backup.");
            Assert(wallet.Cash == 1234, "Backup recovery should restore the last known-good wallet.");
            Assert(inventory.Count("parcel") == 7 && inventory.Count("new_item") == 0,
                "Backup recovery should restore the complete previous inventory.");
            passed += 3;

            PlayerPrefs.SetString(SaveKey, "not-json");
            PlayerPrefs.SetString(BackupKey, "also-not-json");
            PlayerPrefs.Save();
            wallet.SetCash(777);
            Assert(!saveSystem.Load(), "Load should fail cleanly when primary and backup are both corrupt.");
            Assert(wallet.Cash == 777, "Failed load must not mutate live game state.");
            passed += 2;

            // A v3-format payload has no schema field in the original game; schemaVersion 0
            // represents that legacy shape and must remain readable.
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BackupKey);
            GameSaveData legacy = new GameSaveData
            {
                schemaVersion = 0,
                x = 4f, y = 1f, z = 6f,
                rotX = 0f, rotY = 0f, rotZ = 0f, rotW = 1f,
                cash = 321,
                health = 80f,
                timeOfDay = 0.5f,
                inventory = new List<InventoryEntry>
                {
                    new InventoryEntry { itemId = "legacy_item", quantity = 2 }
                },
                missions = new List<MissionState>()
            };
            PlayerPrefs.SetString(LegacyKey, JsonUtility.ToJson(legacy));
            PlayerPrefs.Save();
            Assert(saveSystem.Load(), "Legacy v3 save data should still load.");
            Assert(wallet.Cash == 321 && inventory.Count("legacy_item") == 2,
                "Legacy save migration should preserve wallet and inventory.");
            passed += 2;

            // Schema v4 migration into the unified schema v5 save format.
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BackupKey);
            GameSaveData versionFour = new GameSaveData
            {
                schemaVersion = 4,
                saveSignature = "GTAINDIA_SAVE_V4",
                x = 7f, y = 2f, z = 9f,
                rotX = 0f, rotY = 0f, rotZ = 0f, rotW = 1f,
                cash = 654,
                health = 90f,
                timeOfDay = 0.4f,
                inventory = new List<InventoryEntry>(),
                missions = new List<MissionState>()
            };
            PlayerPrefs.SetString("GTAIndia_Save_v4", JsonUtility.ToJson(versionFour));
            PlayerPrefs.Save();
            Assert(saveSystem.Load(), "A valid schema-v4 save should migrate and load.");
            Assert(wallet.Cash == 654 && Mathf.Abs(player.position.x - 7f) < 0.001f,
                "Schema-v4 migration should preserve player position and cash.");
            passed += 2;

            // A damaged v4 primary must still recover its v4 backup.
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BackupKey);
            versionFour.x = 17f;
            versionFour.cash = 987;
            PlayerPrefs.SetString("GTAIndia_Save_v4", "corrupted-v4-primary");
            PlayerPrefs.SetString("GTAIndia_Save_v4_Backup", JsonUtility.ToJson(versionFour));
            PlayerPrefs.Save();
            Assert(saveSystem.Load(), "A valid schema-v4 backup should load when its primary is corrupt.");
            Assert(wallet.Cash == 987 && Mathf.Abs(player.position.x - 17f) < 0.001f,
                "Schema-v4 backup recovery should preserve its saved position and cash.");
            passed += 2;

            Debug.Log("[GTA-INDIA] Economy/save self-tests passed: " + passed + " assertions.");
            EditorUtility.DisplayDialog("GTA-INDIA Self-Tests", "Passed " + passed +
                " economy and save assertions. Run this after opening the project in Unity.", "OK");
        }
        catch (Exception exception)
        {
            Debug.LogError("[GTA-INDIA] Economy/save self-test failed: " + exception);
            EditorUtility.DisplayDialog("GTA-INDIA Self-Tests Failed", exception.Message, "OK");
            throw;
        }
        finally
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.DeleteKey(BackupKey);
            PlayerPrefs.DeleteKey(LegacyKey);
            PlayerPrefs.DeleteKey("GTAIndia_Jobs_v1");
            PlayerPrefs.DeleteKey("GTAIndia_Jobs_v2");
            PlayerPrefs.DeleteKey("GTAIndia_Businesses_v1");
            PlayerPrefs.DeleteKey("GTAIndia_Save_v5");
            PlayerPrefs.DeleteKey("GTAIndia_Save_v5_Backup");
            PlayerPrefs.DeleteKey("GTAIndia_Save_v4");
            PlayerPrefs.DeleteKey("GTAIndia_Save_v4_Backup");
            PlayerPrefs.DeleteKey("GTAIndia_Save_v3");
            PlayerPrefs.Save();
            UnityEngine.Object.DestroyImmediate(playerObject);
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
#endif
