using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Assigns shared grip actions and controller transforms to spawned throwable props.</summary>
public class VRPropInputBinder : MonoBehaviour
{
    public InputActionReference leftGrip, rightGrip;
    public Transform leftHand, rightHand;
    public bool bindOnStart = true;
    void Start() { if (bindOnStart) BindAll(); }
    public void BindAll()
    {
        VRInteractableProp[] props = FindObjectsOfType<VRInteractableProp>(true);
        foreach (VRInteractableProp prop in props)
        {
            prop.leftGrip = leftGrip; prop.rightGrip = rightGrip;
            prop.leftHand = leftHand; prop.rightHand = rightHand;
            if (prop.isActiveAndEnabled) { if (leftGrip != null) leftGrip.action.Enable(); if (rightGrip != null) rightGrip.action.Enable(); }
        }
    }
}
