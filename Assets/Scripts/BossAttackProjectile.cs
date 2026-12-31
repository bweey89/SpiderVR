using UnityEngine;

/// <summary>Simple homing signature projectile used by ranged boss archetypes.</summary>
public class BossAttackProjectile : MonoBehaviour
{
    public Transform target;
    public float speed = 12f;
    public float damage = 18f;
    public float lifeSeconds = 4f;
    float age;
    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifeSeconds) { Destroy(gameObject); return; }
        if (!target) { transform.position += transform.forward * speed * Time.deltaTime; return; }
        Vector3 delta = target.position + Vector3.up * .9f - transform.position;
        if (delta.sqrMagnitude > .001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),7f*Time.deltaTime);
            transform.position += transform.forward * speed * Time.deltaTime;
        }
        if (delta.magnitude < .65f) HitTarget();
    }
    void OnTriggerEnter(Collider other)
    {
        PlayerCombatHealth health=other.GetComponentInParent<PlayerCombatHealth>();
        if(health) { health.TakeDamage(damage,transform.position); Destroy(gameObject); }
    }
    void HitTarget()
    {
        PlayerCombatHealth health=target.GetComponentInParent<PlayerCombatHealth>();
        if(health) health.TakeDamage(damage,transform.position);
        Destroy(gameObject);
    }
}
