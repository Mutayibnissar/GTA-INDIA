# GTA-INDIA — prototype handoff and release gate

## Current delivery

The repository contains an original Unity 6 / URP project shell, gameplay-code foundation and an Editor-generated, fictionalized Srinagar greybox workflow. It is a development prototype, not a finished commercial game or production-ready Unity project.

Committed foundations include:
- Third-person movement and camera, vehicle entry/exit and WheelCollider driving.
- A generated district blockout with waterfront, Boulevard corridor, market, Old City, residential/garden and commercial landmarks.
- Waypoint pedestrian and traffic prototypes, timed signals and a basic police response.
- Dialogue, interaction, shops, wallet, inventory, mission progression, checkpoints, local save/load, health, wanted level, day/night, rain and HUD.
- Starter timed job contracts and four purchasable businesses with capped revenue collection.
- Editor scene validation and an Editor self-test menu for economy, persistence, mission, vehicle-condition, traffic and pedestrian checks.

## Required Unity project setup

1. Install Unity 6.0.23f1 with Windows Build Support.
2. Clone this repository and open the repository root in Unity Hub. `Packages/manifest.json` declares the URP dependency.
3. In Project Settings → Player → Other Settings, set Active Input Handling to Both or Input Manager (Old). The current prototype uses the legacy Input API.
4. Let Unity resolve packages and compile. Resolve every Console error before continuing.
5. Run Tools → GTA India → Generate Srinagar Greybox. The builder creates/assigns the URP pipeline, bootstrap scene, persistent materials and five additive district cell scenes, then registers the scenes in Build Settings.
6. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.
7. Run Tools → GTA India → Validate Current Scene and resolve all reported errors.
8. Run Tools → GTA India → Run Economy & Save Self-Tests. Record the actual pass/fail result and Unity version; the source currently contains 97 assertions, but these assertions have not been executed in this environment.
9. Enter Play Mode and complete the acceptance checks below.

## Minimum acceptance checks

### Build and scene
- [ ] Unity imports the scripts without compile errors or missing references.
- [ ] Greybox generator completes and saves the scene.
- [ ] Scene validator reports no errors.
- [ ] Self-test executes and all assertions pass.

### Player and vehicle
- [ ] Player moves, looks, jumps and collides as expected.
- [ ] Camera remains stable near walls and during vehicle entry/exit.
- [ ] Vehicle accelerates, brakes, reverses, steers and remains controllable.
- [ ] WheelCollider references, suspension and ground contact are tuned.
- [ ] Vehicle damage reduces performance; repair restores condition without exceeding maximum health.

### City simulation
- [ ] Pedestrians follow their routes, pause and recover from route edge cases.
- [ ] Traffic agents follow routes without becoming permanently stuck.
- [ ] Traffic signal stop behaviour and queued intersection reservations are observed from each approach direction; current junction control still uses one exclusive conflict zone rather than a movement-compatible lane/turn matrix. Pedestrians must wait on vehicle green/yellow and cross on vehicle red.
- [ ] Police pursuit, arrest range and wanted-level clearing work without physics or navigation failures.

### Missions, economy and persistence
- [ ] All three linked missions can be offered, accepted, completed and rewarded in the intended order, including the waterfront checkpoint sequence. Verify the restricted-depot failure condition and retry reset.
- [ ] Required items are collected and consumed exactly once.
- [ ] Shops reject unaffordable purchases and update wallet/inventory correctly.
- [ ] Each active job shows only its matching destination marker; markers hide after completion or failure.
- [ ] Save/load restores position, rotation, cash, inventory, missions, job contracts, reputation, business ownership/revenue, wanted level, checkpoint, time, weather and health.
- [ ] Corrupt primary save falls back to backup; invalid saves do not partially mutate live state.

### Performance and release
- [ ] Profile CPU, GPU, memory, physics and draw calls on the target PC.
- [ ] Test long sessions, repeated save/load, scene reload and edge-of-world movement.
- [ ] Replace primitive blockout geometry, procedural capsule pedestrians, placeholder vehicles, materials and UI with original or properly licensed production assets.
- [ ] Add production audio/animation assets, accessibility, settings, controller support, NavMesh navigation, movement-compatible traffic phases and performance-verified streaming.
- [ ] Create and test a Windows build on a clean machine.

## Known blockers to calling this a finished game

- The repository now includes a Unity 6.0.23f1 version declaration and URP package manifest, but the project has not been opened in that editor and no resolved package lock or generated scene assets are committed.
- The city is a compact fictionalized blockout, not a detailed or surveyed Srinagar world.
- Characters, vehicles, buildings, roads, signals and UI are placeholders.
- Traffic and pedestrian behaviours are lightweight waypoint prototypes, not production navigation or traffic simulation.
- The project still lacks a complete crime/combat loop, broad mission campaign, rich NPC schedules, production interiors, production audio/animation assets, multiplayer and Android optimisation. Five district cell scenes are generated by the Editor builder but remain unverified until the workflow runs in Unity.
- No Unity Editor is available in this execution environment. Compilation, generated cell scenes, self-tests, Play Mode, profiling and Windows builds therefore remain unverified.

## Definition of done

Do not label the project finished until all minimum acceptance checks pass in Unity, the release blockers above are either implemented or explicitly descoped, and a reproducible Windows build has been tested. Source-code commits alone are not evidence of a playable release.


## Latest systems added

- Save schema v5 unifies jobs, reputation and business ownership with the player save. Schema-v4 migration remains supported.
- Third three-stage mission chain, retryable failed missions, signal-aware pedestrian crossings, and distance LOD for ambient agents.
- Generated world includes audio routing sources but no production audio assets.
- 97 Editor assertion calls are authored, not executed. Unity compilation, scene generation, validator, Play Mode and build remain release gates.


## District streaming acceptance

- [ ] Generate the greybox and confirm five additive district scenes are created under Assets/GTAIndia/Scenes/Cells.
- [ ] Confirm the bootstrap scene is first in Build Settings and all five cell scenes are enabled.
- [ ] Confirm cell scenes load near the player and unload beyond the hysteresis radius without losing player references or breaking collision.
- [ ] Walk/drive across every district boundary repeatedly and profile scene memory and frame time.


## Windows build

- After the generated bootstrap and five cell scenes pass validation, use Tools → GTA India → Build Windows Player.
- The build tool checks that all enabled Build Settings scene files exist and writes Builds/GTA-INDIA.exe.
- The Windows player build has not been run in this environment.
