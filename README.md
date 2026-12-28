# GTA-INDIA 🇮🇳

An original India-inspired open-world action-adventure game. The first playable prototype targets **PC**, with Android considered after the core systems are stable.

> An Open World. A Thousand Stories. One India.

## Current development direction

- **Engine:** Unity 6, 3D URP
- **Initial platform:** Windows PC
- **First world prototype:** Srinagar, Kashmir
- **Core loop:** Explore on foot, enter and drive vehicles, discover locations, and build toward missions and city-life systems.
- **Visual target:** Realistic third-person 3D, developed in achievable greybox-to-art stages.

This repository currently contains the first gameplay-code foundation. It is a starter framework, not a complete playable game or finished Unity project.

## Repository structure

```
Assets/
  GTAIndia/
    Scripts/
      Camera/
        ThirdPersonCamera.cs
      Core/
        GameSession.cs
      Player/
        PlayerMotor.cs
      Vehicles/
        VehicleController.cs
        VehicleInteractable.cs
```

## Getting started in Unity

1. Install Unity 6 with the **3D (URP)** project template.
2. Create a new project and copy this repository's `Assets/GTAIndia` folder into its `Assets` directory.
3. In **Edit → Project Settings → Player → Other Settings**, set **Active Input Handling** to **Both** (or **Input Manager (Old)**). These starter scripts use Unity's legacy `Input` API.
4. Create a player object with a `CharacterController` and `PlayerMotor`. Add a child transform named `CameraTarget` around head/shoulder height and assign it to the motor.
5. Add a camera and `ThirdPersonCamera`; assign the player's `CameraTarget` as its target.
6. Add an empty object with `GameSession`; assign the player root, player motor, camera controller, and the camera transform.
7. For a test vehicle, add a Rigidbody, `VehicleController`, four WheelColliders and visible wheel meshes. Add child transforms named/assigned as the driver seat and exit point, then add `VehicleInteractable`.
8. Assign the vehicle and its references in the Inspector. Enter/exit uses **E**; driving uses **WASD**, **Space** for handbrake, and **E** to exit.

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

1. **Foundation:** player movement, third-person camera, vehicle entry/exit and basic driving.
2. **Srinagar greybox:** block out a compact, original city district with roads, waterfront, landmarks and navigable interiors.
3. **City systems:** traffic routes, pedestrian navigation, ambient audio and day/night cycle.
4. **Gameplay:** interaction framework, mission flow, wanted/police response and save/load.
5. **Polish:** licensed environment/vehicle assets, optimisation, accessibility and controller support.
6. **Android adaptation:** profile and redesign controls/performance after the PC prototype is stable.

## Important

- This is an original project. It is **not affiliated with Rockstar Games** and does not use Rockstar's proprietary code, maps, characters, logos, audio or assets.
- Use only original or appropriately licensed assets. Check each asset and package licence before distribution.
- If OpenStreetMap data is used, provide the required attribution and comply with its ODbL terms.
- No Unity build or runtime test is claimed by this repository scaffold yet. Test and tune the scripts in the target Unity version.

## Contributing

Keep systems modular, document setup requirements, and prefer small commits that can be tested independently.
