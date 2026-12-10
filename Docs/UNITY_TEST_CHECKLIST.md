# Manual Unity Test Checklist

Run this checklist after opening the repository with Unity 2022.3.8f1.

## Setup
- [ ] Open the repository folder in Unity Hub.
- [ ] Wait for package import to finish.
- [ ] Confirm the Console has no red compile errors.
- [ ] Run Tools > Battle Royale > Create Starter Test Scene.
- [ ] Open Assets/Scenes/StarterTestScene.unity.

## Movement and camera
- [ ] WASD moves the player relative to camera direction.
- [ ] Left Shift sprints.
- [ ] Space jumps and gravity returns the player to the floor.
- [ ] Mouse rotates the camera.
- [ ] Mouse wheel zooms in and out.
- [ ] Right mouse button enters shoulder aim mode.
- [ ] While aiming, the player faces camera direction and can strafe.
- [ ] Camera does not pass through nearby walls.

## Combat and HUD
- [ ] Crosshair stays at screen center.
- [ ] Left mouse button fires toward the crosshair.
- [ ] Ammo decreases when firing.
- [ ] R reloads the magazine.
- [ ] Practice dummy loses health and disappears when defeated.
- [ ] Player health and magazine ammo appear on the HUD.

## Known limitations
- The player is still a capsule; no humanoid model or animation clips are bundled.
- The rifle has no visible weapon mesh, muzzle flash, recoil, or sound yet.
- No bots, loot, shrinking zone, lobby, or online networking yet.
- Do not mark the milestone complete until the checks above are actually tested in Unity.
