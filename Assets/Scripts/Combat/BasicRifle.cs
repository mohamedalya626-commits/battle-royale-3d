using UnityEngine;

/// <summary>Hitscan weapon. Each weapon keeps its own magazine and shares reserve ammo.</summary>
public class BasicRifle : MonoBehaviour
{
    public string weaponName = "Assault Rifle";
    public Camera aimCamera;
    [Min(0f)] public float damage = 25f;
    [Min(1f)] public float range = 120f;
    [Min(1)] public int magazineSize = 30;
    public int startingReserveAmmo = 90;
    public PlayerInventory inventory;
    public int ReserveAmmo => inventory != null ? inventory.ReserveAmmo : fallbackReserveAmmo;
    private int fallbackReserveAmmo;
    [Min(0f)] public float reloadSeconds = 1.5f;
    [Min(0.1f)] public float shotsPerSecond = 8f;
    public LayerMask hitMask = ~0;
    public int AmmoInMagazine { get; private set; }
    public bool IsReloading => reloading;
    private float nextShotTime;
    private bool reloading;

    void Awake()
    {
        magazineSize = Mathf.Max(1, magazineSize);
        AmmoInMagazine = magazineSize;
        if (inventory == null) inventory = GetComponentInParent<PlayerInventory>();
        fallbackReserveAmmo = Mathf.Max(0, startingReserveAmmo);
        if (aimCamera == null) aimCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) RequestReload();
        if (Input.GetMouseButton(0)) Fire();
    }

    public void Configure(string displayName, float weaponDamage, int magSize, float fireRate,
        float reloadDuration, float weaponRange, Camera cameraRef, PlayerInventory playerInventory)
    {
        weaponName = displayName;
        damage = Mathf.Max(0f, weaponDamage);
        magazineSize = Mathf.Max(1, magSize);
        shotsPerSecond = Mathf.Max(0.1f, fireRate);
        reloadSeconds = Mathf.Max(0f, reloadDuration);
        range = Mathf.Max(1f, weaponRange);
        aimCamera = cameraRef;
        inventory = playerInventory;
        AmmoInMagazine = magazineSize;
        reloading = false;
    }

    public void Fire()
    {
        if (!enabled || reloading || Time.time < nextShotTime || AmmoInMagazine <= 0 || aimCamera == null) return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        AmmoInMagazine--;
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore)) return;
        Hitbox hitbox = hit.collider.GetComponent<Hitbox>();
        Health health = hitbox != null ? hitbox.GetHealth() : hit.collider.GetComponentInParent<Health>();
        if (health == null) return;
        health.ApplyDamage(damage * (hitbox != null ? Mathf.Max(0.1f, hitbox.damageMultiplier) : 1f));
    }

    public void RequestReload()
    {
        if (!enabled || reloading || AmmoInMagazine >= magazineSize || ReserveAmmo <= 0) return;
        StartCoroutine(Reload());
    }

    private System.Collections.IEnumerator Reload()
    {
        int needed = magazineSize - AmmoInMagazine;
        int available = Mathf.Min(needed, ReserveAmmo);
        if (available <= 0) yield break;
        reloading = true;
        yield return new WaitForSeconds(reloadSeconds);
        bool paid = inventory != null ? inventory.TrySpendAmmo(available) : SpendFallbackAmmo(available);
        if (paid) AmmoInMagazine += available;
        reloading = false;
    }

    private bool SpendFallbackAmmo(int amount)
    {
        if (fallbackReserveAmmo < amount) return false;
        fallbackReserveAmmo -= amount;
        return true;
    }
}