# GTA-INDIA — implementation status

This checklist records code committed to `main`. **Implemented** means source code and/or scene-generator wiring has been committed; it does not mean Unity compilation or Play Mode testing has passed. Unity 6 verification remains an explicit release gate.

## Implemented workstreams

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

## Recent mission and persistence hardening

- Mission objective text now changes after the parcel is collected, so the HUD reflects the next action.
- Parcel pickup checks the player's inventory and hides itself if the saved inventory already contains the parcel, preventing duplicate collection after loading.
- Mission state restoration now selects at most one active mission and clears accidental extra active flags in malformed/older save data.
- The delivery destination still requires the parcel and consumes it on successful delivery.
- Save data now includes current player health, and loading restores it within the configured health range.
- The save key has been advanced to v3 because the serialized payload gained a health field; earlier v2 prototype saves are intentionally not read by the new build.
- The generated scene validator now requires the pause menu component.
- These changes are committed; Unity Play Mode verification remains pending.

## Driving and city-life behaviour milestone

- Reworked player vehicle handling with forward/reverse speed limits, braking-before-direction-change, speed-sensitive steering, traction scaling, downforce and anti-roll force.
- Added greybox wheel friction profiles and improved Rigidbody solver settings in the scene generator.
- Pedestrians now attempt simple steering around obstacles and maintain separation from nearby pedestrian agents.
- Traffic agents now approach red/yellow signals with a decelerating stop and use a forward sphere cast to avoid driving into another traffic agent.
- The traffic signal now changes its visible material colour and displays its state/countdown above the pole when visible to the camera.
- These are lightweight prototype behaviours; they still need in-Unity tuning and do not replace NavMesh, full traffic rules or collision-aware simulation.

## Five-system expansion milestone

- Pedestrian behaviour now includes waypoint dwell time, simple obstacle steering, personal-space separation and a flee response when the player or player-driven vehicle approaches.
- Player vehicle impacts reduce a condition value; engine output scales down as condition falls. Severe impacts can damage the player while driving or on foot; pedestrians flee briefly after being struck. The HUD displays vehicle condition.
- Police response now follows the player vehicle when occupied, steers around simple obstacles, flashes emergency lights during pursuit and clears wanted status when it reaches arrest range. A restricted-depot trigger can raise wanted level for an in-game pursuit test.
- The market now has five interactive purchase counters and the district includes additional paired entry/exit doors for an Old City craft house and a southern garden cafe. A vehicle workshop provides a paid full repair service.
- The generated district footprint has expanded to 360 × 300 metres, with Old City and southern roads, commercial/residential landmarks, added pedestrian loops, two traffic routes and a second timed signal. The schematic map bounds and landmarks have been updated.
- The scene validator now checks minimum counts for pedestrian, traffic, shop, door and signal content, plus vehicle damage, repair workshop and wanted-trigger components.
- These are implemented source and generator changes. Unity compilation, scene generation, physics tuning and Play Mode acceptance tests are still required; this environment cannot run Unity Editor.

## Mission journal milestone

- Added a J-key mission journal showing every registered mission, its available/in-progress/completed state, current objective, description and reward.
- The journal reads the existing MissionManager state, so it reflects mission acceptance, objective updates, completion and save restoration without duplicating mission data.
- The generated player receives the journal component and the scene validator requires it. Unity UI layout and Play Mode testing remain pending.

## Two-mission district milestone

- Added a second side mission, **A Phone Returned**, offered by Amin the Old City craft merchant.
- The player collects a lost phone in the Old City and returns it to its owner at the South Garden Cafe for ₹500.
- Generalised the existing pickup and destination trigger so multiple mission IDs, item IDs, objective text and missing-item prompts can share the same interaction components.
- Added contextual pickup and destination markers to the district map while the phone mission is active.
- The scene validator now requires two mission givers, two pickup objects and two destination triggers.
- Mission acceptance, inventory and completion use the existing save-backed mission/inventory systems. Unity compilation and Play Mode testing remain pending.

## Mission progression milestone

- Added prerequisite-aware mission availability. The lost-phone return mission is locked until the market parcel delivery is completed.
- NPC mission givers now explain the missing prerequisite instead of silently falling back to generic dialogue.
- The mission journal distinguishes locked missions from available missions and displays the requirement needed to unlock each one.
- Mission acceptance and save restoration both enforce prerequisites, preventing a saved or manually accepted mission from bypassing the intended sequence.
- Unity compilation, dialogue interaction and save/load regression tests remain pending.

## Pause-menu milestone

- Added a keyboard pause overlay on P with resume, save, load and checkpoint respawn buttons.
- Gameplay time pauses while the overlay is open; the menu remains interactive and restores the prior time scale/cursor state on resume.
- Save/load and checkpoint respawn actions are disabled while driving.
- Editor generation now attaches the pause component to the player. Unity Play Mode verification remains pending.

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
| 39 | Update the mission HUD objective after parcel pickup | Committed; Play Mode test pending |
| 40 | Reconcile parcel pickup with saved inventory and sanitise restored active missions | Committed; Play Mode test pending |
| 41 | Add pause overlay and pause-safe menu input | Committed; Play Mode test pending |
| 42 | Add save/load and checkpoint actions to pause menu | Committed; Play Mode test pending |
| 43 | Persist current player health in local save data | Committed; Play Mode test pending |
| 44 | Validate pause-menu presence in generated scenes | Committed; Editor validation pending |
| 45 | Add speed-sensitive steering, reverse and braking to player vehicle | Committed; vehicle tuning pending |
| 46 | Add traction scaling, downforce and anti-roll stability | Committed; vehicle tuning pending |
| 47 | Add pedestrian obstacle and personal-space avoidance | Committed; Play Mode test pending |
| 48 | Add traffic signal compliance and vehicle spacing | Committed; Play Mode test pending |
| 49 | Display traffic signal state and countdown | Committed; Play Mode test pending |
| 50 | Tune generated wheel friction and vehicle Rigidbody solver settings | Committed; vehicle tuning pending |
| 51 | Add pedestrian waypoint dwell and ambient behaviour | Committed; Play Mode test pending |
| 52 | Add pedestrian reaction to nearby player/vehicle | Committed; Play Mode test pending |
| 53 | Add impact-based vehicle condition and engine degradation | Committed; collision tuning pending |
| 54 | Apply player impact damage during severe vehicle collisions | Committed; Play Mode test pending |
| 55 | Display vehicle condition in driving HUD | Committed; Play Mode test pending |
| 56 | Add vehicle-aware police pursuit and arrest range | Committed; AI tuning pending |
| 57 | Add flashing police emergency lights | Committed; lighting test pending |
| 58 | Add market/commercial purchase counters and enterable interiors | Committed; interaction test pending |
| 59 | Expand district roads, landmarks, pedestrian and traffic routes | Committed; scene-generation test pending |
| 60 | Expand schematic map and strengthen scene validation | Committed; Editor validation pending |
| 61 | Add restricted-area trigger to activate wanted/police response | Committed; Play Mode test pending |
| 62 | Add paid vehicle repair workshop and condition restoration | Committed; interaction test pending |
| 63 | Add workshop and restricted-depot map markers | Committed; map test pending |
| 64 | Validate the five shops, repair service and wanted trigger | Committed; Editor validation pending |
| 65 | Add second side mission with independent pickup and destination | Committed; Play Mode test pending |
| 66 | Generalise mission pickup/objective interactions for reusable missions | Committed; Play Mode test pending |
| 67 | Add active side-mission map markers and validate mission content | Committed; Editor validation pending |
| 68 | Add mission journal with mission states, objectives and rewards | Committed; Play Mode test pending |
| 69 | Wire mission journal into generated player and scene validator | Committed; Editor validation pending |
| 70 | Add prerequisite-gated mission progression | Committed; Play Mode test pending |
| 71 | Explain locked mission requirements in NPC dialogue and journal | Committed; Play Mode test pending |
| 72 | Reject zero/negative wallet spending and prevent cash overflow | Committed; self-test pending |
| 73 | Sanitize inventory restore data and merge duplicate item IDs | Committed; self-test pending |
| 74 | Prevent inventory quantity overflow and invalid item mutations | Committed; self-test pending |
| 75 | Add signed schema-v4 saves with finite-number validation | Committed; Unity verification pending |
| 76 | Preserve a last-known-good local save backup and fallback load path | Committed; recovery test pending |
| 77 | Retain compatibility with legacy v3 save payloads | Committed; migration test pending |
| 78 | Add Editor self-tests for economy, mission progression and save recovery | Committed; 38 assertions authored, not yet executed |
| 79 | Clamp traffic signal phase durations and expose runtime phase controls | Committed; self-test pending |
| 80 | Preserve traffic signal countdown through frame-time overshoot | Committed; Play Mode test pending |
| 81 | Filter null traffic waypoints and safely handle empty routes | Committed; self-test pending |
| 82 | Add Editor self-tests for traffic signal and route configuration | Committed; 46 assertions authored, not yet executed |
| 83 | Validate all four vehicle wheel references and wheel physics dimensions | Committed; Editor validation pending |
| 84 | Validate traffic agents have complete waypoint routes | Committed; Editor validation pending |
| 85 | Sanitise mission records and reject duplicate or invalid mission IDs | Committed; self-test pending |
| 86 | Reject cyclic mission prerequisite dependencies | Committed; self-test pending |
| 87 | Clone mission state on save export/import and recover one active mission | Committed; self-test pending |
| 88 | Clamp vehicle condition settings and repair inputs | Committed; self-test pending |
| 89 | Expand Editor self-test coverage to 54 assertions | Committed; not yet executed |

## Economy and save-data reliability milestone

- Wallet spending now rejects zero/negative amounts and additions saturate rather than overflowing the cash balance.
- Inventory operations now filter invalid entries, merge duplicate item IDs during restore and prevent quantity overflow.
- Save data now uses schema v4 with a signature, finite-number validation, primary/backup fallback and legacy v3 loading.
- Added a Unity Editor self-test menu covering wallet, inventory, mission progression, save/load round-trip, corrupted-save recovery and legacy migration (38 assertions authored).
- These changes are committed. The self-test has not yet been executed in Unity; compilation and runtime verification remain mandatory.

## Traffic reliability milestone

- Traffic signals now clamp all phase durations to a safe minimum, expose controlled runtime phase/duration configuration and retain the Green → Yellow → Red cycle.
- Signal countdown transitions account for frame-time overshoot instead of discarding all excess elapsed time.
- Traffic route configuration now filters null waypoints, safely accepts empty routes, clamps movement settings and begins newly configured routes from rest.
- The Editor self-test now includes traffic signal phase/countdown and route-configuration assertions (46 assertions authored in total).
- These changes are committed. Unity Editor compilation and Play Mode testing remain pending; no traffic-driving behaviour is marked verified.

## Pedestrian scene-validation milestone

- The Editor scene validator now checks every PedestrianWalker route for an empty waypoint list and missing waypoint references, in addition to its existing vehicle and traffic checks.
- This is a committed static scene check; generated-scene validation has not yet been executed in Unity.

## Pedestrian route and lifecycle milestone

- Pedestrian route configuration now filters null waypoint references and safely accepts empty routes without permanently disabling the component.
- Movement settings and dwell-time ranges are clamped to safe values.
- Player lookup is retried when needed, and route validity is checked before movement to avoid stale waypoint references.
- Added Editor self-test coverage for valid and empty pedestrian route configuration.
- Unity Play Mode movement, crowd density and collision avoidance still require in-engine tuning.

## Mission and vehicle-condition hardening milestone

- Mission registration, lookup and import now sanitize null/blank records, duplicate IDs, missing text and negative rewards.
- Mission prerequisite setup now ignores invalid references and rejects dependency cycles instead of creating permanently locked mission chains.
- Mission save export/import now clones mission records, avoiding shared mutable state between runtime and save payloads.
- Mission recovery permits only one active mission and clears invalid or duplicate accepted flags.
- Vehicle damage settings now clamp to safe ranges; repair ignores NaN/infinite amounts and cannot raise condition above maximum health.
- Added Editor self-test coverage for mission import sanitisation, single-active recovery, export isolation, prerequisite-cycle rejection and vehicle repair bounds.
- The self-test has since expanded to 90 authored assertions. They remain unexecuted until run inside Unity Editor.

## Vehicle and traffic scene-validation milestone

- The scene validator now checks all four wheel-collider references on every VehicleController, positive wheel radius and suspension travel, and a valid positive Rigidbody mass.
- The validator now checks each traffic agent's serialized waypoint route for an empty route or missing waypoint references.
- These checks are committed as Editor validation only. They have not been run against a Unity-generated scene in this environment.


## Open-world systems development milestone

- Added `TrafficIntersection`, a single-conflict-zone reservation controller with a FIFO vehicle queue, stale-agent pruning and reservation timeout. Traffic agents can request and release a junction reservation; the greybox builder now attaches controllers to the Boulevard and Old City signal objects.
- Added Boulevard edge guides and crosswalk placeholder markings. This is a first lane-marking pass, not a complete lane graph, stop-line system or multi-phase conflict matrix.
- Added a persistent starter job board with courier, market, garage, shop and driver contract definitions. Job acceptance, completion, failure, cooldown state and one-time cash payout are implemented; job records currently persist in a separate PlayerPrefs payload.
- Added a job board interaction and a courier destination trigger to the generated greybox.
- Added additive district scene streaming with load/unload hysteresis, plus an optional pedestrian Animator driver and a central ambience/music volume router.
- Extended Editor self-tests to cover intersection reservation ordering and one-time job payouts. The source contains 97 assertion calls; none have been executed in Unity in this environment.
- Extended scene validation to require intersection controllers, a job board, a job completion trigger and a JobManager.

### Remaining limitations

- Junction reservations currently serialize one conflict zone; they do not yet model compatible turn movements, separate stop-line geometry, lane-specific signal phases or pedestrian signal priority.
- Job definitions are starter data and the courier destination is a single greybox contract. There is not yet a complete job UI, timed task simulation, reputation progression or integrated job state in the main schema-v4 save envelope.
- WorldCellStreamer is now configured by the greybox builder. Running Generate Srinagar Greybox is designed to split static geometry into five additive district cell scenes, create persistent material assets and add the scenes to Build Settings. The generated scenes are not checked into the repository because Unity Editor has not been run here; runtime streaming remains unverified.
- The audio router and Animator driver are integration points; no production audio clips, mixer asset, character rigs or animation controllers are included.
- Full LOD, pooling, pathfinding, crowd schedules, vehicle lane changing, mission branches, production art and platform profiling remain future implementation work.

## Required local verification

1. Use Unity 6 with the 3D URP template and set Active Input Handling to Both or Input Manager (Old).
2. Copy `Assets/GTAIndia` into the Unity project's Assets folder.
3. Generate the scene from **Tools → GTA India → Generate Srinagar Greybox**.
4. Run **Tools → GTA India → Validate Current Scene** and resolve all Console errors.
5. Follow the guided gameplay loop in `SRINAGAR_GREYBOX_SETUP.md`.
6. Test save/load after accepting a mission, after collecting the parcel, and after completing delivery. Confirm the parcel cannot be collected twice and the objective text matches the mission stage.
7. Report the full first Console error (if any) and the Unity version so the next code correction can target the actual issue.

## Not complete / future production work

Photoreal assets, animation, audio, NavMesh and crowd avoidance, realistic traffic and collisions, complete police/crime/combat loop, branching missions, robust save slots, full interiors, a production-grade minimap, controller support, Android optimisation, and a distributable build are not included in this prototype batch. The current HUD/map are functional greybox placeholders.


## Contract timing and mission checkpoint milestone

- Job contracts now enforce one active contract at a time, use UTC-based deadlines, automatically fail overdue contracts and apply cooldowns after completion or failure.
- Job definitions now enforce minimum reputation requirements; reputation can be set through the JobManager API. A complete reputation progression loop and HUD are still pending.
- Job persistence has moved to a v2 key and migrates existing v1 job records forward. The job board still needs a richer selection UI and multiple configured destinations.
- Added a reusable `MissionObjectiveTrigger` for advancing the active mission objective or completing the mission when the player enters a configured trigger volume.
- These changes are committed source code only. Unity compilation, Editor self-tests, scene wiring and Play Mode timing checks have not been run here.


## Business ownership and contract progression milestone

- Added four purchasable local businesses: Dal Waterfront Kahwa Stall, Old City Craft Kiosk, Neighbourhood Bakery Counter and Jhelum Tea House.
- Business acquisition deducts the purchase price from the player wallet. Owned businesses accrue capped hourly revenue, including a maximum 24-hour offline accrual window, and the player must visit the business to collect earnings.
- Business ownership and stored revenue persist in a separate PlayerPrefs payload. This is not yet merged into the main schema-v4 save envelope or a cloud-save system.
- Added four business interaction points to the generated greybox and scene validation for the BusinessManager and all four locations.
- Job contracts now enforce one active contract, UTC deadlines, automatic overdue failure, cooldowns and minimum reputation gates. Completed jobs now award reputation, which unlocks higher-tier contracts; reputation changes are persisted. A full reputation level progression UI is still pending.
- Extended the existing world mission trigger to support intermediate objective checkpoints as well as final completion. Removed a duplicate MissionObjectiveTrigger class that would have caused ambiguous type resolution in Editor scripts.
- WorldCellStreamer checks Build Settings before loading. The Editor builder now generates five district cell scenes (Central, Waterfront, Old City, Garden and Riverfront), assigns load/unload radii and registers them in Build Settings. The builder and streaming flow still require Unity Editor execution and Play Mode verification.
- Editor self-tests now contain 97 assertion calls, including timed-job failure and business purchase/accrual/collection checks. These are authored, not executed.
- All work in this milestone is committed source code. Unity compilation, scene generation, self-tests, validator and Play Mode checks remain outstanding.


## Reputation HUD and contract-board usability

- Completed starter contracts now award both cash and reputation points. Higher-tier garage, shop and driver contracts require reputation thresholds; reputation is stored in the job-board save payload.
- The job board explains when another contract is already active and displays reputation requirements when higher-tier contracts remain locked.
- The gameplay HUD now displays the current reputation score and active contract alongside cash, health, time and wanted status.
- These additions are committed but remain subject to Unity compilation and Play Mode testing.


## Junction reservation ownership hardening

- Traffic agents now verify that the intersection controller still recognises them as the reservation owner before entering.
- A reservation timeout no longer revokes ownership while a vehicle is physically inside the conflict zone; the timeout is extended until the vehicle clears the junction.
- Editor self-tests now check reservation ownership before and after FIFO hand-off. The source contains 97 assertions, not executed.


## Latest connected-world milestone

- Unified local save schema v5 now snapshots mission state, inventory, wallet, job records, reputation and business ownership/revenue. Schema-v4 and legacy schema-0 payloads remain loadable.
- Added a third linked mission, "A Taste of the Waterfront", with a pickup, intermediate market checkpoint and final waterfront delivery. It unlocks after the first two missions.
- Mission failures now retain a failure reason and can be retried when prerequisites remain satisfied.
- Added signal-aware pedestrian crossings at Boulevard and Old City. Pedestrians wait during vehicle green/yellow and cross during vehicle red.
- Added distance-based CPU/renderer LOD to generated ambient pedestrians and traffic vehicles.
- World audio routing is now attached to the generated scene with separate ambience and music sources. No production audio clips are included.
- Scene validator now checks crossing controllers, four mission stage/destination triggers, ambient agent LOD and the four businesses.
- The Editor self-test contains 90 authored assertions, including schema-v4 migration, unified job/business restoration, mission retry, pedestrian signal compliance and job cooldown enforcement. Not executed in Unity.


## Additive district scene generation

- The greybox builder now saves its generated materials as reusable .mat assets so multiple scenes can reference them safely.
- Static renderable geometry is partitioned into five additive cell scenes; gameplay agents, interactables, global systems and the terrain base remain in the bootstrap scene.
- The builder configures the WorldCellStreamer, sets the bootstrap scene first in Build Settings and registers the five cell scenes.
- The generated cell scenes are build outputs of the Editor menu, not checked-in scene assets. This workflow has not yet been executed in Unity; verify cross-scene material references, collision continuity, load/unload transitions and memory behaviour before release.


## Full starter-contract destinations

- Added a distinct completion trigger for each of the five starter jobs: Dal Lake Courier, Old City Market Runner, Garage Assistant, Shop Assistant and Private Driver.
- Starter contracts now use individual cooldowns so the board naturally rotates through unlocked contracts rather than offering the same completed task repeatedly.
- Scene validation now requires all five job destinations. The contract cooldown assertion is included in the 97-call Editor self-test suite.


## District identity and traffic population

- The generated blockout now includes three Dal Lake shikara silhouettes and five Chinar-inspired garden trees, using original procedural geometry and persistent material assets.
- Ambient traffic has been increased to eight kinematic vehicles distributed across Boulevard and Old City routes. The scene validator requires all eight agents and their distance-LOD components.
- Each of the five starter jobs now has a distinct completion destination; job cooldowns allow the board to rotate through unlocked work.


- Job HUD and board now show the live remaining deadline for the active contract. The Editor suite verifies the countdown while active and confirms it clears after completion.


## Active job destination guidance

- Each of the five starter job completion zones now has a floating world marker.
- A marker appears only while its matching contract is active and hides after completion/failure; markers remain separate from the trigger collider.
- The scene validator checks all five destination markers.


## Legacy save recovery hardening

- Schema-v5 migration now checks both the old schema-v4 primary and its backup before falling back to the schema-v3 key.
- If no v5 backup exists, Save also preserves the first valid legacy v4 primary, v4 backup or v3 payload as the new backup.
- The Editor self-test now covers a corrupt v4 primary with a valid v4 backup. The suite contains 97 assertions, authored but not executed.


## Mission failure in the generated world

- The waterfront supply mission now has a restricted-depot failure zone. Entering it during that mission records a failure reason and ends the active attempt.
- The mission journal exposes retry; retry resets the objective to its original stage so the player must collect the supply crate again.
- The Editor self-test verifies mission retry restores the original objective. The suite now contains 97 assertions.


## Procedural pedestrian animation

- Generated pedestrians now receive a lightweight procedural walk cycle with arm and leg swing driven by actual movement speed.
- Agent LOD recaches renderers and colliders after procedural limbs are created, then disables distant animation, rendering and collision work together.
- These are greybox animation primitives, not production character rigs or motion-capture animation.


## Mission snapshot correctness and autosave

- Mission export/import now preserves the original objective separately from the current objective, so retry progress resets correctly after a save/load.
- Unified schema-v5 saves are automatically attempted on application pause and quit, while preserving the existing rule that saving is blocked while driving.
- The self-test verifies the original mission objective survives export/import before retry. The suite contains 96 authored assertions.


## URP project bootstrap

- The greybox generator now creates a Universal Renderer Data asset and a URP pipeline asset if missing, then assigns the pipeline to Graphics and the active Quality level.
- The scene validator checks that an active URP asset is configured.
- This setup code depends on the declared URP 17.0.3 package and still requires execution in the target Unity 6.0.23f1 editor.


- The Editor suite also invokes the configured mission failure trigger and verifies that it fails only the matching active mission. The authored assertion count is now 97.


## Windows build automation

- Added Tools → GTA India → Build Windows Player. It validates enabled Build Settings scene paths and invokes the Standalone Windows 64-bit build pipeline.
- Output target: Builds/GTA-INDIA.exe. This command is authored but has not been executed.
