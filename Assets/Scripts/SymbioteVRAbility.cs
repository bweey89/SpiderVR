using UnityEngine;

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
            VRText.Apply(statusText);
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

        Transform view = Camera.main ? Camera.main.transform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized;
        Vector3 origin = transform.position + forward * 1.5f + Vector3.up * 0.8f;
        SpawnBurstVfx(origin);

        Collider[] hits = Physics.OverlapSphere(origin, radius, ~0, QueryTriggerInteraction.Ignore);
        var damaged = new System.Collections.Generic.HashSet<BossCombatant>();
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
            if (boss && damaged.Add(boss)) boss.TakeDamage(bossDamage);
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
