using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Entry menu. City loads into Free Roam; story mode is started at its city beacon.</summary>
public class PrototypeMainMenu : MonoBehaviour
{
    void Start(){Invoke(nameof(AutoLoad),1.5f);}
    void AutoLoad(){if(XRStatus.HeadsetActive||Application.platform==RuntimePlatform.Android)LoadCity();}
    void LoadCity(){SceneManager.LoadScene("CityPrototype");}
    bool showSettings;
    void OnGUI()
    {
        float w=420,h=300;Rect r=new Rect((Screen.width-w)*.5f,(Screen.height-h)*.5f,w,h);GUI.Box(r,"SPIDER-MAN VR // NEW YORK");
        GUI.Label(new Rect(r.x+24,r.y+55,w-48,48),"Explore the city in Free Roam. Story missions and boss fights are optional.");
        if(GUI.Button(new Rect(r.x+30,r.y+120,w-60,48),"FREE ROAM — ENTER THE CITY"))SceneManager.LoadScene("CityPrototype");
        if(GUI.Button(new Rect(r.x+30,r.y+180,w-60,38),"BOSS ARENA TEST"))SceneManager.LoadScene("BossArena");
        GUI.Label(new Rect(r.x+30,r.y+235,w-60,30),"Visit the blue Story Mode beacon in the city to begin the campaign.");
        if(GUI.Button(new Rect(r.x+30,r.y+270,w-60,26), showSettings ? "HIDE SETTINGS" : "SETTINGS")) showSettings = !showSettings;
        if(showSettings)
        {
            bool tricks = PlayerPrefs.GetInt("SpiderVR_ButtonBTricks",1)==1;
            bool next = GUI.Toggle(new Rect(r.x+30,r.y+300,w-60,26),tricks,"Button B: flips & tricks (ground + air)");
            if(next!=tricks){PlayerPrefs.SetInt("SpiderVR_ButtonBTricks",next?1:0);PlayerPrefs.Save();}
        }
    }
}
