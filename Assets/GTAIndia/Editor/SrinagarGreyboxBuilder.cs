#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.IO;
using System.Collections.Generic;
using GTAIndia.Player;
using GTAIndia.CameraSystem;
using GTAIndia.Core;
using GTAIndia.Vehicles;
using GTAIndia.City;
using GTAIndia.Interaction;
using GTAIndia.Gameplay;
using GTAIndia.World;
using GTAIndia.UI;
using GTAIndia.Animation;

/// <summary>
/// Creates a lightweight, original Srinagar-inspired greybox for gameplay prototyping.
/// All geometry is procedural placeholder geometry, not a surveyed or exact city map.
/// </summary>
public static class SrinagarGreyboxBuilder
{
    private const string Root = "Assets/GTAIndia";
    private const string SceneFolder = Root + "/Scenes";
    private const string ScenePath = SceneFolder + "/Srinagar_Greybox.unity";

    [MenuItem("Tools/GTA India/Generate Srinagar Greybox")]
    public static void Generate()
    {
        EnsureFolder(Root, "Scenes");
        EnsureUrpSetup();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var world = new GameObject("SRINAGAR_GREYBOX");
        var audioManager = world.AddComponent<WorldAudioManager>();
        var ambienceObject = new GameObject("World_Ambience_AudioSource");
        ambienceObject.transform.SetParent(world.transform);
        var ambienceSource = ambienceObject.AddComponent<AudioSource>();
        ambienceSource.playOnAwake = false;
        ambienceSource.loop = true;
        ambienceSource.spatialBlend = 0f;
        var musicObject = new GameObject("World_Music_AudioSource");
        musicObject.transform.SetParent(world.transform);
        var musicSource = musicObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        audioManager.Configure(ambienceSource, musicSource);
        var ground = MakeMaterial("Ground", new Color(0.34f, 0.39f, 0.31f));
        var asphalt = MakeMaterial("Road_Asphalt", new Color(0.16f, 0.17f, 0.18f));
        var concrete = MakeMaterial("Promenade_Stone", new Color(0.58f, 0.55f, 0.48f));
        var water = MakeMaterial("Dal_Lake_Water", new Color(0.12f, 0.32f, 0.37f));
        var buildingA = MakeMaterial("Building_Warm_Plaster", new Color(0.67f, 0.56f, 0.43f));
        var buildingB = MakeMaterial("Building_Cool_Plaster", new Color(0.49f, 0.57f, 0.58f));
        var roof = MakeMaterial("Roof_Dark", new Color(0.20f, 0.23f, 0.24f));
        var marking = MakeMaterial("Road_Marking", new Color(0.82f, 0.79f, 0.67f));
        var chinarBark = MakeMaterial("Chinar_Bark", new Color(0.24f, 0.13f, 0.08f));
        var chinarLeaves = MakeMaterial("Chinar_Leaves", new Color(0.58f, 0.24f, 0.12f));
        var shikaraWood = MakeMaterial("Shikara_Wood", new Color(0.32f, 0.16f, 0.09f));

        // Compact blockout: lake to the north, promenade, Boulevard-style road,
        // and a simple street/building grid inland.
        Cube("Terrain_Base", new Vector3(0f, -0.7f, 0f), new Vector3(360f, 1f, 300f), ground, world.transform);
        Cube("DAL_LAKE", new Vector3(0f, -0.05f, 82f), new Vector3(360f, 0.25f, 76f), water, world.transform);
        Cube("WATERFRONT_PROMENADE", new Vector3(0f, 0.12f, 39f), new Vector3(360f, 0.5f, 7f), concrete, world.transform);
        Cube("BOULEVARD_ROAD", new Vector3(0f, 0.05f, 27f), new Vector3(360f, 0.35f, 13f), asphalt, world.transform);
        Cube("INLAND_MAIN_ROAD", new Vector3(0f, 0.05f, -8f), new Vector3(360f, 0.35f, 10f), asphalt, world.transform);
        Cube("CONNECTOR_ROAD_WEST", new Vector3(-82f, 0.05f, 9f), new Vector3(9f, 0.35f, 39f), asphalt, world.transform);
        Cube("CONNECTOR_ROAD_CENTRE", new Vector3(8f, 0.05f, 9f), new Vector3(9f, 0.35f, 39f), asphalt, world.transform);
        Cube("CONNECTOR_ROAD_EAST", new Vector3(92f, 0.05f, 9f), new Vector3(9f, 0.35f, 39f), asphalt, world.transform);
        Cube("CONNECTOR_ROAD_FAR_WEST", new Vector3(-145f, 0.05f, 9f), new Vector3(9f, 0.35f, 39f), asphalt, world.transform);
        Cube("CONNECTOR_ROAD_FAR_EAST", new Vector3(145f, 0.05f, 9f), new Vector3(9f, 0.35f, 39f), asphalt, world.transform);
        Cube("OLD_CITY_CROSSROAD", new Vector3(0f, 0.05f, -70f), new Vector3(360f, 0.35f, 10f), asphalt, world.transform);
        Cube("SOUTH_RESIDENTIAL_ROAD", new Vector3(0f, 0.05f, -112f), new Vector3(360f, 0.35f, 9f), asphalt, world.transform);
        Cube("OLD_CITY_CONNECTOR_WEST", new Vector3(-95f, 0.05f, -90f), new Vector3(9f, 0.35f, 50f), asphalt, world.transform);
        Cube("OLD_CITY_CONNECTOR_CENTRE", new Vector3(35f, 0.05f, -90f), new Vector3(9f, 0.35f, 50f), asphalt, world.transform);
        Cube("OLD_CITY_CONNECTOR_EAST", new Vector3(145f, 0.05f, -90f), new Vector3(9f, 0.35f, 50f), asphalt, world.transform);
        Cube("EAST_DISTRICT_CONNECTOR", new Vector3(145f, 0.05f, -37.5f), new Vector3(9f, 0.35f, 55f), asphalt, world.transform);
        Cube("SOUTH_GARDEN_CONNECTOR", new Vector3(80f, 0.05f, -130f), new Vector3(9f, 0.35f, 36f), asphalt, world.transform);
        Cube("DEPOT_ACCESS_ROAD", new Vector3(-145f, 0.05f, -130f), new Vector3(9f, 0.35f, 36f), asphalt, world.transform);

        for (int x = -170; x <= 170; x += 20)
            Cube("Boulevard_Dashed_Marking", new Vector3(x, 0.245f, 27f), new Vector3(7f, 0.04f, 0.18f), marking, world.transform);

        // Lane-edge guides and pedestrian crossing blockout markings.
        Cube("Boulevard_North_Edge_Line", new Vector3(0f, 0.245f, 20.7f), new Vector3(350f, 0.04f, 0.16f), marking, world.transform);
        Cube("Boulevard_South_Edge_Line", new Vector3(0f, 0.245f, 33.3f), new Vector3(350f, 0.04f, 0.16f), marking, world.transform);
        foreach (float crossX in new float[] { -82f, 8f, 92f })
        {
            for (int stripe = -3; stripe <= 3; stripe++)
                Cube("Boulevard_Crosswalk_Stripe", new Vector3(crossX + stripe * 1.25f, 0.27f, 27f),
                    new Vector3(0.65f, 0.05f, 7.5f), marking, world.transform);
        }

        // Old City's crossroad receives its own two-lane markings and zebra crossing.
        for (int x = -170; x <= 170; x += 20)
            Cube("OldCity_Dashed_Lane_Marking", new Vector3(x, 0.245f, -70f),
                new Vector3(7f, 0.04f, 0.18f), marking, world.transform);
        Cube("OldCity_North_Edge_Line", new Vector3(0f, 0.245f, -65f),
            new Vector3(350f, 0.04f, 0.16f), marking, world.transform);
        Cube("OldCity_South_Edge_Line", new Vector3(0f, 0.245f, -75f),
            new Vector3(350f, 0.04f, 0.16f), marking, world.transform);
        for (int stripe = -3; stripe <= 3; stripe++)
            Cube("OldCity_Crosswalk_Stripe", new Vector3(-95f, 0.27f, -70f + stripe * 1.25f),
                new Vector3(7.5f, 0.05f, 0.65f), marking, world.transform);

        // Promenade edge markers and simple jetty/pier placeholders.
        for (int x = -172; x <= 172; x += 16)
            Cube("Promenade_Lamp_Post", new Vector3(x, 2.2f, 35.5f), new Vector3(0.22f, 4.4f, 0.22f), roof, world.transform);
        for (int x = -120; x <= 120; x += 40)
            Cube("Lake_Jetty", new Vector3(x, 0.05f, 53f), new Vector3(4f, 0.35f, 22f), concrete, world.transform);

        // Recognisable lake craft silhouettes in the Dal waterfront cell.
        CreateShikara(world.transform, "Dal_Shikara_West", new Vector3(-90f, 0.15f, 78f), shikaraWood);
        CreateShikara(world.transform, "Dal_Shikara_Centre", new Vector3(0f, 0.15f, 93f), shikaraWood);
        CreateShikara(world.transform, "Dal_Shikara_East", new Vector3(92f, 0.15f, 75f), shikaraWood);

        // Inland blocks with varied heights and simple pitched-roof silhouettes.
        int index = 0;
        for (int z = -25; z >= -125; z -= 20)
        {
            for (int x = -160; x <= 160; x += 24)
            {
                if (Mathf.Abs(x) < 20 && z > -55) continue; // keep a central route open
                if (z == -65 || z == -105 || z == -125) continue; // preserve cross streets and the southern garden
                if (z == -85 && x > 40f && x < 100f) continue; // reserve the residential courtyard
                if (Mathf.Abs(x + 95f) < 16f || Mathf.Abs(x - 35f) < 16f) continue; // keep connector roads clear
                if (x < -100f && z < -75f && z > -110f) continue; // reserve the Old City bazaar court
                if (x > 130f && z > -105f && z < -75f) continue; // reserve the vehicle workshop yard
                if (Mathf.Abs(x - 145f) < 16f && z > -65f && z < -10f) continue; // keep east connector clear
                float width = 11f + (index % 3) * 2f;
                float depth = 10f + (index % 2) * 3f;
                float height = 7f + (index % 5) * 1.8f;
                var mat = (index % 2 == 0) ? buildingA : buildingB;
                Vector3 pos = new Vector3(x, height * 0.5f, z);
                Cube("Kashmiri_Street_Building_" + index, pos, new Vector3(width, height, depth), mat, world.transform);
                Cube("Roof_Block_" + index, new Vector3(x, height + 0.55f, z), new Vector3(width + 0.8f, 1.1f, depth + 0.8f), roof, world.transform);
                index++;
            }
        }

        // A few open courtyards / market pads as readable gameplay landmarks.
        Cube("MARKET_SQUARE_BLOCKOUT", new Vector3(-48f, 0.03f, -18f), new Vector3(25f, 0.2f, 15f), concrete, world.transform);
        Cube("RESIDENTIAL_COURTYARD_BLOCKOUT", new Vector3(70f, 0.03f, -90f), new Vector3(22f, 0.2f, 18f), concrete, world.transform);
        Cube("OLD_CITY_BAZAAR_BLOCKOUT", new Vector3(-125f, 0.03f, -94f), new Vector3(40f, 0.2f, 24f), concrete, world.transform);
        Cube("SOUTH_RESIDENTIAL_GARDEN", new Vector3(110f, 0.03f, -137f), new Vector3(44f, 0.2f, 20f), concrete, world.transform);
        Cube("RIVERFRONT_COMMERCIAL_PAD", new Vector3(145f, 0.03f, -34f), new Vector3(24f, 0.2f, 18f), concrete, world.transform);

        // Chinar-inspired canopy silhouettes add a distinct Kashmir garden profile.
        CreateChinarTree(world.transform, "Garden_Chinar_01", new Vector3(88f, 0f, -143f), chinarBark, chinarLeaves);
        CreateChinarTree(world.transform, "Garden_Chinar_02", new Vector3(104f, 0f, -128f), chinarBark, chinarLeaves);
        CreateChinarTree(world.transform, "Garden_Chinar_03", new Vector3(130f, 0f, -142f), chinarBark, chinarLeaves);
        CreateChinarTree(world.transform, "Garden_Chinar_04", new Vector3(116f, 0f, -119f), chinarBark, chinarLeaves);
        CreateChinarTree(world.transform, "Garden_Chinar_05", new Vector3(94f, 0f, -116f), chinarBark, chinarLeaves);

        // Spawn marker and a directional light for immediate scene readability.
        var spawn = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        spawn.name = "PLAYER_SPAWN_PLACEHOLDER";
        spawn.transform.SetParent(world.transform);
        spawn.transform.position = new Vector3(0f, 1.2f, 12f);
        spawn.transform.localScale = new Vector3(0.7f, 1.2f, 0.7f);
        spawn.GetComponent<Renderer>().sharedMaterial = marking;

        var light = new GameObject("Greybox_Sun");
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        var directional = light.AddComponent<Light>();
        directional.type = LightType.Directional;
        directional.intensity = 1.15f;
        light.AddComponent<TimeOfDayController>().Configure(directional);

        // Lightweight rainfall particles; disabled until the player toggles weather with F7.
        var rainObject = new GameObject("Rain_Particles");
        rainObject.transform.SetParent(world.transform);
        rainObject.transform.position = new Vector3(0f, 18f, 0f);
        var rain = rainObject.AddComponent<ParticleSystem>();
        var rainMain = rain.main;
        rainMain.loop = true;
        rainMain.playOnAwake = false;
        rainMain.startLifetime = 3.5f;
        rainMain.startSpeed = 18f;
        rainMain.startSize = 0.035f;
        rainMain.maxParticles = 2500;
        rainMain.simulationSpace = ParticleSystemSimulationSpace.World;
        var rainShape = rain.shape;
        rainShape.shapeType = ParticleSystemShapeType.Box;
        rainShape.scale = new Vector3(180f, 1f, 160f);
        var rainEmission = rain.emission;
        rainEmission.rateOverTime = 450f;
        rain.Stop();
        var weatherObject = new GameObject("WeatherController");
        weatherObject.AddComponent<WeatherController>().Configure(rain);

        // The generated scene uses one playable third-person Main Camera below.

        // Playable third-person character.
        var player = new GameObject("Player");
        player.transform.position = new Vector3(-4f, -0.2f, 12f);
        var characterController = player.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.35f;
        characterController.center = new Vector3(0f, 0.9f, 0f);
        var playerVisual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        playerVisual.name = "Player_Visual";
        playerVisual.transform.SetParent(player.transform);
        playerVisual.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        playerVisual.transform.localScale = new Vector3(0.7f, 0.9f, 0.7f);
        Object.DestroyImmediate(playerVisual.GetComponent<Collider>());
        playerVisual.GetComponent<Renderer>().sharedMaterial = marking;
        var cameraTarget = new GameObject("CameraTarget");
        cameraTarget.transform.SetParent(player.transform);
        cameraTarget.transform.localPosition = new Vector3(0f, 1.55f, 0f);
        var motor = player.AddComponent<PlayerMotor>();
        var motorData = new SerializedObject(motor);
        motorData.FindProperty("cameraTarget").objectReferenceValue = cameraTarget.transform;
        motorData.ApplyModifiedPropertiesWithoutUndo();

        // Player-facing gameplay systems.
        player.tag = "Player";
        player.AddComponent<PlayerInteractor>();
        var wallet = player.AddComponent<Wallet>();
        var inventory = player.AddComponent<Inventory>();
        var missionManager = player.AddComponent<MissionManager>();
        player.AddComponent<JobManager>();
        player.AddComponent<BusinessManager>();
        player.AddComponent<WantedSystem>();
        player.AddComponent<PlayerHealth>();
        var checkpoints = player.AddComponent<CheckpointSystem>();
        checkpoints.Configure(player.transform);
        var saveSystem = player.AddComponent<SaveSystem>();
        saveSystem.Configure(player.transform);
        player.AddComponent<GameHUD>();
        player.AddComponent<GTAIndia.UI.MissionJournal>();
        player.AddComponent<PauseMenu>();
        missionManager.RegisterMission("market_delivery", "A Small Favour",
            "A shopkeeper near the market needs a parcel taken to the courtyard.",
            "Collect the sealed parcel from the market.", 350);
        missionManager.RegisterMission("lost_phone_return", "A Phone Returned",
            "A craft merchant in the Old City found a visitor phone. Return it to the owner at the South Garden Cafe.",
            "Collect the lost phone from the Old City merchant.", 500);
        missionManager.SetPrerequisites("lost_phone_return", "market_delivery");
        missionManager.RegisterMission("waterfront_supply_run", "A Taste of the Waterfront",
            "A tea-house owner needs a fresh supply carried from the neighbourhood bakery to the waterfront.",
            "Collect the tea-house supply crate from Noor Bakery.", 700);
        missionManager.SetPrerequisites("waterfront_supply_run", "lost_phone_return");

        var dialogueObject = new GameObject("DialogueUI");
        dialogueObject.AddComponent<DialogueUI>();

        var checkpoint = new GameObject("Market_Checkpoint");
        checkpoint.transform.SetParent(world.transform);
        checkpoint.transform.position = new Vector3(-48f, 0.6f, -18f);
        var checkpointCollider = checkpoint.AddComponent<BoxCollider>();
        checkpointCollider.size = new Vector3(7f, 2f, 7f);
        checkpointCollider.isTrigger = true;
        checkpoint.AddComponent<CheckpointTrigger>();

        // Main third-person camera.
        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-4f, 4f, 6f);
        var camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        var cameraRig = cameraObject.AddComponent<ThirdPersonCamera>();
        var cameraData = new SerializedObject(cameraRig);
        cameraData.FindProperty("target").objectReferenceValue = cameraTarget.transform;
        cameraData.ApplyModifiedPropertiesWithoutUndo();

        // Drivable placeholder vehicle with four WheelColliders.
        var car = new GameObject("Playable_Test_Vehicle");
        car.transform.position = new Vector3(7f, 0.65f, 27f);
        var carBody = car.AddComponent<Rigidbody>();
        carBody.mass = 1250f;
        carBody.linearDamping = 0.05f;
        carBody.angularDamping = 0.8f;
        carBody.maxAngularVelocity = 3.5f;
        carBody.solverIterations = 12;
        carBody.solverVelocityIterations = 8;
        var chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chassis.name = "Vehicle_Chassis";
        chassis.transform.SetParent(car.transform);
        chassis.transform.localPosition = new Vector3(0f, 0.25f, 0f);
        chassis.transform.localScale = new Vector3(1.9f, 0.55f, 3.8f);
        chassis.GetComponent<Renderer>().sharedMaterial = buildingB;
        var cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Vehicle_Cabin";
        cabin.transform.SetParent(car.transform);
        cabin.transform.localPosition = new Vector3(0f, 0.78f, -0.25f);
        cabin.transform.localScale = new Vector3(1.55f, 0.65f, 1.8f);
        cabin.GetComponent<Renderer>().sharedMaterial = roof;

        WheelCollider CreateWheel(string wheelName, Vector3 localPosition)
        {
            var wheelObject = new GameObject(wheelName);
            wheelObject.transform.SetParent(car.transform);
            wheelObject.transform.localPosition = localPosition;
            var wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.36f;
            wheel.suspensionDistance = 0.18f;
            wheel.mass = 20f;
            wheel.wheelDampingRate = 1f;
            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 30000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.5f;
            wheel.suspensionSpring = spring;
            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.extremumSlip = 0.4f;
            forward.extremumValue = 1f;
            forward.asymptoteSlip = 0.8f;
            forward.asymptoteValue = 0.72f;
            forward.stiffness = 1.2f;
            wheel.forwardFriction = forward;
            WheelFrictionCurve sideways = wheel.sidewaysFriction;
            sideways.extremumSlip = 0.22f;
            sideways.extremumValue = 1f;
            sideways.asymptoteSlip = 0.5f;
            sideways.asymptoteValue = 0.75f;
            sideways.stiffness = 1.45f;
            wheel.sidewaysFriction = sideways;
            return wheel;
        }

        WheelCollider fl = CreateWheel("WheelCollider_FrontLeft", new Vector3(-0.9f, -0.065f, 1.25f));
        WheelCollider fr = CreateWheel("WheelCollider_FrontRight", new Vector3(0.9f, -0.065f, 1.25f));
        WheelCollider rl = CreateWheel("WheelCollider_RearLeft", new Vector3(-0.9f, -0.065f, -1.25f));
        WheelCollider rr = CreateWheel("WheelCollider_RearRight", new Vector3(0.9f, -0.065f, -1.25f));

        Transform CreateWheelVisual(string wheelName, Vector3 localPosition)
        {
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            visual.name = wheelName;
            visual.transform.SetParent(car.transform);
            visual.transform.localPosition = localPosition;
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            visual.transform.localScale = new Vector3(0.72f, 0.14f, 0.72f);
            visual.GetComponent<Renderer>().sharedMaterial = roof;
            Object.DestroyImmediate(visual.GetComponent<Collider>());
            return visual.transform;
        }

        Transform flVisual = CreateWheelVisual("WheelVisual_FrontLeft", new Vector3(-0.9f, -0.065f, 1.25f));
        Transform frVisual = CreateWheelVisual("WheelVisual_FrontRight", new Vector3(0.9f, -0.065f, 1.25f));
        Transform rlVisual = CreateWheelVisual("WheelVisual_RearLeft", new Vector3(-0.9f, -0.065f, -1.25f));
        Transform rrVisual = CreateWheelVisual("WheelVisual_RearRight", new Vector3(0.9f, -0.065f, -1.25f));

        var vehicleController = car.AddComponent<VehicleController>();
        car.AddComponent<VehicleDamage>();
        var vehicleData = new SerializedObject(vehicleController);
        vehicleData.FindProperty("frontLeft").objectReferenceValue = fl;
        vehicleData.FindProperty("frontRight").objectReferenceValue = fr;
        vehicleData.FindProperty("rearLeft").objectReferenceValue = rl;
        vehicleData.FindProperty("rearRight").objectReferenceValue = rr;
        vehicleData.FindProperty("frontLeftMesh").objectReferenceValue = flVisual;
        vehicleData.FindProperty("frontRightMesh").objectReferenceValue = frVisual;
        vehicleData.FindProperty("rearLeftMesh").objectReferenceValue = rlVisual;
        vehicleData.FindProperty("rearRightMesh").objectReferenceValue = rrVisual;
        vehicleData.ApplyModifiedPropertiesWithoutUndo();

        var driverSeat = new GameObject("DriverSeat");
        driverSeat.transform.SetParent(car.transform);
        driverSeat.transform.localPosition = new Vector3(0f, 0.75f, 0.1f);
        var exitPoint = new GameObject("ExitPoint");
        exitPoint.transform.SetParent(car.transform);
        exitPoint.transform.localPosition = new Vector3(1.8f, -0.425f, 0f);
        var interactable = car.AddComponent<VehicleInteractable>();
        var interactableData = new SerializedObject(interactable);
        interactableData.FindProperty("driverSeat").objectReferenceValue = driverSeat.transform;
        interactableData.FindProperty("exitPoint").objectReferenceValue = exitPoint.transform;
        interactableData.FindProperty("vehicleController").objectReferenceValue = vehicleController;
        interactableData.ApplyModifiedPropertiesWithoutUndo();

        var sessionObject = new GameObject("GameSession");
        var session = sessionObject.AddComponent<GameSession>();
        var sessionData = new SerializedObject(session);
        sessionData.FindProperty("playerRoot").objectReferenceValue = player.transform;
        sessionData.FindProperty("playerMotor").objectReferenceValue = motor;
        sessionData.FindProperty("thirdPersonCamera").objectReferenceValue = cameraRig;
        sessionData.FindProperty("mainCamera").objectReferenceValue = camera;
        sessionData.ApplyModifiedPropertiesWithoutUndo();

        // Pedestrian promenade loop: a simple waypoint route for early crowd-life tests.
        Transform[] promenadeRoute = new Transform[4];
        Vector3[] promenadePoints =
        {
            new Vector3(-105f, 1.27f, 40.5f),
            new Vector3(105f, 1.27f, 40.5f),
            new Vector3(105f, 1.27f, 42f),
            new Vector3(-105f, 1.27f, 42f)
        };
        for (int i = 0; i < promenadePoints.Length; i++)
        {
            var point = new GameObject("PedestrianRoute_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = promenadePoints[i];
            promenadeRoute[i] = point.transform;
        }

        for (int i = 0; i < 6; i++)
        {
            var npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "Promenade_Pedestrian_" + (i + 1);
            npc.transform.SetParent(world.transform);
            npc.transform.position = Vector3.Lerp(promenadePoints[0], promenadePoints[1], (i + 0.5f) / 6f);
            npc.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            npc.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? buildingA : buildingB;
            var walker = npc.AddComponent<PedestrianWalker>();
            walker.Configure(promenadeRoute, i % promenadeRoute.Length);
            npc.AddComponent<PedestrianProceduralAnimator>();
            npc.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        // A smaller market-lane walking loop.
        Transform[] marketRoute = new Transform[4];
        Vector3[] marketPoints =
        {
            new Vector3(-60f, 1.03f, -18f),
            new Vector3(-36f, 1.03f, -18f),
            new Vector3(-36f, 1.03f, -5f),
            new Vector3(-60f, 1.03f, -5f)
        };
        for (int i = 0; i < marketPoints.Length; i++)
        {
            var point = new GameObject("MarketRoute_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = marketPoints[i];
            marketRoute[i] = point.transform;
        }

        for (int i = 0; i < 3; i++)
        {
            var npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "Market_Pedestrian_" + (i + 1);
            npc.transform.SetParent(world.transform);
            npc.transform.position = marketPoints[i];
            npc.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            npc.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? buildingB : buildingA;
            var walker = npc.AddComponent<PedestrianWalker>();
            walker.Configure(marketRoute, i);
            npc.AddComponent<PedestrianProceduralAnimator>();
            npc.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        // Two simple kinematic traffic cars follow a loop along the Boulevard blockout.
        Transform[] trafficRoute = new Transform[4];
        Vector3[] trafficPoints =
        {
            new Vector3(-115f, 0.35f, 23.5f),
            new Vector3(115f, 0.35f, 23.5f),
            new Vector3(115f, 0.35f, 30.5f),
            new Vector3(-115f, 0.35f, 30.5f)
        };
        for (int i = 0; i < trafficPoints.Length; i++)
        {
            var point = new GameObject("BoulevardTraffic_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = trafficPoints[i];
            trafficRoute[i] = point.transform;
        }

        for (int i = 0; i < 4; i++)
        {
            int start = i;
            var trafficCar = new GameObject("Boulevard_Traffic_Car_" + (i + 1));
            trafficCar.transform.SetParent(world.transform);
            trafficCar.transform.position = trafficPoints[start];
            var trafficBody = trafficCar.AddComponent<Rigidbody>();
            trafficBody.mass = 1000f;
            trafficBody.isKinematic = true;
            var trafficChassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trafficChassis.name = "Traffic_Car_Body";
            trafficChassis.transform.SetParent(trafficCar.transform);
            trafficChassis.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            trafficChassis.transform.localScale = new Vector3(1.8f, 0.55f, 3.5f);
            trafficChassis.GetComponent<Renderer>().sharedMaterial = i == 0 ? buildingA : buildingB;
            var trafficCabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trafficCabin.name = "Traffic_Car_Cabin";
            trafficCabin.transform.SetParent(trafficCar.transform);
            trafficCabin.transform.localPosition = new Vector3(0f, 0.68f, -0.2f);
            trafficCabin.transform.localScale = new Vector3(1.45f, 0.55f, 1.7f);
            trafficCabin.GetComponent<Renderer>().sharedMaterial = roof;
            var trafficAI = trafficCar.AddComponent<TrafficVehicleAI>();
            trafficAI.Configure(trafficRoute, start, 6.5f + i * 0.35f);
            trafficCar.AddComponent<WorldDistanceLod>().Configure(player.transform, 260f, 220f);
        }

        // Old City bazaar pedestrian route adds life beyond the waterfront and market square.
        Transform[] oldCityPedestrianRoute = new Transform[4];
        Vector3[] oldCityPedestrianPoints =
        {
            new Vector3(-145f, 1.03f, -104f), new Vector3(-105f, 1.03f, -104f),
            new Vector3(-105f, 1.03f, -84f), new Vector3(-145f, 1.03f, -84f)
        };
        for (int i = 0; i < oldCityPedestrianPoints.Length; i++)
        {
            var point = new GameObject("OldCityPedestrian_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = oldCityPedestrianPoints[i];
            oldCityPedestrianRoute[i] = point.transform;
        }
        for (int i = 0; i < 4; i++)
        {
            var npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "OldCity_Pedestrian_" + (i + 1);
            npc.transform.SetParent(world.transform);
            npc.transform.position = oldCityPedestrianPoints[i];
            npc.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            npc.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? buildingA : buildingB;
            npc.AddComponent<PedestrianWalker>().Configure(oldCityPedestrianRoute, i);
            npc.AddComponent<PedestrianProceduralAnimator>();
            npc.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        Transform[] gardenPedestrianRoute = new Transform[4];
        Vector3[] gardenPedestrianPoints =
        {
            new Vector3(88f, 1.03f, -146f), new Vector3(132f, 1.03f, -146f),
            new Vector3(132f, 1.03f, -128f), new Vector3(88f, 1.03f, -128f)
        };
        for (int i = 0; i < gardenPedestrianPoints.Length; i++)
        {
            var point = new GameObject("GardenPedestrian_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = gardenPedestrianPoints[i];
            gardenPedestrianRoute[i] = point.transform;
        }
        for (int i = 0; i < 3; i++)
        {
            var npc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            npc.name = "Garden_Pedestrian_" + (i + 1);
            npc.transform.SetParent(world.transform);
            npc.transform.position = gardenPedestrianPoints[i];
            npc.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            npc.GetComponent<Renderer>().sharedMaterial = (i % 2 == 0) ? buildingB : buildingA;
            npc.AddComponent<PedestrianWalker>().Configure(gardenPedestrianRoute, i);
            npc.AddComponent<PedestrianProceduralAnimator>();
            npc.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        // Old City traffic lane uses its own signal and route.
        Transform[] oldCityTrafficRoute = new Transform[4];
        Vector3[] oldCityTrafficPoints =
        {
            new Vector3(-160f, 0.35f, -73f), new Vector3(160f, 0.35f, -73f),
            new Vector3(160f, 0.35f, -67f), new Vector3(-160f, 0.35f, -67f)
        };
        for (int i = 0; i < oldCityTrafficPoints.Length; i++)
        {
            var point = new GameObject("OldCityTraffic_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = oldCityTrafficPoints[i];
            oldCityTrafficRoute[i] = point.transform;
        }
        for (int i = 0; i < 4; i++)
        {
            int start = i;
            var trafficCar = new GameObject("OldCity_Traffic_Car_" + (i + 1));
            trafficCar.transform.SetParent(world.transform);
            trafficCar.transform.position = oldCityTrafficPoints[start];
            var trafficBody = trafficCar.AddComponent<Rigidbody>();
            trafficBody.mass = 1000f;
            trafficBody.isKinematic = true;
            var trafficChassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trafficChassis.name = "OldCity_Traffic_Body";
            trafficChassis.transform.SetParent(trafficCar.transform);
            trafficChassis.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            trafficChassis.transform.localScale = new Vector3(1.8f, 0.55f, 3.5f);
            trafficChassis.GetComponent<Renderer>().sharedMaterial = i == 0 ? buildingB : buildingA;
            trafficCar.AddComponent<TrafficVehicleAI>().Configure(oldCityTrafficRoute, start, 5.2f + i * 0.3f);
            trafficCar.AddComponent<WorldDistanceLod>().Configure(player.transform, 260f, 220f);
        }

        // Dialogue, mission-giver and market shop anchors.
        var missionNpc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        missionNpc.name = "Market_Mission_Giver";
        missionNpc.transform.SetParent(world.transform);
        missionNpc.transform.position = new Vector3(-45f, 1.05f, -16f);
        missionNpc.transform.localScale = new Vector3(0.55f, 0.95f, 0.55f);
        missionNpc.GetComponent<Renderer>().sharedMaterial = marking;
        missionNpc.AddComponent<NPCDialogue>().Configure("Yusuf the Shopkeeper",
            "Salaam! I have a parcel that needs to reach the residential courtyard. Can you help?",
            "market_delivery");

        var parcelCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        parcelCrate.name = "Market_Delivery_Parcel";
        parcelCrate.transform.SetParent(world.transform);
        parcelCrate.transform.position = new Vector3(-39f, 0.55f, -17f);
        parcelCrate.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        parcelCrate.GetComponent<Renderer>().sharedMaterial = roof;
        parcelCrate.AddComponent<ParcelPickup>().Configure("market_delivery", "MarketParcel", "sealed parcel");


        var phoneMissionNpc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        phoneMissionNpc.name = "OldCity_Phone_Mission_Giver";
        phoneMissionNpc.transform.SetParent(world.transform);
        phoneMissionNpc.transform.position = new Vector3(-100f, 1.05f, -90f);
        phoneMissionNpc.transform.localScale = new Vector3(0.55f, 0.95f, 0.55f);
        phoneMissionNpc.GetComponent<Renderer>().sharedMaterial = marking;
        phoneMissionNpc.AddComponent<NPCDialogue>().Configure("Amin the Craft Merchant",
            "A visitor left their phone at my shop. I have kept it safe. Please return it to the owner at the South Garden Cafe.",
            "lost_phone_return");

        var lostPhone = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lostPhone.name = "OldCity_Lost_Phone";
        lostPhone.transform.SetParent(world.transform);
        lostPhone.transform.position = new Vector3(-136f, 0.25f, -94f);
        lostPhone.transform.localScale = new Vector3(0.32f, 0.12f, 0.55f);
        lostPhone.GetComponent<Renderer>().sharedMaterial = marking;
        lostPhone.AddComponent<ParcelPickup>().Configure("lost_phone_return", "LostPhone",
            "lost phone", "Return the phone to its owner at the South Garden Cafe.", "Lost phone");

        var phoneReturn = new GameObject("South_Garden_Phone_Return_Trigger");
        phoneReturn.transform.SetParent(world.transform);
        phoneReturn.transform.position = new Vector3(132f, 1f, -104f);
        var phoneReturnCollider = phoneReturn.AddComponent<BoxCollider>();
        phoneReturnCollider.size = new Vector3(5f, 2.5f, 5f);
        phoneReturnCollider.isTrigger = true;
        phoneReturn.AddComponent<MissionObjectiveTrigger>().Configure("lost_phone_return",
            "The phone has been returned to its owner at the South Garden Cafe. Thank you!", "LostPhone", true,
            "You need to collect the lost phone from the Old City merchant first.");

        // Third linked mission: a three-stage supply run from bakery to market to waterfront.
        var supplyMissionNpc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        supplyMissionNpc.name = "Jhelum_Tea_House_Mission_Giver";
        supplyMissionNpc.transform.SetParent(world.transform);
        supplyMissionNpc.transform.position = new Vector3(142f, 1.05f, -25f);
        supplyMissionNpc.transform.localScale = new Vector3(0.55f, 0.95f, 0.55f);
        supplyMissionNpc.GetComponent<Renderer>().sharedMaterial = buildingB;
        supplyMissionNpc.AddComponent<NPCDialogue>().Configure("Zara at the Jhelum Tea House",
            "Our waterfront guests are waiting. Collect a fresh supply crate from Noor Bakery, bring it through the market, then deliver it to the lakefront store room.",
            "waterfront_supply_run");

        var supplyCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        supplyCrate.name = "Waterfront_Supply_Crate";
        supplyCrate.transform.SetParent(world.transform);
        supplyCrate.transform.position = new Vector3(-22f, 0.55f, -10f);
        supplyCrate.transform.localScale = new Vector3(0.9f, 0.8f, 0.9f);
        supplyCrate.GetComponent<Renderer>().sharedMaterial = roof;
        supplyCrate.AddComponent<ParcelPickup>().Configure("waterfront_supply_run", "WaterfrontSupplies",
            "tea-house supply crate", "Take the supply crate through the market checkpoint.", "Supply crate");

        var marketStage = new GameObject("Waterfront_Supply_Market_Checkpoint");
        marketStage.transform.SetParent(world.transform);
        marketStage.transform.position = new Vector3(-48f, 1f, -18f);
        var marketStageCollider = marketStage.AddComponent<BoxCollider>();
        marketStageCollider.size = new Vector3(5f, 2.5f, 5f);
        marketStageCollider.isTrigger = true;
        marketStage.AddComponent<MissionObjectiveTrigger>().ConfigureStage("waterfront_supply_run",
            "Deliver the supply crate to the lakefront store room.", "Market checkpoint reached. Continue to the waterfront.");

        var waterfrontDelivery = new GameObject("Waterfront_Supply_Delivery");
        waterfrontDelivery.transform.SetParent(world.transform);
        waterfrontDelivery.transform.position = new Vector3(0f, 1f, 55f);
        var waterfrontDeliveryCollider = waterfrontDelivery.AddComponent<BoxCollider>();
        waterfrontDeliveryCollider.size = new Vector3(6f, 2.5f, 6f);
        waterfrontDeliveryCollider.isTrigger = true;
        waterfrontDelivery.AddComponent<MissionObjectiveTrigger>().Configure("waterfront_supply_run",
            "The supply crate reached the waterfront. The tea house is ready for business.", "WaterfrontSupplies", true,
            "Collect the supply crate from Noor Bakery first.");

        var depotFailureZone = new GameObject("Waterfront_Supply_Restricted_Depot_Failure_Zone");
        depotFailureZone.transform.SetParent(world.transform);
        depotFailureZone.transform.position = new Vector3(-145f, 1f, -130f);
        var depotFailureCollider = depotFailureZone.AddComponent<BoxCollider>();
        depotFailureCollider.size = new Vector3(12f, 4f, 12f);
        depotFailureCollider.isTrigger = true;
        depotFailureZone.AddComponent<MissionFailureTrigger>().Configure("waterfront_supply_run",
            "You entered the secured depot route. The supply contract was cancelled; return to Zara to retry.");

        var shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shop.name = "Market_Tea_Stall";
        shop.transform.SetParent(world.transform);
        shop.transform.position = new Vector3(-52f, 1.1f, -13f);
        shop.transform.localScale = new Vector3(2.2f, 2.2f, 1.8f);
        shop.GetComponent<Renderer>().sharedMaterial = buildingA;
        shop.AddComponent<ShopCounter>().Configure("Chai & Kahwa Stall", "KashmiriTea", "Kashmiri kahwa", 40);
        shop.AddComponent<BusinessInteractable>().Configure("kahwa_stall");

        CreateShopCounter("Old City Saffron & Dry Fruit", "SaffronPacket", "Kashmiri saffron packet", 180,
            new Vector3(-64f, 1.1f, -27f), new Vector3(2.8f, 2.2f, 2f), buildingA, world.transform);
        CreateShopCounter("Kashmir Handicrafts", "CraftSouvenir", "Handcrafted souvenir", 250,
            new Vector3(-36f, 1.1f, -29f), new Vector3(2.8f, 2.2f, 2f), buildingB, world.transform);
        CreateShopCounter("Noor Bakery", "BakeryBox", "Local bakery box", 75,
            new Vector3(-26f, 1.1f, -8f), new Vector3(2.6f, 2.2f, 2f), buildingA, world.transform);
        CreateShopCounter("Jhelum Tea House", "KahwaTin", "Kahwa gift tin", 120,
            new Vector3(145f, 1.1f, -34f), new Vector3(2.8f, 2.2f, 2f), buildingB, world.transform);

        var jobBoard = GameObject.CreatePrimitive(PrimitiveType.Cube);
        jobBoard.name = "Srinagar_Local_Job_Board";
        jobBoard.transform.SetParent(world.transform);
        jobBoard.transform.position = new Vector3(-46f, 1.25f, -8f);
        jobBoard.transform.localScale = new Vector3(1.5f, 2.5f, 0.35f);
        jobBoard.GetComponent<Renderer>().sharedMaterial = roof;
        jobBoard.AddComponent<JobBoardInteractable>();

        // A simple enterable shop interior with paired entry/exit interaction points.
        var interior = new GameObject("Shop_Interior_Anchor");
        interior.transform.SetParent(world.transform);
        interior.transform.position = new Vector3(-75f, 0f, -45f);
        Cube("Shop_Interior_Floor", new Vector3(-75f, -0.15f, -45f), new Vector3(18f, 0.3f, 14f), concrete, world.transform);
        Cube("Shop_Interior_BackWall", new Vector3(-75f, 2.5f, -52f), new Vector3(18f, 5f, 0.5f), buildingA, world.transform);

        var exteriorDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exteriorDoor.name = "Shop_Entry_Door";
        exteriorDoor.transform.SetParent(world.transform);
        exteriorDoor.transform.position = new Vector3(-55f, 1f, -13f);
        exteriorDoor.transform.localScale = new Vector3(1.5f, 2f, 0.5f);
        exteriorDoor.GetComponent<Renderer>().sharedMaterial = roof;
        exteriorDoor.AddComponent<BuildingDoor>().Configure(interior.transform, "Enter shop interior");

        var interiorExit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        interiorExit.name = "Shop_Interior_Exit";
        interiorExit.transform.SetParent(world.transform);
        interiorExit.transform.position = new Vector3(-75f, 1f, -43.2f);
        interiorExit.transform.localScale = new Vector3(1.5f, 2f, 0.5f);
        interiorExit.GetComponent<Renderer>().sharedMaterial = roof;
        var exteriorReturn = new GameObject("Shop_Exterior_Return_Anchor");
        exteriorReturn.transform.SetParent(world.transform);
        exteriorReturn.transform.position = new Vector3(-55f, 0.13f, -11f);
        interiorExit.AddComponent<BuildingDoor>().Configure(exteriorReturn.transform, "Exit to market");

        CreateInteriorSpace("OldCity_CraftHouse", new Vector3(-118f, 1f, -79f),
            new Vector3(-112f, 0f, -135f), buildingB, concrete, roof, world.transform);
        CreateInteriorSpace("South_Garden_Cafe", new Vector3(132f, 1f, -104f),
            new Vector3(150f, 0f, -135f), buildingA, concrete, roof, world.transform);

        Cube("VEHICLE_WORKSHOP_PAD", new Vector3(160f, 0.03f, -92f), new Vector3(18f, 0.2f, 14f), concrete, world.transform);
        var workshop = Cube("Jhelum_Vehicle_Workshop", new Vector3(153f, 1.15f, -92f),
            new Vector3(3.2f, 2.3f, 2.8f), roof, world.transform);
        workshop.AddComponent<VehicleRepairShop>().Configure("Jhelum Vehicle Workshop", 250, 7f);

        Cube("RESTRICTED_DEPOT_PAD", new Vector3(-160f, 0.03f, -130f), new Vector3(18f, 0.2f, 18f), concrete, world.transform);
        Cube("RESTRICTED_DEPOT_BUILDING", new Vector3(-160f, 3.1f, -145f), new Vector3(14f, 6f, 8f), buildingB, world.transform);
        var restrictedZone = new GameObject("Restricted_Depot_Alert_Zone");
        restrictedZone.transform.SetParent(world.transform);
        restrictedZone.transform.position = new Vector3(-160f, 1f, -130f);
        var restrictedTrigger = restrictedZone.AddComponent<BoxCollider>();
        restrictedTrigger.size = new Vector3(12f, 2.5f, 12f);
        restrictedTrigger.isTrigger = true;
        restrictedZone.AddComponent<WantedLevelTrigger>().Configure(1,
            "Restricted depot entered. Police units are responding.");

        // Each contract destination receives a marker that appears only for its active job.
        CreateJobDestination(world.transform, "Dal_Lake_Courier_Job_Destination", "courier_dal",
            new Vector3(40f, 1.2f, 42f), "The waterfront delivery is complete. Your payment has been transferred.", marking);
        CreateJobDestination(world.transform, "OldCity_Market_Runner_Destination", "market_runner",
            new Vector3(-125f, 1.2f, -94f), "The Old City market order has been delivered.", marking);
        CreateJobDestination(world.transform, "Workshop_Garage_Helper_Destination", "garage_helper",
            new Vector3(145f, 1.2f, -90f), "The workshop shift is complete. Your wage and reputation have been credited.", marking);
        CreateJobDestination(world.transform, "Commercial_Street_Shop_Shift_Destination", "shop_shift",
            new Vector3(-26f, 1.2f, -8f), "Your shop shift is complete. Thank you for helping the neighbourhood store.", marking);
        CreateJobDestination(world.transform, "City_Centre_Private_Driver_Destination", "driver_hire",
            new Vector3(8f, 1.2f, 27f), "The passenger trip is complete. Your fare and reputation have been credited.", marking);

        // Mission destination trigger at the residential courtyard.
        var objective = new GameObject("Market_Delivery_Destination");
        objective.transform.SetParent(world.transform);
        objective.transform.position = new Vector3(70f, 1f, -90f);
        var objectiveCollider = objective.AddComponent<BoxCollider>();
        objectiveCollider.size = new Vector3(8f, 3f, 8f);
        objectiveCollider.isTrigger = true;
        objective.AddComponent<MissionObjectiveTrigger>().Configure("market_delivery", "Parcel delivered to the courtyard.", "MarketParcel", true);

        // Decorative timed signal and a basic police response prototype.
        var signalObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        signalObject.name = "Boulevard_Traffic_Signal";
        signalObject.transform.SetParent(world.transform);
        signalObject.transform.position = new Vector3(12f, 3f, 27f);
        signalObject.transform.localScale = new Vector3(0.35f, 5f, 0.35f);
        signalObject.GetComponent<Renderer>().sharedMaterial = marking;
        var signal = signalObject.AddComponent<TrafficSignal>();
        var boulevardIntersection = signalObject.AddComponent<TrafficIntersection>();
        foreach (TrafficVehicleAI trafficAgent in Object.FindObjectsByType<TrafficVehicleAI>(FindObjectsSortMode.None))
        {
            trafficAgent.SetTrafficSignal(signal);
            trafficAgent.SetIntersection(boulevardIntersection);
        }

        var oldCitySignalObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        oldCitySignalObject.name = "OldCity_Traffic_Signal";
        oldCitySignalObject.transform.SetParent(world.transform);
        oldCitySignalObject.transform.position = new Vector3(-95f, 3f, -70f);
        oldCitySignalObject.transform.localScale = new Vector3(0.35f, 5f, 0.35f);
        oldCitySignalObject.GetComponent<Renderer>().sharedMaterial = marking;
        var oldCitySignal = oldCitySignalObject.AddComponent<TrafficSignal>();
        var oldCityIntersection = oldCitySignalObject.AddComponent<TrafficIntersection>();
        foreach (TrafficVehicleAI trafficAgent in Object.FindObjectsByType<TrafficVehicleAI>(FindObjectsSortMode.None))
            if (trafficAgent.name.StartsWith("OldCity_"))
            {
                trafficAgent.SetTrafficSignal(oldCitySignal);
                trafficAgent.SetIntersection(oldCityIntersection);
            }

        // Signal-aware pedestrian crossings at the two major junctions.
        var boulevardCrossingObject = new GameObject("Boulevard_Pedestrian_Crossing");
        boulevardCrossingObject.transform.SetParent(world.transform);
        boulevardCrossingObject.transform.position = new Vector3(8f, 0f, 27f);
        var boulevardCrossing = boulevardCrossingObject.AddComponent<PedestrianCrossing>();
        boulevardCrossing.Configure(signal, 5.5f);
        Transform[] boulevardPedestrianCrossingRoute = new Transform[4];
        Vector3[] boulevardPedestrianCrossingPoints =
        {
            new Vector3(8f, 1.03f, 40f), new Vector3(8f, 1.03f, 27f),
            new Vector3(8f, 1.03f, 14f), new Vector3(8f, 1.03f, 27f)
        };
        for (int i = 0; i < boulevardPedestrianCrossingPoints.Length; i++)
        {
            var point = new GameObject("Boulevard_Crossing_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = boulevardPedestrianCrossingPoints[i];
            boulevardPedestrianCrossingRoute[i] = point.transform;
        }
        for (int i = 0; i < 2; i++)
        {
            var pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pedestrian.name = "Boulevard_Crossing_Pedestrian_" + (i + 1);
            pedestrian.transform.SetParent(world.transform);
            pedestrian.transform.position = boulevardPedestrianCrossingPoints[i * 2];
            pedestrian.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            pedestrian.GetComponent<Renderer>().sharedMaterial = buildingA;
            var walker = pedestrian.AddComponent<PedestrianWalker>();
            walker.Configure(boulevardPedestrianCrossingRoute, i == 0 ? 0 : 2);
            walker.SetCrossing(boulevardCrossing);
            pedestrian.AddComponent<PedestrianProceduralAnimator>();
            pedestrian.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        var oldCityCrossingObject = new GameObject("OldCity_Pedestrian_Crossing");
        oldCityCrossingObject.transform.SetParent(world.transform);
        oldCityCrossingObject.transform.position = new Vector3(-95f, 0f, -70f);
        var oldCityCrossing = oldCityCrossingObject.AddComponent<PedestrianCrossing>();
        oldCityCrossing.Configure(oldCitySignal, 5.5f);
        Transform[] oldCityCrossingRoute = new Transform[4];
        Vector3[] oldCityCrossingPoints =
        {
            new Vector3(-95f, 1.03f, -55f), new Vector3(-95f, 1.03f, -70f),
            new Vector3(-95f, 1.03f, -85f), new Vector3(-95f, 1.03f, -70f)
        };
        for (int i = 0; i < oldCityCrossingPoints.Length; i++)
        {
            var point = new GameObject("OldCity_Crossing_Waypoint_" + i);
            point.transform.SetParent(world.transform);
            point.transform.position = oldCityCrossingPoints[i];
            oldCityCrossingRoute[i] = point.transform;
        }
        for (int i = 0; i < 2; i++)
        {
            var pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pedestrian.name = "OldCity_Crossing_Pedestrian_" + (i + 1);
            pedestrian.transform.SetParent(world.transform);
            pedestrian.transform.position = oldCityCrossingPoints[i * 2];
            pedestrian.transform.localScale = new Vector3(0.48f, 0.9f, 0.48f);
            pedestrian.GetComponent<Renderer>().sharedMaterial = buildingB;
            var walker = pedestrian.AddComponent<PedestrianWalker>();
            walker.Configure(oldCityCrossingRoute, i == 0 ? 0 : 2);
            walker.SetCrossing(oldCityCrossing);
            pedestrian.AddComponent<PedestrianProceduralAnimator>();
            pedestrian.AddComponent<WorldDistanceLod>().Configure(player.transform);
        }

        // Split static district geometry into additive cell scenes; keep runtime agents and systems in the bootstrap scene.
        WorldCellDefinition[] worldCells = GenerateWorldCellScenes(world.transform, scene);
        var worldStreamer = world.AddComponent<WorldCellStreamer>();
        worldStreamer.Configure(player.transform, worldCells);

        var policeCar = new GameObject("Police_Response_Prototype");
        policeCar.transform.SetParent(world.transform);
        policeCar.transform.position = new Vector3(100f, 0.325f, 27f);
        var policeBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        policeBody.transform.SetParent(policeCar.transform);
        policeBody.transform.localPosition = new Vector3(0f, 0.2f, 0f);
        policeBody.transform.localScale = new Vector3(1.9f, 0.6f, 3.6f);
        policeBody.GetComponent<Renderer>().sharedMaterial = marking;
        var redBeacon = new GameObject("Police_Red_Beacon");
        redBeacon.transform.SetParent(policeCar.transform);
        redBeacon.transform.localPosition = new Vector3(-0.38f, 0.72f, 0f);
        var redLight = redBeacon.AddComponent<Light>();
        redLight.type = LightType.Point;
        redLight.color = new Color(1f, 0.04f, 0.03f);
        redLight.range = 10f;
        redLight.intensity = 2.5f;
        redLight.enabled = false;
        var blueBeacon = new GameObject("Police_Blue_Beacon");
        blueBeacon.transform.SetParent(policeCar.transform);
        blueBeacon.transform.localPosition = new Vector3(0.38f, 0.72f, 0f);
        var blueLight = blueBeacon.AddComponent<Light>();
        blueLight.type = LightType.Point;
        blueLight.color = new Color(0.05f, 0.2f, 1f);
        blueLight.range = 10f;
        blueLight.intensity = 2.5f;
        blueLight.enabled = false;
        policeCar.AddComponent<PoliceResponseAI>().Configure(player.transform);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        Selection.activeGameObject = world;
        Debug.Log("Srinagar greybox generated at " + ScenePath + ". Replace placeholder geometry with licensed, optimized assets as the project matures.");
    }

    private static void CreateShikara(Transform parent, string name, Vector3 position, Material wood)
    {
        GameObject hull = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hull.name = name;
        hull.transform.SetParent(parent);
        hull.transform.position = position;
        hull.transform.localScale = new Vector3(2.2f, 0.55f, 10f);
        hull.GetComponent<Renderer>().sharedMaterial = wood;

        GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.name = name + "_Seat";
        seat.transform.SetParent(hull.transform);
        seat.transform.localPosition = new Vector3(0f, 0.85f, 0f);
        seat.transform.localScale = new Vector3(0.65f, 0.4f, 0.12f);
        seat.GetComponent<Renderer>().sharedMaterial = wood;
    }

    private static void CreateChinarTree(Transform parent, string name, Vector3 position,
        Material bark, Material leaves)
    {
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = name;
        trunk.transform.SetParent(parent);
        trunk.transform.position = position + Vector3.up * 2.2f;
        trunk.transform.localScale = new Vector3(0.55f, 2.2f, 0.55f);
        trunk.GetComponent<Renderer>().sharedMaterial = bark;

        GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        canopy.name = name + "_Canopy";
        canopy.transform.SetParent(trunk.transform);
        canopy.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        canopy.transform.localScale = new Vector3(6.5f, 2.8f, 6.5f);
        canopy.GetComponent<Renderer>().sharedMaterial = leaves;
        Object.DestroyImmediate(canopy.GetComponent<Collider>());
    }

    private static void CreateJobDestination(Transform parent, string objectName, string jobId,
        Vector3 position, string message, Material markerMaterial)
    {
        GameObject destination = new GameObject(objectName);
        destination.transform.SetParent(parent);
        destination.transform.position = position;
        BoxCollider trigger = destination.AddComponent<BoxCollider>();
        trigger.size = new Vector3(6f, 2.5f, 6f);
        trigger.isTrigger = true;
        destination.AddComponent<JobCompletionTrigger>().Configure(jobId, message);

        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marker.name = objectName + "_Active_Marker";
        marker.transform.SetParent(destination.transform);
        marker.transform.localPosition = Vector3.up * 2.2f;
        marker.transform.localScale = Vector3.one * 0.85f;
        marker.GetComponent<Renderer>().sharedMaterial = markerMaterial;
        Object.DestroyImmediate(marker.GetComponent<Collider>());
        destination.AddComponent<JobDestinationMarker>().Configure(jobId, marker);
    }

    private static void CreateShopCounter(string shopName, string itemId, string itemName, int price,
        Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        GameObject shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shop.name = "Shop_" + shopName.Replace(" ", "_").Replace("&", "And");
        shop.transform.SetParent(parent);
        shop.transform.position = position;
        shop.transform.localScale = scale;
        shop.GetComponent<Renderer>().sharedMaterial = material;
        shop.AddComponent<ShopCounter>().Configure(shopName, itemId, itemName, price);
        string businessId = string.Empty;
        if (shopName.Contains("Craft")) businessId = "craft_kiosk";
        else if (shopName.Contains("Bakery")) businessId = "bakery_counter";
        else if (shopName.Contains("Jhelum")) businessId = "tea_house";
        if (!string.IsNullOrEmpty(businessId))
            shop.AddComponent<BusinessInteractable>().Configure(businessId);
    }

    private static void CreateInteriorSpace(string name, Vector3 exteriorDoorPosition, Vector3 interiorCentre,
        Material wallMaterial, Material floorMaterial, Material doorMaterial, Transform parent)
    {
        GameObject interiorAnchor = new GameObject(name + "_InteriorAnchor");
        interiorAnchor.transform.SetParent(parent);
        interiorAnchor.transform.position = interiorCentre;

        Cube(name + "_Floor", interiorCentre + new Vector3(0f, -0.15f, 0f),
            new Vector3(16f, 0.3f, 12f), floorMaterial, parent);
        Cube(name + "_BackWall", interiorCentre + new Vector3(0f, 2.4f, 6f),
            new Vector3(16f, 4.8f, 0.45f), wallMaterial, parent);
        Cube(name + "_LeftWall", interiorCentre + new Vector3(-8f, 2.4f, 0f),
            new Vector3(0.45f, 4.8f, 12f), wallMaterial, parent);
        Cube(name + "_RightWall", interiorCentre + new Vector3(8f, 2.4f, 0f),
            new Vector3(0.45f, 4.8f, 12f), wallMaterial, parent);

        GameObject exteriorDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exteriorDoor.name = name + "_EntryDoor";
        exteriorDoor.transform.SetParent(parent);
        exteriorDoor.transform.position = exteriorDoorPosition;
        exteriorDoor.transform.localScale = new Vector3(1.6f, 2.1f, 0.5f);
        exteriorDoor.GetComponent<Renderer>().sharedMaterial = doorMaterial;
        exteriorDoor.AddComponent<BuildingDoor>().Configure(interiorAnchor.transform, "Enter " + name.Replace("_", " ").ToLowerInvariant());

        GameObject interiorExit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        interiorExit.name = name + "_ExitDoor";
        interiorExit.transform.SetParent(parent);
        interiorExit.transform.position = interiorCentre + new Vector3(0f, 1f, -5.2f);
        interiorExit.transform.localScale = new Vector3(1.6f, 2.1f, 0.5f);
        interiorExit.GetComponent<Renderer>().sharedMaterial = doorMaterial;
        GameObject exteriorReturn = new GameObject(name + "_ExteriorReturn");
        exteriorReturn.transform.SetParent(parent);
        exteriorReturn.transform.position = exteriorDoorPosition + new Vector3(0f, -0.87f, 2f);
        interiorExit.AddComponent<BuildingDoor>().Configure(exteriorReturn.transform, "Exit to street");
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent))
            AssetDatabase.CreateFolder("Assets", "GTAIndia");
        string path = parent + "/" + child;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, child);
    }

    private static void EnsureUrpSetup()
    {
        EnsureFolder(Root, "Settings");
        const string rendererPath = Root + "/Settings/GTAIndia_UniversalRenderer.asset";
        const string pipelinePath = Root + "/Settings/GTAIndia_URP.asset";

        UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
        if (rendererData == null)
        {
            rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            rendererData.name = "GTAIndia_UniversalRenderer";
            AssetDatabase.CreateAsset(rendererData, rendererPath);
        }

        UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
        if (pipeline == null)
        {
            pipeline = UniversalRenderPipelineAsset.Create(rendererData);
            pipeline.name = "GTAIndia_URP";
            AssetDatabase.CreateAsset(pipeline, pipelinePath);
        }

        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;
        EditorUtility.SetDirty(rendererData);
        EditorUtility.SetDirty(pipeline);
        AssetDatabase.SaveAssets();
    }

    private static Material MakeMaterial(string name, Color color)
    {
        EnsureFolder(Root, "Materials");
        string path = Root + "/Materials/" + name.Replace(" ", "_") + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static WorldCellDefinition[] GenerateWorldCellScenes(Transform worldRoot, Scene mainScene)
    {
        EnsureFolder(SceneFolder, "Cells");
        string[] names = { "Srinagar_Central_Cell", "Srinagar_Waterfront_Cell", "Srinagar_OldCity_Cell",
            "Srinagar_Garden_Cell", "Srinagar_Riverfront_Cell" };
        var grouped = new Dictionary<string, List<GameObject>>();
        foreach (string name in names) grouped[name] = new List<GameObject>();

        var candidates = new List<GameObject>();
        for (int i = 0; i < worldRoot.childCount; i++)
        {
            GameObject child = worldRoot.GetChild(i).gameObject;
            if (child.name == "Terrain_Base" || child.name == "Rain_Particles") continue;
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer == null || child.GetComponents<MonoBehaviour>().Length > 0) continue;
            // Keep city-spanning terrain, water and arterial roads in the bootstrap scene
            // so a player never crosses an unloaded road seam.
            Vector3 boundsSize = renderer.bounds.size;
            if (boundsSize.x > 80f || boundsSize.z > 80f) continue;
            candidates.Add(child);
        }

        foreach (GameObject item in candidates)
        {
            Vector3 p = item.transform.position;
            string cell = p.z >= 35f ? names[1] :
                (p.x <= -80f && p.z <= -55f) ? names[2] :
                (p.x >= 75f && p.z <= -100f) ? names[3] :
                (p.x >= 120f && p.z >= -60f && p.z <= 0f) ? names[4] : names[0];
            grouped[cell].Add(item);
        }

        WorldCellDefinition[] definitions = new WorldCellDefinition[names.Length];
        Vector3[] centres =
        {
            new Vector3(0f, 0f, -40f), new Vector3(0f, 0f, 45f),
            new Vector3(-125f, 0f, -85f), new Vector3(100f, 0f, -135f),
            new Vector3(145f, 0f, -35f)
        };

        for (int i = 0; i < names.Length; i++)
        {
            Scene cellScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(cellScene);
            GameObject cellRoot = new GameObject(names[i]);
            foreach (GameObject item in grouped[names[i]])
            {
                item.transform.SetParent(null, true);
                SceneManager.MoveGameObjectToScene(item, cellScene);
                item.transform.SetParent(cellRoot.transform, true);
                GameObjectUtility.SetStaticEditorFlags(item, StaticEditorFlags.BatchingStatic);
            }

            string path = SceneFolder + "/Cells/" + names[i] + ".unity";
            EditorSceneManager.MarkSceneDirty(cellScene);
            EditorSceneManager.SaveScene(cellScene, path);
            SceneManager.SetActiveScene(mainScene);
            EditorSceneManager.CloseScene(cellScene, true);

            definitions[i] = new WorldCellDefinition
            {
                sceneName = names[i],
                centre = centres[i],
                loadRadius = 125f,
                unloadRadius = 180f
            };
        }

        string[] paths = new string[names.Length + 1];
        paths[0] = ScenePath;
        for (int i = 0; i < names.Length; i++)
            paths[i + 1] = SceneFolder + "/Cells/" + names[i] + ".unity";
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        foreach (string path in paths)
            buildScenes.Add(new EditorBuildSettingsScene(path, true));
        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
            if (!buildScenes.Exists(x => x.path == existing.path))
                buildScenes.Add(existing);
        EditorBuildSettings.scenes = buildScenes.ToArray();
        AssetDatabase.SaveAssets();
        return definitions;
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.SetParent(parent);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().sharedMaterial = material;
        return obj;
    }
}
#endif
