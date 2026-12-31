using UnityEngine;

/// <summary>World-space text. A TextMesh created from code is invisible until it has a font and material.</summary>
public static class VRText
{
    public static void Apply(TextMesh text)
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = font;
        text.GetComponent<MeshRenderer>().sharedMaterial = font.material;
    }
}
