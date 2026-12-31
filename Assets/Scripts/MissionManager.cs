using System;
using System.Collections.Generic;
using UnityEngine;

public enum MissionStatus { Locked, Available, Active, Completed }

[Serializable]
public class MissionData
{
    public string id;
    public string title;
    [TextArea] public string description;
    public MissionStatus status;
    public int xpReward = 100;
    public string suitRewardId;
    public bool unlockSymbiote;
}

public class MissionManager : MonoBehaviour
{
    public List<MissionData> missions = new List<MissionData>();
    public PlayerProgression progression;
    public event Action OnMissionsChanged;

    public bool StartMission(string id)
    {
        MissionData m = missions.Find(x => x.id == id);
        if (m == null || (m.status != MissionStatus.Available && m.status != MissionStatus.Active))
            return false;
        m.status = MissionStatus.Active;
        OnMissionsChanged?.Invoke();
        return true;
    }

    public bool CompleteMission(string id)
    {
        MissionData m = missions.Find(x => x.id == id);
        if (m == null || m.status != MissionStatus.Active) return false;
        m.status = MissionStatus.Completed;
        if (progression != null)
        {
            progression.AddExperience(m.xpReward);
            if (!string.IsNullOrEmpty(m.suitRewardId)) progression.UnlockSuitFromStory(m.suitRewardId);
            if (m.unlockSymbiote) progression.UnlockSymbiote();
        }
        OnMissionsChanged?.Invoke();
        return true;
    }

    public void MakeAvailable(string id)
    {
        MissionData m = missions.Find(x => x.id == id);
        if (m != null && m.status == MissionStatus.Locked)
        {
            m.status = MissionStatus.Available;
            OnMissionsChanged?.Invoke();
        }
    }
}
