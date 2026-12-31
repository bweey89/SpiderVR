using UnityEngine;

/// <summary>Places throwable street trash cans and sewer lids around the generated city streets.</summary>
public class CityPropSpawner : MonoBehaviour
{
    public GameObject trashCanPrefab, sewerLidPrefab;
    public int trashCanCount=32, sewerLidCount=24;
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
    }
    Vector3 StreetPoint()
    {
        float side = Random.Range(-4.5f, 4.5f);
        if (Random.value < .5f) return new Vector3(55f * Random.Range(-1, 2) + side, streetLevel, Random.Range(-80f, 80f));
        return new Vector3(Random.Range(-55f, 55f), streetLevel, (Random.value < .5f ? 27.5f : -27.5f) * (Random.value < .5f ? 1f : 3f) + side);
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
