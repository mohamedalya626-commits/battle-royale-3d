# Battle Royale 3D — Clean Starter

A clean Unity starter foundation for a third-person 3D battle-royale prototype.
Target editor: **Unity 2022.3.8f1**.

## Included
- Third-person movement with walk, sprint, jump and aim-strafing
- Orbit camera with shoulder aim mode, zoom and basic collision avoidance
- Animation driver ready for a humanoid Animator
- Basic health/damage component
- Hitscan rifle with magazine, reserve ammo and reload
- Collectible ammo, medkits, SMGs and shotguns
- Three-slot weapon loadout with independent magazines and number-key switching
- Duplicate weapon pickups convert to reserve ammo
- Collectible ammo and medkits with a simple inventory
- Medkit healing and pickup prompts
- Center crosshair, health and ammo HUD
- Damageable practice dummy
- Match state skeleton
- Editor menu command that builds a playable test scene

## First launch
1. Open this repository folder from Unity Hub using Unity **2022.3.8f1**.
2. Wait for package import and script compilation.
3. In Unity, choose **Tools → Battle Royale → Create Starter Test Scene**.
4. Open Assets/Scenes/StarterTestScene.unity.
5. Press Play.

## Controls
- **WASD:** Move
- **Left Shift:** Sprint (disabled while aiming)
- **Space:** Jump
- **Mouse:** Rotate camera
- **Right mouse button:** Aim / shoulder camera
- **Left mouse button:** Fire
- **Mouse wheel:** Camera zoom
- **R:** Reload active weapon
- **1 / 2 / 3:** Switch weapon slots
- **E:** Pick up nearby loot or weapons
- **H:** Use medkit

## Humanoid animation setup
Add a rigged humanoid model as a child of the Player object, add an Animator, and create these Animator parameters:
- Speed (Float)
- Grounded (Bool)
- VerticalVelocity (Float)

The PlayerAnimatorDriver feeds these values automatically. Animation clips and the humanoid model are not included yet.

## Current scope
This is an offline/single-player prototype foundation. It is not network multiplayer and is not a finished battle royale. The project still needs to be opened and tested in Unity 2022.3.8f1.
