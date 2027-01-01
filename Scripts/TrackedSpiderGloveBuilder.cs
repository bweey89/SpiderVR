using UnityEngine;

/// <summary>
/// Replaces weapon-shaped controller placeholders with compact, articulated-looking
/// red/blue web-hero gloves. All geometry is generated locally and collider-free.
/// </summary>
public sealed class TrackedSpiderGloveBuilder : MonoBehaviour
{
    public Transform leftAnchor, rightAnchor;
    public bool buildOnStart = true;
    Material red, blue, dark, silver, lens;

    void Start()
    {
        if (!buildOnStart) return;
        red = MakeMat(new Color(.72f,.025f,.045f), .18f);
        blue = MakeMat(new Color(.018f,.065f,.24f), .28f);
        dark = MakeMat(new Color(.012f,.018f,.03f), .12f);
        silver = MakeMat(new Color(.34f,.40f,.48f), .72f);
        lens = MakeMat(new Color(.72f,.9f,1f), .38f, true);
        BuildHand(leftAnchor, "Left");
        BuildHand(rightAnchor, "Right");
    }

    Material MakeMat(Color color, float metallic, bool glow = false)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        var material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", .48f);
        if (glow && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * .32f);
        }
        return material;
    }

    void BuildHand(Transform anchor, string side)
    {
        if (!anchor) return;

        // Remove only known legacy weapon/placeholder visuals; preserve the tracked pose.
        string[] legacy = { "LeftSpiderArm", "RightSpiderArm", "LeftWebShooter",
            "RightWebShooter", "WebShooter", "WeaponHand", "GunHand" };
        for (int i = anchor.childCount - 1; i >= 0; i--)
        {
            Transform child = anchor.GetChild(i);
            for (int n = 0; n < legacy.Length; n++)
                if (child.name == legacy[n]) { Destroy(child.gameObject); break; }
        }
        if (anchor.Find(side + "HeroGlove")) return;

        Transform root = new GameObject(side + "HeroGlove").transform;
        root.SetParent(anchor, false);
        root.localPosition = new Vector3(0f, -.012f, .012f);
        root.localRotation = Quaternion.identity;

        // Forearm sleeve and a narrow cuff make the hand read as part of a suit.
        Part(root, "BlueForearmSleeve", PrimitiveType.Capsule,
            new Vector3(0f, 0f, -.135f), new Vector3(.105f,.12f,.205f), blue, Quaternion.Euler(90f,0f,0f));
        Part(root, "RedWristTransition", PrimitiveType.Sphere,
            new Vector3(0f, 0f, -.035f), new Vector3(.112f,.105f,.095f), red);
        Part(root, "WristCuff", PrimitiveType.Cylinder,
            new Vector3(0f, 0f, -.012f), new Vector3(.112f,.018f,.112f), silver,
            Quaternion.Euler(90f,0f,0f));

        // Palm is broad and slightly tapered visually, with raised knuckle pads.
        Part(root, "GlovePalm", PrimitiveType.Sphere,
            new Vector3(0f, 0f, .055f), new Vector3(.145f,.065f,.125f), red);
        Part(root, "BackhandArmor", PrimitiveType.Sphere,
            new Vector3(0f,.045f,.055f), new Vector3(.112f,.025f,.082f), blue);
        Part(root, "BackhandSpiderBody", PrimitiveType.Sphere,
            new Vector3(0f,.068f,.055f), new Vector3(.018f,.009f,.032f), silver);

        // Four distinct fingers, each split into two soft segments and slightly fanned.
        float[] spreads = { -.052f, -.018f, .018f, .052f };
        float[] lengths = { .105f, .125f, .12f, .095f };
        for (int i = 0; i < 4; i++)
        {
            float x = spreads[i];
            float length = lengths[i];
            float z = .135f + (i == 1 || i == 2 ? .006f : 0f);
            Part(root, "Finger_" + i + "_Base", PrimitiveType.Capsule,
                new Vector3(x, -.002f, z), new Vector3(.023f,length*.62f,.025f), red,
                Quaternion.Euler(90f, (i-1.5f)*-4f, 0f));
            Part(root, "Finger_" + i + "_Tip", PrimitiveType.Sphere,
                new Vector3(x, -.002f, z + length*.53f), new Vector3(.022f,.023f,.032f), red);
            Part(root, "Knuckle_" + i, PrimitiveType.Sphere,
                new Vector3(x, .025f, .105f), new Vector3(.027f,.018f,.027f), blue);
        }

        // Thumb angles naturally away from the palm; no trigger grip or weapon silhouette.
        Part(root, "Thumb_Base", PrimitiveType.Capsule,
            new Vector3(side == "Left" ? -.105f : .105f, 0f, .045f),
            new Vector3(.03f,.032f,.075f), red,
            Quaternion.Euler(90f,0f,side == "Left" ? -42f : 42f));
        Part(root, "Thumb_Tip", PrimitiveType.Sphere,
            new Vector3(side == "Left" ? -.137f : .137f, 0f, .095f),
            new Vector3(.03f,.03f,.035f), red);

        // Low-profile wrist web emitter: flush disc, tiny status light, no barrels.
        Part(root, "WebShooterCuffPlate", PrimitiveType.Cube,
            new Vector3(0f,.075f,-.025f), new Vector3(.07f,.018f,.07f), dark);
        Part(root, "WebEmitterDisc", PrimitiveType.Cylinder,
            new Vector3(0f,.09f,-.005f), new Vector3(.026f,.009f,.026f), silver);
        Part(root, "WebEmitterCore", PrimitiveType.Sphere,
            new Vector3(0f,.101f,-.005f), new Vector3(.012f,.006f,.012f), lens);

        // Fine web seams across the glove back.
        for (int i = -2; i <= 2; i++)
        {
            float x = i * .021f;
            Line(root, new Vector3(x,.067f,.018f), new Vector3(x*.55f,.067f,.105f), dark, .0025f);
        }
        Line(root, new Vector3(-.075f,.066f,.055f), new Vector3(.075f,.066f,.055f), dark, .0025f);
    }

    void Part(Transform parent, string name, PrimitiveType type, Vector3 position,
        Vector3 scale, Material material, Quaternion? rotation = null)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        if (rotation.HasValue) go.transform.localRotation = rotation.Value;
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer) renderer.sharedMaterial = material;
        Collider collider = go.GetComponent<Collider>();
        if (collider) Destroy(collider);
    }

    void Line(Transform parent, Vector3 a, Vector3 b, Material material, float width)
    {
        var go = new GameObject("GloveWebSeam");
        go.transform.SetParent(parent, false);
        var line = go.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = 2;
        line.SetPosition(0, a);
        line.SetPosition(1, b);
        line.startWidth = width;
        line.endWidth = width;
        line.sharedMaterial = material;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
    }
}