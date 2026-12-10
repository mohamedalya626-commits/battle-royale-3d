from pathlib import Path
import sys

required = [
    "Assets/Scripts/Player/ThirdPersonMotor.cs",
    "Assets/Scripts/Player/PlayerInventory.cs",
    "Assets/Scripts/World/LootPickup.cs",
    "Assets/Scripts/Player/PlayerAnimatorDriver.cs",
    "Assets/Scripts/Camera/OrbitCamera.cs",
    "Assets/Scripts/Combat/Health.cs",
    "Assets/Scripts/Combat/BasicRifle.cs",
    "Assets/Scripts/Combat/WeaponLoadout.cs",
    "Assets/Scripts/World/WeaponPickup.cs",
    "Assets/Scripts/Combat/Hitbox.cs",
    "Assets/Scripts/Combat/PracticeDummy.cs",
    "Assets/Scripts/Game/MatchFlow.cs",
    "Assets/Scripts/UI/SimpleCombatHUD.cs",
    "Assets/Editor/StarterSceneBuilder.cs",
    "Packages/manifest.json",
    "ProjectSettings/ProjectVersion.txt",
]

missing = [p for p in required if not Path(p).is_file()]
if missing:
    print("FAIL: required project files are missing:")
    print("\n".join(f" - {p}" for p in missing))
    sys.exit(1)

checks = {
    "Third-person movement": ("Assets/Scripts/Player/ThirdPersonMotor.cs", ["CharacterController", "sprintSpeed", "jumpHeight"]),
    "Aim and camera collision": ("Assets/Scripts/Camera/OrbitCamera.cs", ["aimDistance", "SphereCast"]),
    "Weapon fire and reserve ammo": ("Assets/Scripts/Combat/BasicRifle.cs", ["Fire()", "Reload()", "ReserveAmmo", "TrySpendAmmo", "Configure("]),
    "Weapon switching and pickup": ("Assets/Scripts/Combat/WeaponLoadout.cs", ["AddWeapon(", "SelectWeapon(", "bonusAmmo", "KeyCode.Alpha1", "KeyCode.Alpha2", "KeyCode.Alpha3"]),
    "World weapon pickup": ("Assets/Scripts/World/WeaponPickup.cs", ["OnTriggerEnter", "KeyCode.E", "AddWeapon(weaponType)"]),
    "Player inventory and medkits": ("Assets/Scripts/Player/PlayerInventory.cs", ["AddAmmo", "AddMedkits", "TryUseMedkit", "KeyCode.H", "TrySpendAmmo"]),
    "Loot pickup interaction": ("Assets/Scripts/World/LootPickup.cs", ["OnTriggerEnter", "KeyCode.E", "Collect()"]),
    "Starter loot and weapon spawns": ("Assets/Editor/StarterSceneBuilder.cs", ["Rifle Ammo Pickup", "Medkit Pickup", "SMG Pickup", "Shotgun Pickup"]),
    "Hitbox damage multipliers": ("Assets/Scripts/Combat/Hitbox.cs", ["damageMultiplier", "GetHealth"]),
    "Practice dummy head hitbox": ("Assets/Editor/StarterSceneBuilder.cs", ["Head Hitbox (2x damage)", "damageMultiplier = 2f"]),
    "Health and damage": ("Assets/Scripts/Combat/Health.cs", ["ApplyDamage", "Restore"]),
    "Animation parameters": ("Assets/Scripts/Player/PlayerAnimatorDriver.cs", ['"Speed"', '"Grounded"', '"VerticalVelocity"']),
    "Generated test scene": ("Assets/Editor/StarterSceneBuilder.cs", ["Create Starter Test Scene", "StarterTestScene.unity"]),
}

failed = []
for label, (path, needles) in checks.items():
    source = Path(path).read_text(encoding="utf-8")
    absent = [needle for needle in needles if needle not in source]
    if absent:
        failed.append((label, absent))
        print(f"FAIL: {label}: missing {', '.join(absent)}")
    else:
        print(f"PASS: {label}")

if failed:
    sys.exit(1)
print("PASS: project structure and source-content checks completed.")
print("NOTE: this is not a Unity compilation or Play Mode test.")
