using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Central XR action bridge. Assign actions from an Input Action Asset and the live controller transforms.</summary>
public class Quest2XRInputBootstrap : MonoBehaviour
{
    [Header("Controller transforms — assign from XR Origin")]
    public Transform leftController,rightController,head;
    [Header("OpenXR actions")]
    public InputActionReference leftTrigger,rightTrigger,leftGrip,rightGrip,leftPrimary,rightPrimary;
    [Header("Gameplay targets")]
    public WebSwingController webSwing;
    public VRPropInputBinder propBinder;
    public SpiderVRCombat combat;
    public bool enableActionsOnStart=true;
    void Awake()
    {
        if(!webSwing) webSwing=FindObjectOfType<WebSwingController>();
        if(!propBinder) propBinder=FindObjectOfType<VRPropInputBinder>();
        if(!combat) combat=FindObjectOfType<SpiderVRCombat>();
    }
    void Start() { ApplyBindings(); if(enableActionsOnStart) EnableAll(true); }
    public void ApplyBindings()
    {
        // Only overwrite references that were actually assigned here; keep the scene builder's values otherwise.
        if(webSwing) { if(leftController)webSwing.leftController=leftController; if(rightController)webSwing.rightController=rightController; if(head)webSwing.head=head; if(leftTrigger)webSwing.leftFire=leftTrigger; if(rightTrigger)webSwing.rightFire=rightTrigger; if(leftGrip)webSwing.leftHold=leftGrip; if(rightGrip)webSwing.rightHold=rightGrip; }
        if(propBinder) { if(leftController)propBinder.leftHand=leftController; if(rightController)propBinder.rightHand=rightController; if(leftGrip)propBinder.leftGrip=leftGrip; if(rightGrip)propBinder.rightGrip=rightGrip; propBinder.BindAll(); }
        if(combat) { if(leftController)combat.leftHand=leftController; if(rightController)combat.rightHand=rightController; if(head)combat.head=head; }
    }
    public void EnableAll(bool enabled)
    {
        Set(leftTrigger,enabled); Set(rightTrigger,enabled); Set(leftGrip,enabled); Set(rightGrip,enabled); Set(leftPrimary,enabled); Set(rightPrimary,enabled);
    }
    void OnDisable() { EnableAll(false); }
    static void Set(InputActionReference action,bool enabled) { if(action==null || action.action==null)return; if(enabled)action.action.Enable(); else action.action.Disable(); }
}
