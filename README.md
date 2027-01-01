# GTA-INDIA 🇮🇳

An original India-inspired open-world action-adventure game. The first prototype targets **PC**, with Android considered after the core systems are stable.

> An Open World. A Thousand Stories. One India.

## Development direction

- **Engine:** Unity 6, 3D URP
- **Initial platform:** Windows PC
- **First world prototype:** fictionalized Srinagar district
- **Core loop:** explore on foot, enter and drive vehicles, interact with residents, complete objectives, shop and explore enterable interiors.
- **Visual target:** realistic third-person 3D, developed in greybox-to-art stages.

The repository includes a Unity 6 project manifest and editor baseline, gameplay source and an Editor-generated district workflow. It is **not yet a finished or runtime-verified game**; generated scenes and release QA still need to be run in Unity.

## Repository structure

```text
Packages/manifest.json
ProjectSettings/ProjectVersion.txt
Assets/GTAIndia/
  Editor/
    GTAIndiaSceneValidator.cs
    GTAIndiaEconomySelfTest.cs
    GTAIndiaBuildTools.cs
    SrinagarGreyboxBuilder.cs
  Scripts/
    Camera/ThirdPersonCamera.cs
    City/PedestrianWalker.cs
    City/TrafficSignal.cs
    City/TrafficVehicleAI.cs
    City/TrafficIntersection.cs
    City/PedestrianCrossing.cs
    World/WorldDistanceLod.cs
    City/PoliceResponseAI.cs
    Core/GameSession.cs
    Gameplay/CheckpointSystem.cs
    Gameplay/CheckpointTrigger.cs
    Gameplay/Inventory.cs
    Gameplay/MissionManager.cs
    Gameplay/NPCDialogue.cs
    Gameplay/PlayerHealth.cs
    Gameplay/SaveSystem.cs
    Gameplay/JobManager.cs
    Gameplay/JobDestinationMarker.cs
    Gameplay/MissionFailureTrigger.cs
    Gameplay/BusinessManager.cs
    Gameplay/ShopCounter.cs
    Gameplay/Wallet.cs
    Gameplay/VehicleRepairShop.cs
    Gameplay/WantedLevelTrigger.cs
    Gameplay/WantedSystem.cs
    Interaction/DialogueUI.cs
    Interaction/PlayerInteractor.cs
    Interaction/WorldInteractable.cs
    Player/PlayerMotor.cs
    Vehicles/VehicleController.cs
    Vehicles/VehicleDamage.cs
    Vehicles/VehicleInteractable.cs
    World/BuildingDoor.cs
    World/MissionObjectiveTrigger.cs
    World/ParcelPickup.cs
    World/WorldCellStreamer.cs
    World/WorldAudioManager.cs
    Animation/PedestrianAnimationDriver.cs
    Animation/PedestrianProceduralAnimator.cs
    World/TimeOfDayController.cs
    World/WeatherController.cs
    UI/GameHUD.cs
    UI/MissionJournal.cs
    UI/PauseMenu.cs
Docs/
  DEVELOPMENT_PLAN.md
  FINAL_HANDOFF_AND_QA.md
  SRINAGAR_GREYBOX_SETUP.md
  IMPLEMENTATION_STATUS.md
```

## Getting started

1. Install **Unity 6.0.23f1** with the Windows Build Support module.
2. Clone this repository and open the repository root in Unity Hub as a project. The package manifest installs the Universal Render Pipeline dependency.
3. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** or **Input Manager (Old)**. The prototype uses Unity's legacy `Input` API.
4. Wait for Unity to resolve packages and compile scripts. Choose **Tools → GTA India → Generate Srinagar Greybox**.
5. The generator configures the URP asset, creates the bootstrap scene, persistent materials and five additive district cell scenes, then registers the scenes in Build Settings. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.
6. Run **Tools → GTA India → Validate Current Scene**, then run **Tools → GTA India → Run Economy & Save Self-Tests**. Record the actual Unity Console results before treating the project as verified. Use **Tools → GTA India → Build Windows Player** after QA to produce Builds/GTA-INDIA.exe.
7. Follow `Docs/SRINAGAR_GREYBOX_SETUP.md` for controls and the guided gameplay loop. Track remaining QA in `Docs/IMPLEMENTATION_STATUS.md`.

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
- Expanded 360 × 300 m fictionalized Srinagar district blockout with Dal Lake waterfront, Boulevard corridor, Old City bazaar, southern residential garden and riverfront commercial area, including shikara boat silhouettes and Chinar-inspired garden trees.
- Ambient pedestrian routes across the promenade, market, Old City and garden, including pauses, personal-space separation, threat reactions, signal-aware crossings and distance-based LOD.
- Eight kinematic traffic agents across Boulevard and Old City routes, two timed signals, junction reservations, deceleration, basic vehicle spacing and distance-based LOD.
- NPC dialogue, interaction prompts, five purchase counters across the market/commercial district, five job contract destinations, wallet and inventory.
- Three enterable placeholder interiors with paired entry/exit interactions.
- Three linked mission loops with progression gating, including a multi-stage waterfront supply delivery with an intermediate market checkpoint; failed missions can be retried, with a restricted-depot failure condition.
- Mission journal (J) lists locked, available, active and completed missions, current objectives, unlock requirements and rewards.
- Mission-specific pickup and destination interactions, inventory requirements, objective updates and contextual district-map markers.
- Live mission-stage text: the objective changes from collecting the parcel to delivering it after pickup.
- Pickup/inventory reconciliation prevents collecting a second copy after loading a save that already contains the parcel.
- Mission-state restore recovers at most one active mission from saved data.
- Shared entry/exit interaction logic for all generated placeholder interiors.
- Checkpoint, player-health and local save/load (schema v5: position, rotation, cash, inventory, missions, job contracts, reputation, business ownership/revenue, wanted level, checkpoint, time, weather and current health), with v4/legacy migration.
- Vehicle-aware police pursuit prototype with obstacle steering, flashing emergency lights and a close-range arrest/wanted-clear interaction, triggered by a one-shot restricted-depot zone.
- Impact-based vehicle condition, reduced engine output after crashes, player impact damage while driving or on foot, pedestrian panic reactions after impacts, a vehicle-condition HUD readout and a paid repair workshop.
- Directional-light day/night cycle and toggleable particle rain.
- Player HUD with cash, health, wanted level, time, weather, driving speed and inventory status.
- Pause menu with resume, save, load and checkpoint respawn actions.
- Expanded schematic Srinagar district map with player, market, Old City, garden, riverfront, workshop, restricted-area and mission markers.
- Editor scene validator for required scene objects and key references.
- Pause overlay with resume, save, load and checkpoint respawn actions.

## Important limitations

- The generated 360 × 300 m district is a fictionalized blockout, not an accurate map or full representation of Srinagar. All geometry and characters are placeholders.
- The mission, shop, interior, police, health, traffic, vehicle damage and weather systems are early prototypes. There is no full combat/crime loop, NavMesh navigation, advanced pedestrian decision-making, deformable vehicle damage, robust traffic collision response, production UI, cloud saves, or Android optimisation. Five-cell additive streaming is generated by the Editor builder but remains unverified until Unity runtime testing.
- Health and wanted-level systems remain prototype systems; wanted levels are not yet driven by a complete crime/event system.
- Use only original or appropriately licensed assets. If OpenStreetMap data is incorporated, provide required attribution and comply with ODbL terms.
- This is an original project, not affiliated with Rockstar Games. Do not use Rockstar proprietary code, maps, characters, logos, audio or assets.
- The code and generated scene have **not been compiled or runtime-tested in Unity in this environment**. The 97 Editor self-test assertions are authored but not executed. The scene validator is an editor-side structural check, not a substitute for compiling and testing in Unity 6.

## Roadmap

1. Compile and playtest the generated scene; fix all Unity Console errors.
2. Replace primitive placeholders with original/licensed Srinagar environment, character and vehicle assets.
3. Expand mission authoring, NPC schedules, traffic behaviour, police response and city activities.
4. Add combat, safehouses, garages, economy, map and production save slots.
5. Profile and optimise the PC build; then design a separate Android control/performance pass.

## Prototype handoff and QA

See [Docs/FINAL_HANDOFF_AND_QA.md](Docs/FINAL_HANDOFF_AND_QA.md) for the Unity setup sequence, minimum acceptance checks, known release blockers and definition of done. Do not treat committed source code as a verified playable build until the Unity checks have actually passed.
