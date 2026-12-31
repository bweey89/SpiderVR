using UnityEngine;

/// <summary>Spawns a small Quest-friendly population and moving traffic loop in the generated district.</summary>
public class CityAmbientSpawner : MonoBehaviour
{
    public int pedestrianCount=12,vehicleCount=5; public float routeRadius=48f; public int seed=81;
    void Start(){Spawn();}
    void Spawn()
    {
        Random.State old=Random.state;Random.InitState(seed);
        Transform[] route=new Transform[8];for(int i=0;i<route.Length;i++){var p=new GameObject("CityRoutePoint_"+i).transform;p.SetParent(transform,false);float a=i*Mathf.PI*2f/route.Length;p.position=new Vector3(Mathf.Cos(a)*routeRadius,.1f,Mathf.Sin(a)*routeRadius);route[i]=p;}
        for(int i=0;i<pedestrianCount;i++)
        {
            var npc=GameObject.CreatePrimitive(PrimitiveType.Capsule);npc.name="Pedestrian_"+(i+1);npc.transform.SetParent(transform,false);npc.transform.position=new Vector3(Random.Range(-routeRadius,routeRadius),1f,Random.Range(-routeRadius,routeRadius));npc.transform.localScale=new Vector3(.42f,.9f,.42f);
            var r=npc.GetComponent<Renderer>();var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));m.color=Color.HSVToRGB(Random.value,.38f,.8f);r.sharedMaterial=m;
            var actor=npc.AddComponent<CityAmbientActor>();actor.route=route;actor.residentName="Resident "+(i+1);
            var head=GameObject.CreatePrimitive(PrimitiveType.Sphere);head.name="Head";head.transform.SetParent(npc.transform,false);head.transform.localPosition=new Vector3(0,.78f,0);head.transform.localScale=Vector3.one*.48f;Destroy(head.GetComponent<Collider>());head.GetComponent<Renderer>().sharedMaterial=m;
        }
        for(int i=0;i<vehicleCount;i++)
        {
            var car=GameObject.CreatePrimitive(PrimitiveType.Cube);car.name="CityTrafficCar_"+(i+1);car.transform.SetParent(transform,false);car.transform.position=route[i%route.Length].position+Vector3.up*.65f;car.transform.localScale=new Vector3(1.8f,.9f,3.4f);
            var r=car.GetComponent<Renderer>();var m=new Material(Shader.Find("Universal Render Pipeline/Lit")??Shader.Find("Standard"));m.color=Color.HSVToRGB(Random.value,.65f,.72f);r.sharedMaterial=m;
            var rb=car.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;car.AddComponent<AmbientTrafficVehicle>().route=route;
        }
        Random.state=old;
    }
}
