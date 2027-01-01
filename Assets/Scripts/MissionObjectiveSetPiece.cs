using UnityEngine;

/// <summary>Builds small physical story props for mission objective markers.</summary>
public class MissionObjectiveSetPiece : MonoBehaviour
{
    public string missionType;
    public string missionId;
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
            BuildMissionSpecificProp(m);
        }
    }
    void BuildMissionSpecificProp(Material m)
    {
        string id = (missionId ?? "").ToLowerInvariant();
        if (id.Contains("power") || id.Contains("blackout") || id.Contains("signal"))
        {
            Part("PowerRelayCabinet",PrimitiveType.Cube,new Vector3(0,-.55f,1.35f),new Vector3(.95f,1.2f,.55f),m);
            Part("RelayScreen",PrimitiveType.Cube,new Vector3(0,-.2f,1.64f),new Vector3(.55f,.32f,.04f),MaterialColor(Color.cyan));
            Part("Antenna",PrimitiveType.Cylinder,new Vector3(0,.35f,1.35f),new Vector3(.045f,.55f,.045f),m);
        }
        else if (id.Contains("chase") || id.Contains("convoy") || id.Contains("delivery"))
        {
            Part("StolenCargo",PrimitiveType.Cube,new Vector3(0,-.48f,1.35f),new Vector3(1.35f,.85f,1.1f),m);
            Part("CargoSeal",PrimitiveType.Cube,new Vector3(0,-.02f,1.92f),new Vector3(.55f,.18f,.035f),MaterialColor(Color.yellow));
            Part("WheelMarker",PrimitiveType.Cylinder,new Vector3(.58f,-.88f,1.35f),new Vector3(.22f,.08f,.22f),m);
        }
        else if (id.Contains("photo") || id.Contains("evidence") || id.Contains("investigation") || id.Contains("setup"))
        {
            Part("EvidenceCase",PrimitiveType.Cube,new Vector3(0,-.62f,1.35f),new Vector3(.85f,.35f,.62f),m);
            Part("CameraRig",PrimitiveType.Cube,new Vector3(0,-.1f,1.35f),new Vector3(.42f,.25f,.3f),MaterialColor(Color.white));
            Part("Lens",PrimitiveType.Cylinder,new Vector3(0,-.1f,1.53f),new Vector3(.12f,.08f,.12f),MaterialColor(Color.black));
        }
        else if (id.Contains("stealth") || id.Contains("alarm"))
        {
            Part("SecurityConsole",PrimitiveType.Cube,new Vector3(0,-.5f,1.35f),new Vector3(.8f,1f,.45f),m);
            Part("Keypad",PrimitiveType.Cube,new Vector3(0,-.25f,1.6f),new Vector3(.32f,.26f,.035f),MaterialColor(Color.green));
            Part("Camera",PrimitiveType.Sphere,new Vector3(0,.2f,1.35f),Vector3.one*.22f,MaterialColor(Color.red));
        }
        else if (id.Contains("bridge") || id.Contains("rescue") || id.Contains("prologue_1") || id.Contains("epilogue_09"))
        {
            Part("RescueCradle",PrimitiveType.Cube,new Vector3(0,-.62f,1.35f),new Vector3(1.25f,.35f,.8f),m);
            Part("RescueBeacon",PrimitiveType.Sphere,new Vector3(0,.05f,1.35f),Vector3.one*.3f,MaterialColor(Color.yellow));
            Part("SupportPost",PrimitiveType.Cylinder,new Vector3(.62f,-.1f,1.35f),new Vector3(.08f,.8f,.08f),m);
        }
        else if (id.Contains("science") || id.Contains("research") || id.Contains("lab"))
        {
            Part("ResearchPod",PrimitiveType.Cylinder,new Vector3(0,-.42f,1.35f),new Vector3(.5f,.55f,.5f),m);
            Part("SampleCore",PrimitiveType.Sphere,new Vector3(0,.18f,1.35f),Vector3.one*.32f,MaterialColor(Color.cyan));
        }
        else
        {
            Part("EmergencySupplyCrate",PrimitiveType.Cube,new Vector3(0,-.58f,1.35f),new Vector3(1.05f,.8f,.85f),m);
            Part("EmergencyMark",PrimitiveType.Cube,new Vector3(0,-.08f,1.79f),new Vector3(.45f,.12f,.035f),MaterialColor(Color.white));
        }
    }

    Material MaterialColor(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        if (material.HasProperty("_Color")) material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        return material;
    }

    void Part(string n,PrimitiveType t,Vector3 p,Vector3 z,Material m)
    {
        var g=GameObject.CreatePrimitive(t);g.name=n;g.transform.SetParent(transform,false);g.transform.localPosition=p;g.transform.localScale=z;
        var r=g.GetComponent<Renderer>();if(r)r.sharedMaterial=m;var c=g.GetComponent<Collider>();if(c)Destroy(c);
    }
}