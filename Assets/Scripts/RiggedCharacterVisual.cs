using UnityEngine;

/// <summary>Loads the CC0 Quaternius Humanoid mesh as a rigged character and adds original suit details.</summary>
public sealed class RiggedCharacterVisual : MonoBehaviour
{
    public string resourcesPath = "CharacterModels/QuaterniusMale";
    public Color outfitTint = new Color(.72f,.035f,.06f);
    public Color trimTint = new Color(.025f,.08f,.38f);
    public float modelScale = 1f;
    public bool buildOnStart = false;
    public bool addSpiderInsignia;
    GameObject visual;
    Transform detailRoot;

    void Start() { if (buildOnStart) BuildNow(resourcesPath, outfitTint, trimTint, modelScale, addSpiderInsignia); }

    public bool BuildNow(string path, Color main, Color trim, float scale, bool spiderInsignia)
    {
        if (visual) return true;
        GameObject prefab = Resources.Load<GameObject>(path);
        if (!prefab) { Debug.LogWarning("Spider VR rigged model not found in Resources: " + path); return false; }
        visual = Instantiate(prefab, transform);
        visual.name = "RiggedCharacterMesh";
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.identity;
        visual.transform.localScale = Vector3.one * Mathf.Max(.01f, scale);
        outfitTint = main; trimTint = trim; addSpiderInsignia = spiderInsignia;
        ApplyPalette(main, trim);
        if (spiderInsignia) BuildSpiderDetails();
        return true;
    }

    public void ApplyPalette(Color main, Color trim)
    {
        outfitTint = main; trimTint = trim;
        if (!visual) return;
        foreach (Renderer renderer in visual.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = renderer.materials;
            for (int i=0;i<mats.Length;i++)
            {
                if (!mats[i] || !mats[i].HasProperty("_Color")) continue;
                string n = mats[i].name.ToLowerInvariant();
                Color tint = (n.Contains("hair") || n.Contains("eye")) ? Color.white : Color.Lerp(main, trim, .18f);
                mats[i].color = tint;
            }
            renderer.materials = mats;
        }
        if (detailRoot) SetDetailColors(main, trim);
    }

    void BuildSpiderDetails()
    {
        Animator animator = visual.GetComponentInChildren<Animator>();
        if (!animator) return;
        Transform chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        if (!chest) chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
        if (!chest) chest = animator.GetBoneTransform(HumanBodyBones.Spine);
        Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
        if (chest)
        {
            detailRoot = new GameObject("OriginalSpiderSuitDetails").transform;
            detailRoot.SetParent(chest, false);
            detailRoot.localPosition = new Vector3(0f,.08f,.105f);
            detailRoot.localRotation = Quaternion.identity;
            MakePart(detailRoot,"ChestSpiderBody",PrimitiveType.Capsule,new Vector3(0,0,0),new Vector3(.025f,.11f,.018f),Color.black);
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<3;i++)
                    MakeLine(detailRoot,new Vector3(0,(i-1)*.035f,.012f),new Vector3(side*(.055f+i*.018f),(i-1)*.035f+side*.025f,.01f),Color.black,.006f);
        }
        if (head)
        {
            Transform eyes = new GameObject("SpiderMaskLenses").transform;
            eyes.SetParent(head,false);
            eyes.localPosition = new Vector3(0,.015f,.095f);
            MakePart(eyes,"Lens_L",PrimitiveType.Sphere,new Vector3(-.045f,0,0),new Vector3(.05f,.027f,.014f),new Color(.88f,.96f,1f));
            MakePart(eyes,"Lens_R",PrimitiveType.Sphere,new Vector3(.045f,0,0),new Vector3(.05f,.027f,.014f),new Color(.88f,.96f,1f));
        }
    }

    void SetDetailColors(Color main, Color trim)
    {
        foreach(Renderer r in detailRoot.GetComponentsInChildren<Renderer>(true))
            if(r.name.Contains("Lens")) r.material.color = new Color(.88f,.96f,1f);
            else r.material.color = Color.Lerp(main,Color.black,.8f);
    }

    static void MakePart(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject go=GameObject.CreatePrimitive(type); go.name=name; go.transform.SetParent(parent,false);
        go.transform.localPosition=pos; go.transform.localScale=scale;
        Renderer r=go.GetComponent<Renderer>(); r.material=MakeMaterial(color);
        Collider c=go.GetComponent<Collider>(); if(c) { if(Application.isPlaying) Destroy(c); else DestroyImmediate(c); }
    }
    static void MakeLine(Transform parent,Vector3 a,Vector3 b,Color color,float width)
    {
        GameObject go=new GameObject("SuitWebSeam"); go.transform.SetParent(parent,false);
        LineRenderer lr=go.AddComponent<LineRenderer>(); lr.useWorldSpace=false; lr.positionCount=2;
        lr.SetPosition(0,a); lr.SetPosition(1,b); lr.startWidth=width; lr.endWidth=width;
        lr.material=MakeMaterial(color); lr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    static Material MakeMaterial(Color color)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit"); if(!shader) shader=Shader.Find("Standard");
        Material m=new Material(shader); m.color=color; return m;
    }
}
