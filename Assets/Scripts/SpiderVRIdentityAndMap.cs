using System.Collections.Generic;
using UnityEngine;

/// <summary>Quest HUD: square city radar, manual mask toggle, and civilian identity penalties.</summary>
public sealed class SpiderVRIdentityAndMap : MonoBehaviour
{
    public Transform playerHead;
    public PlayerProgression progression;
    public bool isMasked = true;
    public float witnessRange = 24f;
    public int xpLossPerWitness = 35;
    public float witnessScanInterval = .35f;

    Transform maskVisual;
    readonly HashSet<int> witnessesThisReveal = new HashSet<int>();
    float nextWitnessScan;
    string notice = "";
    float noticeUntil;
    Texture2D pixel;

    void Awake()
    {
        if (!progression) progression = GetComponent<PlayerProgression>();
        if (!progression) progression = FindObjectOfType<PlayerProgression>();
        if (!playerHead)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam) playerHead = cam.transform;
        }
        Transform[] all = GetComponentsInChildren<Transform>(true);
        foreach (Transform t in all)
            if (t.name == "SpiderMask") { maskVisual = t; break; }
        if (!pixel) { pixel = new Texture2D(1, 1); pixel.SetPixel(0, 0, Color.white); pixel.Apply(); }
        ApplyMask();
    }

    public void ToggleMask()
    {
        isMasked = !isMasked;
        ApplyMask();
        if (isMasked)
        {
            witnessesThisReveal.Clear();
            ShowNotice("MASK ON  •  Identity protected");
        }
        else
        {
            ShowNotice("MASK OFF  •  Keep civilians from seeing your face!");
            nextWitnessScan = 0f;
        }
    }

    void ApplyMask()
    {
        if (!maskVisual)
        {
            Transform[] all = GetComponentsInChildren<Transform>(true);
            foreach (Transform t in all) if (t.name == "SpiderMask") { maskVisual = t; break; }
        }
        if (maskVisual) maskVisual.gameObject.SetActive(isMasked);
    }

    void Update()
    {
        if (isMasked || Time.time < nextWitnessScan) return;
        nextWitnessScan = Time.time + witnessScanInterval;
        int newlySeen = 0;
        foreach (CityAmbientActor npc in FindObjectsOfType<CityAmbientActor>())
            if (CanWitness(npc.transform) && witnessesThisReveal.Add(npc.GetInstanceID())) newlySeen++;
        foreach (CityPedestrianNPC npc in FindObjectsOfType<CityPedestrianNPC>())
            if (CanWitness(npc.transform) && witnessesThisReveal.Add(npc.GetInstanceID())) newlySeen++;

        if (newlySeen > 0)
        {
            int loss = newlySeen * Mathf.Max(0, xpLossPerWitness);
            if (progression) progression.RemoveExperience(loss);
            ShowNotice("IDENTITY SPOTTED! -" + loss + " XP (" + newlySeen + " witness" + (newlySeen == 1 ? "" : "es") + ")");
        }
    }

    bool CanWitness(Transform npc)
    {
        if (!npc || !playerHead) return false;
        Vector3 from = npc.position + Vector3.up * 1.45f;
        Vector3 to = playerHead.position;
        Vector3 delta = to - from;
        if (delta.magnitude > witnessRange || delta.sqrMagnitude < .01f) return false;
        Vector3 flat = delta; flat.y = 0f;
        Vector3 facing = npc.forward; facing.y = 0f;
        if (flat.sqrMagnitude > .01f && facing.sqrMagnitude > .01f &&
            Vector3.Dot(facing.normalized, flat.normalized) < .35f) return false;
        RaycastHit[] hits = Physics.RaycastAll(from, delta.normalized, delta.magnitude, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            bool belongsToNpc = hit.transform == npc || hit.transform.IsChildOf(npc) || npc.IsChildOf(hit.transform);
            bool belongsToPlayer = hit.transform == transform || hit.transform.IsChildOf(transform) || transform.IsChildOf(hit.transform);
            if (!belongsToNpc && !belongsToPlayer) return false;
        }
        return true;
    }

    void ShowNotice(string message) { notice = message; noticeUntil = Time.time + 3.5f; }

    void OnGUI()
    {
        DrawMinimap();
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 16; style.fontStyle = FontStyle.Bold; style.alignment = TextAnchor.MiddleCenter;
        if (Time.time < noticeUntil)
            GUI.Box(new Rect(Screen.width * .28f, 18f, Screen.width * .44f, 42f), notice, style);
        GUIStyle hint = new GUIStyle(GUI.skin.box);
        hint.fontSize = 13; hint.alignment = TextAnchor.MiddleCenter;
        GUI.Box(new Rect(18f, Screen.height - 222f, 168f, 25f), isMasked ? "HOLD Y: REMOVE MASK" : "HOLD Y: PUT MASK ON", hint);
    }

    void DrawMinimap()
    {
        const float size = 168f;
        Rect r = new Rect(18f, Screen.height - size - 48f, size, size);
        Color old = GUI.color;
        GUI.color = new Color(.025f, .045f, .07f, .94f);
        GUI.DrawTexture(r, pixel);
        GUI.color = new Color(.32f, .4f, .48f, .9f);
        GUI.Box(r, GUIContent.none);
        GUI.BeginGroup(r);
        // Simple street grid, north-up, with player fixed in the centre.
        GUI.color = new Color(.25f, .31f, .37f, .95f);
        for (int i = 1; i <= 3; i++)
        {
            float p = size * i / 4f;
            GUI.DrawTexture(new Rect(p - 2f, 0f, 4f, size), pixel);
            GUI.DrawTexture(new Rect(0f, p - 2f, size, 4f), pixel);
        }
        GUI.color = new Color(.52f, .62f, .68f, .95f);
        GUI.DrawTexture(new Rect(size * .5f - 1f, 0f, 2f, size), pixel);
        GUI.DrawTexture(new Rect(0f, size * .5f - 1f, size, 2f), pixel);
        Vector3 origin = transform.position;
        foreach (CityAmbientActor npc in FindObjectsOfType<CityAmbientActor>())
            DrawMapDot(r, npc.transform.position, origin, new Color(.25f,.85f,1f), 5f);
        foreach (CityPedestrianNPC npc in FindObjectsOfType<CityPedestrianNPC>())
            DrawMapDot(r, npc.transform.position, origin, new Color(.25f,.85f,1f), 5f);
        foreach (BossCombatant boss in FindObjectsOfType<BossCombatant>())
            if (boss && !boss.Defeated) DrawMapDot(r, boss.transform.position, origin, new Color(1f,.22f,.18f), 8f);
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(size*.5f-5f,size*.5f-5f,10f,10f),pixel);
        GUI.DrawTexture(new Rect(size*.5f-1f,size*.5f-13f,2f,9f),pixel);
        GUI.Label(new Rect(5f,2f,18f,16f),"N");
        GUI.EndGroup();
        GUI.color = old;
    }

    void DrawMapDot(Rect map, Vector3 world, Vector3 origin, Color color, float diameter)
    {
        Vector3 delta = world - origin;
        const float range = 62f;
        float x = map.width*.5f + delta.x/range*map.width*.5f;
        float y = map.height*.5f - delta.z/range*map.height*.5f;
        if (x < 2f || y < 2f || x > map.width-2f || y > map.height-2f) return;
        Color old = GUI.color; GUI.color = color;
        GUI.DrawTexture(new Rect(x-diameter*.5f,y-diameter*.5f,diameter,diameter),pixel);
        GUI.color = old;
    }

    void OnDestroy() { if (pixel) Destroy(pixel); }
}
