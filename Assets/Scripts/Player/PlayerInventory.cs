using UnityEngine;

/// <summary>
/// Small offline inventory for the prototype: reserve rifle ammo and healing kits.
/// </summary>
public class PlayerInventory : MonoBehaviour
{
    [Min(0)] public int startingReserveAmmo = 90;
    [Min(0)] public int maxReserveAmmo = 240;
    [Min(0)] public int startingMedkits = 1;
    [Min(0)] public int maxMedkits = 5;
    [Min(1f)] public float medkitHealAmount = 50f;
    public Health health;

    public int ReserveAmmo { get; private set; }
    public int Medkits { get; private set; }

    void Awake()
    {
        if (health == null) health = GetComponent<Health>();
        ReserveAmmo = Mathf.Clamp(startingReserveAmmo, 0, maxReserveAmmo);
        Medkits = Mathf.Clamp(startingMedkits, 0, maxMedkits);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H)) TryUseMedkit();
    }

    public int AddAmmo(int amount)
    {
        int accepted = Mathf.Clamp(amount, 0, maxReserveAmmo - ReserveAmmo);
        ReserveAmmo += accepted;
        return accepted;
    }

    public bool AddMedkits(int amount)
    {
        int accepted = Mathf.Clamp(amount, 0, maxMedkits - Medkits);
        Medkits += accepted;
        return accepted > 0;
    }

    public bool TryUseMedkit()
    {
        if (Medkits <= 0 || health == null || health.CurrentHealth <= 0f ||
            health.CurrentHealth >= health.maxHealth)
            return false;

        Medkits--;
        health.Restore(medkitHealAmount);
        return true;
    }

    public bool TrySpendAmmo(int amount)
    {
        if (amount <= 0 || ReserveAmmo < amount) return false;
        ReserveAmmo -= amount;
        return true;
    }
}
