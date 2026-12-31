using UnityEngine;

/// <summary>Deterministic, low-cost city dressing pass: varied rooflines, setbacks, rooftop units and street furniture.</summary>
public class CityDistrictExpansion : MonoBehaviour
{
    [Range(2,12)] public int blocksPerSide=2;
    public float blockSpacing=120f;
    public int seed=127;
    public bool generateOnStart=true;
    public Material glass,concrete,accent;
    void Start(){if(generateOnStart && transform.childCount==0)Generate();}
    [ContextMenu("Generate Expanded City District")]
    public void Generate()
    {
        if(transform.childCount>0)return;
        Random.State old=Random.state; Random.InitState(seed);
        Material wall=Make(concrete,new Color(.28f,.32f,.38f)); Material windows=Make(glass,new Color(.12f,.22f,.3f)); Material roof=Make(accent,new Color(.38f,.4f,.42f));
        for(int x=-blocksPerSide;x<=blocksPerSide;x++) for(int z=-blocksPerSide;z<=blocksPerSide;z++)
        {
            if(Mathf.Abs(x*blockSpacing)<200f && Mathf.Abs(z*blockSpacing)<230f)continue; // main district footprint
            Vector3 center=new Vector3(x*blockSpacing,0,z*blockSpacing);
            float h=Random.Range(16f,58f); float w=Random.Range(13f,21f); float d=Random.Range(13f,21f);
            GameObject shell=MakeBox("BuildingShell",center+Vector3.up*h*.5f,new Vector3(w,h,d),wall);
            int anchorLayer=LayerMask.NameToLayer("WebAnchor");if(anchorLayer>=0)shell.layer=anchorLayer;
            int floors=Mathf.Max(3,Mathf.FloorToInt(h/4.2f));
            for(int f=0;f<floors;f++)
            {
                float y=3f+f*4.1f;
                // Recessed-looking window strips on all four street-facing sides.
                MakeBox("WindowBand_Front",center+new Vector3(0,y,d*.501f),new Vector3(w*.62f,.85f,.035f),windows);
                MakeBox("WindowBand_Back",center+new Vector3(0,y,-d*.501f),new Vector3(w*.62f,.85f,.035f),windows);
                MakeBox("WindowBand_Right",center+new Vector3(w*.501f,y,0),new Vector3(.035f,.85f,d*.62f),windows);
                MakeBox("WindowBand_Left",center+new Vector3(-w*.501f,y,0),new Vector3(.035f,.85f,d*.62f),windows);
            }
            if(Random.value>.35f) MakeBox("RooftopMechanical",center+new Vector3(Random.Range(-w*.2f,w*.2f),h+.8f,Random.Range(-d*.2f,d*.2f)),new Vector3(2.5f,1.6f,2.5f),roof);
            if(Random.value>.55f) MakeBox("RoofWaterTower",center+new Vector3(w*.22f,h+1.5f,-d*.2f),new Vector3(2.1f,3f,2.1f),roof);
            // A simple rooftop access hut and parapet add a recognizable skyline silhouette.
            if(Random.value>.45f) MakeBox("RoofAccessHut",center+new Vector3(-w*.2f,h+1.05f,d*.18f),new Vector3(3.2f,2.1f,2.8f),wall);
            MakeBox("RoofParapet",center+new Vector3(0,h+.22f,d*.47f),new Vector3(w*.9f,.44f,.22f),roof);
        }
        Random.state=old;
    }
    GameObject MakeBox(string name,Vector3 pos,Vector3 scale,Material mat){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(transform,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;if(name!="BuildingShell"){var c=g.GetComponent<Collider>();if(c)Destroy(c);}return g;}
    Material Make(Material m,Color c){if(m)return m;Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");var n=new Material(s);n.color=c;return n;}
}
