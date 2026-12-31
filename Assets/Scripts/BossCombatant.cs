using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine.Events;

public enum SpiderBossType { GreenGoblin, DoctorOctopus, Venom, Electro, Rhino, Mysterio, Vulture, Scorpion, Kingpin }

/// <summary>Playable prototype boss brain with distinct attack cadence, phases, telegraphs and damage response.
/// Uses original procedural/blockout visuals. Replace visuals/audio/animation events with licensed production assets.</summary>
public class BossCombatant : MonoBehaviour
{
    [System.Serializable] public class BossEvent : UnityEvent<SpiderBossType> { }
    public SpiderBossType bossType;
    public Transform target;
    public float maxHealth = 500f;
    public float moveSpeed = 3.2f;
    public float attackRange = 3f;
    public float attackDamage = 18f;
    public float attackCooldown = 3f;
    public float attackWindup = 0.85f;
    public float rangedRange = 12f;
    public float phaseTwoAt = .65f;
    public float phaseThreeAt = .3f;
    public LayerMask playerMask = ~0;
    public Animator animator;
    public ProceduralBossAnimator proceduralAnimator;
    public BossDialogueCue dialogueCue;
    public NavMeshAgent agent;
    public UnityEvent onTelegraph=new UnityEvent(), onAttack=new UnityEvent(), onDamaged=new UnityEvent(), onPhaseChanged=new UnityEvent(), onDefeated=new UnityEvent();
    public BossEvent onBossEvent=new BossEvent();
    public float CurrentHealth { get; private set; }
    public float Health01 => maxHealth <= 0 ? 0 : CurrentHealth / maxHealth;
    public int Phase { get; private set; } = 1;
    public bool Defeated { get; private set; }
    float nextAttack;
    bool attacking;
    Rigidbody body;

    void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        attackCooldown = Mathf.Max(.25f, attackCooldown);
        attackWindup = Mathf.Max(.1f, attackWindup);
        CurrentHealth=maxHealth; body=GetComponent<Rigidbody>(); if(!agent)agent=GetComponent<NavMeshAgent>();
        if(!proceduralAnimator)proceduralAnimator=GetComponent<ProceduralBossAnimator>();
        if(!dialogueCue)dialogueCue=GetComponent<BossDialogueCue>();
        if(onTelegraph==null)onTelegraph=new UnityEvent(); if(onAttack==null)onAttack=new UnityEvent(); if(onDamaged==null)onDamaged=new UnityEvent();
        if(onPhaseChanged==null)onPhaseChanged=new UnityEvent(); if(onDefeated==null)onDefeated=new UnityEvent(); if(onBossEvent==null)onBossEvent=new BossEvent();
    }
    // Visual, animator and voice components are added after this one on runtime-spawned bosses.
    void Start()
    {
        if(!proceduralAnimator)proceduralAnimator=GetComponent<ProceduralBossAnimator>();
        if(!dialogueCue)dialogueCue=GetComponent<BossDialogueCue>();
    }
    void Update()
    {
        if (Defeated || !target) return;
        Vector3 flat = target.position - transform.position; flat.y = 0;
        if (flat.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flat), 6f * Time.deltaTime);
        float distance = Vector3.Distance(transform.position, target.position);
        if (!attacking)
        {
            if (agent && agent.enabled && agent.isOnNavMesh)
            {
                agent.speed = moveSpeed * (Phase == 3 ? 1.35f : 1f);
                if (distance > attackRange * .8f) agent.SetDestination(target.position); else agent.ResetPath();
            }
            else if (distance > attackRange * .8f)
                transform.position = Vector3.MoveTowards(transform.position, new Vector3(target.position.x, transform.position.y, target.position.z), moveSpeed * (Phase == 3 ? 1.35f : 1f) * Time.deltaTime);
        }
        if (!attacking && Time.time >= nextAttack && distance <= GetPreferredRange()) StartCoroutine(AttackRoutine(distance));
        if (animator) animator.SetFloat("MoveSpeed", agent && agent.enabled ? agent.velocity.magnitude : 0f);
    }

    float GetPreferredRange()
    {
        switch (bossType)
        {
            case SpiderBossType.GreenGoblin: case SpiderBossType.Electro: case SpiderBossType.Mysterio: case SpiderBossType.Vulture: return rangedRange;
            case SpiderBossType.DoctorOctopus: return attackRange + 3f;
            case SpiderBossType.Venom: case SpiderBossType.Rhino: case SpiderBossType.Scorpion: case SpiderBossType.Kingpin: return attackRange + 1f;
            default: return attackRange;
        }
    }

    IEnumerator AttackRoutine(float distance)
    {
        attacking = true; nextAttack = Time.time + attackCooldown * (Phase == 3 ? .72f : 1f);
        if(proceduralAnimator)proceduralAnimator.PlayAttack(); if(dialogueCue && Random.value<.28f)dialogueCue.PlayTaunt();
        if (agent && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
        string attack = AttackName(distance);
        if (animator) animator.SetTrigger(attack);
        onTelegraph?.Invoke(); onBossEvent?.Invoke(bossType);
        Vector3 aim = target.position;
        yield return new WaitForSeconds(Mathf.Max(.1f, attackWindup * (Phase == 3 ? .8f : 1f)));
        if (!Defeated && target && Vector3.Distance(transform.position, target.position) <= GetPreferredRange() + 1.5f)
        {
            ApplyAttack(aim); onAttack?.Invoke();
        }
        attacking = false;
    }

    string AttackName(float distance)
    {
        switch (bossType)
        {
            case SpiderBossType.GreenGoblin: return distance > attackRange ? "Bomb" : "GliderStrike";
            case SpiderBossType.DoctorOctopus: return distance > attackRange ? "TentacleGrab" : "TentacleSlam";
            case SpiderBossType.Venom: return distance > attackRange ? "Tendril" : "HeavySlam";
            case SpiderBossType.Electro: return distance > attackRange ? "ElectricBlast" : "ElectricBurst";
            case SpiderBossType.Rhino: return distance > attackRange ? "Charge" : "Smash";
            case SpiderBossType.Vulture: return distance > attackRange ? "WingDive" : "WingStrike";
            case SpiderBossType.Scorpion: return distance > attackRange ? "TailSting" : "TailWhip";
            case SpiderBossType.Kingpin: return distance > attackRange ? "BodyCharge" : "HeavyPunch";
            default: return distance > attackRange ? "IllusionBlast" : "IllusionStrike";
        }
    }

    void ApplyAttack(Vector3 center)
    {
        float radius = 2.2f;
        float damageScale = 1f;
        switch (bossType)
        {
            case SpiderBossType.GreenGoblin: radius = 3.1f; damageScale = 1.05f; break;
            case SpiderBossType.DoctorOctopus: radius = 3.8f; damageScale = .95f; break;
            case SpiderBossType.Venom: radius = 4.5f; damageScale = 1.25f; break;
            case SpiderBossType.Electro: radius = 5f; damageScale = .9f; break;
            case SpiderBossType.Rhino: radius = 2.8f; damageScale = 1.4f; break;
            case SpiderBossType.Vulture: radius = 3.4f; damageScale = 1.0f; break;
            case SpiderBossType.Scorpion: radius = 4.0f; damageScale = 1.15f; break;
            case SpiderBossType.Kingpin: radius = 3.2f; damageScale = 1.35f; break;
            case SpiderBossType.Mysterio: radius = 4.2f; damageScale = .85f; break;
        }
        Color effectColor = bossType == SpiderBossType.Electro ? Color.cyan : bossType == SpiderBossType.Venom ? new Color(.25f,1f,.35f) : bossType == SpiderBossType.Mysterio ? new Color(.2f,1f,.7f) : bossType == SpiderBossType.GreenGoblin ? new Color(.45f,1f,.2f) : new Color(1f,.55f,.18f);
        ProceduralCombatVFX.Burst(center, effectColor, radius * .45f);
        Collider[] hits = Physics.OverlapSphere(center, radius, playerMask, QueryTriggerInteraction.Ignore);
        HashSet<PlayerCombatHealth> damaged = new HashSet<PlayerCombatHealth>();
        foreach (Collider c in hits)
        {
            PlayerCombatHealth health = c.GetComponentInParent<PlayerCombatHealth>();
            if (health && damaged.Add(health)) health.TakeDamage(attackDamage * damageScale * (Phase == 3 ? 1.25f : 1f), transform.position);
        }
    }

    public void TakeDamage(float amount)
    {
        if (Defeated || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount); onDamaged?.Invoke();
        if (animator) animator.SetTrigger("Hit"); if(proceduralAnimator)proceduralAnimator.PlayHit();
        float ratio = Health01;
        int newPhase = ratio <= phaseThreeAt ? 3 : ratio <= phaseTwoAt ? 2 : 1;
        if (newPhase > Phase) { Phase = newPhase; onPhaseChanged?.Invoke(); }
        if (CurrentHealth <= 0) { Defeated = true; if(dialogueCue)dialogueCue.PlayDefeat(); if (agent && agent.enabled) agent.isStopped = true; if (animator) animator.SetTrigger("Defeat"); onDefeated?.Invoke(); }
    }

    void OnDrawGizmosSelected() { Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, GetPreferredRange()); }
}
