using UnityEngine;

/// <summary>Press E near a weapon to add it to the player's loadout.</summary>
[RequireComponent(typeof(Collider))]
public class WeaponPickup : MonoBehaviour
{
    public enum WeaponType { SMG, Shotgun }
    public WeaponType weaponType = WeaponType.SMG;
    private WeaponLoadout nearbyLoadout;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider other)
    {
        WeaponLoadout loadout = other.GetComponentInParent<WeaponLoadout>();
        if (loadout != null) nearbyLoadout = loadout;
    }

    void OnTriggerExit(Collider other)
    {
        WeaponLoadout loadout = other.GetComponentInParent<WeaponLoadout>();
        if (loadout != null && loadout == nearbyLoadout) nearbyLoadout = null;
    }

    void Update()
    {
        if (nearbyLoadout != null && Input.GetKeyDown(KeyCode.E) && nearbyLoadout.AddWeapon(weaponType))
            Destroy(gameObject);
    }

    void OnGUI()
    {
        if (nearbyLoadout == null || Camera.main == null) return;
        Vector3 screen = Camera.main.WorldToScreenPoint(transform.position);
        if (screen.z > 0f)
            GUI.Label(new Rect(screen.x - 70f, Screen.height - screen.y - 32f, 200f, 24f),
                "E - Pick up " + WeaponLoadout.GetWeaponName(weaponType));
    }
}