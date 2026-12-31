using UnityEngine;

/// <summary>Expanding emissive ring used to accent impacts, boss telegraphs and defeats.</summary>
public class ProceduralShockwaveVFX : MonoBehaviour
{
    public Color color=Color.white;
    public float duration=.42f, radius=1.8f, width=.055f;
    float age;
    LineRenderer line;
    Material runtimeMaterial;
    void Awake()
    {
        line=gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace=false; line.loop=true; line.positionCount=33;
        line.startWidth=width; line.endWidth=width*.15f;
        Shader shader=Shader.Find("Sprites/Default");
        runtimeMaterial=new Material(shader); runtimeMaterial.color=color;
        line.sharedMaterial=runtimeMaterial;
        for(int i=0;i<=32;i++){float a=i*Mathf.PI*2f/32f;line.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)));}
    }
    void Update()
    {
        age+=Time.deltaTime;
        float t=Mathf.Clamp01(age/Mathf.Max(.05f,duration));
        transform.localScale=Vector3.one*Mathf.Lerp(.12f,radius,t);
        Color c=color; c.a=1f-t;
        if(runtimeMaterial)runtimeMaterial.color=c;
        if(age>=duration)Destroy(gameObject);
    }
    void OnDestroy(){if(runtimeMaterial)Destroy(runtimeMaterial);}
    public static void Spawn(Vector3 position,Color tint,float size)
    {
        GameObject ring=new GameObject("ImpactShockwaveRing");
        ring.transform.position=position+Vector3.up*.035f;
        ProceduralShockwaveVFX effect=ring.AddComponent<ProceduralShockwaveVFX>();
        effect.color=tint; effect.radius=Mathf.Max(.5f,size); effect.duration=.42f;
    }
}
