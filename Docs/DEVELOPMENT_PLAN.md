# GTA-INDIA — Development Plan

## Current prototype: Srinagar district

The repository now contains an editor-generated Srinagar-inspired greybox and a connected set of early gameplay systems. This is a code prototype, not a finished or Unity-verified game. See `SRINAGAR_GREYBOX_SETUP.md` for setup and `IMPLEMENTATION_STATUS.md` for the 30-step implementation record.

### Implemented in code
- Third-person player movement and camera.
- Test vehicle driving, entry/exit and wheel visuals.
- Dal Lake waterfront, promenade, Boulevard-style road, connectors, market and courtyard blockout.
- Waypoint pedestrian and traffic prototypes; a timed traffic signal can stop nearby traffic.
- Player interaction prompts, NPC dialogue and a basic dialogue choice UI.
- Wallet, inventory, market shop and a small paired-door interior.
- Starter parcel pickup and delivery mission, inventory requirement, objective trigger and cash reward.
- Checkpoint, health, expanded local save/load (position, rotation, cash, inventory, mission progress, wanted level, checkpoint, time and weather), wanted-level and police pursuit prototypes.
- Directional-light time-of-day cycle and toggleable rain particles.
- Editor scene validator and setup documentation.

## Next milestone: validate and stabilise
1. Open the repository's Assets folder in a Unity 6 URP project.
2. Resolve every Console compile error and warning that affects runtime behaviour.
3. Generate the scene and run the editor validator.
4. Playtest movement, camera, vehicle entry/exit, interactions, mission completion, shop purchase, interior teleport, checkpoint and save/load.
5. Tune vehicle suspension, friction, camera collision, pedestrian routes, traffic signal placement and UI layout.
6. Test rain and day/night on the target PC hardware.

## Production milestones after validation
- Replace primitives with original or properly licensed Srinagar architecture, roads, vegetation, people, vehicles and props.
- Add robust pedestrian navigation, lane-based traffic, obstacle avoidance, collision response and police dispatch.
- Expand mission authoring, dialogue branching, activities, economy, shops, garages and interiors.
- Add combat and a complete crime/wanted gameplay loop only after core movement and AI are stable.
- Add audio, animation, weather transitions, wet surfaces, accessibility, controller support and performance profiling.
- Build and profile a Windows PC release candidate before beginning Android-specific controls and optimisation.

## Quality and legal gates
- Test each system in a small isolated scene before scaling the world.
- Profile CPU, GPU, memory, physics and draw calls before increasing crowd/world density.
- Maintain an asset register with source, licence and attribution for every third-party asset.
- Use original layouts and properly licensed assets. If OpenStreetMap data is used, preserve required attribution and comply with its ODbL terms.
- Do not use Rockstar proprietary code, maps, characters, logos, audio or assets. GTA-INDIA is an independent original project.
- Do not mark the prototype as playable or validated until it has compiled and passed Play Mode testing in Unity 6.
