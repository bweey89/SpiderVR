using UnityEngine;

/// <summary>
/// Builds lightweight, original red-and-blue web-hero forearms for the tracked VR hands.
/// All geometry is procedural so no external model downloads or runtime asset dependencies are needed.
/// </summary>
public class FirstPersonArmsBuilder : MonoBehaviour
{
    public Transform leftAnchor, rightAnchor;
    public Material redMaterial, blueMaterial, gloveMaterial, webMaterial, emblemMaterial;
    public bool buildOnStart = true;

    void Start() { if (buildOnStart) Build(); }

    [ContextMenu("Build First Person Arms")]
    public void Build()
    {
        if (!redMaterial) redMaterial = MakeMaterial(new Color(.72f,.035f,.055f));
        if (!blueMaterial) blueMaterial = MakeMaterial(new Color(.025f,.09f,.38f));
        if (!gloveMaterial) gloveMaterial = redMaterial;
        if (!webMaterial) webMaterial = MakeMaterial(new Color(.035f,.025f,.035f));
        if (!emblemMaterial) emblemMaterial = MakeMaterial(new Color(.92f,.92f,.88f));
        BuildArm(leftAnchor, "LeftSpiderArm");
        BuildArm(rightAnchor, "RightSpiderArm");
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material m = new Material(shader);
        m.color = color;
        return m;
    }

    void BuildArm(Transform anchor, string label)
    {
        if (!anchor || anchor.Find(label)) return;
        GameObject root = new GameObject(label);
        root.transform.SetParent(anchor, false);
        root.transform.localPosition = new Vector3(0, -.12f, .18f);

        Make(root.transform, "BlueUpperSleeve", PrimitiveType.Capsule,
            new Vector3(0, -.34f, .18f), new Vector3(.17f, .28f, .16f), blueMaterial);
        Make(root.transform, "RedForearm", PrimitiveType.Capsule,
            new Vector3(0, -.13f, .12f), new Vector3(.14f, .34f, .14f), redMaterial);
        Make(root.transform, "BlueWristCuff", PrimitiveType.Cylinder,
            new Vector3(0, .015f, .035f), new Vector3(.145f, .065f, .145f), blueMaterial);
        Make(root.transform, "RedGlovePalm", PrimitiveType.Sphere,
            new Vector3(0, .09f, -.035f), new Vector3(.17f, .12f, .20f), gloveMaterial);

        // Fine dark web ribs around the forearm, kept as simple low-cost line renderers.
        for (int ring = 0; ring < 4; ring++)
        {
            float y = -.27f + ring * .085f;
            AddRing(root.transform, y, .071f);
        }
        for (int side = 0; side < 8; side++)
        {
            float a = side * Mathf.PI * 2f / 8f;
            Vector3 p0 = new Vector3(Mathf.Sin(a) * .071f, -.31f, .12f + Mathf.Cos(a) * .071f);
            Vector3 p1 = new Vector3(Mathf.Sin(a) * .071f, -.005f, .12f + Mathf.Cos(a) * .071f);
            AddWebLine(root.transform, p0, p1);
        }

        // Andrew Garfield-era inspired mechanical web-shooter wrist assembly.
        Material gunmetal = MakeMaterial(new Color(.075f,.09f,.11f));
        Material steel = MakeMaterial(new Color(.42f,.47f,.50f));
        Material darkGlass = MakeMaterial(new Color(.025f,.055f,.07f));
        Material signalRed = MakeMaterial(new Color(.85f,.035f,.025f));
        Make(root.transform, "WebShooterWristMount", PrimitiveType.Cube,
            new Vector3(0,.075f,.105f), new Vector3(.105f,.045f,.19f), gunmetal);
        Make(root.transform, "WebShooterTopShell", PrimitiveType.Cube,
            new Vector3(0,.105f,.105f), new Vector3(.085f,.035f,.145f), steel);
        Make(root.transform, "WebShooterCenterRail", PrimitiveType.Cube,
            new Vector3(0,.128f,.105f), new Vector3(.022f,.012f,.12f), gunmetal);
        // Twin launch barrels and dark muzzle openings.
        MakeRot(root.transform, "WebShooterLeftNozzle", PrimitiveType.Cylinder,
            new Vector3(-.027f,.125f,.185f), new Vector3(.014f,.012f,.014f), steel, new Vector3(90,0,0));
        MakeRot(root.transform, "WebShooterRightNozzle", PrimitiveType.Cylinder,
            new Vector3(.027f,.125f,.185f), new Vector3(.014f,.012f,.014f), steel, new Vector3(90,0,0));
        Make(root.transform, "WebShooterLeftMuzzle", PrimitiveType.Sphere,
            new Vector3(-.027f,.125f,.197f), new Vector3(.012f,.012f,.006f), darkGlass);
        Make(root.transform, "WebShooterRightMuzzle", PrimitiveType.Sphere,
            new Vector3(.027f,.125f,.197f), new Vector3(.012f,.012f,.006f), darkGlass);
        // Slim replaceable web-fluid capsules, status lamp and mounting screws.
        Make(root.transform, "WebFluidCartridgeLeft", PrimitiveType.Cylinder,
            new Vector3(-.052f,.105f,.105f), new Vector3(.012f,.052f,.012f), darkGlass);
        Make(root.transform, "WebFluidCartridgeRight", PrimitiveType.Cylinder,
            new Vector3(.052f,.105f,.105f), new Vector3(.012f,.052f,.012f), darkGlass);
        Make(root.transform, "WebShooterIndicator", PrimitiveType.Sphere,
            new Vector3(0,.128f,.055f), new Vector3(.012f,.008f,.012f), signalRed);
        for (int screw = -1; screw <= 1; screw += 2)
        {
            Make(root.transform, "WebShooterMountScrew", PrimitiveType.Sphere,
                new Vector3(screw*.038f,.13f,.045f), new Vector3(.008f,.006f,.008f), gunmetal);
            Make(root.transform, "WebShooterSideBand", PrimitiveType.Cube,
                new Vector3(screw*.057f,.075f,.105f), new Vector3(.008f,.035f,.15f), gunmetal);
        }

        // Small raised spider mark on the back of the glove.
        Make(root.transform, "SpiderBody", PrimitiveType.Sphere,
            new Vector3(0, .105f, -.13f), new Vector3(.025f, .045f, .018f), emblemMaterial);
        for (int side = -1; side <= 1; side += 2)
        for (int leg = 0; leg < 3; leg++)
        {
            float y = .075f - leg * .018f;
            Vector3 start = new Vector3(side * .012f, y, -.13f);
            Vector3 end = new Vector3(side * (.045f + leg * .008f), y + (leg - 1) * .018f, -.14f);
            AddWebLine(root.transform, start, end, emblemMaterial);
        }
    }

    void MakeRot(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Vector3 euler)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localEulerAngles = euler;
        Collider c = go.GetComponent<Collider>();
        if (c) Destroy(c);
        if (mat) go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void AddRing(Transform parent, float y, float radius)
    {
        const int segments = 16;
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            float b = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 p0 = new Vector3(Mathf.Sin(a) * radius, y, .12f + Mathf.Cos(a) * radius);
            Vector3 p1 = new Vector3(Mathf.Sin(b) * radius, y, .12f + Mathf.Cos(b) * radius);
            AddWebLine(parent, p0, p1);
        }
    }

    void AddWebLine(Transform parent, Vector3 from, Vector3 to, Material overrideMaterial = null)
    {
        GameObject lineObject = new GameObject("SuitWebDetail");
        lineObject.transform.SetParent(parent, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.positionCount = 2;
        line.SetPosition(0, from);
        line.SetPosition(1, to);
        line.startWidth = .006f;
        line.endWidth = .006f;
        line.sharedMaterial = overrideMaterial ? overrideMaterial : webMaterial;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
    }

    void Make(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        Collider c = go.GetComponent<Collider>();
        if (c) Destroy(c);
        if (mat) go.GetComponent<Renderer>().sharedMaterial = mat;
    }
}