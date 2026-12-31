# GTA-INDIA — Deep-Dive Audit 02: Unity Candidates & Integration Decisions

Audit date: 2027-01-01

This report extends `Docs/REPOSITORY_AUDIT.md`. Findings are based on public README/documentation and selected source files. None of the external projects has been imported, compiled, or play-tested inside GTA-INDIA.

## Executive decision

Keep **GTA-INDIA (Unity 6 / URP / PC-first)** as the canonical production repository. Do not merge whole projects. Several newly discovered repositories have overlapping ambitions, but their own documentation says code is uncompiled or untested. Treat them as design/code references until they pass isolated builds and licence review.

The most useful new discovery is **APNA MOHALLA**: its architecture describes a pure-C# economy/simulation core, event-driven systems, save migration, Indian daily-life interactions and procedural street generation. It is a strong design reference for expanding GTA-INDIA's currently lighter economy and lifestyle layer. It is not yet verified as a working game.

## Newly discovered candidate repositories

| Repository | Evidence inspected | Potential value | Decision |
|---|---|---|---|
| https://github.com/Dalvishreyas14/apna-mohalla-game | README, Architecture, Status | Unity 6 URP; pure-data game models; event bus; wallet/cash/bank/UPI; bills, needs, jobs, shops, daily-life interactions; procedural Indian street and interiors; save validation and 30+ claimed EditMode tests | **Highest-priority reference.** Review pure-C# systems and tests. No direct copy until licence and test status are verified. Its own status says not compiled or play-tested. |
| https://github.com/Ujjwal-ray/Indian-Life-Simulator-Unity-game | README, Architecture, Checklist | Unity 6.3 LTS URP; modular Core/Game/Editor assemblies; save slots, atomic backup/checksum, input abstraction, scene flow, town generator and mobile performance ideas | **High-priority architecture reference.** Its checklist says Phase 1 is written but not tested; no pedestrians, traffic or driving yet. |
| https://github.com/kumarroushan6859-spec/OWG-India-Project | README | Broad Indian-world feature ideas: economy, railway, history, missions, NPCs, multiplayer and parkour | **Concept reference only.** README claims are not implementation evidence; inspect source before assigning engineering value. |
| https://github.com/DK4695162-glitch/Desi-Life-The-Living-Legacy | README | Indian village/city life-sim direction | **Low priority.** README is only a one-line project description; implementation not established. |
| https://github.com/Shivamspectral/Indian-Open-World-Driving | GitHub search metadata | Name suggests Indian open-world driving | **Reject for now.** GitHub reports the repository is empty. |
| https://github.com/vishaldev24/zhb-gta | Source file listing | Three.js digital-twin scene with building detail, procedural city, vegetation, vehicle and pedestrian presentation | **Reference only.** Web/Three.js code is not a Unity gameplay module. |

## Deeper source-level findings

### 1. Existing GTA-INDIA foundation

The current README describes a Unity 6 URP project with a fictionalized 360 × 300 m Srinagar greybox and a PC-first direction. It includes early implementations for player movement, WheelCollider vehicles, pedestrians, traffic signals, traffic agents, police response, mission progression, dialogue, wallet, inventory, shops, interiors, save/load, wanted level, time-of-day, rain and HUD.

Selected source review:
- `VehicleController.cs`: four WheelCollider layout; rear-wheel drive; opposite-direction input first brakes before reverse; speed-dependent steering; traction scaling based on wheel slip; anti-roll forces; damage multiplier; downforce.
- `TrafficVehicleAI.cs`: waypoint-based kinematic movement; traffic-signal stop check; sphere-cast vehicle-ahead check; simple acceleration.
- `README.md`: explicitly says the prototype has not been compiled or runtime-tested in Unity in the current environment.

**Assessment:** This is a useful vertical-slice skeleton, but vehicle dynamics and traffic are still greybox-level. Before expanding features, the project needs a reproducible Unity import, compile, scene-generation and play-test pass.

### 2. APNA MOHALLA

Its architecture separates pure C# models from MonoBehaviours and describes an event-driven design. Its current feature list includes an Indian street, a small number of enterable interiors, needs, wallet/bank/UPI, rent and electricity bills, a manual labour job, a short tutorial chain, pedestrians and day/night.

**What to study first:**
- `GameClock`, `Wallet`, `BillsLedger`, `NeedsModel`, `GameSession` and event bus patterns.
- Atomic save/backup and versioning strategy.
- Data-driven catalogues and separation between simulation state and scene presentation.
- Tests for money formatting, clock, needs, save/load and progression.

**Do not import wholesale:** It is a separate project with a different fictional city and its own generated scene. Its status says it has not been compiled or play-tested. Its architecture is a promising pattern, not proof of correctness.

### 3. Indian Life Simulator

The project documents a clean assembly split: Core for rules/data, Game for scene runtime, Editor for setup/build tools, and Tests for unit/play-mode checks. It describes input abstraction, scene flow, JSON saves with backups and checksums, and merged city-block meshes.

**What to study:** assembly boundaries, testable economy/simulation models, input abstraction and save corruption recovery. Its checklist explicitly says its Phase 1 systems have not been tested; driving, traffic, jobs, businesses and pedestrians are not started.

### 4. Unreal GTA India

Selected C++ source confirms real implementation detail rather than only a feature-list claim:
- `GIBike.cpp` includes a custom bike/vehicle actor with mesh overrides, passenger placement, engine audio, mounting/dismounting, throttle, steering, lean, collision response and damage hooks.
- `GICharacterMovement.cpp` includes custom swimming, diving and climb-out movement logic.

These are useful examples for the design of a richer vehicle and movement model. They cannot be pasted into Unity; port the behaviour in C# only if the licence permits and the implementation is worth the engineering cost.

### 5. ZHB GTA

The scene source listing contains `buildingDetails.ts`, `gtaVehicleController.ts`, `livingCity.ts`, `organicTrees.ts`, `realisticWorld.ts` and `surfaceTextures.ts`. These files may help inform procedural city composition and visual reference workflows. They are Three.js/TypeScript-oriented, not drop-in Unity systems.

## Updated compatibility / priority matrix

| System | Best current source | GTA-INDIA action | Priority |
|---|---|---|---|
| Vehicle physics | GTA-INDIA VehicleController + Unreal GIBike reference | Keep Unity controller; add test track, tuning profiles, bike-specific controller, suspension/grounding and telemetry | P0 |
| Traffic | GTA-INDIA TrafficVehicleAI + ZHB city reference | Replace waypoint-only prototype over time with lane graph, junction reservations, queueing and route selection | P0 |
| Economy / wallet | APNA MOHALLA design reference | Create a pure-C# economy domain model; connect wallet, shop, jobs and mission rewards via events | P1 |
| Save architecture | APNA MOHALLA and Indian Life Simulator references | Versioned save schema, migration tests, atomic write, backup recovery and validation | P1 |
| Pedestrian / NPC AI | Unreal GTA India animation-budget reference; GTA-INDIA walker | Add schedules, state machines, pooling, LOD and update budgets; do not start with large crowd counts | P1 |
| Indian daily life | APNA MOHALLA + Indian Life Simulator concepts | Add hunger/thirst/rest, rent, work, shops and local interactions only after core loop tests | P2 |
| World generation | ZHB scene references + GTA-INDIA Srinagar builder | Build data-driven district blocks, road graph and asset catalogue; maintain original Kashmir setting | P1 |
| Missions | GTA-INDIA mission manager + APNA MOHALLA tutorial pattern | Make missions data-driven with prerequisites, objectives, rewards and save-safe state | P1 |
| Swim / traversal | Unreal GTA India movement reference | Port only if waterways and shoreline gameplay become part of the first district slice | P3 |

## Licence and reuse status

A repository without a declared licence is not automatically reusable. No external code or asset from these new candidates is approved for copying based on this audit. Check repository-level and asset-specific licences, third-party notices, model/audio provenance and any data-provider terms. OpenStreetMap-derived content requires appropriate attribution and ODbL compliance. Keep a source/provenance record for every approved third-party item.

## Next engineering sprint (do not add more feature breadth yet)

1. **Baseline QA:** Open the current project in the declared Unity 6 editor, generate Srinagar greybox, compile, run validator and capture the first Play-mode smoke-test checklist.
2. **Test harness:** Add EditMode tests for wallet, mission progression, save round-trip, wanted-state transitions and traffic route configuration.
3. **Vehicle test track:** Create repeatable acceleration, braking, steering, slope and collision tests. Record frame rate and speed metrics.
4. **Traffic test scene:** Test signals, route loops, spacing, blocked road and vehicle despawn/respawn.
5. **Architecture extraction:** Design a pure-C# simulation layer for wallet/economy/mission/save data; do not transplant third-party code yet.
6. **Licence audit:** Verify licences and third-party asset credits for every candidate before any integration pull request.

## Evidence limitations

- GitHub repository search is discovery, not an exhaustive catalogue. Search results are ranked and subject to API limits; additional language and keyword searches are needed.
- Documentation and selected source files were inspected, not full repositories.
- No external candidate was cloned, imported into Unity, compiled, or play-tested.
- No third-party code/assets were copied into GTA-INDIA in this sprint.
