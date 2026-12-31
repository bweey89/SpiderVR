using UnityEngine;

/// <summary>Lightweight bone-driven walk/idle motion for Humanoid models without animation clips.</summary>
public sealed class HumanoidMotionDriver : MonoBehaviour
{
    public float walkCycleSpeed = 7.2f;
    public float strideDegrees = 28f;
    public float idleBreath = .018f;
    public float turnLean = 4f;
    Animator animator;
    Transform hips, spine, chest, head, leftUpperArm, rightUpperArm, leftUpperLeg, rightUpperLeg;
    Quaternion hipsBase, spineBase, chestBase, headBase, leftArmBase, rightArmBase, leftLegBase, rightLegBase;\n    Vector3 hipsBasePosition;
    Vector3 lastPosition;
    float phase, smoothedSpeed;
    void Awake()
    {
        animator=GetComponent<Animator>();
        if(!animator) animator=GetComponentInChildren<Animator>();
        if(!animator || !animator.isHuman) { enabled=false; return; }
        hips=animator.GetBoneTransform(HumanBodyBones.Hips);
        spine=animator.GetBoneTransform(HumanBodyBones.Spine);
        chest=animator.GetBoneTransform(HumanBodyBones.Chest);
        if(!chest) chest=animator.GetBoneTransform(HumanBodyBones.UpperChest);
        head=animator.GetBoneTransform(HumanBodyBones.Head);
        leftUpperArm=animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        rightUpperArm=animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        leftUpperLeg=animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
        rightUpperLeg=animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
        hipsBase=Base(hips); hipsBasePosition=hips?hips.localPosition:Vector3.zero; spineBase=Base(spine); chestBase=Base(chest); headBase=Base(head);
        leftArmBase=Base(leftUpperArm); rightArmBase=Base(rightUpperArm);
        leftLegBase=Base(leftUpperLeg); rightLegBase=Base(rightUpperLeg);
        lastPosition=transform.position;
    }
    void LateUpdate()
    {
        Vector3 delta=transform.position-lastPosition; lastPosition=transform.position;
        delta.y=0;
        float speed=delta.magnitude/Mathf.Max(Time.deltaTime,.0001f);
        smoothedSpeed=Mathf.Lerp(smoothedSpeed,speed,1f-Mathf.Exp(-8f*Time.deltaTime));
        float amount=Mathf.Clamp01(smoothedSpeed/1.8f);
        phase+=Time.deltaTime*(walkCycleSpeed*Mathf.Lerp(.55f,1.35f,Mathf.Clamp01(smoothedSpeed/3.5f)));
        float swing=Mathf.Sin(phase)*strideDegrees*amount;
        float opposite=-swing;
        SetRotation(leftUpperArm,leftArmBase,Quaternion.Euler(swing*.72f,0,0));
        SetRotation(rightUpperArm,rightArmBase,Quaternion.Euler(opposite*.72f,0,0));
        SetRotation(leftUpperLeg,leftLegBase,Quaternion.Euler(opposite,0,0));
        SetRotation(rightUpperLeg,rightLegBase,Quaternion.Euler(swing,0,0));
        float breath=Mathf.Sin(Time.time*2.1f)*idleBreath;
        SetRotation(spine,spineBase,Quaternion.Euler(-amount*2f+breath*35f,0,0));
        SetRotation(chest,chestBase,Quaternion.Euler(amount*2f,0,Mathf.Clamp(delta.x*turnLean,-turnLean,turnLean)));
        SetRotation(head,headBase,Quaternion.Euler(-amount*1.5f,0,0));
        if(hips) hips.localPosition = hipsBasePosition + Vector3.up*(Mathf.Abs(Mathf.Sin(phase))*idleBreath*amount);
    }
    static Quaternion Base(Transform t){return t?t.localRotation:Quaternion.identity;}
    static void SetRotation(Transform t,Quaternion baseline,Quaternion offset){if(t)t.localRotation=baseline*offset;}
}
