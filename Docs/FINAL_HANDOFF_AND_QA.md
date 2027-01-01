# GTA-INDIA — prototype handoff and release gate

## Current delivery

The repository contains an original Unity 6 / URP gameplay-code foundation and an Editor-generated, fictionalized Srinagar greybox. It is a development prototype, not a finished commercial game or a complete Unity project template.

Committed foundations include:
- Third-person movement and camera, vehicle entry/exit and WheelCollider driving.
- A generated district blockout with waterfront, Boulevard corridor, market, Old City, residential/garden and commercial landmarks.
- Waypoint pedestrian and traffic prototypes, timed signals and a basic police response.
- Dialogue, interaction, shops, wallet, inventory, mission progression, checkpoints, local save/load, health, wanted level, day/night, rain and HUD.
- Starter timed job contracts and four purchasable businesses with capped revenue collection.
- Editor scene validation and an Editor self-test menu for economy, persistence, mission, vehicle-condition, traffic and pedestrian checks.

## Required Unity project setup

1. Install a current Unity 6 editor with the 3D (URP) template.
2. Create a clean 3D URP project.
3. Copy the repository's entire `Assets/GTAIndia` folder into the new project's `Assets` folder.
4. In Project Settings → Player → Other Settings, set Active Input Handling to Both or Input Manager (Old). The current prototype uses the legacy Input API.
5. Let Unity finish importing and compiling. Resolve every Console error before continuing.
6. Run Tools → GTA India → Generate Srinagar Greybox.
7. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.
8. Run Tools → GTA India → Validate Current Scene and resolve all reported errors.
9. Run Tools → GTA India → Run Economy & Save Self-Tests. Record the actual pass/fail result and Unity version; the source currently contains 89 assertions, but these assertions have not been executed in this environment.
10. Enter Play Mode and complete the acceptance checks below.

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
- [ ] Traffic signal stop behaviour is observed from each approach direction; current signal logic is a simple proximity/direction prototype, not a full intersection controller.
- [ ] Police pursuit, arrest range and wanted-level clearing work without physics or navigation failures.

### Missions, economy and persistence
- [ ] All three linked missions can be offered, accepted, completed and rewarded in the intended order, including the waterfront checkpoint sequence.
- [ ] Required items are collected and consumed exactly once.
- [ ] Shops reject unaffordable purchases and update wallet/inventory correctly.
- [ ] Save/load restores position, rotation, cash, inventory, missions, wanted level, checkpoint, time, weather and health.
- [ ] Corrupt primary save falls back to backup; invalid saves do not partially mutate live state.

### Performance and release
- [ ] Profile CPU, GPU, memory, physics and draw calls on the target PC.
- [ ] Test long sessions, repeated save/load, scene reload and edge-of-world movement.
- [ ] Replace primitive blockout geometry, capsule pedestrians, placeholder vehicles, materials and UI with original or properly licensed production assets.
- [ ] Add audio, animation, accessibility, settings, controller support, robust navigation, traffic rules, streaming and production-quality save management.
- [ ] Create and test a Windows build on a clean machine.

## Known blockers to calling this a finished game

- The repository does not yet provide a complete Unity project shell with verified ProjectSettings and package lock state; the documented workflow imports Assets into a new Unity 6 URP project.
- The city is a compact fictionalized blockout, not a detailed or surveyed Srinagar world.
- Characters, vehicles, buildings, roads, signals and UI are placeholders.
- Traffic and pedestrian behaviours are lightweight waypoint prototypes, not production navigation or traffic simulation.
- The project still lacks a complete crime/combat loop, broad mission campaign, rich NPC schedules, interiors, complete economy, production audio/animation pipeline, district cell scene generation and additive streaming, multiplayer and Android optimisation.
- No Unity Editor is available in this execution environment. Compilation, scene generation, self-tests, Play Mode, profiling and Windows builds therefore remain unverified.

## Definition of done

Do not label the project finished until all minimum acceptance checks pass in Unity, the release blockers above are either implemented or explicitly descoped, and a reproducible Windows build has been tested. Source-code commits alone are not evidence of a playable release.


## Latest systems added

- Save schema v5 unifies jobs, reputation and business ownership with the player save. Schema-v4 migration remains supported.
- Third three-stage mission chain, retryable failed missions, signal-aware pedestrian crossings, and distance LOD for ambient agents.
- Generated world includes audio routing sources but no production audio assets.
- 89 Editor assertion calls are authored, not executed. Unity compilation, scene generation, validator, Play Mode and build remain release gates.


## District streaming acceptance

- [ ] Generate the greybox and confirm five additive district scenes are created under Assets/GTAIndia/Scenes/Cells.
- [ ] Confirm the bootstrap scene is first in Build Settings and all five cell scenes are enabled.
- [ ] Confirm cell scenes load near the player and unload beyond the hysteresis radius without losing player references or breaking collision.
- [ ] Walk/drive across every district boundary repeatedly and profile scene memory and frame time.
