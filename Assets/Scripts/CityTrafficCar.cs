using UnityEngine;

/// <summary>
/// Simple lane-following traffic car. Requires waypoint transforms and a trigger collider
/// around the vehicle to detect nearby pedestrian danger.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CityTrafficCar : MonoBehaviour
{
    public Transform[] route;
    public float speed = 9f;
    public float turnSpeed = 4f;
    public float waypointRadius = 3f;
    public float dangerRadius = 7f;
    public LayerMask pedestrianMask;
    public AudioSource hornAudio;
    public GameObject dangerLights;

    Rigidbody body;
    int targetIndex;
    bool stoppedForDanger;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        if (dangerLights != null) dangerLights.SetActive(false);
    }

    void FixedUpdate()
    {
        if (route == null || route.Length == 0) return;
        DetectPedestrians();

        if (stoppedForDanger) return;

        Transform target = route[targetIndex % route.Length];
        Vector3 delta = target.position - transform.position;
        delta.y = 0f;

        if (delta.magnitude <= waypointRadius)
        {
            targetIndex++;
            return;
        }

        Quaternion look = Quaternion.LookRotation(delta.normalized, Vector3.up);
        body.MoveRotation(Quaternion.Slerp(body.rotation, look, turnSpeed * Time.fixedDeltaTime));
        body.MovePosition(body.position + transform.forward * speed * Time.fixedDeltaTime);
    }

    void DetectPedestrians()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, dangerRadius,
            pedestrianMask, QueryTriggerInteraction.Collide);
        stoppedForDanger = nearby.Length > 0;
        if (dangerLights != null) dangerLights.SetActive(stoppedForDanger);
        if (stoppedForDanger && hornAudio != null && !hornAudio.isPlaying) hornAudio.Play();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, dangerRadius);
    }
}
