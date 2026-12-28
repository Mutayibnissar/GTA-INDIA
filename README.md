# GTA-INDIA 🇮🇳

An original India-inspired open-world action-adventure game. The first prototype targets **PC**, with Android considered after the core systems are stable.

> An Open World. A Thousand Stories. One India.

## Development direction

- **Engine:** Unity 6, 3D URP
- **Initial platform:** Windows PC
- **First world prototype:** fictionalized Srinagar district
- **Core loop:** explore on foot, enter and drive vehicles, interact with residents, complete objectives, shop and explore a small interior.
- **Visual target:** realistic third-person 3D, developed in greybox-to-art stages.

This repository contains an early gameplay-code foundation and an Editor-generated test environment. It is **not yet a finished game or a complete Unity project**.

## Repository structure

```text
Assets/GTAIndia/
  Editor/
    GTAIndiaSceneValidator.cs
    SrinagarGreyboxBuilder.cs
  Scripts/
    Camera/ThirdPersonCamera.cs
    City/PedestrianWalker.cs
    City/TrafficSignal.cs
    City/TrafficVehicleAI.cs
    City/PoliceResponseAI.cs
    Core/GameSession.cs
    Gameplay/CheckpointSystem.cs
    Gameplay/CheckpointTrigger.cs
    Gameplay/Inventory.cs
    Gameplay/MissionManager.cs
    Gameplay/NPCDialogue.cs
    Gameplay/PlayerHealth.cs
    Gameplay/SaveSystem.cs
    Gameplay/ShopCounter.cs
    Gameplay/Wallet.cs
    Gameplay/WantedSystem.cs
    Interaction/DialogueUI.cs
    Interaction/PlayerInteractor.cs
    Interaction/WorldInteractable.cs
    Player/PlayerMotor.cs
    Vehicles/VehicleController.cs
    Vehicles/VehicleInteractable.cs
    World/BuildingDoor.cs
    World/MissionObjectiveTrigger.cs
    World/ParcelPickup.cs
    World/TimeOfDayController.cs
    World/WeatherController.cs
    UI/GameHUD.cs
    UI/PauseMenu.cs
Docs/
  DEVELOPMENT_PLAN.md
  SRINAGAR_GREYBOX_SETUP.md
  IMPLEMENTATION_STATUS.md
```

## Getting started

1. Install Unity 6 with the **3D (URP)** project template.
2. Create a new Unity project and copy this repository's `Assets/GTAIndia` folder into its `Assets` directory.
3. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** or **Input Manager (Old)**. The prototype uses Unity's legacy `Input` API.
4. Wait for Unity to compile. Choose **Tools → GTA India → Generate Srinagar Greybox**.
5. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`, run **Tools → GTA India → Validate Current Scene**, then press Play.
6. Follow `Docs/SRINAGAR_GREYBOX_SETUP.md` for controls and the guided gameplay loop.
7. Track implementation and pending Unity QA in `Docs/IMPLEMENTATION_STATUS.md`.

## Prototype controls

| Action | Control |
|---|---|
| Move / drive | WASD |
| Sprint | Left Shift |
| Jump / handbrake | Space |
| Enter / exit vehicle | E |
| Interact | F |
| Accept dialogue choice | Y |
| Look / cursor toggle | Mouse / Escape |
| Save / load | F5 / F9 |
| Toggle rain | F7 |
| Toggle district map | M |
| Expand / close map | N |
| Pause / resume | P |

## Implemented prototype systems

- Third-person player movement and orbit camera.
- WheelCollider test vehicle with speed-sensitive steering, reverse, service braking, handbrake, traction scaling, downforce and anti-roll stability.
- Procedural Srinagar-inspired lakefront, promenade, road loop, market/courtyard blockout.
- Waypoint pedestrians with basic obstacle/personal-space avoidance, plus kinematic traffic with signal stopping, vehicle spacing and visible light countdown.
- NPC dialogue, interaction prompts, a shop counter, wallet and inventory.
- A parcel pickup and delivery mission: accept the task, collect the parcel, deliver it to the courtyard and receive a cash reward.
- Live mission-stage text: the objective changes from collecting the parcel to delivering it after pickup.
- Pickup/inventory reconciliation prevents collecting a second copy after loading a save that already contains the parcel.
- Mission-state restore recovers at most one active mission from saved data.
- One paired entry/exit interaction for a placeholder shop interior.
- Checkpoint, player-health and local save/load prototypes (position, rotation, cash, inventory, missions, wanted level, checkpoint, time, weather and current health).
- Wanted-level data and a simple police pursuit prototype.
- Directional-light day/night cycle and toggleable particle rain.
- Player HUD with cash, health, wanted level, time, weather, driving speed and inventory status.
- Pause menu with resume, save, load and checkpoint respawn actions.
- Schematic Srinagar district map with player, market and delivery markers.
- Editor scene validator for required scene objects and key references.
- Pause overlay with resume, save, load and checkpoint respawn actions.

## Important limitations

- The generated city is a fictionalized blockout, not an accurate map or full representation of Srinagar. All geometry and characters are placeholders.
- The mission, shop, interior, police, health, traffic and weather systems are early prototypes. No full combat/crime loop, advanced AI, NavMesh, vehicle traffic physics, collision avoidance, streaming, production UI, cloud saves, or Android optimisation is implemented.
- The health and wanted-level systems expose methods for future gameplay systems; no full damage/crime events currently drive them.
- Use only original or appropriately licensed assets. If OpenStreetMap data is incorporated, provide required attribution and comply with ODbL terms.
- This is an original project, not affiliated with Rockstar Games. Do not use Rockstar proprietary code, maps, characters, logos, audio or assets.
- The code and generated scene have **not been compiled or runtime-tested in Unity in this environment**. The scene validator is an editor-side structural check, not a substitute for compiling and testing in Unity 6.

## Roadmap

1. Compile and playtest the generated scene; fix all Unity Console errors.
2. Replace primitive placeholders with original/licensed Srinagar environment, character and vehicle assets.
3. Expand mission authoring, NPC schedules, traffic behaviour, police response and city activities.
4. Add combat, safehouses, garages, economy, map and production save slots.
5. Profile and optimise the PC build; then design a separate Android control/performance pass.
