using UnityEngine;
using UnityEngine.Events;
using System.Collections;

/// <summary>Boss subtitle and spatial voice playback. Clips are loaded from Resources/BossVoices.</summary>
[RequireComponent(typeof(AudioSource))]
public class BossDialogueCue : MonoBehaviour
{
    public string bossName = "Boss";
    [TextArea] public string[] introLines, taunts, defeatLines;
    public UnityEvent<string> onSubtitle = new UnityEvent<string>();
    [Range(0f,1f)] public float voiceVolume = .9f;
    public float subtitleDuration = 4.0f;
    public bool playIntroOnStart = true;
    AudioSource voice;
    int tauntIndex;
    string currentSubtitle = "";
    float subtitleUntil;
    Coroutine playerReplyRoutine;

    void Awake()
    {
        voice = GetComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 1f;
        voice.minDistance = 3f;
        voice.maxDistance = 32f;
        voice.rolloffMode = AudioRolloffMode.Logarithmic;
        voice.dopplerLevel = 0f;
        voice.volume = voiceVolume;
    }
    void Start()
    {
        BossCombatant combatant = GetComponent<BossCombatant>();
        if ((string.IsNullOrEmpty(bossName) || bossName == "Boss") && combatant)
            bossName = combatant.bossType.ToString();
        if (playIntroOnStart) PlayIntro();
    }
    void OnGUI()
    {
        if (Time.time > subtitleUntil || string.IsNullOrEmpty(currentSubtitle)) return;
        GUIStyle st = new GUIStyle(GUI.skin.box);
        st.fontSize = 18; st.alignment = TextAnchor.MiddleCenter; st.wordWrap = true;
        GUI.Box(new Rect(Screen.width * .12f, Screen.height * .78f, Screen.width * .76f, 64), currentSubtitle, st);
    }
    public void PlayIntro() { Play("intro", introLines, 0); }
    public void PlayTaunt() { int index = tauntIndex++; Play("taunt" + ((index % 3) + 1), taunts, index); }
    public void PlayDefeat() { Play("defeat", defeatLines, 0); }

    public void RespondToPlayerSpeech(string words)
    {
        if (string.IsNullOrWhiteSpace(words)) return;
        currentSubtitle = "Spider-Man: " + words.Trim();
        subtitleUntil = Time.time + Mathf.Clamp(1.5f + words.Length * .025f, 1.5f, 3.2f);
        onSubtitle?.Invoke(currentSubtitle);
        if (playerReplyRoutine != null) StopCoroutine(playerReplyRoutine);
        playerReplyRoutine = StartCoroutine(ReplyToPlayer());
    }

    IEnumerator ReplyToPlayer()
    {
        yield return new WaitForSeconds(1.35f);
        PlayTaunt();
        playerReplyRoutine = null;
    }

    void Play(string clipKey, string[] lines, int index)
    {
        // Voice playback is independent of optional manually authored subtitle arrays.
        string line = lines != null && lines.Length > 0
            ? lines[Mathf.Abs(index) % lines.Length]
            : DefaultLine(clipKey);
        currentSubtitle = bossName + ": " + line;
        subtitleUntil = Time.time + subtitleDuration;
        onSubtitle?.Invoke(currentSubtitle);
        AudioClip clip = Resources.Load<AudioClip>("BossVoices/" + bossName + "_" + clipKey);
        if (clip && voice)
        {
            voice.Stop();
            voice.clip = clip;
            voice.volume = voiceVolume;
            voice.Play();
        }
#if UNITY_ANDROID && !UNITY_EDITOR
        else
        {
            // Bosses without recorded dialogue use the headset's available system TTS voice.
            try { using (var bridge = new AndroidJavaClass("com.spidervr.voice.VoiceRecognizerBridge")) bridge.CallStatic("speak", bossName + ". " + line); }
            catch (System.Exception ex) { Debug.LogWarning("Boss text-to-speech unavailable: " + ex.Message); }
        }
#endif
    }

    string DefaultLine(string clipKey)
    {
        if (clipKey == "defeat") return "You have won this time...";
        if (clipKey.StartsWith("taunt")) return "You cannot stop me, Spider-Man!";
        return "You should not have come here, Spider-Man!";
    }
}
