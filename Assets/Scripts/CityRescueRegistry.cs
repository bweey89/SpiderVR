using UnityEngine;
using UnityEngine.Events;

public class CityRescueRegistry : MonoBehaviour
{
    public static CityRescueRegistry Instance { get; private set; }
    public UnityEvent onCivilianRescued;
    public int rescuedCount;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public static void RegisterRescue()
    {
        if (Instance == null) return;
        Instance.rescuedCount++;
        Instance.onCivilianRescued?.Invoke();
    }
}
