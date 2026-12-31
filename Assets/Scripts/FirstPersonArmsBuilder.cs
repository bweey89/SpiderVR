using UnityEngine;

/// <summary>Creates simple red/blue prototype forearms and hands under controller anchors.</summary>
public class FirstPersonArmsBuilder : MonoBehaviour
{
    public Transform leftAnchor, rightAnchor;
    public Material redMaterial, blueMaterial, gloveMaterial;
    public bool buildOnStart = true;
    void Start() { if (buildOnStart) Build(); }
    [ContextMenu("Build First Person Arms")]
    public void Build()
    {
        if (!redMaterial) redMaterial = MakeMaterial(new Color(.72f,.035f,.055f));
        if (!blueMaterial) blueMaterial = MakeMaterial(new Color(.035f,.12f,.48f));
        if (!gloveMaterial) gloveMaterial = redMaterial;
        BuildArm(leftAnchor, "LeftSpiderArm"); BuildArm(rightAnchor, "RightSpiderArm");
    }
    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit"); if (!shader) shader = Shader.Find("Standard");
        Material m = new Material(shader); m.color = color; return m;
    }
    void BuildArm(Transform anchor, string label)
    {
        if (!anchor || anchor.Find(label)) return;
        GameObject root = new GameObject(label); root.transform.SetParent(anchor, false); root.transform.localPosition = new Vector3(0, -.12f, .18f);
        Make(root.transform, "Forearm", PrimitiveType.Capsule, new Vector3(0, -.16f, .12f), new Vector3(.13f, .32f, .13f), redMaterial);
        Make(root.transform, "Wrist", PrimitiveType.Cylinder, new Vector3(0, -.02f, .02f), new Vector3(.14f, .07f, .14f), blueMaterial);
        Make(root.transform, "Glove", PrimitiveType.Sphere, new Vector3(0, .06f, -.02f), new Vector3(.16f, .12f, .2f), gloveMaterial ? gloveMaterial : redMaterial);
    }
    void Make(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
    {
        GameObject go=GameObject.CreatePrimitive(type); go.name=name; go.transform.SetParent(parent,false); go.transform.localPosition=pos; go.transform.localScale=scale;
        Collider c=go.GetComponent<Collider>(); if(c) Destroy(c); if(mat) go.GetComponent<Renderer>().sharedMaterial=mat;
    }
}
