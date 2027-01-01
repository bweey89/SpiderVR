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
        root.localPosition = new Vector3(0f,-.012f,.018f);
        root.localRotation = Quaternion.identity;
        root.localScale = Vector3.one;

        // Cuff sits behind the palm; the palm and fingers follow the controller's aim.
        Part(root,"WristCuff",PrimitiveType.Cylinder,new Vector3(0,0,-.065f),
            new Vector3(.105f,.026f,.105f),blue,Quaternion.Euler(90,0,0));
        Part(root,"CuffRidge",PrimitiveType.Cylinder,new Vector3(0,0,-.043f),
            new Vector3(.108f,.009f,.108f),red,Quaternion.Euler(90,0,0));
        Part(root,"Palm",PrimitiveType.Sphere,new Vector3(0,0,.015f),
            new Vector3(.096f,.032f,.115f),red,Quaternion.identity);
        Part(root,"BackhandArmor",PrimitiveType.Sphere,new Vector3(0,.017f,.015f),
            new Vector3(.078f,.012f,.086f),blue,Quaternion.identity);
        Part(root,"SpiderMark",PrimitiveType.Sphere,new Vector3(0,.027f,.018f),
            new Vector3(.018f,.006f,.038f),dark,Quaternion.identity);

        for (int i=0;i<4;i++)
        {
            float x=(i-1.5f)*.025f;
            float length=(i==0 || i==3) ? .052f : .064f;
            float startZ=.062f + (i==1 || i==2 ? .006f : 0f);
            Part(root,"Finger_"+i,PrimitiveType.Capsule,new Vector3(x,0,startZ+length*.35f),
                new Vector3(.018f,length*.5f,.018f),red,Quaternion.Euler(90,0,0));
            Part(root,"FingerTip_"+i,PrimitiveType.Sphere,new Vector3(x,0,startZ+length*.72f),
                new Vector3(.018f,.018f,.018f),red,Quaternion.identity);
            Part(root,"Knuckle_"+i,PrimitiveType.Sphere,new Vector3(x,.017f,.059f),
                new Vector3(.021f,.012f,.019f),blue,Quaternion.identity);
        }

        Part(root,"Thumb",PrimitiveType.Capsule,new Vector3(isLeft?-.061f:.061f,0,.012f),
            new Vector3(.02f,.044f,.02f),red,Quaternion.Euler(90,0,isLeft?-32f:32f));
        Part(root,"ThumbTip",PrimitiveType.Sphere,new Vector3(isLeft?-.077f:.077f,0,.036f),
            new Vector3(.02f,.02f,.02f),red,Quaternion.identity);

        // Fine web seams are on the back of the glove, never protruding like barrels.
        Seam(root,new Vector3(-.032f,.025f,-.005f),new Vector3(0,.026f,.058f),dark,.0025f);
        Seam(root,new Vector3(.032f,.025f,-.005f),new Vector3(0,.026f,.058f),dark,.0025f);
        Seam(root,new Vector3(-.035f,.024f,.035f),new Vector3(.035f,.024f,.035f),dark,.002f);
        Part(root,"WebEmitter",PrimitiveType.Sphere,new Vector3(0,.025f,-.039f),
            new Vector3(.012f,.006f,.012f),white,Quaternion.identity);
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
        PlaceCapsule(upper,shoulder,elbow,.105f);
        PlaceCapsule(forearm,elbow,wrist,.078f);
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
