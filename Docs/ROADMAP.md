# Development Roadmap

## Phase 0 — Foundation
- [x] Clean Unity project structure
- [x] Third-person movement and orbit camera starter
- [x] Health, basic hitscan weapon, practice dummy
- [x] Editor-generated test scene
- [ ] Open in Unity 2022.3.8f1 and verify compilation/play mode

## Phase 1 — Character
- Replace capsule with a rigged humanoid
- Configure Animator Controller: Idle, Walk, Run, Jump, Fall
- Connect movement parameters to animation
- Add camera collision and shoulder aim mode

## Phase 2 — Combat
- Weapon data/configuration
- Fire/reload feedback, muzzle flash and impact effects
- Head/body hit zones and damage multipliers
- Health UI and ammo UI

## Phase 3 — Battle Royale loop
- Lobby and match start
- Spawn points and player spawning
- Loot pickups and inventory
- Shrinking safe zone
- Elimination and spectating
- Match results

## Phase 4 — Online multiplayer
- Select networking stack only after the offline prototype is stable
- Server-authoritative health, movement and weapon validation
- Dedicated server and matchmaking evaluation

## Important
The current foundation is offline/single-player test code. It is not yet network multiplayer and is not a finished battle royale.
