using UnityEngine;

/// <summary>
/// Trigger-based loot. Walk into the pickup and press E to collect it.
/// </summary>
[RequireComponent(typeof(Collider))]
public class LootPickup : MonoBehaviour
{
    public enum LootType { RifleAmmo, Medkit }

    public LootType lootType = LootType.RifleAmmo;
    [Min(1)] public int amount = 30;
    public string displayName = "Rifle Ammo";
    private bool playerNearby;
    private PlayerInventory nearbyInventory;

    void Reset()
    {
        Collider pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
    }

    void Update()
    {
        if (playerNearby && nearbyInventory != null && Input.GetKeyDown(KeyCode.E))
            Collect();
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;
        nearbyInventory = inventory;
        playerNearby = true;
    }

    void OnTriggerExit(Collider other)
    {
        PlayerInventory inventory = other.GetComponentInParent<PlayerInventory>();
        if (inventory == null || inventory != nearbyInventory) return;
        playerNearby = false;
        nearbyInventory = null;
    }

    private void Collect()
    {
        bool accepted = lootType == LootType.RifleAmmo
            ? nearbyInventory.AddAmmo(amount) > 0
            : nearbyInventory.AddMedkits(amount);

        if (accepted) Destroy(gameObject);
    }

    void OnGUI()
    {
        if (!playerNearby || Camera.main == null) return;
        Vector3 screen = Camera.main.WorldToScreenPoint(transform.position);
        if (screen.z <= 0f) return;
        GUI.Label(new Rect(screen.x - 65f, Screen.height - screen.y - 34f, 180f, 26f),
            "E - Pick up " + displayName);
    }
}
