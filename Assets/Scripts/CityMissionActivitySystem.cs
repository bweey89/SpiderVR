using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Turns non-boss campaign entries into playable, visible city objectives.
/// Players complete a short chain of physical objectives by reaching each beacon.
/// </summary>
public class CityMissionActivitySystem : MonoBehaviour
{
    public Transform player;
    public StoryCampaignDirector campaign;
    public float objectiveRadius = 2.6f;
    public float spacing = 13f;
    public Material objectiveMaterial;
    readonly List<GameObject> spawned = new List<GameObject>();
    int nextObjective;
    string[] labels;
    string activityName = "CITY ACTIVITY";
    string missionId = "";
    bool listening;

    void Awake()
    {
        if (!campaign) campaign = FindObjectOfType<StoryCampaignDirector>();
        if (!player)
        {
            var rig = GameObject.Find("XR_Player_Rig");
            if (rig) player = rig.transform;
        }
    }

    void OnEnable() { }

    void OnDisable()
    {
        if (listening && campaign != null)
        {
            campaign.onMissionStarted.RemoveListener(OnMissionStarted);
            campaign.onMissionCompleted.RemoveListener(OnMissionCompleted);
        }
        listening = false;
    }

    void Start()
    {
        if (campaign == null) campaign = FindObjectOfType<StoryCampaignDirector>();
        // Subscribe in Start, after every scene object's Awake has initialized its events.
        if (campaign != null && campaign.onMissionStarted != null && campaign.onMissionCompleted != null)
        {
            campaign.onMissionStarted.AddListener(OnMissionStarted);
            campaign.onMissionCompleted.AddListener(OnMissionCompleted);
            listening = true;
        }
        if (campaign != null && campaign.MissionActive && campaign.CurrentMission != null)
            BuildObjectives(campaign.CurrentMission);
    }

    void OnMissionStarted(string message)
    {
        if (campaign != null && campaign.CurrentMission != null)
            BuildObjectives(campaign.CurrentMission);
    }

    void OnMissionCompleted(string message) { ClearObjectives(); }

    void BuildObjectives(StoryCampaignDirector.MissionEntry mission)
    {
        ClearObjectives();
        if (mission == null || mission.hasBoss) return;
        if (!player) player = GameObject.Find("XR_Player_Rig")?.transform;
        if (!player) return;

        string id = mission.id.ToLowerInvariant();
        missionId = id;
        if (id.Contains("train")) { activityName = "RUNAWAY TRAIN"; return; }
        if (id.Contains("stealth")) { activityName = "STEALTH INFILTRATION"; labels = new[] { "Reach the lookout post", "Avoid the marked patrol zone", "Disable the rooftop relay" }; }
        else if (id.Contains("chase") || id.Contains("convoy")) { activityName = "CITY CHASE"; labels = new[] { "Catch up to the vehicle", "Reach the next intercept point", "Secure the stolen cargo" }; }
        else if (id.Contains("rescue") || id.Contains("bridge") || id.Contains("prologue_1")) { activityName = "CIVILIAN RESCUE"; labels = new[] { "Reach the stranded civilian", "Move to the safe zone", "Check the final rescue point" }; }
        else if (id.Contains("photo") || id.Contains("science") || id.Contains("investigation") || id.Contains("setup") || id.Contains("evidence")) { activityName = "INVESTIGATION"; labels = new[] { "Search the first clue", "Follow the evidence", "Reach the final lead" }; }
        else { activityName = "NEIGHBORHOOD RESPONSE"; labels = new[] { "Reach the emergency", "Secure the nearby block", "Assist at the final location" }; }

        nextObjective = 0;
        Vector3 origin = mission.objectiveOffset;
        if (origin == Vector3.zero) origin = player.position + player.forward * 18f;
        Vector3 forward = (player.position - origin).sqrMagnitude > 1f ? (player.position - origin).normalized : Vector3.forward;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        for (int i = 0; i < labels.Length; i++)
        {
            Vector3 p = origin + forward * (i * spacing) + right * ((i % 2 == 0) ? 0f : 8f);
            CreateBeacon(p, i);
        }
    }

    void CreateBeacon(Vector3 position, int index)
    {
        GameObject root = new GameObject("MissionObjective_" + index);
        root.transform.position = position + Vector3.up * 1.2f;
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "ObjectiveBeacon";
        orb.transform.SetParent(root.transform, false);
        orb.transform.localScale = Vector3.one * 1.25f;
        var renderer = orb.GetComponent<Renderer>();
        if (objectiveMaterial) renderer.sharedMaterial = objectiveMaterial;
        else
        {
            var mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.05f, 0.75f, 1f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.02f, 0.45f, 0.9f));
            renderer.sharedMaterial = mat;
        }
        var col = orb.GetComponent<SphereCollider>();
        col.isTrigger = true;
        var relay = orb.AddComponent<CityMissionObjectiveTrigger>();
        relay.owner = this;
        relay.index = index;
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "ObjectiveBeam";
        beam.transform.SetParent(root.transform, false);
        beam.transform.localPosition = Vector3.down * 1.15f;
        beam.transform.localScale = new Vector3(0.08f, 1.2f, 0.08f);
        beam.GetComponent<Collider>().enabled = false;
        beam.GetComponent<Renderer>().sharedMaterial = renderer.sharedMaterial;
        MissionObjectiveSetPiece setPiece = root.AddComponent<MissionObjectiveSetPiece>();
        setPiece.objectiveIndex = index;
        setPiece.missionId = missionId;
        setPiece.missionType = activityName.Contains("RESCUE") ? "RESCUE" :
            activityName.Contains("INVESTIGATION") ? "INVESTIGATION" :
            activityName.Contains("STEALTH") ? "STEALTH" : "CHASE";
        setPiece.Build();
        spawned.Add(root);
    }

    public bool TryInteract()
    {
        if (labels == null || nextObjective >= labels.Length || nextObjective >= spawned.Count) return false;
        GameObject current = spawned[nextObjective];
        if (!current || !player || Vector3.Distance(player.position, current.transform.position) > objectiveRadius + 2f)
            return false;
        ReachObjective(nextObjective);
        return true;
    }

    public void ReachObjective(int index)
    {
        if (index != nextObjective || labels == null || index >= labels.Length) return;
        if (spawned[index]) spawned[index].SetActive(false);
        nextObjective++;
        if (nextObjective >= labels.Length)
        {
            if (campaign != null) campaign.CompleteCurrentMission();
            ClearObjectives();
        }
    }

    void ClearObjectives()
    {
        for (int i = 0; i < spawned.Count; i++) if (spawned[i]) Destroy(spawned[i]);
        spawned.Clear();
        labels = null;
        nextObjective = 0;
    }

    void OnGUI()
    {
        if (labels == null || labels.Length == 0 || nextObjective >= labels.Length) return;
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 18;
        style.alignment = TextAnchor.MiddleLeft;
        style.normal.textColor = Color.white;
        float distance = player && nextObjective < spawned.Count && spawned[nextObjective]
            ? Vector3.Distance(player.position, spawned[nextObjective].transform.position) : 0f;
        GUI.Box(new Rect(20, 155, 420, 88),
            activityName + "\n" + (nextObjective + 1) + "/" + labels.Length + "  " + labels[nextObjective] +
            "\n" + Mathf.CeilToInt(distance) + "m — reach the prop and press B to interact.", style);
    }
}

public class CityMissionObjectiveTrigger : MonoBehaviour
{
    public CityMissionActivitySystem owner;
    public int index;
    // Objectives are deliberately not auto-completed by walking through them.
    // The player must reach the physical set-piece and press the Quest interact button.
    void OnTriggerEnter(Collider other) { }
}
