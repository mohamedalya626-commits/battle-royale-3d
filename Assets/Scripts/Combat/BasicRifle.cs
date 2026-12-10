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
    private float nextShotTime;
    private bool reloading;

    void Awake()
    {
        AmmoInMagazine = magazineSize;
        if (aimCamera == null) aimCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)) StartCoroutine(Reload());
        if (Input.GetMouseButton(0)) Fire();
    }

    public void Fire()
    {
        if (reloading || Time.time < nextShotTime || AmmoInMagazine <= 0 || aimCamera == null)
            return;
        nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        AmmoInMagazine--;
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            Health health = hit.collider.GetComponentInParent<Health>();
            if (health != null) health.ApplyDamage(damage);
        }
    }

    private System.Collections.IEnumerator Reload()
    {
        if (reloading || AmmoInMagazine == magazineSize) yield break;
        reloading = true;
        yield return new WaitForSeconds(reloadSeconds);
        AmmoInMagazine = magazineSize;
        reloading = false;
    }
}
