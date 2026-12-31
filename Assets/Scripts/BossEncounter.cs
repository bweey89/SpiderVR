using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Reusable boss encounter prototype: health, phase thresholds, telegraphed attacks and defeat event.
/// Connect animator/VFX/audio/UI through the UnityEvents in the Inspector.
/// </summary>
public class BossEncounter : MonoBehaviour
{
    [System.Serializable] public class BossPhase
    {
        [Range(0.05f, 1f)] public float healthPercent = 0.66f;
        public string phaseName = "Enraged";
        public UnityEvent onPhaseEntered;
    }

    [System.Serializable] public class SignatureAbility
    {
        [Tooltip("Name the recognizable ability from the selected Spider-Man show/game portrayal.")]
        public string abilityName = "Signature attack";
        [Min(0f)] public float minRange = 0f;
        [Min(0.1f)] public float maxRange = 8f;
        [Min(0.1f)] public float cooldown = 5f;
        [Min(0f)] public float windup = 0.8f;
        public UnityEvent onTelegraph;
        public UnityEvent onExecute;
        [HideInInspector] public float nextReadyTime;
    }

    public string bossName = "Prototype Boss";
    public float maxHealth = 500f;
    public float attackDamage = 15f;
    public float attackRange = 3f;
    public float attackCooldown = 2.5f;
    public Transform player;
    public BossPhase[] phases;
    [Tooltip("Configure each boss with signature abilities adapted from Spider-Man animated shows and games.")]
    public SignatureAbility[] signatureAbilities;
    public UnityEvent onAttackTelegraph;
    public UnityEvent onAttack;
    public UnityEvent onDefeated;

    float health;
    float nextAttack;
    int phaseIndex;
    bool defeated;
    bool attackPending;

    void Awake() { maxHealth = Mathf.Max(1f, maxHealth); health = maxHealth; }

    void Update()
    {
        if (defeated || player == null) return;
        transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));
        if (attackPending) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (signatureAbilities != null && signatureAbilities.Length > 0)
        {
            for (int i = 0; i < signatureAbilities.Length; i++)
            {
                SignatureAbility ability = signatureAbilities[i];
                if (ability != null && Time.time >= ability.nextReadyTime && distance >= ability.minRange && distance <= ability.maxRange)
                {
                    StartCoroutine(UseSignatureAbility(ability));
                    break;
                }
            }
        }
        else if (Time.time >= nextAttack && distance <= attackRange)
        {
            nextAttack = Time.time + attackCooldown;
            onAttackTelegraph?.Invoke();
            // Legacy fallback: wire an animation event to call DealBossAttackDamage after the wind-up.
        }
    }

    System.Collections.IEnumerator UseSignatureAbility(SignatureAbility ability)
    {
        attackPending = true;
        ability.nextReadyTime = Time.time + ability.cooldown;
        onAttackTelegraph?.Invoke();
        ability.onTelegraph?.Invoke();
        yield return new WaitForSeconds(ability.windup);
        if (!defeated && player != null)
        {
            float distance = Vector3.Distance(transform.position, player.position);
            if (distance <= ability.maxRange + 0.5f)
            {
                ability.onExecute?.Invoke();
                onAttack?.Invoke();
            }
        }
        attackPending = false;
    }

    public void DealBossAttackDamage()
    {
        if (defeated || player == null || Vector3.Distance(transform.position, player.position) > attackRange + 0.5f) return;
        PlayerCombatHealth healthTarget = player.GetComponentInParent<PlayerCombatHealth>();
        if (healthTarget != null) healthTarget.TakeDamage(attackDamage, transform.position);
        onAttack?.Invoke();
    }

    public void TakeDamage(float amount)
    {
        if (defeated || amount <= 0f) return;
        health = Mathf.Max(0f, health - amount);
        while (phases != null && phaseIndex < phases.Length && phases[phaseIndex] != null &&
            health / maxHealth <= phases[phaseIndex].healthPercent)
        {
            phases[phaseIndex].onPhaseEntered?.Invoke();
            phaseIndex++;
        }
        if (health <= 0f)
        {
            defeated = true;
            onDefeated?.Invoke();
        }
    }

    public float Health01 => maxHealth <= 0f ? 0f : health / maxHealth;
}
