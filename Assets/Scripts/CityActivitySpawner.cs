using UnityEngine;

/// <summary>
/// Spawns city collectibles, side missions, and civilian rescues at runtime
/// so generated scenes always contain discoverable activities.
/// </summary>
public class CityActivitySpawner : MonoBehaviour
{
    public Transform player;
    public PlayerProgression progression;
    public int tokenCount = 8;

    void Start()
    {
        if (!player)
        {
            var p = GameObject.FindWithTag("Player");
            if (p) player = p.transform;
        }
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        if (!player) return;
        SpawnTokens();
        SpawnActivity("SIDE MISSION: Emergency Supply Drop", new Vector3(28f, 0f, 27.5f), 100, new Color(1f, 0.65f, 0.08f));
        SpawnActivity("CIVILIAN RESCUE", new Vector3(-28f, 0f, 27.5f), 75, new Color(0.2f, 1f, 0.3f));
        SpawnActivity("CIVILIAN RESCUE — ALLEY", new Vector3(0f, 0f, 48f), 90, new Color(0.15f, 0.9f, 0.35f));
        SpawnActivity("SIDE MISSION: Power Relay", new Vector3(20f, 0f, -27.5f), 120, new Color(1f, 0.45f, 0.1f));
    }

    static readonly Vector3[] TokenSpots =
    {
        new Vector3(-3, 0, 16), new Vector3(3, 0, 36), new Vector3(-18, 0, -27.5f), new Vector3(36, 0, -27.5f),
        new Vector3(45, 0, 27.5f), new Vector3(-45, 0, 27.5f), new Vector3(0, 0, -45), new Vector3(55, 0, 0)
    };

    void SpawnTokens()
    {
        for (int i = 0; i < tokenCount; i++)
        {
            Vector3 p = TokenSpots[i % TokenSpots.Length];
            p.y = 0.8f;
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = "Spider-Token-" + (i + 1);
            g.transform.position = p;
            g.transform.localScale = Vector3.one * 0.55f;
            var c = g.GetComponent<SphereCollider>();
            c.isTrigger = true;
            var rb = g.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var col = g.AddComponent<Collectible>();
            col.collectibleId = "city_token_" + i;
            col.progression = progression;
            col.experienceReward = 30;
            Shader shader = Shader.Find("Standard");
            if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
            var r = g.GetComponent<Renderer>();
            r.material = new Material(shader);
            r.material.color = new Color(0.1f, 0.85f, 1f);
            r.material.EnableKeyword("_EMISSION");
            r.material.SetColor("_EmissionColor", new Color(0.1f, 0.6f, 0.9f));
        }
    }

    void SpawnActivity(string title, Vector3 pos, int xp, Color color)
    {
        pos.y = 0.05f;
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        g.name = title;
        g.transform.position = pos;
        g.transform.localScale = new Vector3(1.8f, 0.15f, 1.8f);
        var col = g.GetComponent<Collider>();
        col.isTrigger = true;
        var rb = g.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        var a = g.AddComponent<CityActivityTrigger>();
        a.progression = progression;
        a.xpReward = xp;
        a.activityName = title;
        a.civilianRescue = title.Contains("CIVILIAN RESCUE");
        if (a.civilianRescue)
        {
            var civilian = new GameObject("Civilian_To_Rescue");
            civilian.transform.SetParent(g.transform, false);
            civilian.transform.localScale = new Vector3(1f / 1.8f, 1f / 0.15f, 1f / 1.8f); // undo pad scale
            civilian.transform.localPosition = Vector3.zero;
            Shader shader = Shader.Find("Standard");
            if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
            var body = new Material(shader);
            body.color = new Color(0.25f, 0.55f, 0.85f);
            var accent = new Material(shader);
            accent.color = new Color(0.9f, 0.68f, 0.48f);
            var placeholder = civilian.AddComponent<CharacterPlaceholderBuilder>();
            placeholder.bodyMaterial = body;
            placeholder.accentMaterial = accent;
            placeholder.buildOnStart = true;
        }
        Shader sh = Shader.Find("Standard");
        if (!sh) sh = Shader.Find("Universal Render Pipeline/Lit");
        var mat = new Material(sh);
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color);
        g.GetComponent<Renderer>().material = mat;
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "ActivityMarker";
        beam.transform.SetParent(g.transform, false);
        beam.transform.localPosition = Vector3.up * (5f / 0.15f); // pad is 0.15 tall
        beam.transform.localScale = new Vector3(0.08f, 5f / 0.15f, 0.08f);
        beam.GetComponent<Collider>().enabled = false;
        beam.GetComponent<Renderer>().material = mat;
    }
}
