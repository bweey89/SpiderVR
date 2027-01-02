using UnityEngine;

/// <summary>
/// Lightweight controller-mounted Spider gloves. The controller pose is the wrist pose;
/// no weapon-shaped proxy is created. Geometry is deliberately compact for Quest rendering.
/// </summary>
public sealed class TrackedSpiderGloveBuilder : MonoBehaviour
{
    public Transform leftAnchor;
    public Transform rightAnchor;
    public bool buildOnStart = true;
    Transform leftRoot, rightRoot;
    Transform leftUpperArm,leftForearm,rightUpperArm,rightForearm;
    Material red, blue, dark, white;

    void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Tracked Spider Gloves")]
    public void Build()
    {
        if (!red) CreateMaterials();
        if (leftAnchor) BuildHand(leftAnchor, true, ref leftRoot);
        if (rightAnchor) BuildHand(rightAnchor, false, ref rightRoot);
        if (leftAnchor) { leftUpperArm=CreateArmPart("LeftUpperSleeve",blue); leftForearm=CreateArmPart("LeftForearm",red); }
        if (rightAnchor) { rightUpperArm=CreateArmPart("RightUpperSleeve",blue); rightForearm=CreateArmPart("RightForearm",red); }
    }

    void CreateMaterials()
    {
        red = MakeMaterial(new Color(.72f,.018f,.035f), .22f);
        blue = MakeMaterial(new Color(.012f,.045f,.24f), .32f);
        dark = MakeMaterial(new Color(.012f,.016f,.027f), .1f);
        white = MakeMaterial(new Color(.78f,.9f,1f), .08f);
    }

    void BuildHand(Transform anchor, bool isLeft, ref Transform root)
    {
        if (root) return;
        root = new GameObject(isLeft ? "LeftSpiderGlove" : "RightSpiderGlove").transform;
        root.SetParent(anchor, false);
        root.localPosition = new Vector3(0f,-.008f,.012f);
        root.localRotation = Quaternion.identity;
        root.localScale = Vector3.one * .86f;

        // Low-profile cuff sits at the wrist; the hand itself extends forward from it.
        Part(root,"WristCuff",PrimitiveType.Cylinder,new Vector3(0,0,-.060f),
            new Vector3(.092f,.022f,.092f),blue,Quaternion.Euler(90,0,0));
        Part(root,"CuffEdge",PrimitiveType.Cylinder,new Vector3(0,0,-.039f),
            new Vector3(.096f,.008f,.096f),red,Quaternion.Euler(90,0,0));
        Part(root,"Palm",PrimitiveType.Sphere,new Vector3(0,0,.014f),
            new Vector3(.094f,.031f,.119f),red,Quaternion.identity);
        Part(root,"BackhandArmor",PrimitiveType.Sphere,new Vector3(0,.019f,.018f),
            new Vector3(.079f,.013f,.089f),blue,Quaternion.identity);
        Part(root,"PalmHeel",PrimitiveType.Sphere,new Vector3(0,.006f,-.026f),
            new Vector3(.073f,.027f,.045f),red,Quaternion.identity);

        // Four anatomically spaced fingers, each with a visible knuckle and fingertip.
        for (int i=0;i<4;i++)
        {
            float x=(i-1.5f)*.026f;
            float length=(i==0 || i==3) ? .055f : .069f;
            float startZ=.064f + ((i==1 || i==2) ? .004f : 0f);
            Part(root,"FingerBase_"+i,PrimitiveType.Capsule,
                new Vector3(x,.001f,startZ+length*.27f),
                new Vector3(.017f,length*.34f,.017f),red,Quaternion.Euler(90,0,0));
            Part(root,"FingerTip_"+i,PrimitiveType.Sphere,
                new Vector3(x,.001f,startZ+length*.70f),
                new Vector3(.017f,.016f,.019f),red,Quaternion.identity);
            Part(root,"Knuckle_"+i,PrimitiveType.Sphere,
                new Vector3(x,.018f,.061f),
                new Vector3(.020f,.012f,.019f),blue,Quaternion.identity);
            Seam(root,new Vector3(x-.008f,.014f,startZ+.018f),
                new Vector3(x+.008f,.014f,startZ+.018f),dark,.0016f);
        }

        // Thumb angles naturally inward rather than forming a rigid weapon grip.
        Part(root,"ThumbBase",PrimitiveType.Capsule,
            new Vector3(isLeft?-.060f:.060f,.001f,.006f),
            new Vector3(.020f,.045f,.020f),red,Quaternion.Euler(90,0,isLeft?-38f:38f));
        Part(root,"ThumbTip",PrimitiveType.Sphere,
            new Vector3(isLeft?-.075f:.075f,.006f,.035f),
            new Vector3(.020f,.019f,.022f),red,Quaternion.identity);

        // Raised web-shooter is mounted on the dorsal hand, just behind the knuckles.
        // The empty transform is the actual firing origin used by the XR driver.
        Transform emitter = new GameObject("WebEmitter").transform;
        emitter.SetParent(root,false);
        emitter.localPosition = new Vector3(0f,.034f,.047f);
        emitter.localRotation = Quaternion.identity;
        Part(emitter,"EmitterHousing",PrimitiveType.Cylinder,new Vector3(0f,-.004f,0f),
            new Vector3(.027f,.008f,.027f),dark,Quaternion.identity);
        Part(emitter,"EmitterNozzle",PrimitiveType.Sphere,new Vector3(0f,.006f,.004f),
            new Vector3(.012f,.006f,.014f),white,Quaternion.identity);
        Part(emitter,"EmitterSidePin_L",PrimitiveType.Sphere,new Vector3(-.022f,0f,-.004f),
            new Vector3(.008f,.008f,.008f),white,Quaternion.identity);
        Part(emitter,"EmitterSidePin_R",PrimitiveType.Sphere,new Vector3(.022f,0f,-.004f),
            new Vector3(.008f,.008f,.008f),white,Quaternion.identity);

        // Fine raised web seams run over the back of the glove.
        Seam(root,new Vector3(-.032f,.026f,-.012f),new Vector3(0,.027f,.056f),dark,.0022f);
        Seam(root,new Vector3(.032f,.026f,-.012f),new Vector3(0,.027f,.056f),dark,.0022f);
        Seam(root,new Vector3(-.036f,.024f,.030f),new Vector3(.036f,.024f,.030f),dark,.0018f);
    }

    void LateUpdate()
    {
        // Keep the visual roots at the live controller poses without adding any physics.
        if (leftRoot && leftAnchor && leftRoot.parent != leftAnchor) leftRoot.SetParent(leftAnchor,false);
        if (rightRoot && rightAnchor && rightRoot.parent != rightAnchor) rightRoot.SetParent(rightAnchor,false);
        UpdateArm(leftAnchor,true,leftUpperArm,leftForearm);
        UpdateArm(rightAnchor,false,rightUpperArm,rightForearm);
    }


    Transform CreateArmPart(string name,Material material)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name=name; go.transform.SetParent(transform,false);
        Renderer renderer=go.GetComponent<Renderer>();
        if(renderer) renderer.sharedMaterial=material;
        Collider collider=go.GetComponent<Collider>();
        if(collider) Object.Destroy(collider);
        return go.transform;
    }

    void UpdateArm(Transform anchor,bool isLeft,Transform upper,Transform forearm)
    {
        if(!anchor || !upper || !forearm)return;
        Vector3 shoulder=transform.TransformPoint(new Vector3(isLeft?-.255f:.255f,1.39f,.005f));
        Vector3 wrist=anchor.position + anchor.forward*-.035f;
        Vector3 elbow=Vector3.Lerp(shoulder,wrist,.52f) + transform.forward*-.025f;
        PlaceCapsule(upper,shoulder,elbow,.074f);
        PlaceCapsule(forearm,elbow,wrist,.058f);
    }

    static void PlaceCapsule(Transform capsule,Vector3 a,Vector3 b,float radius)
    {
        Vector3 delta=b-a;
        float length=Mathf.Max(.02f,delta.magnitude);
        capsule.position=(a+b)*.5f;
        capsule.rotation=Quaternion.FromToRotation(Vector3.up,delta.normalized);
        capsule.localScale=new Vector3(radius*2f,length*.5f,radius*2f);
    }

    static Transform Part(Transform parent,string name,PrimitiveType type,Vector3 position,
        Vector3 scale,Material material,Quaternion rotation)
    {
        GameObject go=GameObject.CreatePrimitive(type);
        go.name=name; go.transform.SetParent(parent,false);
        go.transform.localPosition=position; go.transform.localScale=scale; go.transform.localRotation=rotation;
        Renderer renderer=go.GetComponent<Renderer>();
        if(renderer) renderer.sharedMaterial=material;
        Collider collider=go.GetComponent<Collider>();
        if(collider) Object.Destroy(collider);
        return go.transform;
    }

    static void Seam(Transform parent,Vector3 a,Vector3 b,Material material,float width)
    {
        GameObject go=new GameObject("GloveWebSeam");
        go.transform.SetParent(parent,false);
        LineRenderer line=go.AddComponent<LineRenderer>();
        line.useWorldSpace=false; line.positionCount=2;
        line.SetPosition(0,a); line.SetPosition(1,b);
        line.startWidth=width; line.endWidth=width;
        line.sharedMaterial=material;
        line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows=false;
    }

    static Material MakeMaterial(Color color,float metallic)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader) shader=Shader.Find("Standard");
        Material material=new Material(shader);
        if(material.HasProperty("_BaseColor")) material.SetColor("_BaseColor",color);
        if(material.HasProperty("_Color")) material.SetColor("_Color",color);
        if(material.HasProperty("_Metallic")) material.SetFloat("_Metallic",metallic);
        if(material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness",.48f);
        if(material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness",.48f);
        return material;
    }
}
