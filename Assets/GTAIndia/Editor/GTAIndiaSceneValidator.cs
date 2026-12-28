#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using GTAIndia.City;
using GTAIndia.Core;
using GTAIndia.Player;
using GTAIndia.Vehicles;

public static class GTAIndiaSceneValidator
{
    [MenuItem("Tools/GTA India/Validate Current Scene")]
    public static void Validate()
    {
        var issues = new List<string>();
        int cameraCount = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int wheelCount = Object.FindObjectsByType<WheelCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int pedestrianCount = Object.FindObjectsByType<PedestrianWalker>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
        int trafficCount = Object.FindObjectsByType<TrafficVehicleAI>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        if (cameraCount != 1) issues.Add("Expected exactly one Camera; found " + cameraCount + ".");
        if (Object.FindFirstObjectByType<PlayerMotor>() == null) issues.Add("No PlayerMotor found.");
        if (Object.FindFirstObjectByType<GameSession>() == null) issues.Add("No GameSession found.");
        if (wheelCount < 4) issues.Add("Expected at least four WheelColliders; found " + wheelCount + ".");
        if (pedestrianCount == 0) issues.Add("No PedestrianWalker agents found.");
        if (trafficCount == 0) issues.Add("No TrafficVehicleAI agents found.");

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
                      ", traffic agents: " + trafficCount + ".");
        }
        else
        {
            Debug.LogError("[GTA-INDIA] Scene validation found " + issues.Count + " issue(s):\n- " +
                           string.Join("\n- ", issues));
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
