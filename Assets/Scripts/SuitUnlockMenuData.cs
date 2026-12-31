using UnityEngine;

/// <summary>Small suit selection helper for a UI list. Visual suit assets must be assigned separately.</summary>
public class SuitUnlockMenuData : MonoBehaviour
{
    public PlayerProgression progression;
    public string selectedSuitId = "classic";

    public bool SelectSuit(string suitId)
    {
        if (progression == null || !progression.IsSuitUnlocked(suitId)) return false;
        selectedSuitId = suitId;
        return true;
    }
}
