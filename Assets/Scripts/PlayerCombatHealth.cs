using UnityEngine;
using UnityEngine.Events;

public class PlayerCombatHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float CurrentHealth { get; private set; }
    public UnityEvent onDamaged = new UnityEvent(), onDefeated = new UnityEvent(), onHealed = new UnityEvent();
    bool defeated;
    void Awake() { CurrentHealth = maxHealth; }
    public void TakeDamage(float amount, Vector3 source)
    {
        if (defeated || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb) rb.AddForce((transform.position - source).normalized * 2.5f + Vector3.up, ForceMode.Impulse);
        onDamaged?.Invoke();
        if (CurrentHealth <= 0) { defeated = true; onDefeated?.Invoke(); }
    }
    public void Heal(float amount) { if (amount <= 0) return; CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount); onHealed?.Invoke(); }
    public void ResetHealth() { CurrentHealth = maxHealth; defeated = false; }
}
