using UnityEngine;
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
    readonly Dictionary<string, Material> suitMaterials = new Dictionary<string, Material>();
    TextMesh statusText;
    ProceduralSpiderSuitBuilder fullBodySuit;
    RiggedCharacterVisual riggedSuit;

    void Start()
    {
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        classicMat = Make(new Color(0.72f, 0.04f, 0.06f), new Color(0.05f, 0.12f, 0.55f));
        brandMat = Make(new Color(0.85f, 0.08f, 0.12f), new Color(0.02f, 0.35f, 0.75f));
        symbioteMat = Make(new Color(0.03f, 0.03f, 0.04f), new Color(0.15f, 0.0f, 0.18f));
        suitMaterials["classic"] = classicMat;
        suitMaterials["brand_new_day"] = brandMat;
        suitMaterials["symbiote"] = symbioteMat;
        suitMaterials["advanced"] = Make(new Color(.88f,.08f,.12f),new Color(.05f,.42f,.85f));
        suitMaterials["black"] = Make(new Color(.025f,.03f,.04f),new Color(.45f,.02f,.05f));
        suitMaterials["doomsday"] = Make(new Color(.12f,.16f,.2f),new Color(.8f,.72f,.25f));
        suitMaterials["iron_spider"] = Make(new Color(.55f,.06f,.08f),new Color(.95f,.58f,.08f));
        suitMaterials["future_foundation"] = Make(new Color(.9f,.92f,.96f),new Color(.05f,.1f,.2f));
        suitMaterials["spider_armor"] = Make(new Color(.2f,.24f,.3f),new Color(.12f,.65f,.9f));
        suitMaterials["stealth"] = Make(new Color(.025f,.04f,.08f),new Color(.08f,.7f,.72f));
        suitMaterials["scarlet_classic"] = Make(new Color(.65f,.025f,.06f),new Color(.18f,.16f,.18f));
        suitMaterials["scarlet_hood"] = Make(new Color(.65f,.025f,.06f),new Color(.12f,.12f,.14f));
        suitMaterials["2099"] = Make(new Color(.04f,.07f,.16f),new Color(.75f,.05f,.08f));
        suitMaterials["noir"] = Make(new Color(.025f,.03f,.04f),new Color(.55f,.55f,.6f));
        suitMaterials["velocity"] = Make(new Color(.08f,.12f,.2f),new Color(.05f,.75f,1f));
        fullBodySuit = GetComponent<ProceduralSpiderSuitBuilder>();
        riggedSuit = GetComponent<RiggedCharacterVisual>();
        Refresh();
        CreateHudLabel();
        Select(PlayerPrefs.GetString("SpiderVR_Suit", "classic"));
        StartCoroutine(CollectRenderersDelayed());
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
        VRText.Apply(statusText);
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
        suitRenderers = found.ToArray();
        ApplySelectedMaterial();
    }

    void ApplySelectedMaterial()
    {
        Material mat;
        if (!suitMaterials.TryGetValue(selectedId, out mat)) mat = classicMat;
        if (suitRenderers != null)
            foreach (Renderer r in suitRenderers)
                if (r) r.material = mat;
        if (fullBodySuit) fullBodySuit.ApplyPalette(mat.color, Color.Lerp(mat.color, Color.white, .28f));
        if (riggedSuit) riggedSuit.ApplyPalette(mat.color, Color.Lerp(mat.color, Color.white, .28f));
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
        PlayerPrefs.SetString("SpiderVR_Suit", id);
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
        if (id == "iron_spider") return "IRON SPIDER";
        if (id == "future_foundation") return "FUTURE FOUNDATION";
        if (id == "spider_armor") return "SPIDER-ARMOR";
        if (id == "scarlet_classic") return "SCARLET SPIDER";
        if (id == "scarlet_hood") return "SCARLET SPIDER HOOD";
        return id.Replace("_", " ").ToUpperInvariant();
    }

    void OnGUI()
    {
        if (XRStatus.HeadsetActive)
            GUI.Label(new Rect(20, 20, 480, 32), message + "  (LEFT Y: CHANGE SUIT)");
    }
}
