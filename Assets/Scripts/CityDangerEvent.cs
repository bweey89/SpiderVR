using UnityEngine;

/// <summary>
/// A danger event that can put nearby pedestrians at risk and create a rescue objective.
/// Place on a trigger or call ActivateDanger from a mission event.
/// </summary>
public class CityDangerEvent : MonoBehaviour
{
    public float radius = 16f;
    public LayerMask pedestrianMask;
    public bool activateOnStart;
    public GameObject dangerMarker;
    public MissionObjective rescueObjective;

    bool active;

    void Start()
    {
        if (dangerMarker != null) dangerMarker.SetActive(false);
        if (activateOnStart) ActivateDanger();
    }

    public void ActivateDanger()
    {
        active = true;
        if (dangerMarker != null) dangerMarker.SetActive(true);
        Collider[] people = Physics.OverlapSphere(transform.position, radius,
            pedestrianMask, QueryTriggerInteraction.Collide);
        foreach (Collider c in people)
        {
            CityPedestrianNPC npc = c.GetComponentInParent<CityPedestrianNPC>();
            if (npc != null) npc.EnterDanger(transform.position);
        }
    }

    public void ResolveDanger()
    {
        active = false;
        if (dangerMarker != null) dangerMarker.SetActive(false);
    }

    public void RegisterRescue()
    {
        if (active && rescueObjective != null) rescueObjective.AddProgress(1);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
