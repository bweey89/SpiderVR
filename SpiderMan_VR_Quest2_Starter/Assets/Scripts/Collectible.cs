using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string collectibleId;
    public int experienceReward = 25;
    public PlayerProgression progression;
    private bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        bool isPlayer = other.CompareTag("Player")
            || other.GetComponentInParent<CharacterController>() != null
            || other.GetComponentInParent<Quest2NativeXRDriver>() != null;
        if (!isPlayer) return;

        collected = true;
        if (progression == null)
            progression = FindObjectOfType<PlayerProgression>();
        if (progression != null)
            progression.AddExperience(experienceReward);
        var save = FindObjectOfType<ProgressSaveSystem>();
        if (save) save.Save();
        gameObject.SetActive(false);
    }
}
