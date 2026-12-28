# Srinagar Greybox — setup and gameplay

This editor-generated scene is a compact, fictionalized Srinagar-inspired test district: Dal Lake waterfront, promenade, Boulevard-style road, connector streets, placeholder buildings, a market square and courtyard. It wires a player, test vehicle, waypoint pedestrians/traffic, NPC dialogue, one starter mission, a small shop, a simple enterable interior, checkpoints, health, a wanted-level/police prototype, a day/night cycle and toggleable rain.

## Generate the scene

1. Create/open a Unity 6 project using the **3D (URP)** template.
2. Copy the repository's `Assets/GTAIndia` folder into the Unity project's `Assets` directory (or pull the latest repository changes if already linked).
3. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** or **Input Manager (Old)**. The starter scripts use Unity's legacy `Input` API.
4. Wait for Unity to compile.
5. Choose **Tools → GTA India → Generate Srinagar Greybox**.
6. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.
7. Choose **Tools → GTA India → Validate Current Scene** and review the Console.
8. Press Play.

## Controls

| Action | Control |
|---|---|
| Move / steer / throttle | WASD |
| Sprint | Left Shift |
| Jump on foot / handbrake in vehicle | Space |
| Enter / exit vehicle | E |
| Interact with NPCs, shop and doors | F |
| Accept a displayed mission/shop choice | Y |
| Look | Mouse |
| Lock / unlock cursor | Escape |
| Save | F5 |
| Load | F9 |
| Toggle rain | F7 |
| Toggle district map | M |
| Expand / close map | N |
| Pause / resume | P |

## Test the gameplay loop

1. Walk to **Yusuf the Shopkeeper** in the market and press **F**.
2. Read the mission offer and press **Y** to accept **A Small Favour**.
3. Check that the HUD objective says to collect the parcel.
4. Collect the sealed parcel beside the shopkeeper by pressing **F**. The parcel appears in your inventory and the HUD objective changes to delivering it to the residential courtyard.
5. Reach the marked residential courtyard with the parcel to complete the delivery objective and receive ₹350.
6. Walk to the **Chai & Kahwa Stall**, press **F**, then **Y** to buy Kashmiri kahwa for ₹40. The purchase is recorded in the inventory.
7. Press **F** at the shop's exterior door to enter the placeholder interior; use the interior exit marker and press **F** to return.
8. Walk through the market checkpoint marker to update the respawn point.
9. Press **F5** to save and **F9** to load player position/rotation, cash, health, inventory, mission progress, wanted level, checkpoint, time and weather. Save/load while on foot; exit the vehicle first.
10. For a persistence check, accept the delivery, collect the parcel, save, then reload. The parcel pickup should remain hidden because the saved inventory already contains it. The delivery objective should remain active. Complete the delivery and verify the reward is paid once.
11. Toggle rain with **F7**. The directional sun follows a simple time-of-day cycle.
12. Press **P** to pause/resume. While paused, test save/load and checkpoint respawn; those actions are disabled while driving.
13. Check the HUD for cash, health, wanted level, time, weather and vehicle speed. Press **M** to hide/show the schematic district map and **N** to expand/collapse it.

## Current limitations

- The district is a procedural blockout, not an accurate survey/map of Srinagar or a finished environment.
- Buildings, roads, shoreline, characters and vehicles use primitive placeholder geometry.
- Pedestrians use waypoint movement with lightweight forward obstacle steering and personal-space separation. Traffic uses kinematic waypoint movement, visible timed lights, signal-aware deceleration and a forward check for another traffic agent. This is still a small prototype: there is no lane planning, path replanning, robust collision response, pedestrian crossing logic or advanced traffic simulation.
- The player test vehicle now has speed-sensitive steering, reverse, braking, handbrake, traction scaling, downforce and anti-roll forces. Its WheelCollider friction and suspension still require hands-on tuning against the actual Unity physics scene.
- NPC dialogue and the shop use a basic keyboard-driven prototype UI. The mission objective is a simple trigger volume; there is no full mission scripting/editor yet.
- The enterable shop is a small placeholder room, not a fully furnished or streamed interior.
- Player position/rotation, cash, health, inventory, mission state, wanted level, checkpoint, time and weather are saved locally with PlayerPrefs JSON under save format v3. Earlier v2 prototype saves are not migrated. Save/load is blocked while seated in a vehicle. This is prototype persistence, not a production save-slot/cloud-save system.
- Health and wanted-level systems expose gameplay methods but no complete combat/crime system currently calls them. The police response agent is a simple pursuit prototype, not full police AI.
- Rain is a basic particle effect. There are no wet-surface shaders, puddles, weather transitions or ambient audio assets yet.
- The HUD and district map use Unity's immediate-mode `OnGUI` system as a functional placeholder; replace them with a production UI Toolkit or Canvas interface during polish.
- The schematic map uses the greybox coordinate bounds and is not a real-world navigation map.
- The time-of-day system is a simple directional-light/ambient-colour cycle and needs visual tuning in the target URP project.
- Tune vehicle suspension, friction, steering and torque in Unity before treating the vehicle as production-ready.
- Unity Editor compilation and runtime testing have not been performed in this environment. The validator checks scene object counts and references, but it is not a substitute for Play Mode testing.
- Use only original or appropriately licensed assets. If OpenStreetMap data is added, preserve required attribution and comply with ODbL terms.
