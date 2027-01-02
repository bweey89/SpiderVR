using UnityEngine;

/// <summary>
/// Web of Shadows-inspired living tether: a dark central filament wrapped in twisting
/// crimson and charcoal fibers. The original LineRenderer remains the gameplay tether.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class BraidedWebRenderer : MonoBehaviour
{
    [Range(4,48)] public int segments = 22;
    [Range(.002f,.04f)] public float braidRadius = .0045f;
    [Range(.001f,.02f)] public float strandWidth = .0018f;
    public float twistsPerMeter = 8f;
    public float pulseSpeed = 3.2f;
    public bool webOfShadowsLook = true;
    LineRenderer source, core;
    LineRenderer[] strands;
    Material[] strandMaterials;
    static readonly Color[] ShadowColors = {
        new Color(.035f,.012f,.022f,1f),
        new Color(.48f,.018f,.045f,1f),
        new Color(.78f,.035f,.075f,1f),
        new Color(.12f,.012f,.025f,1f)
    };

    void Awake()
    {
        source = GetComponent<LineRenderer>();
        strands = new LineRenderer[4];
        strandMaterials = new Material[4];
        Shader shader = Shader.Find("Sprites/Default");
        if (!shader) shader = Shader.Find("Unlit/Color");
        GameObject coreObject = new GameObject("ShadowWeb_Core");
        coreObject.transform.SetParent(transform,false);
        core = coreObject.AddComponent<LineRenderer>();
        core.useWorldSpace = true; core.positionCount = 2;
        core.startWidth = strandWidth * 2.2f; core.endWidth = strandWidth * 1.5f;
        core.material = NewMaterial(new Color(.018f,.008f,.014f,1f),shader);
        core.startColor = new Color(.025f,.008f,.018f,1f);
        core.endColor = new Color(.12f,.012f,.028f,1f);
        core.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        for (int i=0;i<strands.Length;i++)
        {
            GameObject child = new GameObject("ShadowWeb_Fiber_"+(i+1));
            child.transform.SetParent(transform,false);
            LineRenderer line = child.AddComponent<LineRenderer>();
            line.useWorldSpace = true; line.positionCount = segments + 1;
            line.startWidth = strandWidth * (i==2 ? 1.2f : 1f);
            line.endWidth = strandWidth * .62f;
            strandMaterials[i] = NewMaterial(ShadowColors[i],shader);
            line.material = strandMaterials[i];
            line.startColor = ShadowColors[i];
            line.endColor = Color.Lerp(ShadowColors[i],Color.black,.28f);
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            strands[i] = line;
        }
    }

    void LateUpdate()
    {
        if (!source || !source.enabled || source.positionCount < 2)
        { SetVisible(false); return; }
        Vector3 start = source.GetPosition(0), end = source.GetPosition(source.positionCount-1);
        Vector3 axis = end-start;
        float length = axis.magnitude;
        if (length < .025f) { SetVisible(false); return; }
        SetVisible(true);
        core.SetPosition(0,start); core.SetPosition(1,end);
        Vector3 forward = axis/length;
        Vector3 reference = Mathf.Abs(Vector3.Dot(forward,Vector3.up)) > .92f ? Vector3.right : Vector3.up;
        Vector3 right = Vector3.Cross(forward,reference).normalized;
        Vector3 up = Vector3.Cross(forward,right).normalized;
        float turns = Mathf.Max(1f,length*twistsPerMeter);
        float pulse = webOfShadowsLook ? 1f + Mathf.Sin(Time.time*pulseSpeed)*.13f : 1f;
        for(int strand=0;strand<strands.Length;strand++)
        {
            LineRenderer line = strands[strand];
            for(int j=0;j<=segments;j++)
            {
                float t=j/(float)segments;
                float angle=t*turns*Mathf.PI*2f + strand*Mathf.PI*.5f + Time.time*1.7f;
                float envelope=Mathf.Sin(Mathf.PI*t)*.82f+.18f;
                float radius=braidRadius*pulse*envelope;
                Vector3 offset=(right*Mathf.Cos(angle)+up*Mathf.Sin(angle))*radius;
                line.SetPosition(j,Vector3.Lerp(start,end,t)+offset);
            }
        }
    }

    Material NewMaterial(Color color,Shader shader)
    { Material m=new Material(shader); m.color=color; return m; }

    void SetVisible(bool visible)
    {
        if(core) core.enabled=visible;
        if(strands==null)return;
        for(int i=0;i<strands.Length;i++) if(strands[i]) strands[i].enabled=visible;
    }
}
