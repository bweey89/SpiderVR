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
    public UnityEvent onCampaignCompleted;
    public bool CampaignComplete => campaign != null && campaign.Length > 0 && CurrentIndex >= campaign.Length;
    public int CurrentIndex { get; private set; }
    public int OptionalIndex { get; private set; }
    const string OptionalSaveKey = "SpiderVR_OptionalIndex_v1";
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
        // Original extended epilogue using recurring Spider-Man themes: rescue, street crime, public trust, science, stealth and difficult choices.
        list.Add(Street("epilogue_01_photo", "The City's Other Side", "A local news desk needs proof of the damage caused by the recent attacks. Reach three rooftops and capture evidence while keeping civilians safe.", 260, points[1]));
        list.Add(Street("epilogue_02_bridge", "The Long Way Down", "A damaged elevated crossing is giving way. Swing between support points, reach stranded commuters and guide them to safety.", 300, points[4]));
        list.Add(Street("epilogue_03_convoy", "No One Left Behind", "A stolen armored vehicle races through crowded streets. Keep pace from the rooftops, clear civilians from its route and stop the getaway crew.", 320, points[2]));
        list.Add(Street("epilogue_04_stealth", "Eyes in the Shadows", "A hidden criminal relay is tracking your movements. Infiltrate the rooftop hideout, avoid its lookouts and disable the transmitters.", 330, points[6]));
        list.Add(Street("epilogue_05_science", "A Brilliant Mistake", "A prototype experiment has destabilized a research lab. Solve the power-routing problem, secure the samples and help the researchers escape.", 350, points[0]));
        list.Add(Street("epilogue_06_blackout", "City Without a Signal", "A coordinated blackout has cut power to several blocks. Restore emergency relays, rescue people trapped in dark buildings and bring the district back online.", 375, points[7]));
        list.Add(Street("epilogue_07_trust", "A Friendly Neighborhood", "Not everyone trusts Spider-Man after the recent destruction. Respond to emergency calls, stop street crimes without endangering bystanders and earn back the neighborhood's confidence.", 390, points[3]));
        list.Add(Street("epilogue_08_chase", "Above the Traffic", "A crew is moving stolen experimental tech across the city. Follow their route from the rooftops, web up road hazards and recover the cargo.", 410, points[5]));
        list.Add(Street("epilogue_09_rescue", "The Weight of the City", "A construction accident has left workers stranded high above the street. Use careful web lines and fast traversal to reach every worker and secure the site.", 430, points[4]));
        list.Add(Street("epilogue_10_symbiote", "A Voice in the Suit", "The strange suit reacts whenever danger rises. Investigate the signal drawing it toward an abandoned facility, protect the staff and decide whether power is worth the risk.", 460, points[0]));
        list.Add(Boss("epilogue_11_electro", "Rematch: Living Current", "The blackout was only a test. Face the returning energy threat at the power station and prevent another citywide outage.", SpiderBossType.Electro, 600));
        list.Add(Street("epilogue_12_aftermath", "Small Acts, Big City", "With the power restored, patrol the neighborhood, help residents, stop opportunistic crimes and collect evidence against the people funding the attacks.", 500, points[2]));
        list.Add(Street("epilogue_13_final_signal", "One More Call", "A new emergency signal appears beyond the district. Check the rooftops, secure the last clues and prepare the city for whatever comes next.", 550, points[7]));
        list.Add(Street("epilogue_14_train", "The Last Stop", "A runaway train is racing toward a crowded station. Get close and rapidly pull either controller trigger to fire web lines and slow it before it reaches the platform!", 700, points[4]));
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
        OptionalIndex = optionalMissions != null && optionalMissions.Length > 0
            ? Mathf.Clamp(PlayerPrefs.GetInt(OptionalSaveKey, 0), 0, optionalMissions.Length - 1) : 0;
        if (onMissionStarted == null) onMissionStarted = new UnityEvent<string>();
        if (onMissionCompleted == null) onMissionCompleted = new UnityEvent<string>();
        if (onCampaignCompleted == null) onCampaignCompleted = new UnityEvent();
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
            if(mission.id=="chapter_19_boss") progress.UnlockSymbiote();
        }
        if(activeBoss) activeBoss.onDefeated.RemoveListener(CompleteCurrentMission);
        activeBoss=null;
        if (wasOptional && optionalMissions != null && optionalMissions.Length > 0)
        {
            OptionalIndex = (OptionalIndex + 1) % optionalMissions.Length;
            PlayerPrefs.SetInt(OptionalSaveKey, OptionalIndex);
            PlayerPrefs.Save();
        }
        onMissionCompleted?.Invoke(mission.title+" complete! +"+mission.rewardXP+" XP");
        if (!wasOptional)
        {
            CurrentIndex=Mathf.Min(CurrentIndex+1,campaign.Length);
            PlayerPrefs.SetInt(SaveKey,CurrentIndex); PlayerPrefs.Save();
            if (CampaignComplete)
            {
                onCampaignCompleted?.Invoke();
                Debug.Log("SPIDERVR STORY COMPLETE: The city is safe for now. Campaign progress has been saved.");
            }
        }
    }
    void OnGUI()
    {
        if (CampaignComplete && !MissionActive)
        {
            GUIStyle ending = new GUIStyle(GUI.skin.box);
            ending.fontSize = 24; ending.alignment = TextAnchor.MiddleCenter;
            ending.wordWrap = true; ending.normal.textColor = Color.white;
            GUI.Box(new Rect(Screen.width * .5f - 260f, 24f, 520f, 110f),
                "STORY MODE COMPLETE\\nThe city is safe for now. Your progress is saved. Optional villain investigations remain available.", ending);
        }
        if (!MissionActive || CurrentMission == null) return;

        const float panelWidth = 430f;
        const float panelHeight = 76f;
        GUIStyle panel = new GUIStyle(GUI.skin.box);
        panel.fontSize = 22;
        panel.alignment = TextAnchor.MiddleCenter;
        panel.wordWrap = true;
        panel.normal.textColor = Color.white;

        GUI.Box(new Rect(Screen.width - panelWidth - 20f, 20f, panelWidth, panelHeight),
            "CURRENT MISSION\n" + CurrentMission.title, panel);
    }

    public void ResetCampaign()
    {
        CurrentIndex=0; OptionalIndex=0; MissionActive=false; ActiveMission=null;
        activeMissionIsOptional=false; activeBoss=null;
        PlayerPrefs.SetInt(SaveKey,0); PlayerPrefs.SetInt(OptionalSaveKey,0); PlayerPrefs.Save();
    }
}
