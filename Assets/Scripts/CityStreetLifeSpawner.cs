using UnityEngine;

/// <summary>Quest-friendly district pass: storefronts, lit shop interiors, crosswalks and traffic signals.</summary>
public class CityStreetLifeSpawner : MonoBehaviour
{
    public int storefrontCount = 8;
    Material brick, glass, awning, sign, metal, warm;
    void Start()
    {
        Shader s=Shader.Find("Universal Render Pipeline/Lit"); if(!s)s=Shader.Find("Standard");
        brick=Mat(s,new Color(.28f,.24f,.22f)); glass=Mat(s,new Color(.08f,.25f,.34f));
        awning=Mat(s,new Color(.72f,.16f,.12f)); sign=Mat(s,new Color(.08f,.12f,.16f));
        metal=Mat(s,new Color(.12f,.14f,.16f)); warm=Mat(s,new Color(1f,.68f,.3f));
        warm.EnableKeyword("_EMISSION"); if(warm.HasProperty("_EmissionColor"))warm.SetColor("_EmissionColor",new Color(1f,.4f,.12f)*1.2f);
        BuildStorefronts(); BuildSignals();
    }
    Material Mat(Shader s,Color c){var m=new Material(s);if(m.HasProperty("_Color"))m.color=c;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",c);return m;}
    void BuildStorefronts()
    {
        Vector3[] spots={new Vector3(22,0,19),new Vector3(-22,0,19),new Vector3(22,0,-19),new Vector3(-22,0,-19),
            new Vector3(82,0,19),new Vector3(-82,0,-19),new Vector3(19,0,82),new Vector3(-19,0,-82)};
        for(int i=0;i<Mathf.Min(storefrontCount,spots.Length);i++)
        {
            Transform root=new GameObject("StreetStorefront_"+i).transform;root.SetParent(transform,true);root.position=spots[i];
            Part(root,"ShopFrame",PrimitiveType.Cube,new Vector3(0,1.55f,0),new Vector3(4.8f,3.1f,.28f),brick);
            Part(root,"DisplayGlass",PrimitiveType.Cube,new Vector3(0,1.45f,.17f),new Vector3(3.65f,1.9f,.06f),glass);
            Part(root,"Door",PrimitiveType.Cube,new Vector3(1.72f,1.12f,.22f),new Vector3(.72f,2.25f,.1f),metal);
            Part(root,"Awning",PrimitiveType.Cube,new Vector3(0,2.8f,.65f),new Vector3(5.15f,.28f,1.25f),awning);
            Part(root,"SignPanel",PrimitiveType.Cube,new Vector3(0,3.18f,.2f),new Vector3(3.7f,.42f,.12f),sign);
            Part(root,"WarmInteriorCounter",PrimitiveType.Cube,new Vector3(-.5f,.78f,.9f),new Vector3(1.8f,.85f,.65f),warm);
            Part(root,"InteriorShelf",PrimitiveType.Cube,new Vector3(-1.25f,1.65f,.95f),new Vector3(.22f,1.25f,.35f),metal);
            Part(root,"InteriorLight",PrimitiveType.Sphere,new Vector3(0,2.5f,1.15f),Vector3.one*.18f,warm);
        }
    }
    void BuildSignals()
    {
        Vector3[] corners={new Vector3(8,0,8),new Vector3(-8,0,8),new Vector3(8,0,-8),new Vector3(-8,0,-8),
            new Vector3(52,0,8),new Vector3(-52,0,-8)};
        for(int i=0;i<corners.Length;i++)
        {
            Transform root=new GameObject("TrafficSignal_"+i).transform;root.SetParent(transform,true);root.position=corners[i];
            Part(root,"SignalPole",PrimitiveType.Cylinder,new Vector3(0,2.1f,0),new Vector3(.09f,2.1f,.09f),metal);
            Part(root,"SignalBox",PrimitiveType.Cube,new Vector3(.0f,4.1f,0),new Vector3(.42f,1.05f,.28f),sign);
            Part(root,"RedLight",PrimitiveType.Sphere,new Vector3(0,4.42f,.16f),Vector3.one*.2f,awning);
            Part(root,"GreenLight",PrimitiveType.Sphere,new Vector3(0,3.82f,.16f),Vector3.one*.2f,warm);
        }
    }
    GameObject Part(Transform p,string n,PrimitiveType t,Vector3 pos,Vector3 scale,Material m)
    {
        var g=GameObject.CreatePrimitive(t);g.name=n;g.transform.SetParent(p,false);g.transform.localPosition=pos;g.transform.localScale=scale;
        var r=g.GetComponent<Renderer>();if(r)r.sharedMaterial=m;var c=g.GetComponent<Collider>();if(c)Destroy(c);return g;
    }
}