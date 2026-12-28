# Srinagar Greybox — setup

This milestone generates a compact, fictionalized Srinagar-inspired gameplay test area: a Dal Lake water plane, waterfront promenade, Boulevard-style road, connector streets, inland building blocks, a market pad, and a residential courtyard. It also adds a basic player, third-person camera, test vehicle, waypoint pedestrians, and simple waypoint traffic.

## Generate the scene

1. Open the repository as part of a Unity 6 3D URP project.
2. Copy the repository's `Assets/GTAIndia` folder into the Unity project's `Assets` folder (or pull the latest repository changes if it is already linked).
3. Wait for Unity to compile scripts.
4. In Unity, choose **Tools → GTA India → Generate Srinagar Greybox**.
5. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.
6. Choose **Tools → GTA India → Validate Current Scene** to run the editor-side reference/count checks.\n7. Press Play to test walking, camera look, vehicle entry/exit, and the simple city agents.

## Prototype controls

- **WASD:** walk / steer and throttle
- **Left Shift:** sprint
- **Space:** jump on foot / handbrake in vehicle
- **E:** enter or exit the test vehicle when close
- **Mouse:** camera look
- **Escape:** unlock or relock the cursor

## Current limitations

- This is a procedural greybox, not an accurate survey/map of Srinagar or a finished environment.
- All buildings, roads, shoreline, people and vehicles are placeholder geometry intended for scale and gameplay tests.
- Pedestrians and traffic follow simple waypoint loops. They do not yet avoid obstacles, obey signals, react to the player, or use NavMesh/pathfinding.
- Traffic cars are kinematic prototypes, not full vehicle-physics traffic. The player vehicle now has visible placeholder wheel meshes driven by the WheelCollider poses.
- The generated test vehicle uses WheelColliders; tune suspension, friction, torque and steering in Unity before driving.
- The generator creates placeholder materials in the editor. Replace them with project-managed materials and optimized assets before production.
- Unity Editor compilation and runtime testing have not been performed in this environment.
- If OpenStreetMap data is added later, preserve required attribution and comply with ODbL terms. Use only assets whose licences permit the intended distribution.
