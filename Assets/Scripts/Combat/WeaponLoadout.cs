using System.Collections.Generic;
using UnityEngine;

/// <summary>Owns up to three weapons. Press 1, 2 or 3 to switch slots.</summary>
public class WeaponLoadout : MonoBehaviour
{
    public Camera aimCamera;
    public PlayerInventory inventory;
    public BasicRifle startingWeapon;
    [Min(1)] public int maxWeapons = 3;
    private readonly List<BasicRifle> weapons = new List<BasicRifle>();
    public BasicRifle ActiveWeapon { get; private set; }
    public int WeaponCount => weapons.Count;

    void Start()
    {
        if (inventory == null) inventory = GetComponent<PlayerInventory>();
        if (aimCamera == null && Camera.main != null) aimCamera = Camera.main;
        if (startingWeapon == null) startingWeapon = GetComponentInChildren<BasicRifle>(true);
        if (startingWeapon == null) return;
        startingWeapon.Configure("Assault Rifle", 25f, 30, 8f, 1.5f, 120f, aimCamera, inventory);
        weapons.Add(startingWeapon);
        SelectWeapon(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SelectWeapon(2);
    }

    public bool AddWeapon(WeaponPickup.WeaponType type)
    {
        string name = GetWeaponName(type);
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i].weaponName != name) continue;
            int bonusAmmo = type == WeaponPickup.WeaponType.Shotgun ? 12 : 30;
            return inventory != null && inventory.AddAmmo(bonusAmmo) > 0;
        }
        if (weapons.Count >= Mathf.Clamp(maxWeapons, 1, 3)) return false;

        GameObject weaponObject = new GameObject(name);
        weaponObject.transform.SetParent(transform, false);
        weaponObject.transform.localPosition = new Vector3(0.35f, 1.2f, 0.4f);
        BasicRifle weapon = weaponObject.AddComponent<BasicRifle>();
        if (type == WeaponPickup.WeaponType.Shotgun)
            weapon.Configure(name, 12f, 6, 1.1f, 2.2f, 35f, aimCamera, inventory);
        else
            weapon.Configure(name, 14f, 32, 11f, 1.7f, 85f, aimCamera, inventory);
        weapons.Add(weapon);
        SelectWeapon(weapons.Count - 1);
        return true;
    }

    public bool SelectWeapon(int index)
    {
        if (index < 0 || index >= weapons.Count) return false;
        for (int i = 0; i < weapons.Count; i++) weapons[i].enabled = i == index;
        ActiveWeapon = weapons[index];
        return true;
    }

    public static string GetWeaponName(WeaponPickup.WeaponType type)
    {
        return type == WeaponPickup.WeaponType.Shotgun ? "Shotgun" : "SMG";
    }
}