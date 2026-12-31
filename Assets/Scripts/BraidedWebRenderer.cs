using UnityEngine;

/// <summary>
/// Adds three helical fiber strands around the gameplay tether LineRenderer.
/// It follows the existing Quest web input, so controller release/attachment logic remains authoritative.
/// </summary>
[RequireComponent(typeof(LineRenderer))]
public class BraidedWebRenderer : MonoBehaviour
{
    [Range(4,48)] public int segments = 18;
    [Range(.002f,.04f)] public float braidRadius = .012f;
    [Range(.001f,.02f)] public float strandWidth = .0045f;
    public float twistsPerMeter = 7f;
    LineRenderer source;
    LineRenderer[] strands;
    Material strandMaterial;

    void Awake()
    {
        source = GetComponent<LineRenderer>();
        Shader shader = Shader.Find("Sprites/Default");
        strandMaterial = new Material(shader);
        strandMaterial.color = new Color(.92f,.96f,1f,1f);
        strands = new LineRenderer[3];
        for (int i=0;i<3;i++)
        {
            GameObject child = new GameObject("BraidedFiber_"+(i+1));
            child.transform.SetParent(transform,false);
            LineRenderer line = child.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = segments + 1;
            line.startWidth = strandWidth; line.endWidth = strandWidth * .72f;
            line.material = strandMaterial;
            line.startColor = new Color(.98f,.99f,1f,1f);
            line.endColor = new Color(.78f,.86f,.95f,1f);
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            strands[i] = line;
        }
    }

    void LateUpdate()
    {
        if (!source || !source.enabled || source.positionCount < 2)
        { SetVisible(false); return; }
        SetVisible(true);
        Vector3 start = source.GetPosition(0), end = source.GetPosition(source.positionCount-1);
        Vector3 axis = end-start;
        float length = axis.magnitude;
        if (length < .025f) { SetVisible(false); return; }
        Vector3 forward = axis/length;
        Vector3 reference = Mathf.Abs(Vector3.Dot(forward,Vector3.up)) > .92f ? Vector3.right : Vector3.up;
        Vector3 right = Vector3.Cross(forward,reference).normalized;
        Vector3 up = Vector3.Cross(forward,right).normalized;
        float turns = Mathf.Max(1f,length*twistsPerMeter);
        for(int strand=0;strand<3;strand++)
        {
            LineRenderer line = strands[strand];
            for(int j=0;j<=segments;j++)
            {
                float t=j/(float)segments;
                float angle=t*turns*Mathf.PI*2f + strand*Mathf.PI*2f/3f;
                float envelope=Mathf.Sin(Mathf.PI*t)*.85f+.15f;
                Vector3 offset=(right*Mathf.Cos(angle)+up*Mathf.Sin(angle))*braidRadius*envelope;
                line.SetPosition(j,Vector3.Lerp(start,end,t)+offset);
            }
        }
    }

    void SetVisible(bool visible)
    { if(strands==null)return; for(int i=0;i<strands.Length;i++) if(strands[i]) strands[i].enabled=visible; }
}
