using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

/// <summary>Controller-trigger melee/web impact prototype. Assign hand transforms and trigger actions.</summary>
public class SpiderVRCombat : MonoBehaviour
{
    public Transform leftHand, rightHand, head;
    public InputActionReference leftAttack, rightAttack;
    public float punchRange = 2.2f, punchRadius = .32f, punchDamage = 28f;
    public LayerMask enemyMask;
    public UnityEvent onPunch, onHit;
    public float attackCooldown = .28f;
    float nextLeft, nextRight;
    void OnEnable() { Enable(leftAttack); Enable(rightAttack); }
    void OnDisable() { Disable(leftAttack); Disable(rightAttack); }
    void Update()
    {
        if (leftAttack != null && leftAttack.action.WasPressedThisFrame() && Time.time >= nextLeft) { nextLeft = Time.time + attackCooldown; Punch(leftHand); }
        if (rightAttack != null && rightAttack.action.WasPressedThisFrame() && Time.time >= nextRight) { nextRight = Time.time + attackCooldown; Punch(rightHand); }
    }
    public void Punch(Transform hand)
    {
        if (!hand) return;
        onPunch?.Invoke();
        ProceduralCombatVFX.Burst(hand.position + hand.forward * .35f, new Color(.85f,.9f,1f), .55f);
        Vector3 origin = hand.position;
        Vector3 direction = head ? head.forward : hand.forward;
        if (Physics.SphereCast(origin, punchRadius, direction, out RaycastHit hit, punchRange, enemyMask, QueryTriggerInteraction.Ignore))
        {
            BossCombatant boss = hit.collider.GetComponentInParent<BossCombatant>();
            if (boss) { boss.TakeDamage(punchDamage); ProceduralCombatVFX.Burst(hit.point, Color.white, .8f); onHit?.Invoke(); }
        }
    }
    static void Enable(InputActionReference a) { if (a != null) a.action.Enable(); }
    static void Disable(InputActionReference a) { if (a != null) a.action.Disable(); }
}
