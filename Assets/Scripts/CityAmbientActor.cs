using UnityEngine;

/// <summary>NavMesh-free pedestrian prototype: loops between street waypoints, panics near active bosses, and supports dialogue.</summary>
public class CityAmbientActor : MonoBehaviour
{
    public Transform[] route; public float walkSpeed=1.35f,runSpeed=3.6f,turnSpeed=4f,panicRadius=18f;
    public string residentName="New Yorker"; public string[] greetings={"Hey, Spider-Man!","Stay safe out there!","Nice landing!"};
    public string[] teases={"You call that a swing?","Friendly neighborhood show-off!","Try not to break another window!"};
    int index; float nextBossScan; BossCombatant threat; bool panicking; float panicUntil; bool trapped;
    Transform player; float nextPlayerScan; float reactionUntil; bool reacting;
    public float playerNoticeRadius = 6f, playerPersonalSpace = 1.8f;
    string currentSubtitle = ""; float subtitleUntil;
    public void StartAt(int waypoint){index=waypoint;}
    public void SetTrapped(bool value){trapped=value; if(!value) panicUntil=Time.time+1f;}
    void Update()
    {
        if(trapped)return;
        if(Time.time>=nextPlayerScan)
        {
            nextPlayerScan=Time.time+.45f;
            if(!player){GameObject p=GameObject.FindGameObjectWithTag("Player");if(p)player=p.transform;}
            if(player)
            {
                Vector3 toPlayer=player.position-transform.position;toPlayer.y=0f;
                float distance=toPlayer.magnitude;
                if(distance<playerPersonalSpace){panicking=true;panicUntil=Time.time+1.6f;reacting=false;}
                else if(distance<playerNoticeRadius&&!panicking){reacting=true;reactionUntil=Time.time+.7f;}
            }
        }
        if(reacting && player && Time.time<reactionUntil)
        {
            Vector3 face=player.position-transform.position;face.y=0f;
            if(face.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(face),turnSpeed*Time.deltaTime);
            return;
        }
        if(Time.time>=reactionUntil)reacting=false;
        if(Time.time>=nextBossScan){nextBossScan=Time.time+1f;threat=FindObjectOfType<BossCombatant>();if(threat&&!threat.Defeated&&Vector3.Distance(transform.position,threat.transform.position)<panicRadius){panicking=true;panicUntil=Time.time+5f;}else if(Time.time>panicUntil)panicking=false;}
        Vector3 destination;
        if(panicking&&(threat || player))
        {
            Transform danger = threat ? threat.transform : player;
            Vector3 away=transform.position-danger.position;away.y=0;
            destination=transform.position+(away.sqrMagnitude>.01f?away.normalized:transform.forward)*10f;
        }
        else if(route!=null&&route.Length>0&&route[index])destination=route[index].position;
        else return;
        Vector3 delta=destination-transform.position;delta.y=0;
        if(delta.magnitude<.7f&&!panicking){index=(index+1)%route.Length;return;}
        if(delta.sqrMagnitude>.01f){Quaternion q=Quaternion.LookRotation(delta.normalized);transform.rotation=Quaternion.Slerp(transform.rotation,q,turnSpeed*Time.deltaTime);transform.position+=transform.forward*(panicking?runSpeed:walkSpeed)*Time.deltaTime;}
    }
    public string Talk(){return residentName+": "+Pick(greetings,"Thanks for keeping the city safe!");}
    public string RespondToPlayerSpeech(string words)
    {
        string lower = words == null ? "" : words.ToLowerInvariant();
        string reply;
        if (lower.Contains("help") || lower.Contains("hurt") || lower.Contains("safe"))
            reply = "Thanks for looking out for us, Spider-Man!";
        else if (lower.Contains("joke") || lower.Contains("funny") || lower.Contains("laugh"))
            reply = "You're a real comedian. Now go save the city!";
        else if (lower.Contains("hello") || lower.Contains("hi") || lower.Contains("hey"))
            reply = Pick(greetings,"Hey, Spider-Man! Good to see you!");
        else
            reply = Pick(greetings,"I hear you, Spider-Man. Stay safe out there!");
        currentSubtitle = residentName + ": " + reply;
        subtitleUntil = Time.time + 3.5f;
        Debug.Log("[SpiderVR Pedestrian] Heard Spider-Man say: " + words + " | Reply: " + reply);
        return reply;
    }
    void OnGUI()
    {
        if (Time.time > subtitleUntil || string.IsNullOrEmpty(currentSubtitle)) return;
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 17; style.alignment = TextAnchor.MiddleCenter; style.wordWrap = true;
        GUI.Box(new Rect(Screen.width * .2f, Screen.height * .73f, Screen.width * .6f, 52f), currentSubtitle, style);
    }
    public string Tease(){return residentName+": "+Pick(teases,"Nice costume!");}
    string Pick(string[] lines,string fallback){return lines!=null&&lines.Length>0?lines[Random.Range(0,lines.Length)]:fallback;}
}
