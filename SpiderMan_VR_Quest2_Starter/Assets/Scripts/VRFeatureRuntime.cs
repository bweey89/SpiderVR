using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Controller-driven suit selection (Left controller Y / secondary button cycles unlocked suits).
/// Generated placeholder materials change first-person arm appearance until real suit art is assigned.
/// </summary>
public class VRSuitSelector : MonoBehaviour
{
    public PlayerProgression progression;
    public Renderer[] suitRenderers;
    public string selectedId = "classic";

    readonly List<string> available = new List<string>();
    int index;
    string message = "SUIT: Classic Red and Blue";
    Material classicMat, brandMat, symbioteMat;
    TextMesh statusText;

    void Start()
    {
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        classicMat = Make(new Color(0.72f, 0.04f, 0.06f), new Color(0.05f, 0.12f, 0.55f));
        brandMat = Make(new Color(0.85f, 0.08f, 0.12f), new Color(0.02f, 0.35f, 0.75f));
        symbioteMat = Make(new Color(0.03f, 0.03f, 0.04f), new Color(0.15f, 0.0f, 0.18f));
        Refresh();
        Select("classic");
        StartCoroutine(CollectRenderersDelayed());
        CreateHudLabel();
        if (progression != null)
            progression.OnProgressChanged += Refresh;
    }

    void OnDestroy()
    {
        if (progression != null)
            progression.OnProgressChanged -= Refresh;
    }

    IEnumerator CollectRenderersDelayed()
    {
        // FirstPersonArmsBuilder builds arms in its own Start; wait then gather renderers.
        yield return null;
        yield return new WaitForSeconds(0.15f);
        CollectRenderers();
        yield return new WaitForSeconds(0.5f);
        CollectRenderers();
    }

    void CreateHudLabel()
    {
        if (!Camera.main) return;
        var label = new GameObject("SuitSelectionStatus");
        label.transform.SetParent(Camera.main.transform, false);
        label.transform.localPosition = new Vector3(0f, -0.48f, 1.25f);
        statusText = label.AddComponent<TextMesh>();
        statusText.anchor = TextAnchor.MiddleCenter;
        statusText.alignment = TextAlignment.Center;
        statusText.fontSize = 36;
        statusText.characterSize = 0.004f;
        statusText.color = Color.white;
        statusText.text = message + "\nLEFT Y: CHANGE SUIT";
    }

    void CollectRenderers()
    {
        List<Renderer> found = new List<Renderer>();
        foreach (var arm in GetComponentsInChildren<Transform>(true))
        {
            if (arm.name.Contains("SpiderArm") || arm.name.Contains("Forearm") ||
                arm.name.Contains("Glove") || arm.name.Contains("Wrist"))
            {
                var r = arm.GetComponent<Renderer>();
                if (r) found.Add(r);
            }
        }
        if (found.Count == 0)
            found.AddRange(GetComponentsInChildren<Renderer>(true));
        suitRenderers = found.ToArray();
        ApplySelectedMaterial();
    }

    void ApplySelectedMaterial()
    {
        Material mat = selectedId == "symbiote" ? symbioteMat
            : (selectedId == "brand_new_day" ? brandMat : classicMat);
        if (suitRenderers == null) return;
        foreach (Renderer r in suitRenderers)
            if (r) r.material = mat;
    }

    Material Make(Color primary, Color secondary)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        var m = new Material(shader);
        m.color = primary;
        if (m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", secondary * 0.15f);
        }
        return m;
    }

    public void Refresh()
    {
        available.Clear();
        if (progression != null)
        {
            foreach (var s in progression.suits)
                if (s != null && s.unlocked && !available.Contains(s.id))
                    available.Add(s.id);
            if (progression.symbioteUnlocked && !available.Contains("symbiote"))
                available.Add("symbiote");
        }
        if (!available.Contains("classic"))
            available.Insert(0, "classic");
        index = Mathf.Clamp(available.IndexOf(selectedId), 0, Mathf.Max(0, available.Count - 1));
    }

    public void Cycle()
    {
        Refresh();
        if (available.Count == 0) return;
        index = (index + 1) % available.Count;
        Select(available[index]);
    }

    public bool Select(string id)
    {
        Refresh();
        if (!available.Contains(id))
        {
            message = "SUIT LOCKED";
            if (statusText) statusText.text = message;
            return false;
        }
        selectedId = id;
        index = available.IndexOf(id);
        CollectRenderers();
        ApplySelectedMaterial();
        message = "SUIT EQUIPPED: " + DisplayName(id);
        if (statusText) statusText.text = message + "\nLEFT Y: CHANGE SUIT";
        return true;
    }

    static string DisplayName(string id)
    {
        if (id == "symbiote") return "SYMBIOTE";
        if (id == "brand_new_day") return "BRAND NEW DAY";
        return "CLASSIC";
    }

    void OnGUI()
    {
        if (XRStatus.HeadsetActive)
            GUI.Label(new Rect(20, 20, 480, 32), message + "  (LEFT Y: CHANGE SUIT)");
    }
}

/// <summary>
/// Symbiote tendril burst: left thumbstick click after story unlock.
/// Damages nearby bosses, pushes rigidbodies, spawns a short visual burst.
/// </summary>
public class SymbioteVRAbility : MonoBehaviour
{
    public PlayerProgression progression;
    public float radius = 8f;
    public float cooldown = 4f;
    public float impulse = 12f;
    public float bossDamage = 40f;

    float readyAt;
    string status = "SYMBIOTE ABILITY LOCKED";
    TextMesh statusText;

    void Start()
    {
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        if (Camera.main)
        {
            var label = new GameObject("SymbioteAbilityStatus");
            label.transform.SetParent(Camera.main.transform, false);
            label.transform.localPosition = new Vector3(0f, -0.58f, 1.25f);
            statusText = label.AddComponent<TextMesh>();
            statusText.anchor = TextAnchor.MiddleCenter;
            statusText.alignment = TextAlignment.Center;
            statusText.fontSize = 30;
            statusText.characterSize = 0.0035f;
            statusText.color = new Color(0.8f, 0.95f, 1f);
            statusText.text = status;
        }
    }

    void Update()
    {
        if (progression != null && progression.symbioteUnlocked)
        {
            float remain = readyAt - Time.time;
            if (remain > 0f)
                status = "SYMBIOTE RECHARGING " + remain.ToString("0.0") + "s";
            else
                status = "SYMBIOTE READY — LEFT STICK CLICK";
            if (statusText) statusText.text = status;
        }
    }

    public bool Activate()
    {
        if (!progression || !progression.symbioteUnlocked)
        {
            status = "SYMBIOTE ABILITY LOCKED";
            if (statusText) statusText.text = status;
            return false;
        }
        if (Time.time < readyAt)
        {
            status = "SYMBIOTE RECHARGING";
            if (statusText) statusText.text = status;
            return false;
        }

        readyAt = Time.time + cooldown;
        status = "TENDRIL BURST!";
        if (statusText) statusText.text = status;

        Vector3 origin = transform.position + (transform.forward * 1.5f) + Vector3.up * 0.8f;
        SpawnBurstVfx(origin);

        Collider[] hits = Physics.OverlapSphere(origin, radius, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.transform.root == transform.root) continue;
            if (hit.GetComponentInParent<PlayerCombatHealth>()) continue;

            Rigidbody rb = hit.attachedRigidbody;
            if (rb)
            {
                Vector3 away = (hit.transform.position - origin).normalized;
                rb.AddForce(away * impulse + Vector3.up * 3.5f, ForceMode.Impulse);
            }

            BossCombatant boss = hit.GetComponentInParent<BossCombatant>();
            if (boss) boss.TakeDamage(bossDamage);
        }
        return true;
    }

    void SpawnBurstVfx(Vector3 origin)
    {
        for (int i = 0; i < 6; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "SymbioteTendrilBurst";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.position = origin + Random.insideUnitSphere * 0.4f;
            go.transform.localScale = Vector3.one * 0.2f;
            Shader shader = Shader.Find("Standard");
            if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
            var mat = new Material(shader);
            mat.color = new Color(0.05f, 0.02f, 0.08f, 0.85f);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.4f, 0.05f, 0.55f));
            go.GetComponent<Renderer>().material = mat;
            var pulse = go.AddComponent<SymbioteBurstPulse>();
            pulse.life = 0.55f + i * 0.04f;
            pulse.grow = 2.2f + i * 0.3f;
        }
    }

    void OnGUI()
    {
        if (XRStatus.HeadsetActive)
            GUI.Label(new Rect(20, 52, 480, 28), status + "  (LEFT STICK CLICK)");
    }
}

/// <summary>One-shot scale-up and fade for symbiote burst spheres.</summary>
public class SymbioteBurstPulse : MonoBehaviour
{
    public float life = 0.6f;
    public float grow = 3f;
    float t;
    Vector3 startScale;
    Renderer rend;

    void Start()
    {
        startScale = transform.localScale;
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        t += Time.deltaTime;
        float n = Mathf.Clamp01(t / life);
        transform.localScale = startScale * (1f + n * grow);
        if (rend && rend.material.HasProperty("_Color"))
        {
            Color c = rend.material.color;
            c.a = 1f - n;
            rend.material.color = c;
        }
        if (t >= life) Destroy(gameObject);
    }
}

/// <summary>
/// At zero health: lock movement, show a VR-visible defeat message, then restore health and respawn at checkpoint.
/// </summary>
public class PlayerDefeatHandler : MonoBehaviour
{
    public PlayerCombatHealth health;
    public Transform checkpoint;
    public float respawnDelay = 3f;

    bool respawning;
    float respawnAt;
    TextMesh defeatText;
    GameObject defeatRoot;

    void Awake()
    {
        if (!health) health = GetComponent<PlayerCombatHealth>();
    }

    void OnEnable()
    {
        if (health) health.onDefeated.AddListener(Defeated);
    }

    void OnDisable()
    {
        if (health) health.onDefeated.RemoveListener(Defeated);
    }

    void Defeated()
    {
        if (respawning) return;
        respawning = true;
        respawnAt = Time.time + respawnDelay;

        var xr = GetComponent<Quest2NativeXRDriver>();
        if (xr) xr.enabled = false;
        var desktop = GetComponent<PrototypePlayerController>();
        if (desktop) desktop.enabled = false;
        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        ShowDefeatMessage();
    }

    void ShowDefeatMessage()
    {
        if (defeatRoot) Destroy(defeatRoot);
        Camera cam = Camera.main;
        if (!cam) return;
        defeatRoot = new GameObject("DefeatHUD");
        defeatRoot.transform.SetParent(cam.transform, false);
        defeatRoot.transform.localPosition = new Vector3(0f, 0.05f, 1.4f);
        defeatText = defeatRoot.AddComponent<TextMesh>();
        defeatText.anchor = TextAnchor.MiddleCenter;
        defeatText.alignment = TextAlignment.Center;
        defeatText.fontSize = 48;
        defeatText.characterSize = 0.006f;
        defeatText.color = new Color(1f, 0.25f, 0.2f);
        defeatText.text = "YOU WERE DEFEATED\nRespawning...";
    }

    void Update()
    {
        if (!respawning) return;

        if (defeatText)
        {
            float remain = Mathf.Max(0f, respawnAt - Time.time);
            defeatText.text = "YOU WERE DEFEATED\nRespawning in " + remain.ToString("0.0") + "s";
        }

        if (Time.time < respawnAt) return;

        Vector3 pos = checkpoint ? checkpoint.position : Vector3.zero;
        Quaternion rot = checkpoint ? checkpoint.rotation : Quaternion.identity;
        transform.SetPositionAndRotation(pos, rot);

        var rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = true;
        var xr = GetComponent<Quest2NativeXRDriver>();
        if (xr) xr.enabled = true;
        var desktop = GetComponent<PrototypePlayerController>();
        if (desktop) desktop.enabled = true;

        if (health) health.ResetHealth();
        respawning = false;
        if (defeatRoot) Destroy(defeatRoot);
        defeatRoot = null;
        defeatText = null;
    }

    void OnGUI()
    {
        if (respawning)
            GUI.Box(new Rect(Screen.width * 0.5f - 150, Screen.height * 0.5f - 55, 300, 110), "YOU WERE DEFEATED\nRespawning...");
    }
}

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
        SpawnActivity("SIDE MISSION: Emergency Supply Drop",
            player.position + player.right * 15f + player.forward * 18f, 100, new Color(1f, 0.65f, 0.08f));
        SpawnActivity("CIVILIAN RESCUE",
            player.position - player.right * 16f + player.forward * 22f, 75, new Color(0.2f, 1f, 0.3f));
        SpawnActivity("CIVILIAN RESCUE — ALLEY",
            player.position + player.forward * 40f + player.right * -8f, 90, new Color(0.15f, 0.9f, 0.35f));
        SpawnActivity("SIDE MISSION: Power Relay",
            player.position + player.forward * -25f + player.right * 20f, 120, new Color(1f, 0.45f, 0.1f));
    }

    void SpawnTokens()
    {
        for (int i = 0; i < tokenCount; i++)
        {
            Vector3 p = player.position
                + player.right * ((i % 4) - 1.5f) * 12f
                + player.forward * (12f + (i % 3) * 5f);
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
            civilian.transform.localPosition = Vector3.up * 1.0f;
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
        beam.transform.localPosition = Vector3.up * 5f;
        beam.transform.localScale = new Vector3(0.08f, 5f, 0.08f);
        beam.GetComponent<Collider>().enabled = false;
        beam.GetComponent<Renderer>().material = mat;
    }
}

public class CityActivityTrigger : MonoBehaviour
{
    public PlayerProgression progression;
    public int xpReward = 100;
    public string activityName;
    public bool civilianRescue;
    bool complete;

    void OnTriggerEnter(Collider other)
    {
        if (complete) return;
        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<CharacterController>() != null
            || other.GetComponentInParent<Quest2NativeXRDriver>() != null;
        if (!isPlayer) return;

        complete = true;
        if (progression) progression.AddExperience(xpReward);
        if (civilianRescue) CityRescueRegistry.RegisterRescue();
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
        gameObject.SetActive(false);
        Debug.Log(activityName + " complete. +" + xpReward + " XP");
    }
}

/// <summary>Walk-up Boss Arena gate. Right controller Y near the beacon loads the target scene.</summary>
public class BossArenaPortal : MonoBehaviour
{
    public Transform player;
    public float interactionRange = 4f;
    public string targetScene = "BossArena";
    public bool isExit;

    public bool CanEnter => player && Vector3.Distance(player.position, transform.position) <= interactionRange;

    public void Enter()
    {
        if (!CanEnter) return;
        SceneManager.LoadScene(string.IsNullOrEmpty(targetScene) ? "BossArena" : targetScene);
    }
}
