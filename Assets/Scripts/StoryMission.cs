using UnityEngine;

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
