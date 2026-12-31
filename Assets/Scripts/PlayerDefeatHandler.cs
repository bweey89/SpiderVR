using UnityEngine;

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
        if (xr) { xr.ResetMotion(); xr.Frozen = true; }
        var desktop = GetComponent<PrototypePlayerController>();
        if (desktop) desktop.enabled = false;
        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = false;

        ShowDefeatMessage();
        var story = FindObjectOfType<PrototypeBossFightUI>();
        if (story) story.OnPlayerDefeated();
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
        VRText.Apply(defeatText);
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
        if (xr) { xr.ResetMotion(); xr.Frozen = false; }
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
