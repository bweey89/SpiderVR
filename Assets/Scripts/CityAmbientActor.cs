using UnityEngine;

/// <summary>NavMesh-free pedestrian prototype: loops between street waypoints, panics near active bosses, and supports dialogue.</summary>
public class CityAmbientActor : MonoBehaviour
{
    public Transform[] route; public float walkSpeed=1.35f,runSpeed=3.6f,turnSpeed=4f,panicRadius=18f;
    public string residentName="New Yorker"; public string[] greetings={"Hey, Spider-Man!","Stay safe out there!","Nice landing!"};
    public string[] teases={"You call that a swing?","Friendly neighborhood show-off!","Try not to break another window!"};
    int index; float nextBossScan; BossCombatant threat; bool panicking; float panicUntil; bool trapped;
    public void StartAt(int waypoint){index=waypoint;}
    public void SetTrapped(bool value){trapped=value; if(!value) panicUntil=Time.time+1f;}
    void Update()
    {
        if(trapped)return;
        if(Time.time>=nextBossScan){nextBossScan=Time.time+1f;threat=FindObjectOfType<BossCombatant>();if(threat&&!threat.Defeated&&Vector3.Distance(transform.position,threat.transform.position)<panicRadius){panicking=true;panicUntil=Time.time+5f;}else if(Time.time>panicUntil)panicking=false;}
        Vector3 destination;
        if(panicking&&threat){Vector3 away=transform.position-threat.transform.position;away.y=0;destination=transform.position+(away.sqrMagnitude>.01f?away.normalized:transform.forward)*10f;}
        else if(route!=null&&route.Length>0&&route[index])destination=route[index].position;
        else return;
        Vector3 delta=destination-transform.position;delta.y=0;
        if(delta.magnitude<.7f&&!panicking){index=(index+1)%route.Length;return;}
        if(delta.sqrMagnitude>.01f){Quaternion q=Quaternion.LookRotation(delta.normalized);transform.rotation=Quaternion.Slerp(transform.rotation,q,turnSpeed*Time.deltaTime);transform.position+=transform.forward*(panicking?runSpeed:walkSpeed)*Time.deltaTime;}
    }
    public string Talk(){return residentName+": "+Pick(greetings,"Thanks for keeping the city safe!");}
    public string Tease(){return residentName+": "+Pick(teases,"Nice costume!");}
    string Pick(string[] lines,string fallback){return lines!=null&&lines.Length>0?lines[Random.Range(0,lines.Length)]:fallback;}
}
