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
        rescuedCount = PlayerPrefs.GetInt("SpiderVR_Rescues", 0);
    }

    public static void RegisterRescue()
    {
        if (Instance == null) return;
        Instance.rescuedCount++;
        PlayerPrefs.SetInt("SpiderVR_Rescues", Instance.rescuedCount);
        Instance.onCivilianRescued?.Invoke();
    }
}
