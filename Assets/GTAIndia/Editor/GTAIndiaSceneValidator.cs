#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using GTAIndia.City;
using GTAIndia.Gameplay;
using GTAIndia.Interaction;
using GTAIndia.World;
using GTAIndia.Core;
using GTAIndia.Player;
using GTAIndia.Vehicles;
using GTAIndia.UI;
using GTAIndia.Animation;

public static class GTAIndiaSceneValidator
{
    [MenuItem("Tools/GTA India/Validate Current Scene")]
    public static void Validate()
    {
        var issues = new List<string>();
        if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset))
            issues.Add("The project is not configured with an active Universal Render Pipeline asset. Run the greybox generator first.");
        int cameraCount = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int wheelCount = Object.FindObjectsByType<WheelCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int pedestrianCount = Object.FindObjectsByType<PedestrianWalker>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int pedestrianAnimatorCount = Object.FindObjectsByType<PedestrianProceduralAnimator>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int trafficCount = Object.FindObjectsByType<TrafficVehicleAI>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int shopCount = Object.FindObjectsByType<ShopCounter>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int doorCount = Object.FindObjectsByType<BuildingDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int signalCount = Object.FindObjectsByType<TrafficSignal>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int intersectionCount = Object.FindObjectsByType<TrafficIntersection>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int crossingCount = Object.FindObjectsByType<PedestrianCrossing>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int distanceLodCount = Object.FindObjectsByType<WorldDistanceLod>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int jobBoardCount = Object.FindObjectsByType<JobBoardInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int jobTriggerCount = Object.FindObjectsByType<JobCompletionTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int jobMarkerCount = Object.FindObjectsByType<JobDestinationMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int businessCount = Object.FindObjectsByType<BusinessInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int missionNpcCount = Object.FindObjectsByType<NPCDialogue>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int pickupCount = Object.FindObjectsByType<ParcelPickup>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int objectiveTriggerCount = Object.FindObjectsByType<MissionObjectiveTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int missionFailureCount = Object.FindObjectsByType<MissionFailureTrigger>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        if (cameraCount != 1) issues.Add("Expected exactly one Camera; found " + cameraCount + ".");
        if (Object.FindFirstObjectByType<PlayerMotor>() == null) issues.Add("No PlayerMotor found.");
        if (Object.FindFirstObjectByType<GameSession>() == null) issues.Add("No GameSession found.");
        if (wheelCount < 4) issues.Add("Expected at least four WheelColliders; found " + wheelCount + ".");
        if (pedestrianCount == 0) issues.Add("No PedestrianWalker agents found.");
        if (trafficCount < 8) issues.Add("Expected eight traffic agents across Boulevard and Old City; found " + trafficCount + ".");
        if (shopCount < 5) issues.Add("Expected at least five interactive shops; found " + shopCount + ".");
        if (doorCount < 6) issues.Add("Expected at least six enter/exit doors; found " + doorCount + ".");
        if (signalCount < 2) issues.Add("Expected two traffic signals; found " + signalCount + ".");
        if (intersectionCount < 2) issues.Add("Expected two traffic intersection controllers; found " + intersectionCount + ".");
        if (crossingCount < 2) issues.Add("Expected two signal-aware pedestrian crossings; found " + crossingCount + ".");
        if (distanceLodCount < pedestrianCount + trafficCount) issues.Add("Every ambient pedestrian and traffic vehicle must have distance LOD; found " + distanceLodCount + " for " + (pedestrianCount + trafficCount) + " agents.");
        if (jobBoardCount < 1) issues.Add("No interactive job board found.");
        if (jobTriggerCount < 5) issues.Add("Expected five job contract destinations; found " + jobTriggerCount + ".");
        if (jobMarkerCount < 5) issues.Add("Expected five active-contract destination markers; found " + jobMarkerCount + ".");
        if (businessCount < 4) issues.Add("Expected four purchasable business locations; found " + businessCount + ".");
        if (missionNpcCount < 2) issues.Add("Expected at least two mission-giver NPCs; found " + missionNpcCount + ".");
        if (pickupCount < 3) issues.Add("Expected at least three mission pickup objects; found " + pickupCount + ".");
        if (objectiveTriggerCount < 4) issues.Add("Expected four mission stage/destination triggers; found " + objectiveTriggerCount + ".");
        if (missionFailureCount < 1) issues.Add("Expected at least one mission failure zone; found none.");
        if (pedestrianCount < 20) issues.Add("Expected twenty pedestrian agents including signal-crossing routes; found " + pedestrianCount + ".");
        if (pedestrianAnimatorCount < pedestrianCount) issues.Add("Every pedestrian must have a procedural walk-cycle animator; found " + pedestrianAnimatorCount + " for " + pedestrianCount + " agents.");
        if (Object.FindFirstObjectByType<PlayerInteractor>() == null) issues.Add("No PlayerInteractor found.");
        if (Object.FindFirstObjectByType<DialogueUI>() == null) issues.Add("No DialogueUI found.");
        if (Object.FindFirstObjectByType<MissionManager>() == null) issues.Add("No MissionManager found.");
        if (Object.FindFirstObjectByType<Wallet>() == null) issues.Add("No Wallet found.");
        if (Object.FindFirstObjectByType<JobManager>() == null) issues.Add("No JobManager found.");
        if (Object.FindFirstObjectByType<BusinessManager>() == null) issues.Add("No BusinessManager found.");
        WorldCellStreamer streamer = Object.FindFirstObjectByType<WorldCellStreamer>();
        if (streamer == null) issues.Add("No WorldCellStreamer found.");
        else
        {
            if (streamer.ConfiguredCellCount < 5) issues.Add("Expected five configured district cells; found " + streamer.ConfiguredCellCount + ".");
            if (!streamer.AllCellsAvailableInBuild) issues.Add("One or more district cell scenes are missing from Build Settings.");
        }
        if (Object.FindFirstObjectByType<Inventory>() == null) issues.Add("No Inventory found.");
        if (Object.FindFirstObjectByType<SaveSystem>() == null) issues.Add("No SaveSystem found.");
        if (Object.FindFirstObjectByType<TrafficSignal>() == null) issues.Add("No TrafficSignal found.");
        if (Object.FindFirstObjectByType<NPCDialogue>() == null) issues.Add("No NPCDialogue found.");
        if (Object.FindFirstObjectByType<ShopCounter>() == null) issues.Add("No ShopCounter found.");
        if (Object.FindFirstObjectByType<BuildingDoor>() == null) issues.Add("No BuildingDoor found.");
        if (Object.FindFirstObjectByType<MissionObjectiveTrigger>() == null) issues.Add("No MissionObjectiveTrigger found.");
        if (Object.FindFirstObjectByType<ParcelPickup>() == null) issues.Add("No ParcelPickup found.");
        if (Object.FindFirstObjectByType<PoliceResponseAI>() == null) issues.Add("No PoliceResponseAI found.");
        if (Object.FindFirstObjectByType<PlayerHealth>() == null) issues.Add("No PlayerHealth found.");
        if (Object.FindFirstObjectByType<CheckpointSystem>() == null) issues.Add("No CheckpointSystem found.");
        if (Object.FindFirstObjectByType<CheckpointTrigger>() == null) issues.Add("No CheckpointTrigger found.");
        if (Object.FindFirstObjectByType<TimeOfDayController>() == null) issues.Add("No TimeOfDayController found.");
        if (Object.FindFirstObjectByType<WeatherController>() == null) issues.Add("No WeatherController found.");
        if (Object.FindFirstObjectByType<GameHUD>() == null) issues.Add("No GameHUD found.");
        if (Object.FindFirstObjectByType<MissionJournal>() == null) issues.Add("No MissionJournal found.");
        if (Object.FindFirstObjectByType<PauseMenu>() == null) issues.Add("No PauseMenu found.");
        if (Object.FindFirstObjectByType<VehicleController>() == null) issues.Add("No VehicleController found.");
        ValidateVehicleSetup(issues);
        ValidateTrafficRoutes(issues);
        ValidatePedestrianRoutes(issues);
        if (Object.FindFirstObjectByType<VehicleDamage>() == null) issues.Add("No VehicleDamage found.");
        if (Object.FindFirstObjectByType<VehicleRepairShop>() == null) issues.Add("No VehicleRepairShop found.");
        if (Object.FindFirstObjectByType<WantedLevelTrigger>() == null) issues.Add("No WantedLevelTrigger found.");

        var session = Object.FindFirstObjectByType<GameSession>();
        if (session != null)
        {
            var serialized = new SerializedObject(session);
            CheckReference(serialized, "playerRoot", "GameSession.playerRoot", issues);
            CheckReference(serialized, "playerMotor", "GameSession.playerMotor", issues);
            CheckReference(serialized, "thirdPersonCamera", "GameSession.thirdPersonCamera", issues);
            CheckReference(serialized, "mainCamera", "GameSession.mainCamera", issues);
        }

        string scenePath = SceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath))
            issues.Add("The active scene has not been saved yet.");

        if (issues.Count == 0)
        {
            Debug.Log("[GTA-INDIA] Scene validation passed. Cameras: " + cameraCount +
                      ", WheelColliders: " + wheelCount + ", pedestrians: " + pedestrianCount +
                      ", pedestrian animators: " + pedestrianAnimatorCount + ", traffic agents: " + trafficCount + ", intersections: " + intersectionCount + ", crossings: " + crossingCount + ", distance LOD: " + distanceLodCount + ", job boards: " + jobBoardCount + ", job markers: " + jobMarkerCount + ", shops: " + shopCount + ", businesses: " + businessCount + ", world cells: " + (streamer != null ? streamer.ConfiguredCellCount : 0) + ", doors: " + doorCount + ", mission givers: " + missionNpcCount + ", pickups: " + pickupCount + ".");
        }
        else
        {
            Debug.LogError("[GTA-INDIA] Scene validation found " + issues.Count + " issue(s):\n- " +
                           string.Join("\n- ", issues));
        }
    }


    private static void ValidateVehicleSetup(List<string> issues)
    {
        VehicleController[] vehicles = Object.FindObjectsByType<VehicleController>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (VehicleController vehicle in vehicles)
        {
            SerializedObject serialized = new SerializedObject(vehicle);
            string[] wheelFields = { "frontLeft", "frontRight", "rearLeft", "rearRight" };

            foreach (string field in wheelFields)
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null || property.objectReferenceValue == null)
                {
                    issues.Add(vehicle.name + ": VehicleController." + field + " is not assigned.");
                    continue;
                }

                WheelCollider wheel = property.objectReferenceValue as WheelCollider;
                if (wheel != null)
                {
                    if (wheel.radius <= 0f)
                        issues.Add(vehicle.name + ": " + field + " has a non-positive wheel radius.");
                    if (wheel.suspensionDistance <= 0f)
                        issues.Add(vehicle.name + ": " + field + " has a non-positive suspension distance.");
                }
            }

            Rigidbody body = vehicle.GetComponent<Rigidbody>();
            if (body == null)
                issues.Add(vehicle.name + ": VehicleController requires a Rigidbody.");
            else if (body.mass <= 0f)
                issues.Add(vehicle.name + ": vehicle Rigidbody mass must be positive.");
        }
    }

    private static void ValidateTrafficRoutes(List<string> issues)
    {
        TrafficVehicleAI[] trafficVehicles = Object.FindObjectsByType<TrafficVehicleAI>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (TrafficVehicleAI traffic in trafficVehicles)
        {
            SerializedObject serialized = new SerializedObject(traffic);
            SerializedProperty route = serialized.FindProperty("waypoints");
            if (route == null || !route.isArray || route.arraySize == 0)
            {
                issues.Add(traffic.name + ": traffic route has no waypoints.");
                continue;
            }

            for (int i = 0; i < route.arraySize; i++)
            {
                if (route.GetArrayElementAtIndex(i).objectReferenceValue == null)
                    issues.Add(traffic.name + ": traffic route contains a missing waypoint at index " + i + ".");
            }
        }
    }

    private static void ValidatePedestrianRoutes(List<string> issues)
    {
        PedestrianWalker[] pedestrians = Object.FindObjectsByType<PedestrianWalker>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (PedestrianWalker pedestrian in pedestrians)
        {
            SerializedObject serialized = new SerializedObject(pedestrian);
            SerializedProperty route = serialized.FindProperty("waypoints");
            if (route == null || !route.isArray || route.arraySize == 0)
            {
                issues.Add(pedestrian.name + ": pedestrian route has no waypoints.");
                continue;
            }

            for (int i = 0; i < route.arraySize; i++)
            {
                if (route.GetArrayElementAtIndex(i).objectReferenceValue == null)
                    issues.Add(pedestrian.name + ": pedestrian route contains a missing waypoint at index " + i + ".");
            }
        }
    }

    private static void CheckReference(SerializedObject serialized, string propertyName, string label, List<string> issues)
    {
        var property = serialized.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null)
            issues.Add(label + " is not assigned.");
    }
}
#endif
