using UnityEngine;

/// <summary>Spawns pedestrians and varied low-poly traffic for the city prototype.</summary>
public class CityAmbientSpawner : MonoBehaviour
{
    public int pedestrianCount=12,vehicleCount=12;
    public int seed=81;
    static readonly Vector3[] StreetLoop={new Vector3(55,.1f,0),new Vector3(55,.1f,27.5f),new Vector3(0,.1f,27.5f),new Vector3(-55,.1f,27.5f),new Vector3(-55,.1f,0),new Vector3(-55,.1f,-27.5f),new Vector3(0,.1f,-27.5f),new Vector3(55,.1f,-27.5f)};
    static readonly Color[] OutfitColors={new Color(.12f,.32f,.72f),new Color(.72f,.16f,.12f),new Color(.16f,.48f,.34f),new Color(.68f,.48f,.18f),new Color(.34f,.24f,.58f),new Color(.16f,.18f,.22f),new Color(.72f,.72f,.68f),new Color(.12f,.52f,.62f)};
    void Start(){Spawn();}
    void Spawn()
    {
        Random.State old=Random.state;Random.InitState(seed);
        Transform[] route=new Transform[StreetLoop.Length];
        for(int i=0;i<route.Length;i++){var p=new GameObject("CityRoutePoint_"+i).transform;p.SetParent(transform,false);p.position=StreetLoop[i];route[i]=p;}
        GameObject male=Resources.Load<GameObject>("CharacterModels/QuaterniusMale");
        GameObject female=Resources.Load<GameObject>("CharacterModels/QuaterniusFemale");
        for(int i=0;i<pedestrianCount;i++)
        {
            var npc=new GameObject("Pedestrian_"+(i+1));npc.transform.SetParent(transform,false);
            npc.transform.position=Vector3.Lerp(route[i%8].position,route[(i+1)%8].position,Random.value);
            GameObject model=Random.value<.5f?male:female;
            if(model){GameObject visual=Instantiate(model,npc.transform);visual.name="RiggedCivilianVisual";visual.transform.localPosition=Vector3.zero;visual.transform.localRotation=Quaternion.identity;visual.transform.localScale=Vector3.one;TintOutfit(visual,OutfitColors[Random.Range(0,OutfitColors.Length)]);}
            else{var visual=npc.AddComponent<ProceduralHumanoidBuilder>();visual.clothing=Color.HSVToRGB(Random.value,.58f,.72f);visual.accent=Color.HSVToRGB(Random.value,.72f,.92f);visual.trousers=Color.HSVToRGB(Random.value,.35f,.28f);visual.skin=Color.HSVToRGB(Random.Range(.04f,.12f),.35f,Random.Range(.55f,.82f));visual.animationScale=Random.Range(.7f,1.15f);}
            var bodyCollider=npc.AddComponent<CapsuleCollider>();bodyCollider.height=1.85f;bodyCollider.radius=.28f;bodyCollider.center=new Vector3(0,.92f,0);
            // Imported humanoid civilians receive lightweight bone-driven walk cycles.
            // The procedural fallback keeps its own generated motion.
            if (npc.GetComponentInChildren<Animator>() != null)
                npc.AddComponent<HumanoidMotionDriver>();
            var actor=npc.AddComponent<CityAmbientActor>();actor.route=route;actor.StartAt((i+1)%route.Length);
            actor.walkSpeed=Random.Range(1.05f,1.65f);actor.runSpeed=Random.Range(3.1f,4.2f);
            actor.residentName="Resident "+(i+1);
        }
        for(int i=0;i<vehicleCount;i++)
        {
            int lane=i%3;int routeIndex=(i*2)%route.Length;
            GameObject car=new GameObject("CityTrafficVehicle_"+(i+1));
            car.transform.SetParent(transform,false);
            car.transform.position=route[routeIndex].position+new Vector3((lane-1)*2.1f,.43f,0);
            car.transform.rotation=Quaternion.LookRotation((route[(routeIndex+1)%route.Length].position-route[routeIndex].position).normalized);
            // Mix compact cars, sports coupes, taxis, SUVs, vans and pickups.
            int style=i%6;
            car.transform.localScale=style==3?new Vector3(1.12f,1.12f,1.18f):style==4?new Vector3(1.05f,1.22f,1.35f):style==5?new Vector3(1.12f,1f,1.3f):style==1?new Vector3(.92f,.82f,.9f):Vector3.one;
            var box=car.AddComponent<BoxCollider>();box.size=new Vector3(1.85f,.9f,3.65f);
            var rb=car.AddComponent<Rigidbody>();rb.isKinematic=true;rb.useGravity=false;rb.mass=1100f;
            var drive=car.AddComponent<AmbientTrafficVehicle>();drive.vehicleStyle=style;drive.route=route;drive.speed=Random.Range(5.5f,9f);drive.StartAt((routeIndex+1)%route.Length);
        }
        Random.state=old;
    }
    static void TintOutfit(GameObject root,Color tint)
    {
        foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
        {Material[] materials=renderer.materials;for(int i=0;i<materials.Length;i++)if(materials[i]&&materials[i].HasProperty("_Color"))materials[i].color=Color.Lerp(materials[i].color,tint,.42f);renderer.materials=materials;}
    }
}