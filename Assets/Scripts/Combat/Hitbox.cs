using UnityEngine;

/// <summary>
/// Optional damage multiplier for a specific collider (for example, a head hitbox).
/// Place this component on the same GameObject as the collider.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Hitbox : MonoBehaviour
{
    [Min(0.1f)]
    public float damageMultiplier = 1f;

    public Health GetHealth()
    {
        return GetComponentInParent<Health>();
    }
}
