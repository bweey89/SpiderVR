using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine.Events;

public enum SpiderBossType { GreenGoblin, DoctorOctopus, Venom, Electro, Rhino, Mysterio, Vulture, Scorpion, Kingpin, Carnage, Hobgoblin, Sandman, Kraven, Lizard, Shocker, Morbius, BlackCat, Chameleon, MisterNegative, Tombstone, Prowler, HydroMan, MoltenMan, Beetle, Hammerhead, Silvermane, Taskmaster, Morlun, Swarm, TheSpot, MadameWeb, Jackal, SinEater, JackOLantern, Tarantula, BigWheel, Overdrive, Doppelganger }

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
    [Range(0f,1f)] public float dodgeChance = .22f;
    public float dodgeDistance = 2.2f;
    public float strafeSpeed = 2.1f;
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
    float nextDodge;
    float dodgeUntil;
    Vector3 dodgeDestination;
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
            // Bosses actively reposition instead of walking straight into the player's hands.
            if (distance < attackRange * 1.5f && Time.time >= nextDodge && Random.value < dodgeChance * Time.deltaTime * 3f)
            {
                Vector3 side = Vector3.Cross(Vector3.up, flat.normalized) * (Random.value < .5f ? -1f : 1f);
                dodgeDestination = transform.position + side * dodgeDistance;
                dodgeUntil = Time.time + .48f;
                nextDodge = Time.time + Random.Range(1.8f, 3.4f);
            }
            if (Time.time < dodgeUntil)
            {
                if (agent && agent.enabled && agent.isOnNavMesh) { agent.speed = strafeSpeed * 1.25f; agent.SetDestination(dodgeDestination); }
                else transform.position = Vector3.MoveTowards(transform.position, dodgeDestination, strafeSpeed * Time.deltaTime);
            }
            else if (agent && agent.enabled && agent.isOnNavMesh)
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
            case SpiderBossType.GreenGoblin: case SpiderBossType.Hobgoblin: case SpiderBossType.Electro: case SpiderBossType.Mysterio: case SpiderBossType.Vulture: case SpiderBossType.Shocker: case SpiderBossType.Beetle: case SpiderBossType.Swarm: case SpiderBossType.TheSpot: case SpiderBossType.Morbius: case SpiderBossType.JackOLantern: case SpiderBossType.Overdrive: return rangedRange;
            case SpiderBossType.DoctorOctopus: case SpiderBossType.Carnage: case SpiderBossType.Sandman: case SpiderBossType.HydroMan: case SpiderBossType.MoltenMan: return attackRange + 4f;
            case SpiderBossType.Venom: case SpiderBossType.Rhino: case SpiderBossType.Scorpion: case SpiderBossType.Kingpin: case SpiderBossType.Tombstone: case SpiderBossType.Morlun: case SpiderBossType.Tarantula: return attackRange + 1.5f;
            default: return attackRange;
        }
    }

    IEnumerator AttackRoutine(float distance)
    {
        attacking = true; nextAttack = Time.time + attackCooldown * (Phase == 3 ? .72f : 1f);
        if(proceduralAnimator)proceduralAnimator.PlayAttack(.85f * (Phase == 3 ? .68f : Phase == 2 ? .82f : 1f)); if(dialogueCue && Random.value<.28f)dialogueCue.PlayTaunt();
        if (agent && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
        string attack = AttackName(distance);
        if (animator) animator.SetTrigger(attack);
        onTelegraph?.Invoke(); onBossEvent?.Invoke(bossType);
        Vector3 aim = target.position;
        float windup = Mathf.Max(.1f, attackWindup * (Phase == 3 ? .8f : 1f));
        GameObject telegraph = CreateAttackTelegraph(aim, GetAttackRadius(), windup);
        yield return new WaitForSeconds(windup);
        if (telegraph) Destroy(telegraph);
        if (!Defeated && target && Vector3.Distance(transform.position, target.position) <= GetPreferredRange() + 1.5f)
        {
            ApplyAttack(aim);
            if (Random.value < (bossType==SpiderBossType.Rhino || bossType==SpiderBossType.Sandman || bossType==SpiderBossType.Venom || bossType==SpiderBossType.Kingpin ? .65f : .3f)) ThrowNearbyVehicle();
            onAttack?.Invoke();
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
            case SpiderBossType.Carnage: return distance > attackRange ? "CarnageSpear" : "BladeFlurry";
            case SpiderBossType.Hobgoblin: return distance > attackRange ? "FireBomb" : "GliderSlash";
            case SpiderBossType.Sandman: return distance > attackRange ? "SandWave" : "GiantFist";
            case SpiderBossType.Kraven: case SpiderBossType.Taskmaster: return distance > attackRange ? "HunterProjectile" : "CounterCombo";
            case SpiderBossType.Lizard: return distance > attackRange ? "Pounce" : "TailSwipe";
            case SpiderBossType.Shocker: return distance > attackRange ? "VibrationBlast" : "GauntletSlam";
            case SpiderBossType.Morbius: return distance > attackRange ? "SonicScreech" : "ClawRush";
            case SpiderBossType.BlackCat: case SpiderBossType.Chameleon: case SpiderBossType.Prowler: case SpiderBossType.Doppelganger: return distance > attackRange ? "AmbushStrike" : "FeintCombo";
            case SpiderBossType.MisterNegative: return distance > attackRange ? "NegativeWave" : "CorruptedBlade";
            case SpiderBossType.Tombstone: case SpiderBossType.Hammerhead: case SpiderBossType.Silvermane: return distance > attackRange ? "EnforcerCharge" : "CrusherCombo";
            case SpiderBossType.HydroMan: return distance > attackRange ? "WaterJet" : "TidalSlam";
            case SpiderBossType.MoltenMan: return distance > attackRange ? "MoltenVolley" : "HeatBurst";
            case SpiderBossType.Beetle: case SpiderBossType.Overdrive: case SpiderBossType.BigWheel: return distance > attackRange ? "AerialMissile" : "ImpactRush";
            case SpiderBossType.Morlun: return distance > attackRange ? "EnergyDrain" : "PredatorCombo";
            case SpiderBossType.Swarm: return distance > attackRange ? "SwarmCloud" : "StingerCloud";
            case SpiderBossType.TheSpot: return distance > attackRange ? "PortalVolley" : "PortalStrike";
            case SpiderBossType.MadameWeb: return distance > attackRange ? "PsychicPulse" : "PrecognitiveStrike";
            case SpiderBossType.Jackal: return distance > attackRange ? "CloneRush" : "ClawCombo";
            case SpiderBossType.SinEater: return distance > attackRange ? "RifleWarning" : "BatonStrike";
            case SpiderBossType.JackOLantern: return distance > attackRange ? "PumpkinVolley" : "FlameBurst";
            default: return distance > attackRange ? "SignatureProjectile" : "SignatureCombo";
        }
    }

    float GetAttackRadius()
    {
        switch (bossType)
        {
            case SpiderBossType.GreenGoblin: return 3.1f;
            case SpiderBossType.DoctorOctopus: return 3.8f;
            case SpiderBossType.Venom: return 4.5f;
            case SpiderBossType.Electro: return 5f;
            case SpiderBossType.Rhino: return 2.8f;
            case SpiderBossType.Vulture: return 3.4f;
            case SpiderBossType.Scorpion: return 4f;
            case SpiderBossType.Kingpin: return 3.2f;
            case SpiderBossType.Mysterio: return 4.2f;
            case SpiderBossType.Carnage: return 4.8f;
            case SpiderBossType.Sandman: case SpiderBossType.HydroMan: case SpiderBossType.MoltenMan: return 5.2f;
            case SpiderBossType.Kraven: case SpiderBossType.Taskmaster: case SpiderBossType.Morlun: return 2.8f;
            case SpiderBossType.Shocker: return 5.4f;
            case SpiderBossType.Tombstone: case SpiderBossType.Hammerhead: case SpiderBossType.Silvermane: return 3.4f;
            default: return 2.2f;
        }
    }

    GameObject CreateAttackTelegraph(Vector3 center, float radius, float duration)
    {
        GameObject warning = new GameObject(bossType + "_AttackWarning");
        LineRenderer line = warning.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.positionCount = 48;
        line.startWidth = .075f;
        line.endWidth = .075f;
        Shader shader = Shader.Find("Sprites/Default");
        if (!shader) shader = Shader.Find("Unlit/Color");
        line.material = new Material(shader);
        Color warningColor = BossColor();
        line.startColor = warningColor;
        line.endColor = warningColor;
        float y = .08f;
        for (int i = 0; i < 48; i++)
        {
            float angle = i * Mathf.PI * 2f / 48f;
            line.SetPosition(i, new Vector3(center.x + Mathf.Cos(angle) * radius, y,
                center.z + Mathf.Sin(angle) * radius));
        }
        BossAttackTelegraph pulse = warning.AddComponent<BossAttackTelegraph>();
        pulse.Initialize(line, warningColor, duration);
        return warning;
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
            case SpiderBossType.Carnage: radius = 4.8f; damageScale = 1.35f; break;
            case SpiderBossType.Sandman: case SpiderBossType.HydroMan: case SpiderBossType.MoltenMan: radius = 5.2f; damageScale = 1.15f; break;
            case SpiderBossType.Kraven: case SpiderBossType.Taskmaster: case SpiderBossType.Morlun: radius = 2.8f; damageScale = 1.3f; break;
            case SpiderBossType.Shocker: radius = 5.4f; damageScale = 1.05f; break;
            case SpiderBossType.Tombstone: case SpiderBossType.Hammerhead: case SpiderBossType.Silvermane: radius = 3.4f; damageScale = 1.45f; break;
        }
        Color effectColor = BossColor();
        if (IsRangedType() && target && Vector3.Distance(transform.position, target.position) > attackRange * 1.35f)
        {
            GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectile.name = bossType + "_SignatureProjectile";
            projectile.transform.position = transform.position + Vector3.up * 1.45f + transform.forward * .7f;
            projectile.transform.localScale = Vector3.one * (bossType == SpiderBossType.Sandman || bossType == SpiderBossType.HydroMan ? .9f : .42f);
            Renderer pr = projectile.GetComponent<Renderer>();
            if (pr) { Shader sh=Shader.Find("Universal Render Pipeline/Lit"); if(!sh)sh=Shader.Find("Standard"); Material pm=new Material(sh); pm.color=effectColor; pm.EnableKeyword("_EMISSION"); pm.SetColor("_EmissionColor",effectColor*.8f); pr.sharedMaterial=pm; }
            SphereCollider pc=projectile.GetComponent<SphereCollider>(); pc.isTrigger=true;
            Rigidbody rb=projectile.AddComponent<Rigidbody>(); rb.useGravity=false; rb.isKinematic=true;
            BossAttackProjectile attack=projectile.AddComponent<BossAttackProjectile>(); attack.target=target; attack.damage=attackDamage*damageScale*(Phase==3?1.25f:1f); attack.speed=10f+Phase*2f; attack.lifeSeconds=4f;
            ProceduralCombatVFX.Burst(projectile.transform.position,effectColor,.55f);
            return;
        }
        ProceduralCombatVFX.Burst(center, effectColor, radius * .45f);
        Collider[] hits = Physics.OverlapSphere(center, radius, playerMask, QueryTriggerInteraction.Ignore);
        HashSet<PlayerCombatHealth> damaged = new HashSet<PlayerCombatHealth>();
        foreach (Collider c in hits)
        {
            PlayerCombatHealth health = c.GetComponentInParent<PlayerCombatHealth>();
            if (health && damaged.Add(health)) health.TakeDamage(attackDamage * damageScale * (Phase == 3 ? 1.25f : 1f), transform.position);
        }
    }

    void ThrowNearbyVehicle()
    {
        AmbientTrafficVehicle[] vehicles=FindObjectsOfType<AmbientTrafficVehicle>();
        AmbientTrafficVehicle nearest=null;float best=14f;
        foreach(AmbientTrafficVehicle vehicle in vehicles)
        {
            if(!vehicle || vehicle.IsThrown || vehicle.IsBurning)continue;
            float d=Vector3.Distance(transform.position,vehicle.transform.position);
            if(d<best){best=d;nearest=vehicle;}
        }
        if(nearest)
        {
            Vector3 direction=target ? (target.position-nearest.transform.position) : transform.forward;
            nearest.TryBossThrow(direction,Random.Range(13f,18f));
        }
    }

    bool IsRangedType()
    {
        switch(bossType)
        {
            case SpiderBossType.GreenGoblin: case SpiderBossType.Hobgoblin: case SpiderBossType.Electro:
            case SpiderBossType.Mysterio: case SpiderBossType.Vulture: case SpiderBossType.Shocker:
            case SpiderBossType.Sandman: case SpiderBossType.HydroMan: case SpiderBossType.MoltenMan:
            case SpiderBossType.Beetle: case SpiderBossType.Swarm: case SpiderBossType.TheSpot:
            case SpiderBossType.Morbius: case SpiderBossType.JackOLantern: case SpiderBossType.Overdrive:
                return true;
            default: return false;
        }
    }

    Color BossColor()
    {
        switch (bossType)
        {
            case SpiderBossType.Electro: case SpiderBossType.Shocker: return Color.cyan;
            case SpiderBossType.Venom: case SpiderBossType.Carnage: return new Color(.2f,1f,.35f);
            case SpiderBossType.Mysterio: case SpiderBossType.TheSpot: return new Color(.25f,.85f,1f);
            case SpiderBossType.GreenGoblin: case SpiderBossType.Hobgoblin: case SpiderBossType.JackOLantern: return new Color(.55f,1f,.2f);
            case SpiderBossType.Sandman: return new Color(.75f,.58f,.32f);
            case SpiderBossType.HydroMan: return new Color(.1f,.55f,1f);
            case SpiderBossType.MoltenMan: return new Color(1f,.25f,.04f);
            case SpiderBossType.MisterNegative: return new Color(.75f,.3f,1f);
            default: return new Color(1f,.55f,.18f);
        }
    }

    public void ConfigureEncounter(float health, float damage, float cooldown, float windup, float dodge, float dodgeRange)
    {
        maxHealth = Mathf.Max(1f, health);
        CurrentHealth = maxHealth;
        attackDamage = Mathf.Max(1f, damage);
        attackCooldown = Mathf.Max(.6f, cooldown);
        attackWindup = Mathf.Max(.25f, windup);
        dodgeChance = Mathf.Clamp01(dodge);
        dodgeDistance = Mathf.Max(.5f, dodgeRange);
        Phase = 1;
        Defeated = false;
        attacking = false;
    }

    public void TakeDamage(float amount)
    {
        if (Defeated || amount <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount); onDamaged?.Invoke();
        Vector3 hitPoint = transform.position + Vector3.up * 1.35f;
        ProceduralCombatVFX.Burst(hitPoint, new Color(1f,.72f,.38f), Mathf.Clamp(.35f + amount / 90f, .35f, .9f));
        if (body && !body.isKinematic)
        {
            float recoil = Mathf.Clamp(amount * .035f, .4f, 2.2f);
            body.AddForce((Vector3.up * .35f - transform.forward * .25f) * recoil, ForceMode.Impulse);
        }
        if (animator) animator.SetTrigger("Hit"); if(proceduralAnimator)proceduralAnimator.PlayHit();
        float ratio = Health01;
        int newPhase = ratio <= phaseThreeAt ? 3 : ratio <= phaseTwoAt ? 2 : 1;
        if (newPhase > Phase) { Phase = newPhase; onPhaseChanged?.Invoke(); }
        if (CurrentHealth <= 0) { Defeated = true; if(dialogueCue)dialogueCue.PlayDefeat(); if (agent && agent.enabled) agent.isStopped = true; if (animator) animator.SetTrigger("Defeat"); onDefeated?.Invoke(); }
    }

    void OnDrawGizmosSelected() { Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, GetPreferredRange()); }
}
