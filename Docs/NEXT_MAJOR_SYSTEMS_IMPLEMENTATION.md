# GTA-INDIA — next major systems implementation brief

This document turns the six requested development areas into implementation work packages. The existing greybox systems are prototypes; the work below is the path from prototype behaviour to a coherent open-world vertical slice.

## 1. Road lanes and intersection behaviour

### Target architecture
- Represent each drivable lane as a directed route with ordered waypoint nodes, lane width, speed limit, direction and optional turn connection.
- Give intersections explicit entry lanes, exit lanes, stop lines and conflict zones.
- Use a central intersection controller to grant one compatible movement at a time. A vehicle must request access, wait at its stop line, enter only after a grant, and release the conflict zone after clearing it.
- Signals must be movement-specific. A green indication for one approach must never authorise a conflicting approach.
- Add lane-change and turn connectors only after the base route graph is deterministic.
- Keep traffic simulation kinematic at first; add physical collision response only after stable lane-following is verified.

### Acceptance criteria
- No vehicle crosses a red stop line.
- Conflicting movements are never granted simultaneously.
- Vehicles queue without overlapping and resume after the conflict zone clears.
- Route gaps, destroyed waypoints and blocked exits fail safely rather than freezing the whole traffic network.
- The Boulevard and Old City junctions each have independently tested movement plans.

## 2. Pedestrian and traffic simulation

### Pedestrians
- Replace single-loop wandering with named route networks and destinations.
- Add simple agent states: walking, waiting, crossing, avoiding, fleeing and despawning.
- Use sidewalk/crosswalk nodes and crossing permissions; pedestrians should not wander through active road lanes by default.
- Add deterministic spawn/despawn zones and density caps.
- Add lightweight daily schedules only after route reliability is proven.

### Traffic
- Add vehicle classes, lane speed limits, headway, braking distance, turn intent and route selection.
- Use spatial partitions or bounded neighbourhood queries instead of every agent scanning the entire scene.
- Add stuck detection and route recovery.
- Keep a configurable maximum active-agent budget and reduce simulation detail outside the active area.

## 3. Businesses, jobs and economy

### Systems
- Define business data separately from scene objects: business ID, category, opening hours, services, stock, prices and reputation.
- Introduce job definitions with prerequisites, location, duration, payout, repeat/cooldown rules and reputation impact.
- Start with delivery, shop assistant, courier, driving and repair work.
- Track cash, inventory, reputation and completed jobs in the save schema.
- Make business interactions use the same transaction rules as shops; validate payment/reward before changing state.

### Acceptance criteria
- A job can be discovered, accepted, completed, rejected or abandoned without duplicating rewards.
- Save/load preserves job state and prevents repeat reward exploits.
- Business inventory and prices remain consistent across visits.
- Rewards are balanced against travel time and item costs.

## 4. Mission variety and progression

- Move mission content out of hard-coded scene setup into data-driven definitions.
- Support objective chains: talk, collect, deliver, reach location, timed travel, follow, inspect and multi-step interactions.
- Add mission branches, prerequisite graphs, optional objectives and fail/retry states.
- Reward cash, items, reputation, access and new job/business opportunities.
- Add mission history and clear active-objective tracking.
- Keep each mission idempotent: a reload or repeated trigger cannot pay twice.

## 5. World streaming and performance

- Split the world into additive district scenes or addressable content cells with explicit boundaries.
- Keep a persistent player/session root; load nearby cells and unload distant cells with hysteresis to avoid boundary thrashing.
- Stream environment assets separately from gameplay-critical state.
- Add object pooling for pedestrians, traffic and temporary effects.
- Add distance-based simulation tiers: full AI nearby, simplified movement at medium range, despawn or aggregate simulation far away.
- Profile on target hardware before selecting cell sizes, agent caps or rendering budgets.

## 6. Audio, animation and visual polish

- Establish original/licensed asset provenance before importing content.
- Add audio mixer groups for ambience, traffic, dialogue, vehicle, UI and music; support volume settings and spatial audio.
- Add character locomotion, idle, turn, interaction and reaction animation with animator parameters driven by movement state.
- Add vehicle wheel/steering animation, lights, indicators and engine/road audio.
- Replace greybox primitives with modular Kashmir-inspired architecture, road markings, signage, vegetation, waterfront assets and weather-aware materials.
- Add lighting/post-processing profiles for clear, overcast, rain, dusk and night.
- Keep placeholder assets clearly separated from production assets.

## Recommended delivery order

1. Stabilise road graph, stop lines and intersection reservations.
2. Improve pedestrian crossings and traffic headway/stuck recovery.
3. Add job/business data model and persistence.
4. Expand mission authoring and progression on top of the job/economy model.
5. Add world-cell streaming and agent budgets.
6. Add audio/animation/visual asset pipeline and polish.
7. Run Unity compilation, editor self-tests, Play Mode regression, profiling and clean Windows-build acceptance.

## Current verification boundary

The repository's existing traffic, pedestrian, economy and mission scripts are prototype foundations. This brief does not claim that the six work packages are implemented. All new runtime systems must be committed in small increments and verified in Unity 6 before being marked complete. The current execution environment cannot run Unity Editor, so it cannot certify compilation, physics behaviour, scene generation, Play Mode, performance or a player-ready build.
