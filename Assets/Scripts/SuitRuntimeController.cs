using UnityEngine;
using UnityEngine.Events;

/// <summary>Runtime suit selection. Applies catalog material to assigned first-person renderers and swaps optional suit prefab.</summary>
public class SuitRuntimeController : MonoBehaviour
{
    public SuitCatalog catalog;
    public PlayerProgression progression;
    public Renderer[] firstPersonRenderers;
    public Transform suitVisualRoot;
    public string selectedSuitId = "classic";
    public UnityEvent onSuitChanged, onLockedSuitRejected;
    GameObject activeVisual;
    public bool Select(string id)
    {
        if (!catalog || catalog.suits == null) return false;
        SuitCatalog.Suit suit = System.Array.Find(catalog.suits, x => x != null && x.id == id);
        if (suit == null || (progression && !progression.IsSuitUnlocked(id))) { onLockedSuitRejected?.Invoke(); return false; }
        selectedSuitId = id;
        if (suit.firstPersonMaterial) foreach (Renderer r in firstPersonRenderers) if (r) r.sharedMaterial = suit.firstPersonMaterial;
        if (activeVisual) Destroy(activeVisual);
        if (suit.suitPrefab && suitVisualRoot) { activeVisual = Instantiate(suit.suitPrefab, suitVisualRoot); activeVisual.transform.localPosition = Vector3.zero; activeVisual.transform.localRotation = Quaternion.identity; }
        onSuitChanged?.Invoke(); return true;
    }
    public void SelectClassic() { Select("classic"); }
    public void SelectBrandNewDay() { Select("brand_new_day"); }
}
