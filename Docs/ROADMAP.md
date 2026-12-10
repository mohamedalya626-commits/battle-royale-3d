# Development Roadmap

## Phase 0 — Foundation
- [x] Clean Unity project structure
- [x] Third-person movement and orbit camera
- [x] Health, hitscan rifle, ammo and reload
- [x] Editor-generated test scene
- [x] Crosshair, health and ammo HUD
- [x] Aim mode with shoulder camera and strafing
- [ ] Open in Unity 2022.3.8f1 and verify compilation/play mode

## Phase 1 — Character
- [x] Animation driver parameters (Speed, Grounded, VerticalVelocity)
- [ ] Import a rigged humanoid model
- [ ] Configure Animator Controller: Idle, Walk, Run, Jump, Fall
- [ ] Connect and test animation transitions
- [ ] Tune camera shoulder position and collision against real level geometry

## Phase 2 — Combat
- [x] Configured SMG and shotgun weapon profiles
- [x] Three-slot weapon loadout and weapon pickups
- [x] Independent magazines with shared reserve-ammo inventory
- [ ] Weapon data/configuration assets (ScriptableObjects)
- [ ] Fire/reload feedback, muzzle flash and impact effects
- [x] Head/body hit zones and configurable damage multipliers
- [ ] Health UI and ammo UI polish

## Phase 3 — Battle Royale loop
- [ ] Lobby and match start
- [ ] Spawn points and player spawning
- [x] Ammo and medkit pickups with a basic player inventory
- [x] SMG and shotgun world pickups and weapon switching
- [x] Reserve-ammo reload and medkit healing
- [ ] Shrinking safe zone
- [ ] Elimination and spectating
- [ ] Match results

## Phase 4 — Online multiplayer
- [ ] Select networking stack after the offline prototype is stable
- [ ] Server-authoritative health, movement and weapon validation
- [ ] Dedicated server and matchmaking evaluation

## Important
The current foundation is offline/single-player test code. It is not yet network multiplayer and is not a finished battle royale. Unity Editor compilation and Play Mode testing are still pending.
