using UnityEngine;

/// <summary>
/// Optional aerial stunt controller. Flick/click the right thumbstick while airborne:
/// up=front flip, down=back flip, left/right=side flips. Comfort mode keeps the horizon stable
/// and animates the visible first-person arms while adding a small stunt impulse.
/// Disable comfortMode for a full 360-degree XR-origin rotation (may cause motion sickness).
/// </summary>
public class AerialTrickController : MonoBehaviour
{
    [Header("Rig")]
    public CharacterController motor;
    public Transform head, leftHand, rightHand;
    [Header("Comfort")]
    public bool comfortMode = true;
    [Range(180,720)] public float rotationDegrees = 360f;
    public float trickDuration = 0.85f;
    public float cooldown = 0.35f;
    public float forwardBoost = 1.8f;
    public float upwardBoost = 0.35f;
    [Header("Input")]
    [Range(.2f,.95f)] public float stickThreshold = .65f;
    public bool requireStickClick = true;
    public bool allowGroundedTricks = true;\n    public bool allowGroundedTricks = true;
    float startedAt=-10f, nextAllowed;
    Vector3 trickAxis;
    Quaternion leftStart,rightStart;
    bool active;
    public string CurrentTrick { get; private set; } = "";
    public bool IsTricking => active;

    void Awake(){ if(!motor)motor=GetComponent<CharacterController>(); }
    public void TryStart(Vector2 stick,bool click)
    {
        if(Time.time<nextAllowed || (requireStickClick&&!click) || (motor && motor.isGrounded && !allowGroundedTricks))return;
        if(stick.sqrMagnitude<stickThreshold*stickThreshold)return;
        if(Mathf.Abs(stick.y)>=Mathf.Abs(stick.x))
        {
            CurrentTrick=stick.y>0?"Front Flip":"Back Flip";
            trickAxis=transform.right*(stick.y>0?1f:-1f);
        }
        else
        {
            CurrentTrick=stick.x>0?"Right Side Flip":"Left Side Flip";
            trickAxis=transform.forward*(stick.x>0?-1f:1f);
        }
        startedAt=Time.time;nextAllowed=Time.time+trickDuration+cooldown;active=true;
        if(leftHand)leftStart=leftHand.localRotation;
        if(rightHand)rightStart=rightHand.localRotation;
        var driver=GetComponent<Quest2NativeXRDriver>();
        bool grounded = motor && motor.isGrounded;
        if(driver && !grounded)driver.AddTrickImpulse((head?head.forward:transform.forward)*forwardBoost+Vector3.up*upwardBoost);
        else if(grounded && motor) motor.Move(Vector3.up * 0.08f);
    }
    void LateUpdate()
    {
        if(!active)return;
        float t=Mathf.Clamp01((Time.time-startedAt)/Mathf.Max(.1f,trickDuration));
        float angle=rotationDegrees*t;
        if(!comfortMode && head)
        {
            float previous=rotationDegrees*(Mathf.Clamp01((Time.time-Time.deltaTime-startedAt)/Mathf.Max(.1f,trickDuration)));
            transform.RotateAround(head.position,trickAxis,angle-previous);
        }
        float wave=Mathf.Sin(t*Mathf.PI);
        if(leftHand)leftHand.localRotation=leftStart*Quaternion.Euler(angle*.7f,0,angle*.22f)*Quaternion.Euler(-wave*28f,0,0);
        if(rightHand)rightHand.localRotation=rightStart*Quaternion.Euler(angle*.7f,0,-angle*.22f)*Quaternion.Euler(-wave*28f,0,0);
        if(t>=1f)
        {
            if(leftHand)leftHand.localRotation=leftStart;
            if(rightHand)rightHand.localRotation=rightStart;
            active=false;CurrentTrick="";
        }
    }
}
