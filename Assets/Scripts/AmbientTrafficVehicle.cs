using UnityEngine;
using System.Collections.Generic;

/// <summary>Traffic vehicle with simple bodywork, damage, fire, boss throwing and pedestrian pinning.</summary>
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class AmbientTrafficVehicle : MonoBehaviour
{
    public Transform[] route;
    public float speed=7f, turnSpeed=3f, maxDamage=100f, fireAtDamage=65f;
    public bool IsThrown { get; private set; }
    public bool IsBurning { get; private set; }
    int index; float damage, nextFireTick;
    Rigidbody body; GameObject flameRoot;
    readonly List<CityAmbientActor> pinned=new List<CityAmbientActor>();

    void Awake(){body=GetComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;BuildDetails();}
    public void StartAt(int waypoint){index=waypoint;}

    void Update()
    {
        if(!IsThrown&&!IsBurning&&route!=null&&route.Length>0&&route[index%route.Length])
        {
            Vector3 d=route[index%route.Length].position-transform.position;d.y=0;
            if(d.magnitude<3f)index=(index+1)%route.Length;
            else{Quaternion q=Quaternion.LookRotation(d.normalized,Vector3.up);transform.rotation=Quaternion.Slerp(transform.rotation,q,turnSpeed*Time.deltaTime);body.MovePosition(body.position+transform.forward*speed*Time.deltaTime);}
        }
        if(IsBurning&&Time.time>=nextFireTick)
        {
            nextFireTick=Time.time+1f;
            foreach(Collider c in Physics.OverlapSphere(transform.position,2.4f))
            {PlayerCombatHealth hp=c.GetComponentInParent<PlayerCombatHealth>();if(hp)hp.TakeDamage(3f,transform.position);}
        }
        if(IsThrown&&body.velocity.sqrMagnitude<.5f&&body.angularVelocity.sqrMagnitude<.5f)CheckPinnedPedestrians();
    }

    void BuildDetails()
    {
        Color paint=Color.HSVToRGB(Random.value,.7f,.78f);
        AddPart("CarBody",PrimitiveType.Cube,new Vector3(0,0,0),new Vector3(1.85f,.62f,3.65f),paint);
        AddPart("Cabin",PrimitiveType.Cube,new Vector3(0,.53f,-.12f),new Vector3(1.42f,.66f,1.8f),Color.Lerp(paint,Color.black,.25f));
        AddPart("Windshield",PrimitiveType.Cube,new Vector3(0,.57f,.78f),new Vector3(1.3f,.48f,.035f),new Color(.2f,.48f,.62f));
        AddPart("RearGlass",PrimitiveType.Cube,new Vector3(0,.57f,-1.02f),new Vector3(1.3f,.45f,.035f),new Color(.2f,.48f,.62f));
        AddPart("FrontBumper",PrimitiveType.Cube,new Vector3(0,-.2f,1.83f),new Vector3(1.8f,.18f,.16f),Color.gray);
        AddPart("RearBumper",PrimitiveType.Cube,new Vector3(0,-.2f,-1.83f),new Vector3(1.8f,.18f,.16f),Color.gray);
        for(int side=-1;side<=1;side+=2)for(int axle=-1;axle<=1;axle+=2)
        {GameObject wheel=AddPart("Wheel",PrimitiveType.Cylinder,new Vector3(side*.94f,-.22f,axle*1.18f),new Vector3(.42f,.18f,.42f),new Color(.035f,.035f,.04f));wheel.transform.localRotation=Quaternion.Euler(0,0,90);}
        AddPart("Headlight_L",PrimitiveType.Cube,new Vector3(-.58f,.02f,1.85f),new Vector3(.34f,.2f,.04f),new Color(1f,.9f,.55f));
        AddPart("Headlight_R",PrimitiveType.Cube,new Vector3(.58f,.02f,1.85f),new Vector3(.34f,.2f,.04f),new Color(1f,.9f,.55f));
    }
    GameObject AddPart(string n,PrimitiveType shape,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject p=GameObject.CreatePrimitive(shape);p.name=n;p.transform.SetParent(transform,false);p.transform.localPosition=pos;p.transform.localScale=scale;
        Collider c=p.GetComponent<Collider>();if(c)Destroy(c);
        Renderer r=p.GetComponent<Renderer>();if(r){Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");Material m=new Material(s);m.color=color;r.sharedMaterial=m;}
        return p;
    }

    public void TakeHit(float amount,Vector3 impulse)
    {
        if(amount<=0||IsBurning)return;damage=Mathf.Min(maxDamage,damage+amount);
        if(body.isKinematic){body.isKinematic=false;body.useGravity=true;}
        body.AddForce(impulse,ForceMode.Impulse);
        if(damage>=fireAtDamage)Ignite();
    }
    void Ignite()
    {
        if(IsBurning)return;IsBurning=true;IsThrown=false;ReleasePinnedPedestrians();body.isKinematic=true;
        flameRoot=new GameObject("VehicleFire");flameRoot.transform.SetParent(transform,false);
        for(int i=0;i<5;i++)
        {
            GameObject flame=GameObject.CreatePrimitive(PrimitiveType.Sphere);flame.name="Flame";flame.transform.SetParent(flameRoot.transform,false);
            flame.transform.localPosition=new Vector3(Random.Range(-.55f,.55f),.55f+Random.Range(0,.5f),Random.Range(-1.1f,1.1f));flame.transform.localScale=Vector3.one*Random.Range(.35f,.65f);
            Renderer r=flame.GetComponent<Renderer>();Shader s=Shader.Find("Legacy Shaders/Particles/Alpha Blended");if(!s)s=Shader.Find("Standard");Material m=new Material(s);m.color=new Color(1f,Random.Range(.18f,.55f),.02f);r.sharedMaterial=m;
            Collider c=flame.GetComponent<Collider>();if(c)Destroy(c);
        }
    }

    public bool TryBossThrow(Vector3 direction,float force)
    {
        if(IsThrown||IsBurning||damage>=maxDamage)return false;
        IsThrown=true;body.isKinematic=false;body.useGravity=true;
        body.AddForce((direction.normalized+Vector3.up*.42f)*force,ForceMode.Impulse);
        body.AddTorque(new Vector3(Random.Range(-2f,2f),Random.Range(-3f,3f),Random.Range(-2f,2f)),ForceMode.Impulse);
        return true;
    }
    void OnCollisionEnter(Collision collision)
    {
        if(!IsThrown)return;
        CityAmbientActor npc=collision.collider.GetComponentInParent<CityAmbientActor>();
        if(npc&&!pinned.Contains(npc)){pinned.Add(npc);npc.SetTrapped(true);}
        if(collision.relativeVelocity.magnitude>5f)TakeHit(collision.relativeVelocity.magnitude*2f,Vector3.zero);
        CheckPinnedPedestrians();
    }
    void CheckPinnedPedestrians()
    {
        if(!IsThrown)return;
        foreach(Collider c in Physics.OverlapBox(transform.position+Vector3.down*.45f,new Vector3(1f,.65f,1.9f),transform.rotation))
        {CityAmbientActor npc=c.GetComponentInParent<CityAmbientActor>();if(npc&&!pinned.Contains(npc)){pinned.Add(npc);npc.SetTrapped(true);}}
    }
    public void ReleasePinnedPedestrians(){foreach(CityAmbientActor npc in pinned)if(npc)npc.SetTrapped(false);pinned.Clear();}
    void OnDestroy(){ReleasePinnedPedestrians();}
}