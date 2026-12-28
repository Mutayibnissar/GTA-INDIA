# GTA-INDIA 🇮🇳

An original India-inspired open-world action-adventure game. The first playable prototype targets **PC**, with Android considered after the core systems are stable.

> An Open World. A Thousand Stories. One India.

## Current development direction

- **Engine:** Unity 6, 3D URP
- **Initial platform:** Windows PC
- **First world prototype:** Srinagar, Kashmir
- **Core loop:** Explore on foot, enter and drive vehicles, discover locations, and build toward missions and city-life systems.
- **Visual target:** Realistic third-person 3D, developed in achievable greybox-to-art stages.

This repository contains an early gameplay-code foundation and a procedural environment blockout tool. It is not yet a complete playable game or finished Unity project.

## Repository structure

```
Assets/
  GTAIndia/
    Editor/
      SrinagarGreyboxBuilder.cs
    Scripts/
      Camera/
        ThirdPersonCamera.cs
      City/
        PedestrianWalker.cs
        TrafficVehicleAI.cs
      Core/
        GameSession.cs
      Player/
        PlayerMotor.cs
      Vehicles/
        VehicleController.cs
        VehicleInteractable.cs
Docs/
  DEVELOPMENT_PLAN.md
  SRINAGAR_GREYBOX_SETUP.md
```

## Getting started in Unity

1. Install Unity 6 with the **3D (URP)** project template.
2. Create a new project and copy this repository's `Assets/GTAIndia` folder into its `Assets` directory.
3. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** (or **Input Manager (Old)**). The starter gameplay scripts use Unity's legacy `Input` API.
4. Wait for Unity to compile. To generate the environment, choose **Tools → GTA India → Generate Srinagar Greybox**. Then run **Tools → GTA India → Validate Current Scene**.
5. Open `Assets/GTAIndia/Scenes/Srinagar_Greybox.unity` and press Play.
6. Read `Docs/SRINAGAR_GREYBOX_SETUP.md` for prototype controls and limitations.

## Controls (prototype)

| Action | Control |
|---|---|
| Move | W A S D |
| Sprint | Left Shift |
| Jump | Space |
| Enter / exit vehicle | E |
| Look | Mouse |
| Unlock / lock cursor | Escape |
| Vehicle handbrake | Space |

## Development roadmap

1. **Foundation:** player movement, third-person camera, vehicle entry/exit and basic driving — starter scripts committed; Unity validation still pending.
2. **Srinagar greybox:** procedural lakefront, promenade, Boulevard-style road, connector streets, building blocks, market pad and courtyard.
3. **City-life prototype:** waypoint pedestrians on the promenade/market loop and two kinematic Boulevard traffic cars are included. The player vehicle has visible WheelCollider-driven wheel meshes. An editor validation command checks the generated scene's key references and system counts. Smarter pathfinding, obstacle avoidance, traffic signals, ambient audio and day/night cycle remain future work.
4. **Gameplay:** interaction framework, mission flow, wanted/police response and save/load.
5. **Polish:** licensed environment/vehicle assets, optimisation, accessibility and controller support.
6. **Android adaptation:** profile and redesign controls/performance after the PC prototype is stable.

## Important

- The greybox is a fictionalized gameplay blockout, not a precise survey or complete representation of Srinagar. Its geometry is placeholder primitives.
- Pedestrians and traffic use simple waypoint loops; they do not yet avoid obstacles, obey signals or react to the player.
- This is an original project. It is **not affiliated with Rockstar Games** and does not use Rockstar's proprietary code, maps, characters, logos, audio or assets.
- Use only original or appropriately licensed assets. Check each asset and package licence before distribution.
- If OpenStreetMap data is used, provide the required attribution and comply with its ODbL terms.
- The scripts and scene generator have not been compiled or runtime-tested in Unity in this environment. Test and tune them in the target Unity version before treating the prototype as playable.

## Contributing

Keep systems modular, document setup requirements, and prefer small commits that can be tested independently.
