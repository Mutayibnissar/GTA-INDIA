# GTA-INDIA — 30-step implementation status

This checklist records code committed to `main`. **Implemented** means source code and/or scene-generator wiring has been committed; it does not mean Unity compilation or Play Mode testing has passed. Unity 6 verification remains an explicit release gate.

## 20 workstreams

1. Player movement — implemented in code.
2. Third-person camera — implemented in code.
3. Vehicle physics controller — implemented in code; tuning pending.
4. Vehicle entry and exit — implemented in code.
5. Srinagar-inspired greybox — procedural generator committed.
6. Dal Lake waterfront and promenade — generated placeholder geometry.
7. Market and residential blockout — generated placeholder geometry.
8. Pedestrian waypoint movement — implemented in code and generator.
9. Boulevard waypoint traffic — implemented in code and generator.
10. Timed traffic signal — implemented in code; traffic stop check wired.
11. Player interaction prompts — implemented in code.
12. NPC dialogue — implemented in code and generator.
13. Wallet/economy foundation — implemented in code.
14. Inventory foundation — implemented in code.
15. Shop purchase interaction — implemented in code and generator.
16. Enterable shop interior — paired teleport door prototype generated.
17. Mission manager and offer/accept flow — implemented in code.
18. Mission objective and reward — trigger and cash reward wired.
19. Checkpoint, health, save/load — prototype systems committed and partly wired.
20. Wanted/police, time-of-day, rain and editor validation — prototype code committed and scene wiring added.

## Additional HUD and driving usability work

- Cash, health, wanted, time, weather and vehicle speed HUD — committed.
- Schematic Srinagar district map with player and landmark markers — committed.
- Map visibility/expanded view controls — committed.
- Keep player HUD and save components active while entering a vehicle — committed; Play Mode verification pending.
- Expanded local save/load to persist position, rotation, cash, inventory, mission progress, wanted level, checkpoint, time and weather; saving/loading is blocked while driving — committed; Play Mode test pending.

## HUD and driving usability milestone

| # | Feature | Status |
|---:|---|---|
| 31 | Add cash, health, wanted, clock and weather HUD | Committed |
| 32 | Add schematic Srinagar district map with player/landmark markers | Committed |
| 33 | Add map show/hide and expanded-map controls | Committed |
| 34 | Add on-foot/driving state and vehicle speed readout | Committed |
| 35 | Keep player HUD active while entering/exiting vehicles | Committed; Unity Play Mode test pending |
| 36 | Hide delivery destination marker when the delivery mission is not active | Committed |
| 37 | Add collectable delivery parcel and inventory requirement at destination | Committed; Play Mode test pending |
| 38 | Persist rotation, wanted level, checkpoint, time and weather in local saves | Committed; Play Mode test pending |

## 30 implementation steps

| # | Step | Status |
|---:|---|---|
| 01 | Establish Unity 6 URP repository structure and setup documentation | Committed |
| 02 | Add third-person player movement | Committed |
| 03 | Add orbit camera and cursor control | Committed |
| 04 | Add WheelCollider vehicle controller | Committed; tuning pending |
| 05 | Add vehicle entry/exit session flow | Committed |
| 06 | Generate Dal Lake, promenade and Boulevard greybox | Committed |
| 07 | Generate market, connector roads and courtyard blockout | Committed |
| 08 | Add pedestrian waypoint routes and agents | Committed |
| 09 | Add kinematic traffic routes and agents | Committed |
| 10 | Add timed traffic signal and red-light stopping | Committed; playtest pending |
| 11 | Add player interaction scanning and prompts | Committed |
| 12 | Add reusable world-interactable base | Committed |
| 13 | Add dialogue UI and keyboard choice handling | Committed |
| 14 | Add named NPC dialogue and mission offer | Committed |
| 15 | Add wallet and cash transactions | Committed |
| 16 | Add inventory item tracking | Committed |
| 17 | Add shop counter and kahwa purchase | Committed |
| 18 | Add paired enter/exit building interaction | Committed; playtest pending |
| 19 | Add mission registration and accept flow | Committed |
| 20 | Add destination trigger and mission reward | Committed; playtest pending |
| 21 | Add checkpoint storage and respawn | Committed; playtest pending |
| 22 | Add player health interface | Committed; damage sources not yet designed |
| 23 | Add local save/load for position and gameplay state | Committed; playtest pending |
| 24 | Add wanted-level state and decay | Committed; crime events not yet wired |
| 25 | Add basic police pursuit prototype | Committed; playtest pending |
| 26 | Add directional-light day/night cycle | Committed; visual tuning pending |
| 27 | Add toggleable rain particle effect | Committed; visual tuning pending |
| 28 | Add editor scene validator | Committed; run in Unity |
| 29 | Update controls, setup guide and development documentation | Committed |
| 30 | Compile, generate scene, run validator and complete Play Mode QA | **Pending Unity 6 test** |

## Required local verification

1. Use Unity 6 with the 3D URP template and set Active Input Handling to Both or Input Manager (Old).
2. Copy `Assets/GTAIndia` into the Unity project's Assets folder.
3. Generate the scene from **Tools → GTA India → Generate Srinagar Greybox**.
4. Run **Tools → GTA India → Validate Current Scene** and resolve all Console errors.
5. Follow the guided gameplay loop in `SRINAGAR_GREYBOX_SETUP.md`.
6. Report the full first Console error (if any) and the Unity version so the next code correction can target the actual issue.

## Not complete / future production work

Photoreal assets, animation, audio, NavMesh and crowd avoidance, realistic traffic and collisions, complete police/crime/combat loop, branching missions, robust save slots, full interiors, a production-grade minimap, controller support, Android optimisation, and a distributable build are not included in this prototype batch. The current HUD/map are functional greybox placeholders.
