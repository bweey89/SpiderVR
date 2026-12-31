using UnityEngine;
using UnityEngine.Events;
using System;

[CreateAssetMenu(menuName="Spider VR/Story Mission",fileName="StoryMission")]
public class StoryMission : ScriptableObject
{
    public string missionId="mission_01";
    public string title="A Strange Signal";
    [TextArea] public string briefing="Investigate the disturbance in the city.";
    public SpiderBossType boss;
    public bool hasBossEncounter;
    public int rewardXP=250;
}

/// <summary>Story progression with optional waypoint chapters, sequential boss encounters, rewards and persistent state.</summary>
public class StoryCampaignDirector : MonoBehaviour
{
    [Serializable] public class MissionEntry { public string id,title,briefing; public SpiderBossType boss; public bool hasBoss; public int rewardXP; public Vector3 objectiveOffset; }
    public MissionEntry[] campaign = new MissionEntry[] {
        new MissionEntry{id="00_rescue",title="First Response",briefing="Visit the marked street corner and check the reported neighborhood emergency.",hasBoss=false,rewardXP=150,objectiveOffset=new Vector3(38,0,28)},
        new MissionEntry{id="01_signal",title="A Strange Signal",briefing="Investigate unusual energy readings above the rooftops.",boss=SpiderBossType.Electro,hasBoss=true,rewardXP=300},
        new MissionEntry{id="02_arms",title="Arms Race",briefing="Stop an armored heist and confront the tentacle-equipped scientist.",boss=SpiderBossType.DoctorOctopus,hasBoss=true,rewardXP=400},
        new MissionEntry{id="02b_evidence",title="Evidence on the Rooftops",briefing="Visit the rooftop marker and recover the evidence cache.",hasBoss=false,rewardXP=200,objectiveOffset=new Vector3(-48,0,62)},
        new MissionEntry{id="03_goblin",title="Goblin's Welcome",briefing="Intercept a glider attack over the city.",boss=SpiderBossType.GreenGoblin,hasBoss=true,rewardXP=500},
        new MissionEntry{id="03b_evacuation",title="Neighborhood Evacuation",briefing="Reach the evacuation checkpoint and confirm the route is clear.",hasBoss=false,rewardXP=225,objectiveOffset=new Vector3(72,0,-36)},
        new MissionEntry{id="04_rampage",title="Heavy Traffic",briefing="Protect civilians from a charging armored threat.",boss=SpiderBossType.Rhino,hasBoss=true,rewardXP=500},
        new MissionEntry{id="04b_drone",title="Drone Sweep",briefing="Reach the signal marker and shut down the surveillance relay.",hasBoss=false,rewardXP=250,objectiveOffset=new Vector3(-82,0,-42)},
        new MissionEntry{id="05_mirage",title="Smoke and Mirrors",briefing="Find the source of the citywide illusion event.",boss=SpiderBossType.Mysterio,hasBoss=true,rewardXP=600},
        new MissionEntry{id="06_black_suit",title="The Hunger",briefing="Confront the symbiote threat and unlock its power.",boss=SpiderBossType.Venom,hasBoss=true,rewardXP=800},
        new MissionEntry{id="07_wings",title="Wings Over the City",briefing="Track down the aerial threat and stop its attack run.",boss=SpiderBossType.Vulture,hasBoss=true,rewardXP=650},
        new MissionEntry{id="08_sting",title="Tail of the Scorpion",briefing="Face the Scorpion and survive his venomous assault.",boss=SpiderBossType.Scorpion,hasBoss=true,rewardXP=700},
        new MissionEntry{id="09_kingpin",title="The Kingpin's Gambit",briefing="Bring down the crime boss behind the city's latest wave of trouble.",boss=SpiderBossType.Kingpin,hasBoss=true,rewardXP=900}
    };
    public UnityEvent<string> onMissionStarted, onMissionCompleted;
    public int CurrentIndex {get; private set;}
    public bool MissionActive {get; private set;}
    BossCombatant activeBoss;
    // Versioned key keeps the older six-boss save index from pointing at the wrong chapter
    // after the expanded side missions and new villains were added.
    const string SaveKey="SpiderVR_CampaignIndex_v2";
    void Awake()
    {
        if (campaign == null) campaign = new MissionEntry[0];
        CurrentIndex = Mathf.Clamp(PlayerPrefs.GetInt(SaveKey, 0), 0, campaign.Length);
        if (onMissionStarted == null) onMissionStarted = new UnityEvent<string>();
        if (onMissionCompleted == null) onMissionCompleted = new UnityEvent<string>();
    }
    public MissionEntry CurrentMission => CurrentIndex<campaign.Length ? campaign[CurrentIndex] : null;
    public void StartCurrentMission() { if (MissionActive || CurrentMission==null) return; MissionActive=true; onMissionStarted?.Invoke(CurrentMission.title+" — "+CurrentMission.briefing); }
    public bool BindBossEncounter(BossCombatant boss, Transform playerTarget)
    {
        if (!MissionActive || CurrentMission == null || !CurrentMission.hasBoss || !boss) return false;
        // One live encounter is permitted per story chapter.
        if (activeBoss && activeBoss != boss && !activeBoss.Defeated) return false;
        if (activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission);
        activeBoss=boss; activeBoss.bossType=CurrentMission.boss; activeBoss.target=playerTarget;
        activeBoss.onDefeated.AddListener(CompleteCurrentMission);
        var presentation=activeBoss.GetComponent<ProceduralBossPresentation>(); if(presentation) presentation.PlayIntroduction();
        return true;
    }
    public void CompleteCurrentMission()
    {
        if (!MissionActive || CurrentMission == null) return;
        // Ignore duplicate defeat callbacks and never advance more than one chapter.
        var mission = CurrentMission;
        MissionActive = false;
        PlayerProgression progress=FindObjectOfType<PlayerProgression>();
        if(progress)
        {
            progress.AddExperience(mission.rewardXP);
            if(mission.id=="03_goblin") progress.UnlockSuitFromStory("brand_new_day");
            if(mission.id=="06_black_suit") progress.UnlockSymbiote();
        }
        if(activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission);
        activeBoss=null;
        onMissionCompleted?.Invoke(mission.title+" complete! +"+mission.rewardXP+" XP");
        CurrentIndex = Mathf.Min(CurrentIndex + 1, campaign.Length);
        PlayerPrefs.SetInt(SaveKey, CurrentIndex);
        PlayerPrefs.Save();
    }
    public void ResetCampaign() { CurrentIndex=0; MissionActive=false; PlayerPrefs.SetInt(SaveKey,0); PlayerPrefs.Save(); }
}
