using UnityEngine;
using UnityEngine.Events;
using System;

public class NPCConversation : MonoBehaviour
{
    [Serializable] public class DialogueLine { [TextArea] public string text; public AudioClip voice; }
    public string npcName="City Resident";
    public DialogueLine[] friendlyLines;
    public DialogueLine[] teaseLines;
    public DialogueLine[] bossTaunts;
    public UnityEvent<string> onDialogue;
    public UnityEvent onConversationStarted;
    public UnityEvent onTeased;
    public UnityEvent onBossTaunted;
    public float repeatCooldown=4f;
    float nextAllowed;

    public void Talk() => Say(friendlyLines, false, false);
    public void Tease() => Say(teaseLines, true, false);
    public void TauntBoss() => Say(bossTaunts, false, true);

    void Say(DialogueLine[] lines, bool tease, bool boss)
    {
        if(Time.time<nextAllowed || lines==null || lines.Length==0) return;
        nextAllowed=Time.time+repeatCooldown;
        var line=lines[UnityEngine.Random.Range(0,lines.Length)];
        if(line==null) return;
        onDialogue?.Invoke(npcName+": "+line.text);
        if(tease) onTeased?.Invoke();
        else if(boss) onBossTaunted?.Invoke();
        else onConversationStarted?.Invoke();
    }
}
