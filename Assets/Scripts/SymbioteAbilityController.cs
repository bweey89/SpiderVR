using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Late-campaign ability prototype. Hook these events to VFX, audio and hitbox prefabs.</summary>
public class SymbioteAbilityController : MonoBehaviour
{
    public PlayerProgression progression;
    public InputActionReference abilityAction;
    public Transform castOrigin;
    public float range = 8f;
    public float cooldown = 3f;
    public LayerMask enemyMask;

    private float nextUse;

    void OnEnable() { if (abilityAction != null) abilityAction.action.Enable(); }
    void OnDisable() { if (abilityAction != null) abilityAction.action.Disable(); }

    void Update()
    {
        if (abilityAction == null || !abilityAction.action.WasPressedThisFrame()) return;
        TryTendrilBurst();
    }

    public bool TryTendrilBurst()
    {
        if (progression == null || !progression.symbioteUnlocked || Time.time < nextUse)
            return false;

        nextUse = Time.time + cooldown;
        Vector3 origin = castOrigin != null ? castOrigin.position : transform.position;
        Collider[] hits = Physics.OverlapSphere(origin, range, enemyMask, QueryTriggerInteraction.Ignore);

        // Prototype hit response: apply a brief impulse to enemy rigidbodies.
        foreach (Collider hit in hits)
        {
            Rigidbody body = hit.attachedRigidbody;
            if (body != null)
            {
                Vector3 away = (hit.transform.position - origin).normalized;
                body.AddForce(away * 8f + Vector3.up * 3f, ForceMode.Impulse);
            }
        }
        return true;
    }
}
