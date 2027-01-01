using UnityEngine;

/// <summary>Quest-friendly procedural full-body red-and-blue Spider suit with tracked arms and locomotion gait.</summary>
public class ProceduralSpiderSuitBuilder : MonoBehaviour
{
    public bool buildOnStart = true;
    public Transform leftAnchor, rightAnchor;
    public Camera playerCamera;
    public bool hideHeadFromPlayerCamera = true;
    [Tooltip("Disable the floating procedural arm segments when using controller-mounted glove visuals.")]
    public bool buildTrackedArms = true;
    Transform suitRoot, torso, leftArm, rightArm, leftElbow, rightElbow, leftLeg, rightLeg, leftKnee, rightKnee, mask;
    Material primary, secondary, web, lens;
    Vector3 lastPosition;
    float smoothedSpeed;

    void Start(){ if(buildOnStart) Build(); }

    [ContextMenu("Build Full Body Spider Suit")]
    public void Build()
    {
        if(suitRoot) return;
        suitRoot=new GameObject("FullBodySpiderSuit").transform;
        suitRoot.SetParent(transform,false);
        primary=MakeMat(new Color(.78f,.025f,.045f));
        secondary=MakeMat(new Color(.018f,.075f,.36f));
        web=MakeMat(new Color(.012f,.012f,.018f));
        lens=MakeMat(new Color(.92f,.97f,1f),true);

        torso=Part(suitRoot,"SuitTorso",PrimitiveType.Capsule,new Vector3(0,1.05f,0),new Vector3(.39f,.58f,.25f),primary);
        Part(suitRoot,"SuitChestPanel",PrimitiveType.Sphere,new Vector3(0,1.25f,.13f),new Vector3(.31f,.31f,.12f),secondary);
        Part(suitRoot,"SuitBelt",PrimitiveType.Cylinder,new Vector3(0,.59f,0),new Vector3(.23f,.045f,.23f),secondary);
        Part(suitRoot,"SuitBackPanel",PrimitiveType.Sphere,new Vector3(0,1.24f,-.13f),new Vector3(.29f,.3f,.1f),secondary);

        mask=Part(suitRoot,"SpiderMask",PrimitiveType.Sphere,new Vector3(0,1.82f,0),new Vector3(.245f,.3f,.23f),primary);
        Part(mask,"EyeFrame_L",PrimitiveType.Sphere,new Vector3(-.09f,.025f,.177f),new Vector3(.115f,.132f,.045f),web);
        Part(mask,"EyeFrame_R",PrimitiveType.Sphere,new Vector3(.09f,.025f,.177f),new Vector3(.115f,.132f,.045f),web);
        Part(mask,"EyeLens_L",PrimitiveType.Sphere,new Vector3(-.09f,.025f,.207f),new Vector3(.082f,.098f,.032f),lens);
        Part(mask,"EyeLens_R",PrimitiveType.Sphere,new Vector3(.09f,.025f,.207f),new Vector3(.082f,.098f,.032f),lens);
        Part(suitRoot,"ChestSpiderBody",PrimitiveType.Capsule,new Vector3(0,1.26f,.245f),new Vector3(.045f,.16f,.028f),web);
        Part(suitRoot,"ChestSpiderHead",PrimitiveType.Sphere,new Vector3(0,1.39f,.25f),new Vector3(.055f,.055f,.03f),web);
        for(int side=-1;side<=1;side+=2)
        for(int leg=0;leg<4;leg++)
        {
            float y=1.39f-leg*.075f, reach=.105f+leg*.035f;
            Line(suitRoot,new Vector3(side*.018f,y,.25f),new Vector3(side*reach,y+(leg-1.5f)*.045f,.235f),web,.014f);
        }
        for(int side=-1;side<=1;side+=2)
        {
            Part(suitRoot,"ShoulderPanel_"+side,PrimitiveType.Sphere,new Vector3(side*.31f,1.43f,.005f),new Vector3(.18f,.2f,.255f),secondary);
            Part(suitRoot,"HipPanel_"+side,PrimitiveType.Sphere,new Vector3(side*.19f,.65f,-.005f),new Vector3(.14f,.22f,.19f),secondary);
            Line(suitRoot,new Vector3(side*.12f,.86f,.19f),new Vector3(side*.2f,1.48f,.16f),web,.009f);
        }
        if(buildTrackedArms)
        {
            leftArm=BuildArm("SuitArm_L",-.34f,primary,secondary,out leftElbow);
            rightArm=BuildArm("SuitArm_R",.34f,primary,secondary,out rightElbow);
        }
        leftLeg=BuildLeg("SuitLeg_L",-.14f,primary,secondary,out leftKnee);
        rightLeg=BuildLeg("SuitLeg_R",.14f,primary,secondary,out rightKnee);
        for(int i=0;i<5;i++)
        {
            float y=.88f+i*.15f;
            Line(suitRoot,new Vector3(-.25f,y,.15f),new Vector3(.25f,y,.15f),web,.006f);
        }
        if(hideHeadFromPlayerCamera)
        {
            SetLayerRecursively(mask.gameObject,31);
            if(!playerCamera) playerCamera=GetComponentInChildren<Camera>();
            if(playerCamera) playerCamera.cullingMask &= ~(1<<31);
        }
        lastPosition=transform.position;
    }

    Transform BuildArm(string n,float x,Material red,Material blue,out Transform elbow)
    {
        Transform pivot=new GameObject(n).transform; pivot.SetParent(suitRoot,false); pivot.localPosition=new Vector3(x,1.34f,0);
        Part(pivot,"UpperSleeve",PrimitiveType.Capsule,new Vector3(0,-.19f,0),new Vector3(.13f,.3f,.13f),blue);
        elbow=new GameObject("ElbowJoint").transform; elbow.SetParent(pivot,false); elbow.localPosition=new Vector3(0,-.38f,.005f);
        Part(elbow,"Forearm",PrimitiveType.Capsule,new Vector3(0,-.15f,.015f),new Vector3(.115f,.27f,.12f),red);
        Part(elbow,"GlovePalm",PrimitiveType.Sphere,new Vector3(0,-.34f,.04f),new Vector3(.12f,.13f,.13f),red);
        // Four short tapered finger segments and a thumb make the tracked hands read as
        // gloved Spider-Man hands instead of featureless weapon grips.
        for(int finger=0;finger<4;finger++)
        {
            float fx=(finger-1.5f)*.047f;
            float length=finger==0||finger==3?.075f:.095f;
            Part(elbow,"GloveFinger_"+finger,PrimitiveType.Capsule,
                new Vector3(fx,-.405f,.085f),new Vector3(.025f,length,.025f),red);
        }
        Part(elbow,"GloveThumb",PrimitiveType.Capsule,new Vector3(.105f,-.36f,.045f),
            new Vector3(.028f,.075f,.03f),red).localRotation=Quaternion.Euler(0,0,-38f);
        // Low-profile wrist web-shooter: a single flush emitter on a narrow cuff,
        // with no protruding barrels, twin muzzles, or gun-shaped silhouette.
        Part(elbow,"WristWebShooterCuff",PrimitiveType.Cylinder,
            new Vector3(0,-.265f,.025f),new Vector3(.125f,.028f,.125f),blue);
        Part(elbow,"WebShooterEmitter",PrimitiveType.Sphere,
            new Vector3(0,-.255f,.12f),new Vector3(.026f,.012f,.018f),web);
        return pivot;
    }

    Transform BuildLeg(string n,float x,Material red,Material blue,out Transform knee)
    {
        Transform pivot=new GameObject(n).transform; pivot.SetParent(suitRoot,false); pivot.localPosition=new Vector3(x,.62f,0);
        Part(pivot,"Thigh",PrimitiveType.Capsule,new Vector3(0,-.17f,0),new Vector3(.15f,.36f,.16f),blue);
        knee=new GameObject("KneeJoint").transform; knee.SetParent(pivot,false); knee.localPosition=new Vector3(0,-.36f,.005f);
        Part(knee,"Shin",PrimitiveType.Capsule,new Vector3(0,-.15f,.015f),new Vector3(.13f,.29f,.14f),red);
        Part(knee,"Boot",PrimitiveType.Cube,new Vector3(0,-.39f,.07f),new Vector3(.18f,.13f,.28f),blue);
        return pivot;
    }

    void Update()
    {
        if(!suitRoot) return;
        Vector3 velocity=(transform.position-lastPosition)/Mathf.Max(Time.deltaTime,.001f);
        lastPosition=transform.position; velocity.y=0;
        smoothedSpeed=Mathf.Lerp(smoothedSpeed,velocity.magnitude,1f-Mathf.Exp(-7f*Time.deltaTime));
        float moving=Mathf.Clamp01(smoothedSpeed/1.2f);
        float gait=Mathf.Sin(Time.time*(3.2f+smoothedSpeed*1.3f))*moving;
        leftLeg.localRotation=Quaternion.Euler(-gait*27f,0,0);
        rightLeg.localRotation=Quaternion.Euler(gait*27f,0,0);
        leftKnee.localRotation=Quaternion.Euler(Mathf.Max(0,gait)*24f,0,0);
        rightKnee.localRotation=Quaternion.Euler(Mathf.Max(0,-gait)*24f,0,0);
        torso.localPosition=new Vector3(0,1.05f+Mathf.Abs(gait)*.018f,0);
        if(buildTrackedArms)
        {
            if(leftAnchor) TrackArm(leftArm,leftElbow,leftAnchor);
            else leftArm.localRotation=Quaternion.Euler(gait*18f,0,0);
            if(rightAnchor) TrackArm(rightArm,rightElbow,rightAnchor);
            else rightArm.localRotation=Quaternion.Euler(-gait*18f,0,0);
        }
    }

    void TrackArm(Transform shoulder,Transform elbow,Transform hand)
    {
        if(!shoulder||!hand) return;
        Vector3 localTarget=suitRoot.InverseTransformPoint(hand.position);
        Vector3 shoulderPosition=shoulder.localPosition;
        Vector3 direction=localTarget-shoulderPosition;
        if(direction.sqrMagnitude<.001f) return;
        shoulder.localRotation=Quaternion.FromToRotation(Vector3.down,direction.normalized);
        float reach=direction.magnitude;
        float bend=Mathf.Clamp((.76f-reach)*75f,0f,42f);
        if(elbow) elbow.localRotation=Quaternion.Euler(-bend,0,0);
    }

    public void ApplyPalette(Color main,Color trim)
    {
        if(!suitRoot) return;
        foreach(Renderer r in suitRoot.GetComponentsInChildren<Renderer>(true))
        {
            string n=r.name;
            if(n.Contains("EyeLens")) r.material.color=new Color(.92f,.97f,1f);
            else if(n.Contains("Web")||n.Contains("SpiderBody")) r.material.color=Color.Lerp(main,Color.black,.82f);
            else if(n.Contains("UpperSleeve")||n.Contains("Boot")||n.Contains("ChestPanel")||n.Contains("Belt")||n.Contains("ShoulderPanel")||n.Contains("HipPanel")) r.material.color=trim;
            else r.material.color=main;
        }
    }

    static void SetLayerRecursively(GameObject go,int layer)
    {
        go.layer=layer;
        foreach(Transform child in go.transform) SetLayerRecursively(child.gameObject,layer);
    }

    Transform Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Material mat)
    {
        GameObject go=GameObject.CreatePrimitive(type); go.name=name; go.transform.SetParent(parent,false); go.transform.localPosition=pos; go.transform.localScale=scale;
        Renderer r=go.GetComponent<Renderer>(); if(r)r.sharedMaterial=mat;
        Collider c=go.GetComponent<Collider>(); if(c)Destroy(c);
        return go.transform;
    }
    void Line(Transform parent,Vector3 a,Vector3 b,Material mat,float width)
    {
        GameObject go=new GameObject("SuitWebSeam"); go.transform.SetParent(parent,false);
        LineRenderer lr=go.AddComponent<LineRenderer>(); lr.useWorldSpace=false; lr.positionCount=2; lr.SetPosition(0,a); lr.SetPosition(1,b);
        lr.startWidth=width; lr.endWidth=width; lr.sharedMaterial=mat; lr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }
    Material MakeMat(Color color,bool glow=false)
    {
        Shader shader=Shader.Find("Universal Render Pipeline/Lit"); if(!shader)shader=Shader.Find("Standard");
        Material m=new Material(shader); m.color=color;
        if(glow&&m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.35f);}
        return m;
    }
}