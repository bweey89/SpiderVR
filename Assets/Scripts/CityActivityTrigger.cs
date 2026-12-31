using UnityEngine;

public class CityActivityTrigger : MonoBehaviour
{
    public PlayerProgression progression;
    public int xpReward = 100;
    public string activityName;
    public bool civilianRescue;
    bool complete;

    string Key => "SpiderVR_Activity_" + activityName;

    void Start()
    {
        if (PlayerPrefs.GetInt(Key, 0) == 1) gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (complete) return;
        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<CharacterController>() != null
            || other.GetComponentInParent<Quest2NativeXRDriver>() != null;
        if (!isPlayer) return;

        complete = true;
        PlayerPrefs.SetInt(Key, 1); PlayerPrefs.Save();
        if (progression) progression.AddExperience(xpReward);
        if (civilianRescue) CityRescueRegistry.RegisterRescue();
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
        gameObject.SetActive(false);
        Debug.Log(activityName + " complete. +" + xpReward + " XP");
    }
}
