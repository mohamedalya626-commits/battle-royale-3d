using UnityEngine;

[RequireComponent(typeof(Health))]
public class PracticeDummy : MonoBehaviour
{
    private Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        health.onDeath.AddListener(OnDefeated);
    }

    private void OnDefeated()
    {
        gameObject.SetActive(false);
    }
}
