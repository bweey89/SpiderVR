using UnityEngine;

/// <summary>
/// Add to a civilian's child trigger collider. When the player enters, the civilian is rescued.
/// Set the trigger's layer/tag rules to match your XR player rig.
/// </summary>
public class CivilianRescueTrigger : MonoBehaviour
{
    public CityPedestrianNPC pedestrian;
    public string playerTag = "Player";
    public bool requireButtonPress;
    bool playerNearby;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerNearby = true;
        if (!requireButtonPress) Rescue();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag)) playerNearby = false;
    }

    public void RescueFromButton()
    {
        if (playerNearby) Rescue();
    }

    void Rescue()
    {
        if (pedestrian != null) pedestrian.Rescue();
        playerNearby = false;
    }
}
