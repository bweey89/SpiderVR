using UnityEngine;
using System;

[CreateAssetMenu(menuName="Spider VR/Suit Catalog")]
public class SuitCatalog : ScriptableObject
{
    [Serializable] public class Suit
    {
        public string id, displayName, unlockCondition, visualNotes;
        public bool unlockedAtStart;
        public Material firstPersonMaterial;
        public GameObject suitPrefab;
    }

    // Add the Brand New Day suit as a catalog entry. Assign its finished
    // first-person material and suit prefab in the Unity Inspector when assets exist.
    public Suit[] suits =
    {
        new Suit {
            id = "brand_new_day",
            displayName = "Brand New Day Suit",
            unlockCondition = "Complete the Brand New Day story chapter",
            unlockedAtStart = false,
            visualNotes = "Original red-and-blue Spider-Man suit inspired by the Brand New Day era; create original geometry and textures."
        },
        new Suit {
            id = "classic",
            displayName = "Classic Red and Blue",
            unlockCondition = "Available from the start",
            unlockedAtStart = true,
            visualNotes = "Classic red-and-blue web-patterned suit."
        }
    };
}
