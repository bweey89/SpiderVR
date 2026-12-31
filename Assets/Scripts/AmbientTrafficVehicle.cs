using UnityEngine;

/// <summary>Low-cost kinematic vehicle following a closed street route.</summary>
public class AmbientTrafficVehicle : MonoBehaviour
{
    public Transform[] route; public float speed=7f,turnSpeed=3f; int index;
    public void StartAt(int waypoint){index=waypoint;}
    void Update(){if(route==null||route.Length==0||!route[index])return;Vector3 d=route[index].position-transform.position;d.y=0;if(d.magnitude<3f){index=(index+1)%route.Length;return;}Quaternion q=Quaternion.LookRotation(d.normalized);transform.rotation=Quaternion.Slerp(transform.rotation,q,turnSpeed*Time.deltaTime);transform.position+=transform.forward*speed*Time.deltaTime;}
}
