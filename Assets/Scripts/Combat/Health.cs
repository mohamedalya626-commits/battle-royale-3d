using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public UnityEvent onDeath;
    public float CurrentHealth { get; private set; }

    void Awake() { CurrentHealth = maxHealth; }

    public void ApplyDamage(float amount)
    {
        if (CurrentHealth <= 0f || amount <= 0f) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        if (CurrentHealth <= 0f) onDeath?.Invoke();
    }

    public void Restore(float amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + Mathf.Max(0f, amount));
    }
}
