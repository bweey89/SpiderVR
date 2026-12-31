using System;
using System.IO;
using UnityEngine;

/// <summary>Local JSON save for XP, level, Symbiote unlock and suit unlock states.</summary>
public class ProgressSaveSystem : MonoBehaviour
{
    [Serializable] class SaveData { public int experience, level; public bool symbioteUnlocked; public string[] unlockedSuits; }
    public PlayerProgression progression;
    void Awake() { Load(); } // before other components read unlocks in Start
    public string SaveFile => Path.Combine(Application.persistentDataPath, "spidervr_save.json");
    public void Save()
    {
        if (!progression) return;
        SaveData data = new SaveData { experience = progression.experience, level = progression.level, symbioteUnlocked = progression.symbioteUnlocked };
        System.Collections.Generic.List<string> ids = new System.Collections.Generic.List<string>();
        foreach (var suit in progression.suits) if (suit.unlocked) ids.Add(suit.id);
        data.unlockedSuits = ids.ToArray();
        File.WriteAllText(SaveFile, JsonUtility.ToJson(data, true));
    }
    public void Load()
    {
        if (!progression || !File.Exists(SaveFile)) return;
        SaveData data;
        try { data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SaveFile)); }
        catch (Exception e) { Debug.LogWarning("Save file unreadable, starting fresh: " + e.Message); return; }
        if (data == null) return;
        progression.experience = Mathf.Max(0, data.experience); progression.level = Mathf.Max(1, data.level); progression.symbioteUnlocked = data.symbioteUnlocked;
        foreach (var suit in progression.suits) suit.unlocked = Array.IndexOf(data.unlockedSuits ?? new string[0], suit.id) >= 0;
        progression.NotifyProgressChanged();
    }
    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() { Save(); }
}
