using UnityEngine;

/// <summary>Builds small physical story props for mission objective markers.</summary>
public class MissionObjectiveSetPiece : MonoBehaviour
{
    public string missionType;
    public int objectiveIndex;
    public void Build()
    {
        Shader s=Shader.Find("Universal Render Pipeline/Lit");if(!s)s=Shader.Find("Standard");
        Color c=missionType=="RESCUE"?new Color(.95f,.55f,.12f):missionType=="INVESTIGATION"?new Color(.15f,.7f,.9f):missionType=="STEALTH"?new Color(.25f,.85f,.45f):new Color(.8f,.28f,.16f);
        Material m=new Material(s);if(m.HasProperty("_Color"))m.color=c;if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",c);
        if(m.HasProperty("_EmissionColor")){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*.35f);}
        if(missionType=="RESCUE")
        {
            Part("RescuePod",PrimitiveType.Cube,new Vector3(0,-.55f,1.4f),new Vector3(1.1f,.8f,.7f),m);
            Part("RescueBeacon",PrimitiveType.Sphere,new Vector3(0,.1f,1.4f),Vector3.one*.22f,m);
        }
        else if(missionType=="INVESTIGATION")
        {
            Part("EvidenceCase",PrimitiveType.Cube,new Vector3(0,-.65f,1.35f),new Vector3(.8f,.35f,.55f),m);
            Part("EvidenceHologram",PrimitiveType.Cube,new Vector3(0,-.15f,1.35f),new Vector3(.62f,.06f,.42f),m);
        }
        else if(missionType=="STEALTH")
        {
            Part("RelayCabinet",PrimitiveType.Cube,new Vector3(0,-.55f,1.35f),new Vector3(.75f,1.15f,.5f),m);
            Part("RelayAntenna",PrimitiveType.Cylinder,new Vector3(0,.25f,1.35f),new Vector3(.045f,.65f,.045f),m);
        }
        else
        {
            Part("CargoCrate",PrimitiveType.Cube,new Vector3(0,-.65f,1.35f),new Vector3(1.05f,.9f,.9f),m);
            Part("CargoMark",PrimitiveType.Cube,new Vector3(0,-.15f,1.82f),new Vector3(.45f,.18f,.035f),m);
        }
    }
    void Part(string n,PrimitiveType t,Vector3 p,Vector3 z,Material m)
    {
        var g=GameObject.CreatePrimitive(t);g.name=n;g.transform.SetParent(transform,false);g.transform.localPosition=p;g.transform.localScale=z;
        var r=g.GetComponent<Renderer>();if(r)r.sharedMaterial=m;var c=g.GetComponent<Collider>();if(c)Destroy(c);
    }
}