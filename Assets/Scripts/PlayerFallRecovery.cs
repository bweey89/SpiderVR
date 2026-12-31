using UnityEngine;

/// <summary>Returns the XR player rig to a safe checkpoint if the player falls below the city.</summary>
public class PlayerFallRecovery : MonoBehaviour
{
    public Transform rigRoot;
    public Transform head;
    public Transform checkpoint;
    public float fallHeight = -25f;
    public float resetDelay = 0.5f;
    float resetAt = -1f;

    void Update()
    {
        if (head == null || rigRoot == null || checkpoint == null) return;
        if (head.position.y < fallHeight && resetAt < 0f) resetAt = Time.time + resetDelay;
        if (resetAt >= 0f && Time.time >= resetAt)
        {
            // A CharacterController overrides transform teleports while enabled.
            var motor = rigRoot.GetComponent<CharacterController>();
            bool wasEnabled = motor && motor.enabled;
            if (wasEnabled) motor.enabled = false;
            var driver = rigRoot.GetComponent<Quest2NativeXRDriver>();
            if (driver) driver.ResetMotion();
            rigRoot.position = checkpoint.position;
            rigRoot.rotation = checkpoint.rotation;
            Rigidbody body = rigRoot.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            if (wasEnabled) motor.enabled = true;
            resetAt = -1f;
        }
    }
}
