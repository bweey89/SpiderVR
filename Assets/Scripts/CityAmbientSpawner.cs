using UnityEngine;

/// <summary>Spawns a small Quest-friendly population and moving traffic loop in the generated district.</summary>
public class CityAmbientSpawner : MonoBehaviour
{
    public int pedestrianCount=12,vehicleCount=5; public float routeRadius=48f; public int seed=81;
    static readonly Vector3[] StreetLoop={new Vector3(55,.1f,0),new Vector3(55,.1f,27.5f),new Vector3(0,.1f,27.5f),new Vector3(-55,.1f,27.5f),new Vector3(-55,.1f,0),new Vector3(-55,.1f,-27.5f),new Vector3(0,.1f,-27.5f),new Vector3(55,.1f,-27.5f)};
    void Start(){Spawn();}
    void Spawn()
    {
        Random.State old=Random.state;Random.InitState(seed);
        Transform[] route=new Transform[8];for(int i=0;i<route.Length;i++){var p=new GameObject("CityRoutePoint_"+i).transform;p.SetParent(transform,false);p.position=StreetLoop[i];route[i]=p;}
        for(int i=0;i<pedestrianCount;i++)
        {
            var npc=new GameObject("Pedestrian_"+(i+1));
            npc.transform.SetParent(transform,false);
            npc.transform.position=Vector3.Lerp(route[i%8].position,route[(i+1)%8].position,Random.value);
            var visual=npc.AddComponent<ProceduralHumanoidBuilder>();
            visual.clothing=Color.HSVToRGB(Random.value,.58f,.72f);
            visual.accent=Color.HSVToRGB(Random.value,.72f,.92f);
            visual.trousers=Color.HSVToRGB(Random.value,.35f,.28f);
            visual.skin=Color.HSVToRGB(Random.Range(.04f,.12f),.35f,Random.Range(.55f,.82f));
            visual.animationScale=Random.Range(.7f,1.15f);
            var bodyCollider=npc.AddComponent<CapsuleCollider>();
            bodyCollider.height=1.85f; bodyCollider.radius=.28f; bodyCollider.center=new Vector3(0,.92f,0);
            var actor=npc.AddComponent<CityAmbientActor>();actor.route=route;actor.StartAt((i+1)%route.Length);actor.residentName="Resident "+(i+1);
            var head=GameObject.CreatePrimitive(PrimitiveType.Sphere);head.name="Head";head.transform.SetParent(npc.transform,false);head.transform.localPosition=new Vector3(0,.78f,0);head.transform.localScale=Vector3.one*.48f;Destroy(head.GetComponent<Collider>());head.GetComponent<Renderer>().sharedMaterial=m;
        }
        for(int i=0;i<vehicleCount;i++)
        {
            var car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="CityTrafficCar_"+(i+1);car.transform.SetParent(transform,false);car.transform.position=route[i%route.Length].position+Vector3.up*.65f;car.transform.localScale=new Vector3(1.8f,.9f,3.4f);
            var r=car.GetComponent<Renderer>();var m=new Material(Shader.Find("Standard"));m.color=Color.HSVToRGB(Random.value,.65f,.72f);r.sharedMaterial=m;
            var rb=car.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;var drive=car.AddComponent<AmbientTrafficVehicle>();drive.route=route;drive.StartAt((i%route.Length+1)%route.Length);
        }
        Random.state=old;
    }
}
