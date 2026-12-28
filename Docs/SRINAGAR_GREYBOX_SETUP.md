# Srinagar Greybox — setup

This is the first blockout milestone for GTA-INDIA. It generates a compact, fictionalized Srinagar-inspired gameplay test area with a Dal Lake water plane, waterfront promenade, Boulevard-style road, connector streets, inland building blocks, a market pad, and a residential courtyard.

## Generate the scene

1. Open the repository as part of a Unity 6 3D URP project.
2. Copy the repository's `Assets/GTAIndia` folder into the Unity project's `Assets` folder (or pull the latest repository changes if it is already linked).
3. Wait for Unity to compile scripts.
4. In Unity, choose **Tools → GTA India → Generate Srinagar Greybox**.
5. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity`.

## Important

- The generator also creates a basic third-person player, follow camera, GameSession, and a test vehicle with four WheelColliders. This is intended as a first integrated play-test setup, not a finished game.\n\nThis is a procedural greybox, not an accurate survey/map of Srinagar and not a finished environment.
- All buildings, roads, shoreline and landmarks are placeholder primitives intended for scale, route and gameplay tests.
- The scene generator creates placeholder materials at runtime in the editor; replace them with project-managed materials and optimized assets before production.
- The generated scene includes placeholder player and vehicle objects wired to the current scripts. Check the Inspector references and tune the WheelCollider suspension/handling in Unity before driving.
- Unity Editor compilation and runtime testing have not been performed in this environment.
- If OpenStreetMap data is added later, preserve required attribution and comply with ODbL terms. Use only assets whose licences permit the intended distribution.
\n## Prototype controls\n\n- **WASD:** walk / steer and throttle\n- **Left Shift:** sprint\n- **Space:** jump on foot / handbrake in vehicle\n- **E:** enter or exit the test vehicle when close\n- **Mouse:** camera look\n- **Escape:** unlock or relock the cursor\n