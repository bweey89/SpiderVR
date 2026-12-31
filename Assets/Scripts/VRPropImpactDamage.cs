using UnityEngine;

/// <summary>Thrown street props damage bosses on sufficiently hard impacts and emit a lightweight hit burst.</summary>
[RequireComponent(typeof(Rigidbody))]
public class VRPropImpactDamage : MonoBehaviour
{
    public float minimumImpactSpeed=3f,damagePerSpeed=4.5f,maximumDamage=85f,cooldown=.35f;
    float nextHit;
    void OnCollisionEnter(Collision collision)
    {
        if(Time.time<nextHit||collision==null)return;
        float speed=collision.relativeVelocity.magnitude;if(speed<minimumImpactSpeed)return;
        BossCombatant boss=collision.collider.GetComponentInParent<BossCombatant>();
        if(boss){float damage=Mathf.Clamp((speed-minimumImpactSpeed)*damagePerSpeed,5f,maximumDamage);boss.TakeDamage(damage);Vector3 point=collision.contactCount>0?collision.GetContact(0).point:transform.position;ProceduralCombatVFX.Burst(point,new Color(1f,.75f,.35f),1.1f);nextHit=Time.time+cooldown;}
    }
}
