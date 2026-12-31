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
    TextMesh statusText;

    void Start()
    {
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        classicMat = Make(new Color(0.72f, 0.04f, 0.06f), new Color(0.05f, 0.12f, 0.55f));
        brandMat = Make(new Color(0.85f, 0.08f, 0.12f), new Color(0.02f, 0.35f, 0.75f));
        symbioteMat = Make(new Color(0.03f, 0.03f, 0.04f), new Color(0.15f, 0.0f, 0.18f));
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
        return "CLASSIC";
    }

    void OnGUI()
    {
        if (XRStatus.HeadsetActive)
            GUI.Label(new Rect(20, 20, 480, 32), message + "  (LEFT Y: CHANGE SUIT)");
    }
}
