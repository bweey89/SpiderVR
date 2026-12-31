using UnityEngine;

/// <summary>Simple procedural wrist/forearm motion for prototype web and idle poses.</summary>
public class ProceduralArmMotion : MonoBehaviour
{
    public Transform arm;
    public float idleBob=1.2f;
    public float webKick=22f;
    public float returnSpeed=12f;
    public bool firing;
    Quaternion rest;
    float kick;
    void Start(){ if(arm!=null) rest=arm.localRotation; }
    public void WebFire(){ kick=1f; }
    void LateUpdate()
    {
        if(arm==null)return;
        kick=Mathf.MoveTowards(kick,0,returnSpeed*Time.deltaTime);
        float bob=Mathf.Sin(Time.time*idleBob)*1.2f;
        Quaternion target=rest*Quaternion.Euler(-bob-kick*webKick,0,kick*webKick*.35f);
        arm.localRotation=Quaternion.Slerp(arm.localRotation,target,18f*Time.deltaTime);
    }
}
