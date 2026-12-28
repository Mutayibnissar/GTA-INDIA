# GTA-INDIA — Development Plan

## Milestone 0: Foundation
- Unity 6 URP project created locally.
- Third-person player movement and camera.
- Enter/exit one test vehicle.
- Basic WheelCollider driving.
- Input and physics tuning tested in a sample scene.

## Milestone 1: Srinagar greybox
Build a compact fictionalised prototype district inspired by Srinagar rather than attempting a full city immediately.

Suggested first playable area:
- A section of Dal Lake waterfront and a promenade.
- A small Boulevard Road-inspired driving loop.
- A market lane, residential lane and public square.
- Landmark silhouettes and navigable pedestrian paths.
- Basic collision, lighting and navigation boundaries.

Use original layouts and properly licensed assets. If real map data is incorporated, preserve required attribution and comply with its licence.

## Milestone 2: Living city
- Pedestrian waypoint navigation and simple schedules.
- Vehicle traffic lanes and junction rules.
- Ambient city audio and weather/time-of-day.
- Basic interaction prompts and NPC dialogue.

## Milestone 3: Gameplay loop
- Mission definitions and objective tracking.
- Checkpoints and save/load.
- Police response/wanted-state prototype.
- Shops, garages and safe locations.

## Quality gates
- Test each system in a small isolated scene before integrating it.
- Profile CPU, GPU, memory and physics before increasing world size.
- Keep PC controls first; design input abstraction before Android porting.
- Record asset source, licence and attribution in an asset register.
