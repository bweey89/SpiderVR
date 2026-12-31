using UnityEngine;

/// <summary>Places throwable street trash cans and sewer lids around the generated city streets.</summary>
public class CityPropSpawner : MonoBehaviour
{
    public GameObject trashCanPrefab, sewerLidPrefab;
    public int trashCanCount=32, sewerLidCount=24, streetDetailCount=42;
    public Vector2 cityBounds=new Vector2(170,210);
    public float streetLevel=0.25f;
    public int seed=73;
    public VRPropInputBinder inputBinder;
    public bool clearBeforeSpawn = true;
    [ContextMenu("Spawn Street Props")]
    public void Spawn()
    {
        if (clearBeforeSpawn)
        {
            for (int i = transform.childCount - 1; i >= 0; i--) DestroyImmediate(transform.GetChild(i).gameObject);
        }
        Random.InitState(seed);
        for(int i=0;i<trashCanCount;i++)
            Make(trashCanPrefab,StreetPoint(),"TrashCan");
        for(int i=0;i<sewerLidCount;i++)
            Make(sewerLidPrefab,StreetPoint(),"SewerLid");
        for(int i=0;i<streetDetailCount;i++)
            MakeStreetDetail(StreetPoint(),i);
    }
    Vector3 StreetPoint()
    {
        float side = Random.Range(-4.5f, 4.5f);
        if (Random.value < .5f) return new Vector3(55f * Random.Range(-1, 2) + side, streetLevel, Random.Range(-80f, 80f));
        return new Vector3(Random.Range(-55f, 55f), streetLevel, (Random.value < .5f ? 27.5f : -27.5f) * (Random.value < .5f ? 1f : 3f) + side);
    }
    void MakeStreetDetail(Vector3 p,int index)
    {
        int kind=index%3;
        GameObject root=new GameObject(kind==0?"StreetHydrant":kind==1?"StreetBench":"SafetyBollard");
        root.transform.SetParent(transform,false);
        root.transform.position=p;
        if(kind==0)
        {
            DetailPart(root.transform,"HydrantBody",PrimitiveType.Cylinder,new Vector3(0,.42f,0),new Vector3(.22f,.42f,.22f),new Color(.78f,.08f,.06f));
            DetailPart(root.transform,"HydrantCap",PrimitiveType.Sphere,new Vector3(0,.83f,0),new Vector3(.28f,.16f,.28f),new Color(.9f,.72f,.12f));
            DetailPart(root.transform,"HydrantOutlet",PrimitiveType.Cylinder,new Vector3(.2f,.48f,0),new Vector3(.1f,.12f,.1f),new Color(.7f,.7f,.72f));
        }
        else if(kind==1)
        {
            DetailPart(root.transform,"BenchSeat",PrimitiveType.Cube,new Vector3(0,.48f,0),new Vector3(1.35f,.12f,.42f),new Color(.38f,.2f,.1f));
            DetailPart(root.transform,"BenchBack",PrimitiveType.Cube,new Vector3(0,.78f,-.17f),new Vector3(1.35f,.48f,.1f),new Color(.38f,.2f,.1f));
            DetailPart(root.transform,"BenchLeg_L",PrimitiveType.Cube,new Vector3(-.52f,.23f,0),new Vector3(.1f,.46f,.34f),new Color(.16f,.17f,.19f));
            DetailPart(root.transform,"BenchLeg_R",PrimitiveType.Cube,new Vector3(.52f,.23f,0),new Vector3(.1f,.46f,.34f),new Color(.16f,.17f,.19f));
        }
        else
        {
            DetailPart(root.transform,"Bollard",PrimitiveType.Cylinder,new Vector3(0,.38f,0),new Vector3(.12f,.38f,.12f),new Color(.9f,.58f,.08f));
            DetailPart(root.transform,"BollardCap",PrimitiveType.Sphere,new Vector3(0,.76f,0),new Vector3(.14f,.12f,.14f),new Color(.95f,.78f,.2f));
        }
    }
    void DetailPart(Transform parent,string label,PrimitiveType type,Vector3 localPosition,Vector3 scale,Color color)
    {
        GameObject part=GameObject.CreatePrimitive(type);
        part.name=label;
        part.transform.SetParent(parent,false);
        part.transform.localPosition=localPosition;
        part.transform.localScale=scale;
        Renderer renderer=part.GetComponent<Renderer>();
        if(renderer)renderer.material.color=color;
        Collider collider=part.GetComponent<Collider>();
        if(collider)DestroyImmediate(collider);
    }
    void Make(GameObject prefab,Vector3 p,string label)
    {
        GameObject go;
        if(prefab!=null) go=Instantiate(prefab,p,Quaternion.Euler(0,Random.Range(0,360),0),transform);
        else
        {
            go=GameObject.CreatePrimitive(label=="TrashCan"?PrimitiveType.Cylinder:PrimitiveType.Cylinder);
            go.transform.SetParent(transform); go.transform.position=p+Vector3.up*(label=="TrashCan"?.4f:-.17f);
            go.transform.localScale=label=="TrashCan"?new Vector3(.55f, .65f,.55f):new Vector3(.9f,.08f,.9f);
            go.name=label+"_Throwable";
            if(label=="SewerLid"){DestroyImmediate(go.GetComponent<Collider>());var mc=go.AddComponent<MeshCollider>();mc.sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;mc.convex=true;}
            var rb=go.AddComponent<Rigidbody>(); rb.mass=label=="TrashCan"?8f:12f;
        }
        if(go.GetComponent<Rigidbody>()==null) go.AddComponent<Rigidbody>();
        VRInteractableProp interactable = go.GetComponent<VRInteractableProp>();
        if(interactable==null) interactable = go.AddComponent<VRInteractableProp>();
        if(go.GetComponent<VRPropImpactDamage>()==null)go.AddComponent<VRPropImpactDamage>();
        if (inputBinder != null)
        {
            interactable.leftGrip = inputBinder.leftGrip; interactable.rightGrip = inputBinder.rightGrip;
            interactable.leftHand = inputBinder.leftHand; interactable.rightHand = inputBinder.rightHand;
            if (interactable.leftGrip != null) interactable.leftGrip.action.Enable();
            if (interactable.rightGrip != null) interactable.rightGrip.action.Enable();
        }
        Collider col = go.GetComponent<Collider>();
        if (col == null) go.AddComponent<CapsuleCollider>();
    }
}
