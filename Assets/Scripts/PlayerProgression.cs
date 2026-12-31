using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Serializable] public class Suit
    {
        public string id;
        public string displayName;
        public int unlockLevel;
        public bool unlocked;
    }

    public int experience;
    public int level = 1;
    public bool symbioteUnlocked;
    public List<Suit> suits = new List<Suit>();

    public event Action OnProgressChanged;

    public void AddExperience(int amount)
    {
        experience = Mathf.Max(0, experience + amount);
        int newLevel = 1 + experience / 250;
        if (newLevel != level) level = newLevel;
        UnlockEligibleSuits();
        OnProgressChanged?.Invoke();
    }

    public void RemoveExperience(int amount)
    {
        experience = Mathf.Max(0, experience - Mathf.Max(0, amount));
        level = 1 + experience / 250;
        OnProgressChanged?.Invoke();
    }

    public bool IsSuitUnlocked(string id)
    {
        Suit suit = suits.Find(s => s.id == id);
        return suit != null && suit.unlocked;
    }

    public bool UnlockSuit(string id)
    {
        Suit suit = suits.Find(s => s.id == id);
        if (suit == null || level < suit.unlockLevel) return false;
        suit.unlocked = true;
        OnProgressChanged?.Invoke();
        return true;
    }

    // Story rewards can unlock a suit independently of XP/level gates.
    public bool UnlockSuitFromStory(string id)
    {
        Suit suit = suits.Find(s => s.id == id);
        if (suit == null) return false;
        if (!suit.unlocked) { suit.unlocked = true; OnProgressChanged?.Invoke(); }
        return true;
    }

    public void UnlockSymbiote()
    {
        symbioteUnlocked = true;
        OnProgressChanged?.Invoke();
    }

    public void NotifyProgressChanged() { OnProgressChanged?.Invoke(); }

    void UnlockEligibleSuits()
    {
        foreach (Suit suit in suits)
            if (level >= suit.unlockLevel) suit.unlocked = true;
    }
}
