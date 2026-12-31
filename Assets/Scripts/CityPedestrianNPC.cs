using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

/// <summary>
/// Lightweight pedestrian NPC. Assign a NavMeshAgent and waypoint transforms.
/// Can panic when a nearby danger trigger calls EnterDanger, then become safe when rescued.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class CityPedestrianNPC : MonoBehaviour
{
    public Transform[] patrolPoints;
    public float waitAtPoint = 1.5f;
    public float dangerRadius = 12f;
    public float fleeDistance = 18f;
    public float panicDuration = 12f;
    public GameObject dangerIcon;
    public Animator animator;
    public UnityEvent onRescued;

    NavMeshAgent agent;
    int nextPoint;
    float waitUntil;
    float panicUntil;
    bool inDanger;
    bool rescued;

    public bool IsInDanger => inDanger && !rescued;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (dangerIcon != null) dangerIcon.SetActive(false);
    }

    void Start()
    {
        GoToNextPoint();
    }

    void Update()
    {
        if (rescued) return;

        if (inDanger)
        {
            if (Time.time >= panicUntil)
            {
                inDanger = false;
                if (dangerIcon != null) dangerIcon.SetActive(false);
                GoToNextPoint();
            }
            UpdateAnimation(true);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f &&
            Time.time >= waitUntil)
        {
            waitUntil = Time.time + waitAtPoint;
            GoToNextPoint();
        }
        UpdateAnimation(false);
    }

    public void EnterDanger(Vector3 threatPosition)
    {
        if (rescued) return;
        inDanger = true;
        panicUntil = Time.time + panicDuration;
        if (dangerIcon != null) dangerIcon.SetActive(true);

        Vector3 away = (transform.position - threatPosition);
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = transform.forward;
        Vector3 target = transform.position + away.normalized * fleeDistance;
        if (NavMesh.SamplePosition(target, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        UpdateAnimation(true);
    }

    public void Rescue()
    {
        if (rescued) return;
        rescued = true;
        inDanger = false;
        agent.ResetPath();
        if (dangerIcon != null) dangerIcon.SetActive(false);
        UpdateAnimation(false);
        CityRescueRegistry.RegisterRescue();
        onRescued?.Invoke();
    }

    void GoToNextPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0 || agent == null) return;
        Transform point = patrolPoints[nextPoint % patrolPoints.Length];
        nextPoint++;
        if (point != null) agent.SetDestination(point.position);
    }

    void UpdateAnimation(bool panic)
    {
        if (animator == null) return;
        animator.SetBool("IsRunning", panic || (agent != null && agent.velocity.magnitude > 0.25f));
        animator.SetBool("IsPanicking", panic);
    }
}
