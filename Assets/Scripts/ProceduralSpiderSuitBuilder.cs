using UnityEngine;

/// <summary>Procedural full-body web-hero suit blockout with articulated limbs and swappable suit palettes.</summary>
public class ProceduralSpiderSuitBuilder : MonoBehaviour
{
    public bool buildOnStart = true;
    Transform suitRoot, torso, leftArm, rightArm, leftLeg, rightLeg;
    Material primary, secondary, web, lens;
    void Start(){ if(buildOnStart) Build(); }
    [ContextMenu("Build Full Body Spider Suit")]
    public void Build()
    {
        if(suitRoot) return;
        suitRoot=new GameObject("FullBodySpiderSuit").transform;
        suitRoot.SetParent(transform,false);
        primary=MakeMat(new Color(.72f,.035f,.06f));
        secondary=MakeMat(new Color(.025f,.08f,.38f));
        web=MakeMat(new Color(.012f,.012f,.018f));
        lens=MakeMat(new Color(.92f,.97f,1f),true);
        torso=Part(suitRoot,"SuitTorso",PrimitiveType.Capsule,new Vector3(0,1.05f,0),new Vector3(.39f,.58f,.25f),primary);
        Part(suitRoot,"SuitChestPanel",PrimitiveType.Sphere,new Vector3(0,1.25f,.13f),new Vector3(.31f,.31f,.12f),secondary);
        Part(suitRoot,"SuitBelt",PrimitiveType.Cylinder,new Vector3(0,.59f,0),new Vector3(.23f,.045f,.23f),secondary);
        Transform mask=Part(suitRoot,"SpiderMask",PrimitiveType.Sphere,new Vector3(0,1.82f,0),new Vector3(.245f,.3f,.23f),primary);
        // Angular, raised eye surrounds make the mask read clearly at close VR distance.
        Part(mask,"EyeFrame_L",PrimitiveType.Sphere,new Vector3(-.09f,.025f,.177f),new Vector3(.115f,.132f,.045f),web);
        Part(mask,"EyeFrame_R",PrimitiveType.Sphere,new Vector3(.09f,.025f,.177f),new Vector3(.115f,.132f,.045f),web);
        Part(mask,"EyeLens_L",PrimitiveType.Sphere,new Vector3(-.09f,.025f,.207f),new Vector3(.082f,.098f,.032f),lens);
        Part(mask,"EyeLens_R",PrimitiveType.Sphere,new Vector3(.09f,.025f,.207f),new Vector3(.082f,.098f,.032f),lens);
        // Raised spider emblem with a longer abdomen and eight tapered-looking legs.
        Part(suitRoot,"ChestSpiderBody",PrimitiveType.Capsule,new Vector3(0,1.26f,.245f),new Vector3(.045f,.16f,.028f),web);
        Part(suitRoot,"ChestSpiderHead",PrimitiveType.Sphere,new Vector3(0,1.39f,.25f),new Vector3(.055f,.055f,.03f),web);
        for(int side=-1;side<=1;side+=2)
        for(int leg=0;leg<4;leg++)
        {
            float y=1.39f-leg*.075f;
            float reach=.105f+leg*.035f;
            Line(suitRoot,new Vector3(side*.018f,y,.25f),new Vector3(side*reach,y+(leg-1.5f)*.045f,.235f),web,.014f);
        }
        // Subtle shoulder panels and red/blue seam accents, all unlit-shadow-free details.
        for(int side=-1;side<=1;side+=2)
        {
            Part(suitRoot,"ShoulderPanel_"+side,PrimitiveType.Sphere,new Vector3(side*.31f,1.43f,.005f),new Vector3(.18f,.2f,.255f),secondary);
            Line(suitRoot,new Vector3(side*.12f,.86f,.19f),new Vector3(side*.2f,1.48f,.16f),web,.009f);
        }
        leftArm=BuildArm("SuitArm_L",-.34f,primary,secondary);
        rightArm=BuildArm("SuitArm_R",.34f,primary,secondary);
        leftLeg=BuildLeg("SuitLeg_L",-.14f,primary,secondary);
        rightLeg=BuildLeg("SuitLeg_R",.14f,primary,secondary);
        // Web lattice on torso and upper legs adds readable suit texture at close range.
        for(int i=0;i<5;i++)
        {
            float y=.88f+i*.15f;
            Line(suitRoot,new Vector3(-.25f,y,.15f),new Vector3(.25f,y,.15f),web,.006f);
        }
        ApplyPalette(primary.color,secondary.color);
    }
    Transform BuildArm(string n,float x,Material red,Material blue)
    {
        Transform pivot=new GameObject(n).transform; pivot.SetParent(suitRoot,false); pivot.localPosition=new Vector3(x,1.34f,0);
        Part(pivot,"UpperSleeve",PrimitiveType.Capsule,new Vector3(0,-.19f,0),new Vector3(.13f,.3f,.13f),blue);
        Part(pivot,"Forearm",PrimitiveType.Capsule,new Vector3(0,-.48f,.015f),new Vector3(.115f,.3f,.12f),red);
        Part(pivot,"Glove",PrimitiveType.Sphere,new Vector3(0,-.68f,.04f),new Vector3(.12f,.13f,.13f),red);
        return pivot;
    }
    Transform BuildLeg(string n,float x,Material red,Material blue)
    {
        Transform pivot=new GameObject(n).transform; pivot.SetParent(suitRoot,false); pivot.localPosition=new Vector3(x,.62f,0);
        Part(pivot,"Thigh",PrimitiveType.Capsule,new Vector3(0,-.17f,0),new Vector3(.15f,.36f,.16f),blue);
        Part(pivot,"Shin",PrimitiveType.Capsule,new Vector3(0,-.49f,.015f),new Vector3(.13f,.32f,.14f),red);
        Part(pivot,"Boot",PrimitiveType.Cube,new Vector3(0,-.76f,.07f),new Vector3(.18f,.13f,.28f),blue);
        return pivot;
    }
    void Update()
    {
        if(!suitRoot) return;
        float gait=Mathf.Sin(Time.time*3.6f);
        leftArm.localRotation=Quaternion.Euler(gait*22f,0,0);
        rightArm.localRotation=Quaternion.Euler(-gait*22f,0,0);
        leftLeg.localRotation=Quaternion.Euler(-gait*25f,0,0);
        rightLeg.localRotation=Quaternion.Euler(gait*25f,0,0);
        torso.localPosition=new Vector3(0,1.05f+Mathf.Abs(gait)*.018f,0);
    }
    public void ApplyPalette(Color main,Color trim)
    {
        if(!suitRoot) return;
        foreach(Renderer r in suitRoot.GetComponentsInChildren<Renderer>(true))
        {
            string n=r.name;
            if(n.Contains("EyeLens")) r.material.color=new Color(.92f,.97f,1f);
            else if(n.Contains("Web")||n.Contains("SpiderBody")) r.material.color=Color.Lerp(main,Color.black,.82f);
            else if(n.Contains("UpperSleeve")||n.Contains("Boot")||n.Contains("ChestPanel")||n.Contains("Belt")) r.material.color=trim;
            else r.material.color=main;
        }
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
