using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Basic first-person web anchor + pendulum swing prototype.
/// Assign XR controller transforms and Input Action References in the Inspector.
/// Building colliders must be on the WebAnchor layer.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class WebSwingController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody playerBody;
    public Transform head;
    public Transform leftController;
    public Transform rightController;
    public LineRenderer leftLine;
    public LineRenderer rightLine;

    [Header("Input Actions")]
    public InputActionReference leftFire;   // trigger
    public InputActionReference rightFire;  // trigger
    public InputActionReference leftHold;   // grip
    public InputActionReference rightHold;  // grip

    [Header("Swing Tuning")]
    public LayerMask webAnchorMask;
    public float maxWebDistance = 55f;
    public float launchBoost = 2.2f;
    public float reelSpeed = 5f;
    public float releaseBoost = 1.08f;
    public float assistDamping = 0.12f;

    private Vector3 leftAnchor, rightAnchor;
    private bool leftAttached, rightAttached;

    void Awake()
    {
        // Add the shadow-braided visual to the actual gameplay tethers.
        AttachShadowWeb(leftLine);
        AttachShadowWeb(rightLine);
    }

    static void AttachShadowWeb(LineRenderer line)
    {
        if (line && !line.GetComponent<BraidedWebRenderer>())
            line.gameObject.AddComponent<BraidedWebRenderer>();
    }

    void OnEnable()
    {
        Enable(leftFire); Enable(rightFire); Enable(leftHold); Enable(rightHold);
    }

    void OnDisable()
    {
        Disable(leftFire); Disable(rightFire); Disable(leftHold); Disable(rightHold);
    }

    void Update()
    {
        HandleWeb(true, leftController, leftFire, leftHold, ref leftAttached, ref leftAnchor, leftLine);
        HandleWeb(false, rightController, rightFire, rightHold, ref rightAttached, ref rightAnchor, rightLine);
        DrawLines();
    }

    void FixedUpdate()
    {
        if (playerBody == null) return;
        if (head == null) return;
        if (leftAttached) ApplySwing(leftAnchor);
        if (rightAttached) ApplySwing(rightAnchor);
        if (leftAttached && rightAttached)
        {
            Vector3 midpoint = (leftAnchor + rightAnchor) * 0.5f;
            Vector3 toward = (midpoint - head.position).normalized;
            playerBody.AddForce(toward * 1.8f, ForceMode.Acceleration);
        }
    }

    void HandleWeb(bool isLeft, Transform controller, InputActionReference fire,
        InputActionReference hold, ref bool attached, ref Vector3 anchor, LineRenderer line)
    {
        if (controller == null || fire == null || hold == null) return;

        if (playerBody == null) return;

        if (fire.action.WasPressedThisFrame() && !attached)
        {
            if (Physics.Raycast(controller.position, controller.forward, out RaycastHit hit,
                maxWebDistance, webAnchorMask, QueryTriggerInteraction.Ignore))
            {
                anchor = hit.point;
                attached = true;
                playerBody.AddForce(controller.forward * launchBoost, ForceMode.VelocityChange);
            }
        }

        // Grip is the physical tether hold: releasing it detaches immediately.
        if (attached && !hold.action.IsPressed())
        {
            attached = false;
            playerBody.velocity *= releaseBoost;
        }

        if (attached && hold.action.IsPressed())
        {
            float distance = Vector3.Distance(head.position, anchor);
            if (distance > 4f)
                playerBody.AddForce((anchor - head.position).normalized * reelSpeed * Time.fixedDeltaTime,
                    ForceMode.VelocityChange);
        }

        if (line != null) line.enabled = attached;
    }

    void ApplySwing(Vector3 anchor)
    {
        Vector3 rope = head.position - anchor;
        float distance = rope.magnitude;
        if (distance < 0.01f) return;

        // Remove only outward radial velocity to approximate a taut rope while retaining tangential motion.
        Vector3 radial = rope / distance;
        float outward = Vector3.Dot(playerBody.velocity, radial);
        if (outward > 0f)
            playerBody.velocity -= radial * outward * (1f - assistDamping);
    }

    void DrawLines()
    {
        Draw(leftLine, leftController, leftAttached, leftAnchor);
        Draw(rightLine, rightController, rightAttached, rightAnchor);
    }

    void Draw(LineRenderer line, Transform controller, bool attached, Vector3 anchor)
    {
        if (line == null || controller == null) return;
        line.enabled = attached;
        if (!attached) return;
        line.positionCount = 2;
        line.SetPosition(0, controller.position);
        line.SetPosition(1, anchor);
    }

    static void Enable(InputActionReference a) { if (a != null) a.action.Enable(); }
    static void Disable(InputActionReference a) { if (a != null) a.action.Disable(); }
}
