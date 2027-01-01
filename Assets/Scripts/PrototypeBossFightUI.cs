using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Free-roam city and opt-in story controller. The player must travel to the story beacon
/// and interact before a mission starts. Bosses are created only for the selected chapter.
/// Non-boss chapters use a visible waypoint and complete when the player reaches it.
/// </summary>
public class PrototypeBossFightUI : MonoBehaviour
{
    public Transform player;
    public StoryCampaignDirector campaign;
    [Min(4f)] public float spawnDistance = 13f;
    [Min(2f)] public float interactionRadius = 5f;

    BossCombatant boss;
    Transform storyPoint;
    Transform optionalPoint;
    Transform objectivePoint;
    GameObject storyMarker;
    GameObject optionalMarker;
    GameObject objectiveMarker;
    GameObject arenaMarker;
    BossArenaPortal arenaPortal;
    string notice = "FREE ROAM — explore the city. Visit the STORY MODE beacon to begin.";
    bool showHelp = true;
    bool missionCleared;
    bool objectiveActive;
    int selectedOptionalIndex;
    bool activeWasOptional;

    bool InArena => SceneManager.GetActiveScene().name == "BossArena";

    void Start()
    {
        if (!campaign) campaign = FindObjectOfType<StoryCampaignDirector>();
        if (!player)
        {
            var p = GameObject.FindWithTag("Player");
            if (p) player = p.transform;
        }

        // Prevent scene-placed/test bosses from appearing in free roam.
        BossCombatant[] sceneBosses = FindObjectsOfType<BossCombatant>(true);
        foreach (BossCombatant sceneBoss in sceneBosses)
            if (sceneBoss) sceneBoss.gameObject.SetActive(false);

        if (!campaign || !player)
        {
            notice = "Campaign setup is missing the player or StoryCampaignDirector.";
            return;
        }

        selectedOptionalIndex = campaign.OptionalIndex;
        if (campaign.onMissionCompleted != null) campaign.onMissionCompleted.AddListener(OnMissionCompleted);
        Vector3 point = player.position + player.forward * 9f;
        point.y = 0f;
        storyMarker = CreateBeacon("STORY MODE — MISSION START", point, new Color(.15f,.65f,1f));
        storyPoint = storyMarker.transform;
        Vector3 sidePoint = point + player.right * 13f;
        sidePoint.y = 0f;
        optionalMarker = CreateBeacon("OPTIONAL VILLAIN CASE FILES", sidePoint, new Color(.72f,.28f,1f));
        optionalPoint = optionalMarker.transform;
        if (!InArena)
        {
        Vector3 arenaPos = player.position + new Vector3(5f, 0f, -10f); arenaPos.y = 0f;
        arenaMarker = CreateBeacon("BOSS ARENA — ENTER", arenaPos, new Color(1f,.18f,.12f));
        arenaPortal = arenaMarker.AddComponent<BossArenaPortal>(); arenaPortal.player = player;
        }
        if (campaign.CurrentMission == null)
            notice = "All story missions complete. The city is yours to explore in Free Roam.";
    }

    void Update()
    {
        if (storyMarker) storyMarker.transform.Rotate(0f, 35f * Time.deltaTime, 0f, Space.World);
        if (optionalMarker) optionalMarker.transform.Rotate(0f, 42f * Time.deltaTime, 0f, Space.World);
        if (objectiveMarker) objectiveMarker.transform.Rotate(0f, 55f * Time.deltaTime, 0f, Space.World);
        if (arenaMarker) arenaMarker.transform.Rotate(0f, 45f * Time.deltaTime, 0f, Space.World);

        if (objectiveActive && objectivePoint && player && Vector3.Distance(player.position, objectivePoint.position) <= interactionRadius)
            CompleteStreetMission();

        UpdateHeadsetHud();
        if (Keyboard.current == null) return;
        if (Keyboard.current.tabKey.wasPressedThisFrame) showHelp = !showHelp;
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (CanStartAtBeacon() || CanStartOptionalAtBeacon()) StartMission();
            else if (objectiveActive && objectivePoint && Vector3.Distance(player.position, objectivePoint.position) <= interactionRadius) CompleteStreetMission();
            else TryNearbyDialogue(false);
        }
        if (Keyboard.current.rKey.wasPressedThisFrame) TryNearbyDialogue(true);
    }

    bool CanStartAtBeacon()
    {
        return campaign && player && storyPoint && !campaign.MissionActive && !boss && campaign.CurrentMission != null &&
               Vector3.Distance(player.position, storyPoint.position) <= interactionRadius;
    }

    bool CanStartOptionalAtBeacon()
    {
        return campaign && player && optionalPoint && !campaign.MissionActive && !boss &&
               campaign.optionalMissions != null && campaign.optionalMissions.Length > 0 &&
               Vector3.Distance(player.position, optionalPoint.position) <= interactionRadius;
    }

    void OnMissionCompleted(string message)
    {
        if (!activeWasOptional) return;
        activeWasOptional = false;
        if (campaign && campaign.optionalMissions != null && campaign.optionalMissions.Length > 0)
            selectedOptionalIndex = campaign.OptionalIndex;
    }

    void OnDestroy()
    {
        if (campaign && campaign.onMissionCompleted != null)
            campaign.onMissionCompleted.RemoveListener(OnMissionCompleted);
    }

    public void StartMission()
    {
        bool optionalStart = CanStartOptionalAtBeacon();
        if (!CanStartAtBeacon() && !optionalStart)
        {
            notice = "Visit the blue STORY MODE beacon or purple OPTIONAL CASE FILES beacon and press B to interact.";
            return;
        }

        StoryCampaignDirector.MissionEntry mission = optionalStart
            ? campaign.optionalMissions[selectedOptionalIndex]
            : campaign.CurrentMission;
        if (mission == null) return;
        missionCleared = false;
        if (InArena && !mission.hasBoss)
        {
            notice = "This chapter takes place in the city. Use the green EXIT TO CITY portal.";
            return;
        }
        activeWasOptional = optionalStart;
        if (optionalStart) campaign.StartOptionalMission(selectedOptionalIndex);
        else campaign.StartCurrentMission();

        if (!mission.hasBoss)
        {
            // Street chapters use the three physical objective set-pieces spawned by
            // CityMissionActivitySystem. The runaway-train chapter has its own timed
            // trigger-pull rescue sequence on the player rig.
            if (objectiveMarker) Destroy(objectiveMarker);
            objectiveMarker = null;
            objectivePoint = null;
            objectiveActive = false;
            if (mission.id == "epilogue_14_train")
                notice = "FINAL RESCUE: " + mission.title + "\n" + mission.briefing + "\nGet close to the train and pull either controller trigger repeatedly before it reaches the platform.";
            else
                notice = "STORY MISSION: " + mission.title + "\n" + mission.briefing + "\nFollow the three marked mission objectives around the city.";
            return;
        }

        // Fixed direction keeps the boss on the street / inside the arena.
        Vector3 spawn = (optionalStart ? optionalPoint.position : storyPoint.position) + Vector3.forward * (InArena ? 9f : spawnDistance);
        spawn.y = 0f;
        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        root.name = (optionalStart ? "OPTIONAL_CASE_" + (selectedOptionalIndex + 1) : "CHAPTER_" + (campaign.CurrentIndex + 1)) + "_" + mission.boss + "_Boss";
        root.transform.position = spawn;
        root.transform.localScale = new Vector3(1.25f, 1.15f, 1.25f);
        Renderer renderer = root.GetComponent<Renderer>();
        if (renderer) renderer.enabled = false;
        CapsuleCollider capsule = root.GetComponent<CapsuleCollider>();
        if (capsule) { capsule.height = 2.4f; capsule.center = new Vector3(0f, 1.1f, 0f); }

        boss = root.AddComponent<BossCombatant>();
        boss.bossType = mission.boss;
        boss.target = player;
        // The later campaign bosses become tougher, more aggressive and less predictable.
        int chapter = optionalStart ? selectedOptionalIndex : campaign.CurrentIndex;
        float difficulty = Mathf.Clamp(chapter * .018f, 0f, 1.15f);
        boss.ConfigureEncounter(560f + chapter * 17f,
            17f + chapter * .42f,
            Mathf.Max(1.45f, 3.15f - difficulty * 1.05f),
            Mathf.Max(.42f, 1.0f - difficulty * .28f),
            Mathf.Clamp(.2f + difficulty * .3f, .2f, .55f),
            2.3f + difficulty * .8f);
        boss.playerMask = ~0;
        BossVisualBuilder visual = root.AddComponent<BossVisualBuilder>();
        visual.type = mission.boss;
        visual.buildOnStart = false;
        visual.Build(); // Build the silhouette before the procedural animator caches its joints.
        ProceduralBossPresentation presentation = root.AddComponent<ProceduralBossPresentation>();
        if (presentation) presentation.onSubtitle.AddListener(SetNotice);
        BossDialogueCue dialogue = root.GetComponent<BossDialogueCue>();
        if (!dialogue) dialogue = root.AddComponent<BossDialogueCue>();
        dialogue.bossName = mission.boss.ToString();
        dialogue.playIntroOnStart = false;
        dialogue.onSubtitle.AddListener(SetNotice);
        dialogue.PlayIntro();
        boss.onDefeated.AddListener(OnCurrentBossDefeated);
        campaign.BindBossEncounter(boss, player);
        notice = "STORY MISSION: " + mission.title + "\n" + mission.briefing + "\nBoss encounter started. Defeat " + mission.boss + " to continue. Watch for telegraphs, dodge, then counterattack.";
    }

    /// <summary>Death ends a live boss fight; the same chapter can be retried from the beacon.</summary>
    public void OnPlayerDefeated()
    {
        if (!boss) return;
        Destroy(boss.gameObject);
        boss = null;
        if (campaign) campaign.AbortMission();
        activeWasOptional = false;
        notice = "You were defeated. Return to the blue STORY MODE beacon or purple OPTIONAL CASE FILES beacon to retry.";
    }

    void CompleteStreetMission()
    {
        if (!objectiveActive || !campaign || !campaign.MissionActive || campaign.CurrentMission == null) return;
        string title = campaign.CurrentMission.title;
        bool wasOptional = activeWasOptional;
        objectiveActive = false;
        if (objectiveMarker) Destroy(objectiveMarker);
        objectiveMarker = null;
        objectivePoint = null;
        campaign.CompleteCurrentMission();
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
        missionCleared = true;
        notice = wasOptional
            ? "OPTIONAL CASE COMPLETE: " + title + "\nReward earned. The next villain case file is ready at the purple beacon."
            : "MISSION COMPLETE: " + title + "\nReward earned. Return to the blue STORY MODE beacon when you want the next chapter.";
    }

    void OnCurrentBossDefeated()
    {
        if (missionCleared) return;
        missionCleared = true;
        bool wasOptional = activeWasOptional;
        if (campaign) campaign.CompleteCurrentMission();
        int completed = campaign ? campaign.CurrentIndex : 0;
        notice = wasOptional
            ? "OPTIONAL VILLAIN DEFEATED!\nThe next case file is ready at the purple beacon."
            : "BOSS DEFEATED! Chapter " + completed + " cleared.\nThe next story mission is unlocked.\nReturn to the blue STORY MODE beacon when you're ready.";
        BossCombatant defeatedBoss = boss;
        boss = null;
        if (defeatedBoss)
        {
            // Hide it now, remove it after the defeat voice line has played.
            foreach (Renderer r in defeatedBoss.GetComponentsInChildren<Renderer>()) r.enabled = false;
            foreach (Collider c in defeatedBoss.GetComponentsInChildren<Collider>()) c.enabled = false;
            Destroy(defeatedBoss.gameObject, 4f);
        }
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
    }

    GameObject CreateBeacon(string label, Vector3 position, Color color)
    {
        GameObject root = new GameObject(label);
        root.transform.position = position;
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * 1.8f);
        GameObject baseRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        baseRing.name = "BeaconBase"; baseRing.transform.SetParent(root.transform, false);
        baseRing.transform.localPosition = new Vector3(0,.12f,0); baseRing.transform.localScale = new Vector3(2.4f,.12f,2.4f);
        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = "BeaconColumn"; beam.transform.SetParent(root.transform, false);
        beam.transform.localPosition = new Vector3(0,1.45f,0); beam.transform.localScale = new Vector3(.18f,1.35f,.18f);
        GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        orb.name = "BeaconOrb"; orb.transform.SetParent(root.transform, false);
        orb.transform.localPosition = new Vector3(0,3.05f,0); orb.transform.localScale = Vector3.one*.72f;
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mat;
        foreach (Collider c in root.GetComponentsInChildren<Collider>()) Destroy(c);
        return root;
    }

    public void SetNotice(string text) { notice = text; }

    /// <summary>Controller-friendly interaction: start the story at the blue beacon,
    /// complete an active waypoint, or talk to the nearest resident.</summary>
    public void TryPrimaryInteraction()
    {
        if (!player) return;
        // Prefer any nearby BossArenaPortal (enter or exit).
        BossArenaPortal[] portals = FindObjectsOfType<BossArenaPortal>();
        BossArenaPortal nearest = null;
        float best = 4.5f;
        foreach (var p in portals)
        {
            if (!p || !p.player) p.player = player;
            float d = Vector3.Distance(player.position, p.transform.position);
            if (d < best) { best = d; nearest = p; }
        }
        if (nearest != null && nearest.CanEnter) { SaveProgress(); nearest.Enter(); return; }
        if (CanStartAtBeacon() || CanStartOptionalAtBeacon())
        {
            StartMission();
            return;
        }
        if (objectiveActive && objectivePoint && Vector3.Distance(player.position, objectivePoint.position) <= interactionRadius)
        {
            CompleteStreetMission();
            return;
        }
        CityMissionActivitySystem cityObjectives = FindObjectOfType<CityMissionActivitySystem>();
        if (cityObjectives && cityObjectives.TryInteract()) return;
        TryNearbyDialogue(false);
    }

    static void SaveProgress()
    {
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
    }

    public void TryNearbyDialogue(bool tease)
    {
        if (!player) return;
        CityAmbientActor[] people = FindObjectsOfType<CityAmbientActor>();
        CityAmbientActor nearest = null;
        float best = 3.2f;
        foreach (CityAmbientActor person in people)
        {
            float distance = Vector3.Distance(player.position, person.transform.position);
            if (distance < best) { best = distance; nearest = person; }
        }
        notice = nearest ? (tease ? nearest.Tease() : nearest.Talk()) : "No one close enough to talk to.";
    }

    TextMesh hud;
    TextMesh healthLabel;
    Transform healthBarFill;
    PlayerCombatHealth cachedPlayerHealth;
    // A compact, head-locked health display sits in the upper-left corner of the headset view.
    void UpdateHeadsetHud()
    {
        if (!XRStatus.HeadsetActive || !Camera.main) return;
        if (!hud)
        {
            var go = new GameObject("HeadsetHUD");
            go.transform.SetParent(Camera.main.transform, false);
            go.transform.localPosition = new Vector3(0f, -.28f, 1.4f);
            hud = go.AddComponent<TextMesh>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hud.font = font; go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            hud.anchor = TextAnchor.MiddleCenter; hud.alignment = TextAlignment.Center;
            hud.fontSize = 48; hud.characterSize = .006f;

            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "PlayerHealthBar_Background";
            panel.transform.SetParent(Camera.main.transform, false);
            panel.transform.localPosition = new Vector3(-.43f, .43f, 1.25f);
            panel.transform.localScale = new Vector3(.42f, .035f, .008f);
            Destroy(panel.GetComponent<Collider>());
            Material backMat = new Material(Shader.Find("Unlit/Color"));
            backMat.color = new Color(.08f,.025f,.035f,.95f);
            panel.GetComponent<Renderer>().material = backMat;

            GameObject fill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fill.name = "PlayerHealthBar_Fill";
            fill.transform.SetParent(Camera.main.transform, false);
            fill.transform.localPosition = new Vector3(-.43f, .43f, 1.235f);
            fill.transform.localScale = new Vector3(.41f, .022f, .009f);
            Destroy(fill.GetComponent<Collider>());
            Material fillMat = new Material(Shader.Find("Unlit/Color"));
            fillMat.color = new Color(.12f,.9f,.28f,1f);
            fill.GetComponent<Renderer>().material = fillMat;
            healthBarFill = fill.transform;

            GameObject label = new GameObject("PlayerHealthBar_Label");
            label.transform.SetParent(Camera.main.transform, false);
            label.transform.localPosition = new Vector3(-.43f, .48f, 1.23f);
            healthLabel = label.AddComponent<TextMesh>();
            healthLabel.font = font;
            label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            healthLabel.anchor = TextAnchor.MiddleLeft;
            healthLabel.alignment = TextAlignment.Left;
            healthLabel.fontSize = 30;
            healthLabel.characterSize = .0038f;
            healthLabel.color = Color.white;
        }
        if (!cachedPlayerHealth && player) cachedPlayerHealth = player.GetComponent<PlayerCombatHealth>();
        float ratio = cachedPlayerHealth ? Mathf.Clamp01(cachedPlayerHealth.CurrentHealth / Mathf.Max(1f,cachedPlayerHealth.maxHealth)) : 1f;
        if (healthBarFill)
        {
            healthBarFill.localScale = new Vector3(.41f * ratio, .022f, .009f);
            healthBarFill.localPosition = new Vector3(-.635f + .205f * ratio, .43f, 1.235f);
            Renderer fillRenderer = healthBarFill.GetComponent<Renderer>();
            if (fillRenderer) fillRenderer.material.color = Color.Lerp(new Color(.95f,.08f,.05f),new Color(.12f,.9f,.28f),ratio);
        }
        if (healthLabel)
            healthLabel.text = cachedPlayerHealth ? "HEALTH  " + Mathf.CeilToInt(cachedPlayerHealth.CurrentHealth) + " / " + Mathf.CeilToInt(cachedPlayerHealth.maxHealth) : "HEALTH";
        string text = Wrap(notice, 48);
        if (boss) text += "\\n" + boss.bossType + " HP " + Mathf.CeilToInt(boss.CurrentHealth);
        else if (objectiveActive && objectivePoint && player) text += "\\nWaypoint " + Mathf.CeilToInt(Vector3.Distance(player.position, objectivePoint.position)) + "m";
        hud.text = text;
    }

    static string Wrap(string text, int width)
    {
        var result = new System.Text.StringBuilder();
        foreach (string line in text.Split('\n'))
        {
            int length = 0;
            foreach (string word in line.Split(' '))
            {
                if (length > 0 && length + word.Length >= width) { result.Append('\n'); length = 0; }
                else if (length > 0) { result.Append(' '); length++; }
                result.Append(word); length += word.Length;
            }
            result.Append('\n');
        }
        return result.ToString().TrimEnd();
    }

    void OnGUI()
    {
        GUI.color = Color.white;
        GUI.Box(new Rect(16, 16, 410, showHelp ? 410 : 190), "SPIDER-MAN VR // CITY" );
        GUI.Label(new Rect(30, 46, 370, 22), "MODE: " + (campaign && campaign.MissionActive ? "STORY MISSION" : "FREE ROAM"));
        if (campaign && campaign.CurrentMission != null)
            GUI.Label(new Rect(30, 70, 370, 22), "NEXT: " + campaign.CurrentMission.title);
        else GUI.Label(new Rect(30, 70, 370, 22), "STORY CAMPAIGN COMPLETE");
        GUI.Label(new Rect(30, 96, 375, 70), notice);
        if (arenaPortal && player) GUI.Label(new Rect(30, 315, 375, 20), "BOSS ARENA GATE: " + Mathf.CeilToInt(Vector3.Distance(player.position, arenaMarker.transform.position)) + "m — press B near the red beacon.");

        if (campaign && player && storyPoint && !campaign.MissionActive && campaign.CurrentMission != null)
        {
            float distance = Vector3.Distance(player.position, storyPoint.position);
            GUI.Label(new Rect(30, 170, 375, 20), "STORY MODE BEACON: " + Mathf.CeilToInt(distance) + "m away");
            if (distance <= interactionRadius)
            {
                if (GUI.Button(new Rect(30, 194, 220, 34), "START STORY MISSION")) StartMission();
            }
            else GUI.Label(new Rect(30, 194, 375, 20), "Explore freely; go to the blue beacon to start story mode.");
        }
        else if (objectiveActive && objectivePoint && player)
            GUI.Label(new Rect(30, 170, 375, 20), "GOLD WAYPOINT: " + Mathf.CeilToInt(Vector3.Distance(player.position, objectivePoint.position)) + "m — reach it to complete.");
        else if (boss)
            GUI.Label(new Rect(30, 170, 375, 20), boss.bossType + " HP: " + Mathf.CeilToInt(boss.CurrentHealth) + " / " + boss.maxHealth + "  PHASE " + boss.Phase);

        if (campaign && player && optionalPoint && !campaign.MissionActive && campaign.optionalMissions != null && campaign.optionalMissions.Length > 0)
        {
            float sideDistance = Vector3.Distance(player.position, optionalPoint.position);
            string sideTitle = campaign.optionalMissions[selectedOptionalIndex].title;
            GUI.Label(new Rect(30, 218, 375, 20), "OPTIONAL CASE FILES: " + Mathf.CeilToInt(sideDistance) + "m away");
            if (sideDistance <= interactionRadius)
            {
                if (GUI.Button(new Rect(30, 240, 250, 28), "START: " + sideTitle)) StartMission();
            }
            else GUI.Label(new Rect(30, 240, 375, 20), "Purple beacon: " + sideTitle);
        }

        if (showHelp)
        {
            GUI.Label(new Rect(30, 278, 375, 18), "QUEST: Sticks move/turn • Triggers shoot webs • Grip reels");
            GUI.Label(new Rect(30, 296, 375, 18), "A/X punch • B tap interact • Hold B for voice");
            GUI.Label(new Rect(30, 314, 375, 18), "Left Y: cycle suit • Hold Y: toggle mask • Left stick click: Symbiote");
            GUI.Label(new Rect(30, 332, 375, 18), "Right stick click: aerial trick • B near a beacon: interact");
            GUI.Label(new Rect(30, 350, 375, 18), "PC: WASD/mouse • Space jump • E interact • Shift sprint • Tab help");
            GUI.Label(new Rect(30, 368, 375, 18), "Free Roam is always available; main story saves automatically.");
        }
    }
}
