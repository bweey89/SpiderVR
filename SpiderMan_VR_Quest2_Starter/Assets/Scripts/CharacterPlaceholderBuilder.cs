using UnityEngine;

/// <summary>
/// Creates an unlicensed greybox humanoid for prototype encounters.
/// Replace with original or properly licensed rigged character art before release.
/// </summary>
public class CharacterPlaceholderBuilder : MonoBehaviour
{
    public Material bodyMaterial;
    public Material accentMaterial;
    public bool buildOnStart = true;

    void Start() { if (buildOnStart) Build(); }

    [ContextMenu("Build Placeholder Character")]
    public void Build()
    {
        if (transform.childCount > 0) return;
        Part("Torso", new Vector3(0, 1.25f, 0), new Vector3(0.48f, 0.7f, 0.25f), bodyMaterial);
        Part("Head", new Vector3(0, 1.92f, 0), new Vector3(0.28f, 0.32f, 0.28f), accentMaterial);
        Part("LeftArm", new Vector3(-0.34f, 1.28f, 0), new Vector3(0.18f, 0.65f, 0.18f), accentMaterial);
        Part("RightArm", new Vector3(0.34f, 1.28f, 0), new Vector3(0.18f, 0.65f, 0.18f), accentMaterial);
        Part("LeftLeg", new Vector3(-0.14f, 0.55f, 0), new Vector3(0.2f, 0.75f, 0.22f), bodyMaterial);
        Part("RightLeg", new Vector3(0.14f, 0.55f, 0), new Vector3(0.2f, 0.75f, 0.22f), bodyMaterial);
    }

    void Part(string partName, Vector3 localPosition, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        part.name = partName;
        part.transform.SetParent(transform, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        Renderer r = part.GetComponent<Renderer>();
        if (r != null && mat != null) r.sharedMaterial = mat;
    }
}
