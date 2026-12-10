#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class StarterSceneBuilder
{
    [MenuItem("Tools/Battle Royale/Create Starter Test Scene")]
    public static void CreateScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Ground";
        floor.transform.localScale = new Vector3(12f, 1f, 12f);

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.45f;
        cc.center = Vector3.zero;
        player.AddComponent<ThirdPersonMotor>();
        player.AddComponent<PlayerAnimatorDriver>();
        Health playerHealth = player.AddComponent<Health>();
        PlayerInventory inventory = player.AddComponent<PlayerInventory>();
        inventory.health = playerHealth;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        OrbitCamera orbit = cameraObject.AddComponent<OrbitCamera>();
        orbit.target = player.transform;
        player.GetComponent<ThirdPersonMotor>().cameraTransform = cameraObject.transform;

        GameObject weapon = new GameObject("Basic Rifle");
        weapon.transform.SetParent(player.transform);
        weapon.transform.localPosition = new Vector3(0.35f, 1.2f, 0.4f);
        BasicRifle rifle = weapon.AddComponent<BasicRifle>();
        rifle.aimCamera = cam;
        rifle.inventory = inventory;
        WeaponLoadout loadout = player.AddComponent<WeaponLoadout>();
        loadout.aimCamera = cam;
        loadout.inventory = inventory;
        loadout.startingWeapon = rifle;
        SimpleCombatHUD hud = cameraObject.AddComponent<SimpleCombatHUD>();
        hud.playerHealth = playerHealth;
        hud.rifle = rifle;
        hud.inventory = inventory;
        hud.loadout = loadout;

        GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        dummy.name = "Practice Dummy";
        dummy.transform.position = new Vector3(0f, 1f, 12f);
        dummy.transform.localScale = new Vector3(1.2f, 2f, 0.7f);
        dummy.AddComponent<Health>();
        dummy.AddComponent<PracticeDummy>();

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "Head Hitbox (2x damage)";
        head.transform.SetParent(dummy.transform);
        head.transform.localPosition = new Vector3(0f, 1.05f, 0f);
        head.transform.localScale = Vector3.one * 0.45f;
        Hitbox headHitbox = head.AddComponent<Hitbox>();
        headHitbox.damageMultiplier = 2f;

        CreateLootPickup("Rifle Ammo Pickup", LootPickup.LootType.RifleAmmo, 30,
            new Vector3(-2f, 0.65f, 3f));
        CreateLootPickup("Medkit Pickup", LootPickup.LootType.Medkit, 1,
            new Vector3(2f, 0.65f, 3f));
        CreateWeaponPickup("SMG Pickup", WeaponPickup.WeaponType.SMG, new Vector3(-3f, 0.6f, 6f));
        CreateWeaponPickup("Shotgun Pickup", WeaponPickup.WeaponType.Shotgun, new Vector3(3f, 0.6f, 6f));

        new GameObject("Match Flow").AddComponent<MatchFlow>();
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/StarterTestScene.unity");
        Selection.activeGameObject = player;
        Debug.Log("Starter Test Scene created. Open Assets/Scenes/StarterTestScene.unity and press Play.");
    }

    private static void CreateWeaponPickup(string objectName, WeaponPickup.WeaponType type, Vector3 position)
    {
        GameObject pickup = GameObject.CreatePrimitive(type == WeaponPickup.WeaponType.SMG ? PrimitiveType.Capsule : PrimitiveType.Cylinder);
        pickup.name = objectName;
        pickup.transform.position = position;
        pickup.transform.localScale = new Vector3(0.45f, 0.35f, 0.9f);
        pickup.GetComponent<Collider>().isTrigger = true;
        WeaponPickup weaponPickup = pickup.AddComponent<WeaponPickup>();
        weaponPickup.weaponType = type;
    }

    private static void CreateLootPickup(string objectName, LootPickup.LootType type,
        int amount, Vector3 position)
    {
        GameObject pickup = GameObject.CreatePrimitive(type == LootPickup.LootType.RifleAmmo
            ? PrimitiveType.Cube : PrimitiveType.Sphere);
        pickup.name = objectName;
        pickup.transform.position = position;
        pickup.transform.localScale = type == LootPickup.LootType.RifleAmmo
            ? new Vector3(0.55f, 0.35f, 0.35f) : Vector3.one * 0.55f;
        Collider pickupCollider = pickup.GetComponent<Collider>();
        pickupCollider.isTrigger = true;
        LootPickup loot = pickup.AddComponent<LootPickup>();
        loot.lootType = type;
        loot.amount = amount;
        loot.displayName = type == LootPickup.LootType.RifleAmmo ? "Ammo" : "Medkit";
    }
}
#endif
