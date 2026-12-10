using UnityEngine;

public class BasicRifle : MonoBehaviour
{
    public Camera aimCamera;
    public float damage = 25f;
    public float range = 120f;
    public int magazineSize = 30;
    public float reloadSeconds = 1.5f;
    public float shotsPerSecond = 8f;
    public LayerMask hitMask = ~0;
    public int AmmoInMagazine { get; private set; }
    public bool IsReloading => reloading;

    private float nextShotTime;
    private bool reloading;

    void Awake()
    {
        magazineSize = Mathf.Max(1, magazineSize);
        AmmoInMagazine = magazineSize;
        if (aimCamera == null) aimCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) RequestReload();
        if (Input.GetMouseButton(0)) Fire();
    }

    public void Fire()
    {
        if (reloading || Time.time < nextShotTime || AmmoInMagazine <= 0 || aimCamera == null)
            return;

        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        AmmoInMagazine--;

        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            return;

        Hitbox hitbox = hit.collider.GetComponent<Hitbox>();
        Health health = hitbox != null
            ? hitbox.GetHealth()
            : hit.collider.GetComponentInParent<Health>();

        if (health == null) return;

        float multiplier = hitbox != null ? Mathf.Max(0.1f, hitbox.damageMultiplier) : 1f;
        health.ApplyDamage(damage * multiplier);
    }

    public void RequestReload()
    {
        if (!reloading && AmmoInMagazine < magazineSize)
            StartCoroutine(Reload());
    }

    private System.Collections.IEnumerator Reload()
    {
        if (reloading || AmmoInMagazine == magazineSize) yield break;
        reloading = true;
        yield return new WaitForSeconds(Mathf.Max(0f, reloadSeconds));
        AmmoInMagazine = magazineSize;
        reloading = false;
    }
}
