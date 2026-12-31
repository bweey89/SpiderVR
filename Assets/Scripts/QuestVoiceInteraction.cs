using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

/// <summary>Push-to-talk bridge for Quest Android speech recognition. Spoken words are sent to a nearby pedestrian or boss.</summary>
public sealed class QuestVoiceInteraction : MonoBehaviour
{
    public Transform playerHead;
    public float conversationRange = 14f;
    string status = "";
    float statusUntil;
    string nearbyPrompt = "";
    float nextPromptScan;

    void Start()
    {
        ShowStatus("Hold B to speak to nearby people or bosses. Short-tap B for an aerial trick.");
    }

    void Update()
    {
        if (Time.time < nextPromptScan) return;
        nextPromptScan = Time.time + .2f;
        nearbyPrompt = "";
        float best = conversationRange;
        foreach (BossCombatant boss in FindObjectsOfType<BossCombatant>())
        {
            if (!boss || boss.Defeated) continue;
            float distance = Vector3.Distance(Origin, boss.transform.position);
            if (distance < best) { best = distance; nearbyPrompt = "BOSS  •  HOLD B TO TALK"; }
        }
        if (string.IsNullOrEmpty(nearbyPrompt))
        {
            foreach (CityAmbientActor pedestrian in FindObjectsOfType<CityAmbientActor>())
            {
                if (!pedestrian) continue;
                float distance = Vector3.Distance(Origin, pedestrian.transform.position);
                if (distance < best) { best = distance; nearbyPrompt = "PEDESTRIAN  •  HOLD B TO TALK"; }
            }
        }
    }

    public void StartListening()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            ShowStatus("Allow microphone access, then hold B again.");
            return;
        }
        try
        {
            using (var bridge = new AndroidJavaClass("com.spidervr.voice.VoiceRecognizerBridge"))
                bridge.CallStatic("start", gameObject.name, "OnSpeechRecognized", "OnSpeechError");
            ShowStatus("Listening... speak naturally.");
        }
        catch (System.Exception ex)
        {
            ShowStatus("Voice input could not start: " + ex.Message);
        }
#else
        ShowStatus("Voice input is available in the Quest Android build.");
#endif
    }

    public void StopListening()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try { using (var bridge = new AndroidJavaClass("com.spidervr.voice.VoiceRecognizerBridge")) bridge.CallStatic("stop"); }
        catch { }
#endif
    }

    public void OnSpeechRecognized(string words)
    {
        if (string.IsNullOrWhiteSpace(words)) { ShowStatus("I didn't catch that. Try again."); return; }
        words = words.Trim();
        ShowStatus("You said: " + words);
        BossCombatant closestBoss = null;
        float bossDistance = conversationRange;
        foreach (BossCombatant boss in FindObjectsOfType<BossCombatant>())
        {
            if (!boss || boss.Defeated) continue;
            float distance = Vector3.Distance(Origin, boss.transform.position);
            if (distance < bossDistance) { bossDistance = distance; closestBoss = boss; }
        }
        if (closestBoss)
        {
            BossDialogueCue cue = closestBoss.GetComponent<BossDialogueCue>();
            if (cue) cue.RespondToPlayerSpeech(words);
            else ShowStatus("The boss heard you: " + words);
            return;
        }

        CityAmbientActor closestPedestrian = null;
        float pedestrianDistance = conversationRange;
        foreach (CityAmbientActor pedestrian in FindObjectsOfType<CityAmbientActor>())
        {
            if (!pedestrian) continue;
            float distance = Vector3.Distance(Origin, pedestrian.transform.position);
            if (distance < pedestrianDistance) { pedestrianDistance = distance; closestPedestrian = pedestrian; }
        }
        if (closestPedestrian)
        {
            string reply = closestPedestrian.RespondToPlayerSpeech(words);
            SpeakNpcReply(reply);
        }
        else ShowStatus("Move closer to a pedestrian or boss to talk.");
    }

    void SpeakNpcReply(string reply)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try { using (var bridge = new AndroidJavaClass("com.spidervr.voice.VoiceRecognizerBridge")) bridge.CallStatic("speak", reply); }
        catch (System.Exception ex) { Debug.LogWarning("Quest TTS unavailable: " + ex.Message); }
#endif
    }

    public void OnSpeechError(string message)
    {
        ShowStatus(string.IsNullOrEmpty(message) ? "Speech recognition failed. Try again." : message);
    }

    Vector3 Origin { get { return playerHead ? playerHead.position : transform.position + Vector3.up * 1.5f; } }

    void ShowStatus(string message)
    {
        status = message;
        statusUntil = Time.time + 4.5f;
        Debug.Log("[SpiderVR Voice] " + message);
    }

    void OnGUI()
    {
        if (Time.time <= statusUntil && !string.IsNullOrEmpty(status))
        {
            GUIStyle style = new GUIStyle(GUI.skin.box);
            style.fontSize = 18;
            style.alignment = TextAnchor.MiddleCenter;
            style.wordWrap = true;
            GUI.Box(new Rect(Screen.width * .16f, Screen.height * .68f, Screen.width * .68f, 54f), status, style);
        }
        if (!string.IsNullOrEmpty(nearbyPrompt))
        {
            GUIStyle promptStyle = new GUIStyle(GUI.skin.box);
            promptStyle.fontSize = 17;
            promptStyle.fontStyle = FontStyle.Bold;
            promptStyle.alignment = TextAnchor.MiddleCenter;
            GUI.Box(new Rect(Screen.width * .25f, Screen.height * .88f, Screen.width * .5f, 38f), nearbyPrompt, promptStyle);
        }
    }

    void OnDestroy() { StopListening(); }
}