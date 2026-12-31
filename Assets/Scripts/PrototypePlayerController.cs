using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Keyboard/mouse fallback for Editor playtesting before XR hardware is configured.</summary>
[RequireComponent(typeof(CharacterController))]
public class PrototypePlayerController : MonoBehaviour
{
    public Transform view;
    public float moveSpeed=5.5f, sprintSpeed=8f, lookSensitivity=.12f, jumpHeight=1.25f, gravity=-22f;
    CharacterController controller; float pitch, verticalVelocity; SpiderVRCombat combat; Transform leftHand,rightHand;
    void Awake()
    {
        controller=GetComponent<CharacterController>();
        if(!view){var cam=GetComponentInChildren<Camera>();if(!cam){var go=new GameObject("PrototypeCamera");go.transform.SetParent(transform);go.transform.localPosition=new Vector3(0,1.62f,0);cam=go.AddComponent<Camera>();}view=cam.transform;}
        combat=GetComponent<SpiderVRCombat>();if(!combat)combat=gameObject.AddComponent<SpiderVRCombat>();
        leftHand=new GameObject("DesktopLeftHand").transform;leftHand.SetParent(view,false);leftHand.localPosition=new Vector3(-.25f,-.2f,.5f);
        rightHand=new GameObject("DesktopRightHand").transform;rightHand.SetParent(view,false);rightHand.localPosition=new Vector3(.25f,-.2f,.5f);
        combat.leftHand=leftHand;combat.rightHand=rightHand;combat.head=view;combat.enemyMask=~0;
    }
    void Start(){if(XRStatus.HeadsetActive){enabled=false;return;}Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
    void Update()
    {
        if(XRStatus.HeadsetActive){enabled=false;return;}
        if(Keyboard.current==null||Mouse.current==null)return;
        if(Keyboard.current.escapeKey.wasPressedThisFrame){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
        if(Mouse.current.leftButton.wasPressedThisFrame&&Cursor.lockState!=CursorLockMode.Locked){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
        if(Cursor.lockState==CursorLockMode.Locked){Vector2 look=Mouse.current.delta.ReadValue()*lookSensitivity;transform.Rotate(Vector3.up,look.x);pitch=Mathf.Clamp(pitch-look.y,-78f,78f);view.localRotation=Quaternion.Euler(pitch,0,0);}
        Vector2 input=Vector2.zero;if(Keyboard.current.wKey.isPressed)input.y++;if(Keyboard.current.sKey.isPressed)input.y--;if(Keyboard.current.dKey.isPressed)input.x++;if(Keyboard.current.aKey.isPressed)input.x--;input=Vector2.ClampMagnitude(input,1);
        Vector3 motion=(transform.right*input.x+transform.forward*input.y)*(Keyboard.current.leftShiftKey.isPressed?sprintSpeed:moveSpeed);
        if(controller.isGrounded&&verticalVelocity<0)verticalVelocity=-2f;if(controller.isGrounded&&Keyboard.current.spaceKey.wasPressedThisFrame)verticalVelocity=Mathf.Sqrt(jumpHeight*-2f*gravity);
        verticalVelocity+=gravity*Time.deltaTime;motion.y=verticalVelocity;controller.Move(motion*Time.deltaTime);
        if(Keyboard.current.fKey.wasPressedThisFrame)combat.Punch(rightHand);if(Keyboard.current.qKey.wasPressedThisFrame)combat.Punch(leftHand);
    }
}
