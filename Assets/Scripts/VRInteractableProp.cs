using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Hold both grip actions while aiming at a prop to grab it; release either grip to throw.</summary>
[RequireComponent(typeof(Rigidbody))]
public class VRInteractableProp : MonoBehaviour
{
    public InputActionReference leftGrip, rightGrip;
    public Transform leftHand, rightHand;
    public float grabDistance=1.35f;
    public float throwMultiplier=1.6f;
    public float maxThrowSpeed=13f;
    public bool requireBothGrips=true;
    Rigidbody body;
    bool held; bool nativeHeld;
    Vector3 previousPosition, handVelocity;

    void Awake(){ body=GetComponent<Rigidbody>(); }
    void OnEnable(){ if(leftGrip!=null)leftGrip.action.Enable(); if(rightGrip!=null)rightGrip.action.Enable(); }
    void OnDisable(){ if(leftGrip!=null)leftGrip.action.Disable(); if(rightGrip!=null)rightGrip.action.Disable(); }
    void Update()
    {
        if(nativeHeld)return;
        bool left=leftGrip!=null && leftGrip.action.IsPressed();
        bool right=rightGrip!=null && rightGrip.action.IsPressed();
        Transform hand=ClosestHand();
        bool inReach=hand!=null && Vector3.Distance(hand.position,transform.position)<=grabDistance;
        bool shouldHold=inReach && (requireBothGrips ? left&&right : left||right);
        if(shouldHold && !held) BeginHold();
        if(held)
        {
            if(!shouldHold){ Throw(); return; }
            if(hand!=null)
            {
                Vector3 target=hand.position+hand.forward*0.35f;
                handVelocity=(target-previousPosition)/Mathf.Max(Time.deltaTime,0.001f);
                transform.position=Vector3.Lerp(transform.position,target,20f*Time.deltaTime);
                previousPosition=transform.position;
            }
        }
    }
    Transform ClosestHand()
    {
        if(leftHand==null)return rightHand;
        if(rightHand==null)return leftHand;
        return Vector3.Distance(leftHand.position,transform.position)<Vector3.Distance(rightHand.position,transform.position)?leftHand:rightHand;
    }
    public void NativeBeginHold(){nativeHeld=true;held=true;body.isKinematic=true;previousPosition=transform.position;}
    public void NativeUpdateHold(Vector3 target){if(!nativeHeld)return;handVelocity=(target-previousPosition)/Mathf.Max(Time.deltaTime,.001f);transform.position=Vector3.Lerp(transform.position,target,22f*Time.deltaTime);previousPosition=transform.position;}
    public void NativeThrow(Vector3 velocity){if(!nativeHeld)return;nativeHeld=false;held=false;body.isKinematic=false;body.velocity=Vector3.ClampMagnitude(velocity*throwMultiplier,maxThrowSpeed);body.angularVelocity=Random.insideUnitSphere*5f;}
    void BeginHold(){ held=true; body.isKinematic=true; previousPosition=transform.position; }
    void Throw()
    {
        held=false; body.isKinematic=false;
        body.velocity=Vector3.ClampMagnitude(handVelocity*throwMultiplier,maxThrowSpeed);
        body.angularVelocity=Random.insideUnitSphere*5f;
    }
}
