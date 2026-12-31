using UnityEngine;

/// <summary>
/// Lightweight procedural humanoid for civilians and prototype player/enemy bodies.
/// Builds a layered low-poly body with clothing, shoes, face details and simple gait animation.
/// Replace with rigged authored art when available.
/// </summary>
public class ProceduralHumanoidBuilder : MonoBehaviour
{
    public Color clothing = new Color(.12f,.28f,.62f);
    public Color accent = new Color(.85f,.18f,.12f);
    public Color skin = new Color(.72f,.52f,.38f);
    public Color trousers = new Color(.12f,.14f,.19f);
    public bool animate = true;
    public float animationScale = 1f;
    Transform torso, head, leftArm, rightArm, leftLeg, rightLeg;
    Vector3 torsoStart;
    Material clothesMat, accentMat, skinMat, pantsMat, darkMat;
    bool built;

    void Start() { Build(); }
    [ContextMenu("Build Humanoid")]
    public void Build()
    {
        if (built || transform.Find("GeneratedHumanoid")) return;
        built = true;
        Transform root = new GameObject("GeneratedHumanoid").transform;
        root.SetParent(transform, false);
        clothesMat = Mat(clothing); accentMat = Mat(accent); skinMat = Mat(skin);
        pantsMat = Mat(trousers); darkMat = Mat(new Color(.045f,.05f,.07f));

        torso = Part(root,"Torso",PrimitiveType.Capsule,new Vector3(0,1.08f,0),new Vector3(.46f,.64f,.28f),clothesMat).transform;
        Part(root,"ChestPanel",PrimitiveType.Sphere,new Vector3(0,1.25f,.17f),new Vector3(.34f,.34f,.12f),accentMat);
        Part(root,"Belt",PrimitiveType.Cylinder,new Vector3(0,.68f,0),new Vector3(.25f,.075f,.25f),darkMat);
        head = Part(root,"Head",PrimitiveType.Sphere,new Vector3(0,1.92f,0),new Vector3(.27f,.32f,.26f),skinMat).transform;
        Part(head,"Hair",PrimitiveType.Sphere,new Vector3(0,.18f,-.015f),new Vector3(1.04f,.48f,1.02f),darkMat);
        Part(head,"Eye_L",PrimitiveType.Sphere,new Vector3(-.095f,.02f,.225f),new Vector3(.055f,.045f,.025f),darkMat);
        Part(head,"Eye_R",PrimitiveType.Sphere,new Vector3(.095f,.02f,.225f),new Vector3(.055f,.045f,.025f),darkMat);

        leftArm = Limb(root,"LeftArm",new Vector3(-.34f,1.28f,0),clothesMat).transform;
        rightArm = Limb(root,"RightArm",new Vector3(.34f,1.28f,0),clothesMat).transform;
        leftLeg = Leg(root,"LeftLeg",-.14f).transform;
        rightLeg = Leg(root,"RightLeg",.14f).transform;
        Part(root,"Shoulder_L",PrimitiveType.Sphere,new Vector3(-.34f,1.48f,0),new Vector3(.22f,.23f,.23f),accentMat);
        Part(root,"Shoulder_R",PrimitiveType.Sphere,new Vector3(.34f,1.48f,0),new Vector3(.22f,.23f,.23f),accentMat);
        torsoStart = torso.localPosition;
    }

    GameObject Limb(Transform root,string n,Vector3 p,Material m)
    {
        var pivot=new GameObject(n).transform; pivot.SetParent(root,false); pivot.localPosition=p;
        Part(pivot,"Upper",PrimitiveType.Capsule,new Vector3(0,-.18f,0),new Vector3(.15f,.34f,.15f),m);
        Part(pivot,"Forearm",PrimitiveType.Capsule,new Vector3(0,-.48f,.015f),new Vector3(.12f,.3f,.12f),m);
        Part(pivot,"Hand",PrimitiveType.Sphere,new Vector3(0,-.68f,.025f),new Vector3(.13f,.13f,.13f),skinMat);
        return pivot.gameObject;
    }

    GameObject Leg(Transform root,string n,float x)
    {
        var pivot=new GameObject(n).transform; pivot.SetParent(root,false); pivot.localPosition=new Vector3(x,.65f,0);
        Part(pivot,"Thigh",PrimitiveType.Capsule,new Vector3(0,-.17f,0),new Vector3(.17f,.38f,.18f),pantsMat);
        Part(pivot,"Shin",PrimitiveType.Capsule,new Vector3(0,-.52f,.015f),new Vector3(.14f,.32f,.15f),pantsMat);
        Part(pivot,"Shoe",PrimitiveType.Cube,new Vector3(0,-.78f,.09f),new Vector3(.2f,.13f,.34f),darkMat);
        return pivot.gameObject;
    }

    void Update()
    {
        if (!animate || !torso) return;
        float speed = 3.8f;
        float gait = Mathf.Sin(Time.time * speed) * animationScale;
        torso.localPosition = torsoStart + Vector3.up * Mathf.Abs(gait) * .025f;
        leftArm.localRotation = Quaternion.Euler(gait * 28f,0,0);
        rightArm.localRotation = Quaternion.Euler(-gait * 28f,0,0);
        leftLeg.localRotation = Quaternion.Euler(-gait * 24f,0,0);
        rightLeg.localRotation = Quaternion.Euler(gait * 24f,0,0);
        head.localRotation = Quaternion.Euler(0,Mathf.Sin(Time.time*1.1f)*3f,0);
    }

    Material Mat(Color c)
    {
        Shader s=Shader.Find("Universal Render Pipeline/Lit");
        if(!s)s=Shader.Find("Standard");
        var m=new Material(s); m.color=c; return m;
    }
    GameObject Part(Transform parent,string n,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
    {
        var g=GameObject.CreatePrimitive(type); g.name=n; g.transform.SetParent(parent,false);
        g.transform.localPosition=pos; g.transform.localScale=scale;
        var r=g.GetComponent<Renderer>(); if(r)r.sharedMaterial=mat;
        var c=g.GetComponent<Collider>(); if(c)Destroy(c);
        return g;
    }
}