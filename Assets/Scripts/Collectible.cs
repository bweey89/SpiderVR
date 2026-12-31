using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string collectibleId;
    public int experienceReward = 25;
    public PlayerProgression progression;
    private bool collected;

    string Key => "SpiderVR_Collected_" + collectibleId;

    void Start()
    {
        if (!string.IsNullOrEmpty(collectibleId) && PlayerPrefs.GetInt(Key, 0) == 1) gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<CharacterController>() != null
            || other.GetComponentInParent<Quest2NativeXRDriver>() != null;
        if (!isPlayer) return;

        collected = true;
        if (!string.IsNullOrEmpty(collectibleId)) { PlayerPrefs.SetInt(Key, 1); PlayerPrefs.Save(); }
        if (progression == null)
            progression = FindObjectOfType<PlayerProgression>();
        if (progression != null)
            progression.AddExperience(experienceReward);
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
        gameObject.SetActive(false);
    }
}
