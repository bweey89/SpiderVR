using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

/// <summary>
/// Sequential open-city campaign. Street missions, rescues and investigations always
/// precede their related boss encounter; a boss is never spawned merely because a scene loads.
/// </summary>
public class StoryCampaignDirector : MonoBehaviour
{
    [Serializable] public class MissionEntry
    {
        public string id, title, briefing;
        public SpiderBossType boss;
        public bool hasBoss;
        public int rewardXP;
        public Vector3 objectiveOffset;
    }

    public MissionEntry[] campaign = BuildCampaign();
    public MissionEntry[] optionalMissions = BuildOptionalMissions();
    public UnityEvent<string> onMissionStarted, onMissionCompleted;
    public int CurrentIndex { get; private set; }
    public bool MissionActive { get; private set; }
    public MissionEntry ActiveMission { get; private set; }
    public MissionEntry CurrentMission => ActiveMission != null ? ActiveMission : (CurrentIndex < campaign.Length ? campaign[CurrentIndex] : null);
    BossCombatant activeBoss;
    bool activeMissionIsOptional;
    const string SaveKey = "SpiderVR_CampaignIndex_v3";

    static MissionEntry Street(string id, string title, string briefing, int xp, Vector3 offset)
    { return new MissionEntry { id=id, title=title, briefing=briefing, hasBoss=false, rewardXP=xp, objectiveOffset=offset }; }
    static MissionEntry Boss(string id, string title, string briefing, SpiderBossType type, int xp)
    { return new MissionEntry { id=id, title=title, briefing=briefing, hasBoss=true, boss=type, rewardXP=xp }; }

    static MissionEntry[] BuildCampaign()
    {
        var list = new List<MissionEntry>();
        Vector3[] points = { new Vector3(55,0,18.5f), new Vector3(-55,0,73.5f), new Vector3(55,0,-36.5f), new Vector3(-110,0,-36.5f), new Vector3(0,0,110), new Vector3(110,0,55), new Vector3(-110,0,0), new Vector3(0,0,-110) };
        string[] streetTitles = { "First Response", "A Neighborhood in Need", "Rooftop Evidence", "Power Grid Emergency", "Missing Delivery", "Evacuation Route", "The Silent Alarm", "A Lead in the Alley", "Emergency Broadcast", "Protect the Block", "The Stolen Research", "A Trail of Damage" };
        string[] streetBriefings = {
            "Respond to a street emergency. Reach the marked block and help the residents.",
            "Rescue civilians and check the surrounding buildings for anyone trapped.",
            "Investigate a rooftop evidence cache and recover the device left behind.",
            "Reach the damaged relay and stabilize the neighborhood power supply.",
            "Track down a missing emergency delivery before the situation gets worse.",
            "Clear the evacuation route and make sure the block is safe.",
            "Investigate a silent alarm and identify what was taken.",
            "Follow the clues through the alley and report what you find.",
            "Restore the emergency broadcast relay on the marked rooftop.",
            "Protect the block from a wave of street trouble and assist civilians.",
            "Recover stolen research before it can be moved out of the district.",
            "Survey the damage and collect evidence about the attacker."
        };
        // A gradual opening: the player learns traversal, rescue and investigation before the first boss.
        for (int i=0;i<4;i++) list.Add(Street("prologue_"+i, streetTitles[i], streetBriefings[i], 150+i*25, points[i]));

        SpiderBossType[] villains = {
            SpiderBossType.Electro, SpiderBossType.Shocker, SpiderBossType.GreenGoblin, SpiderBossType.Hobgoblin,
            SpiderBossType.DoctorOctopus, SpiderBossType.Vulture, SpiderBossType.Rhino, SpiderBossType.Scorpion,
            SpiderBossType.Lizard, SpiderBossType.Kraven, SpiderBossType.Mysterio, SpiderBossType.Sandman,
            SpiderBossType.Tombstone, SpiderBossType.Hammerhead, SpiderBossType.Silvermane, SpiderBossType.Prowler,
            SpiderBossType.MisterNegative, SpiderBossType.Carnage, SpiderBossType.Venom, SpiderBossType.HydroMan,
            SpiderBossType.MoltenMan, SpiderBossType.Beetle, SpiderBossType.Taskmaster, SpiderBossType.Morlun,
            SpiderBossType.Swarm, SpiderBossType.TheSpot, SpiderBossType.Jackal, SpiderBossType.Kingpin
        };
        string[] villainBrief = {
            "A power surge is spreading across the district. Trace the source and stop the attacker.",
            "A series of precision robberies points to a new weapon. Secure the evidence first.",
            "A glider attack has been reported. Evacuate the rooftops and follow the flight path.",
            "Explosive devices have been planted around the neighborhood. Disarm the traps.",
            "A laboratory break-in left dangerous machinery active. Shut down the security systems.",
            "An aerial attacker is targeting supply routes. Rescue the stranded workers.",
            "A convoy is trapped in the street. Clear the route before the armored threat arrives.",
            "Residents report a strange mechanical tail and poisoned equipment. Find the source.",
            "Something is moving through the park and nearby walls. Track the unusual claw marks.",
            "A hunter is stalking people across the district. Find the hidden trail and warn the targets.",
            "Witnesses are seeing things that cannot be real. Investigate the rooftop projector network.",
            "A construction site is collapsing. Rescue workers and secure the unstable ground.",
            "A protected shipment is being moved through the waterfront. Intercept the crew.",
            "A series of heavy assaults has left the docks damaged. Identify the gang leader.",
            "The criminal network is moving weapons through the city. Stop the transfer.",
            "A stealth device is disrupting police communications. Find and disable the relay.",
            "A mysterious thief is leaving clues across the rooftops. Follow the trail carefully.",
            "People are reporting impostors. Verify the witness reports and uncover the disguise operation.",
            "A wave of corrupted energy is spreading. Stabilize the affected block.",
            "A violent symbiote-like creature has been seen near the abandoned lab. Secure the perimeter.",
            "The symbiote threat has grown stronger. Protect the district and prepare for a major encounter.",
            "A water main has ruptured into a dangerous flood. Rescue civilians and close the valves.",
            "A chemical furnace is overheating. Shut down the plant before the fire spreads.",
            "An armored flyer is attacking the transit line. Evacuate passengers and disable the weapons.",
            "A masked fighter is copying Spider-Man's moves. Recover the combat recordings.",
            "An unknown energy predator is draining power from the city. Track its feeding sites.",
            "A strange moving cloud is disrupting the streets. Protect civilians and identify its pattern.",
            "Portals are appearing around the district. Place stabilizers at the marked locations.",
            "A series of nighttime attacks has left unusual evidence. Investigate the rooftops.",
            "A research facility has been compromised. Recover the samples before they are taken.",
            "A dangerous vigilante is targeting witnesses. Protect the remaining witnesses.",
            "Explosive lantern devices have been found on rooftops. Disarm them and trace their maker.",
            "A masked attacker is using unusual climbing gear. Follow the rooftop route.",
            "A giant rolling machine is damaging the avenue. Clear civilians from its path.",
            "Modified vehicles are racing through the district. Stop the illegal street operation.",
            "Multiple lookalike attackers have been reported. Identify the real threat.",
            "A psychic warning has appeared in the city's emergency network. Investigate the signal.",
            "The criminal organization behind the attacks is exposed. Follow the money to its leader."
        };
        for (int i=0;i<villains.Length;i++)
        {
            int p = (i+4) % points.Length;
            list.Add(Street("chapter_"+(i+1)+"_setup", streetTitles[(i+4)%streetTitles.Length], villainBrief[i], 180+i*8, points[p]));
            list.Add(Boss("chapter_"+(i+1)+"_boss", "Confrontation: "+villains[i], "The investigation has led to a direct confrontation. Defeat the enemy and survive their escalating attack phases.", villains[i], 350+i*18));
        }
        return list.ToArray();
    }

    static MissionEntry[] BuildOptionalMissions()
    {
        SpiderBossType[] optional = {
            SpiderBossType.BlackCat, SpiderBossType.Chameleon, SpiderBossType.Morbius,
            SpiderBossType.SinEater, SpiderBossType.JackOLantern, SpiderBossType.Tarantula,
            SpiderBossType.BigWheel, SpiderBossType.Overdrive, SpiderBossType.Doppelganger,
            SpiderBossType.MadameWeb
        };
        var list = new List<MissionEntry>();
        for (int i=0;i<optional.Length;i++)
        {
            SpiderBossType villain=optional[i];
            list.Add(Street("side_"+(i+1)+"_setup", "Optional: "+villain+" sighting",
                "A side investigation has uncovered a lead. Follow the clues if you want to take on this extra threat.", 220, new Vector3((i%4)*55-82,0,(i/4)*65-65)));
            list.Add(Boss("side_"+(i+1)+"_boss", "Optional Confrontation: "+villain,
                "This encounter is optional. Find its lead in the city and defeat the villain for bonus experience.", villain, 500+i*25));
        }
        return list.ToArray();
    }

    void Awake()
    {
        if (campaign == null) campaign = BuildCampaign();
        CurrentIndex = Mathf.Clamp(PlayerPrefs.GetInt(SaveKey, 0), 0, campaign.Length);
        if (onMissionStarted == null) onMissionStarted = new UnityEvent<string>();
        if (onMissionCompleted == null) onMissionCompleted = new UnityEvent<string>();
    }
    public void StartCurrentMission()
    {
        if (MissionActive || CurrentMission == null) return;
        activeMissionIsOptional=false; ActiveMission=campaign[CurrentIndex]; MissionActive=true;
        onMissionStarted?.Invoke(CurrentMission.title+" — "+CurrentMission.briefing);
    }
    public bool StartOptionalMission(int optionalIndex)
    {
        if (MissionActive || optionalMissions == null || optionalIndex < 0 || optionalIndex >= optionalMissions.Length) return false;
        activeMissionIsOptional=true; ActiveMission=optionalMissions[optionalIndex]; MissionActive=true;
        onMissionStarted?.Invoke(CurrentMission.title+" — "+CurrentMission.briefing+" (Optional)");
        return true;
    }
    public bool BindBossEncounter(BossCombatant boss, Transform playerTarget)
    {
        if (!MissionActive || CurrentMission == null || !CurrentMission.hasBoss || !boss) return false;
        if (activeBoss && activeBoss != boss && !activeBoss.Defeated) return false;
        if (activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission);
        activeBoss=boss; activeBoss.bossType=CurrentMission.boss; activeBoss.target=playerTarget;
        activeBoss.onDefeated.AddListener(CompleteCurrentMission);
        var presentation=activeBoss.GetComponent<ProceduralBossPresentation>(); if(presentation) presentation.PlayIntroduction();
        return true;
    }
    public void AbortMission()
    { if(activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission); activeBoss=null; MissionActive=false; ActiveMission=null; activeMissionIsOptional=false; }
    public void CompleteCurrentMission()
    {
        if (!MissionActive || CurrentMission == null) return;
        MissionEntry mission=CurrentMission; bool wasOptional=activeMissionIsOptional; MissionActive=false; ActiveMission=null; activeMissionIsOptional=false;
        PlayerProgression progress=FindObjectOfType<PlayerProgression>();
        if(progress)
        {
            progress.AddExperience(mission.rewardXP);
            if(mission.id=="chapter_3_boss") progress.UnlockSuitFromStory("brand_new_day");
            if(mission.id=="chapter_21_boss") progress.UnlockSymbiote();
        }
        if(activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission);
        activeBoss=null;
        onMissionCompleted?.Invoke(mission.title+" complete! +"+mission.rewardXP+" XP");
        if (!wasOptional)
        {
            CurrentIndex=Mathf.Min(CurrentIndex+1,campaign.Length);
            PlayerPrefs.SetInt(SaveKey,CurrentIndex); PlayerPrefs.Save();
        }
    }
    public void ResetCampaign()
    { CurrentIndex=0; MissionActive=false; ActiveMission=null; activeMissionIsOptional=false; activeBoss=null; PlayerPrefs.SetInt(SaveKey,0); PlayerPrefs.Save(); }
}
