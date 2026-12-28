# Srinagar Greybox — setup and gameplay

This editor-generated scene is a 360 × 300 m fictionalized Srinagar-inspired test district: Dal Lake waterfront, promenade, Boulevard-style road, Old City bazaar, southern residential garden, riverfront commercial area, connector streets, placeholder buildings, market square and courtyard. It wires a player, test vehicle, waypoint pedestrians/traffic, NPC dialogue, one starter mission, five interactive purchase counters, three enterable placeholder interiors, checkpoints, health, a vehicle-aware wanted-level/police pursuit prototype with a restricted-area test trigger, a paid vehicle repair workshop, a day/night cycle and toggleable rain.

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
6. Visit the **Chai & Kahwa Stall**, **Old City Saffron & Dry Fruit**, **Kashmir Handicrafts**, **Noor Bakery** or **Jhelum Tea House**. Press **F**, then **Y** to buy the displayed item if you have enough cash. Purchases are recorded in the inventory.
7. Press **F** at an enterable door. Explore the original shop interior, Old City Craft House and South Garden Cafe placeholders; use the interior exit marker and press **F** to return.
8. Walk through the market checkpoint marker to update the respawn point.
9. Press **F5** to save and **F9** to load player position/rotation, cash, health, inventory, mission progress, wanted level, checkpoint, time and weather. Save/load while on foot; exit the vehicle first.
10. For a persistence check, accept the delivery, collect the parcel, save, then reload. The parcel pickup should remain hidden because the saved inventory already contains it. The delivery objective should remain active. Complete the delivery and verify the reward is paid once.
11. Toggle rain with **F7**. The directional sun follows a simple time-of-day cycle.
12. Press **P** to pause/resume. While paused, test save/load and checkpoint respawn; those actions are disabled while driving.
13. Check the HUD for cash, health, wanted level, time, weather, vehicle speed and vehicle condition. Press **M** to hide/show the schematic district map, **N** to expand/collapse it and **J** to open the mission journal. The journal lists available, active and completed missions with objectives and rewards. Map labels: M Market, B Old City Bazaar, G Garden, R Riverfront, C Collect, D Delivery.
14. To test vehicle damage, drive into a static obstacle at a controlled speed. Vehicle condition should fall and engine output should reduce; severe impacts while seated or hitting the player on foot can also reduce player health. Pedestrians struck by the vehicle should flee briefly.
15. To test police pursuit naturally, enter the marked restricted depot at the south-west edge of the district (X on the map). It raises the wanted level and alerts police. The police vehicle should pursue the player or occupied vehicle, activate its beacons and clear the wanted level when it gets close enough. You can also set Wanted System → Wanted Level in the Player Inspector for repeat testing.
16. To test repairs, drive the test vehicle to the Jhelum Vehicle Workshop (V on the map), exit, stand beside the vehicle and press **F** at the workshop. Confirm the ₹250 repair with **Y**. Vehicle condition should return to 100%.

## Current limitations

- A second mission, **A Phone Returned**, is offered by Amin the Old City craft merchant. Collect the lost phone near the Old City craft house and return it to its owner at the South Garden Cafe for ₹500. The map shows the pickup and return markers only while this mission is active. Complete the first mission before accepting this one.\n\nThe 360 × 300 m district is a procedural blockout, not an accurate survey/map of Srinagar or a finished environment.
- Buildings, roads, shoreline, characters and vehicles use primitive placeholder geometry.
- Pedestrians use waypoint movement with dwell pauses, obstacle steering, personal-space separation and a simple flee reaction. Traffic uses two kinematic route loops, visible timed lights, signal-aware deceleration and a forward check for another traffic agent. This remains a prototype: there is no lane planning, path replanning, robust collision response, pedestrian crossing logic or advanced traffic simulation.
- The player test vehicle now has speed-sensitive steering, reverse, braking, handbrake, traction scaling, downforce and anti-roll forces. Its WheelCollider friction and suspension still require hands-on tuning against the actual Unity physics scene.
- NPC dialogue and the shop use a basic keyboard-driven prototype UI. The mission objective is a simple trigger volume; there is no full mission scripting/editor yet.
- The enterable shop, Old City Craft House and South Garden Cafe are small placeholder rooms, not fully furnished or streamed interiors.
- Player position/rotation, cash, health, inventory, mission state, wanted level, checkpoint, time and weather are saved locally with PlayerPrefs JSON under save format v3. Earlier v2 prototype saves are not migrated. Save/load is blocked while seated in a vehicle. This is prototype persistence, not a production save-slot/cloud-save system.
- Health and wanted-level systems expose gameplay methods but no complete combat/crime system currently calls them. The police response agent now follows the occupied vehicle, uses a basic obstacle-steering check and clears wanted status at close range. The restricted depot is a one-shot test trigger. This is not full police AI or a complete crime/dispatch system.
- Rain is a basic particle effect. There are no wet-surface shaders, puddles, weather transitions or ambient audio assets yet.
- The HUD and district map use Unity's immediate-mode `OnGUI` system as a functional placeholder; replace them with a production UI Toolkit or Canvas interface during polish.
- The schematic map uses the greybox coordinate bounds and is not a real-world navigation map.
- The time-of-day system is a simple directional-light/ambient-colour cycle and needs visual tuning in the target URP project.
- Tune vehicle suspension, friction, steering, torque and impact-damage thresholds in Unity before treating the vehicle as production-ready. Vehicle damage is a condition/engine-output prototype, not visual deformation. Pedestrian impact response is a short flee reaction, not ragdoll physics or a full injury system. The workshop repairs the prototype vehicle only; it does not provide a full garage management system.
- Unity Editor compilation and runtime testing have not been performed in this environment. The validator checks scene object counts and references, but it is not a substitute for Play Mode testing.
- Use only original or appropriately licensed assets. If OpenStreetMap data is added, preserve required attribution and comply with ODbL terms.
