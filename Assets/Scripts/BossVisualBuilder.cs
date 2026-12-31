using UnityEngine;

/// <summary>Generates recognizable low-poly prototype silhouettes for nine boss archetypes.
/// These are gameplay blockout meshes assembled from primitives, not final character art.</summary>
public class BossVisualBuilder : MonoBehaviour
{
    public SpiderBossType type;
    public Material primary, secondary, accent;
    public bool buildOnStart = true;
    void Start() { if (buildOnStart && transform.childCount == 0) Build(); }
    [ContextMenu("Build Boss Prototype Visual")]
    public void Build()
    {
        if (transform.childCount > 0) return;
        Color a = Color.gray, b = Color.black, c = Color.white;
        switch (type)
        {
            case SpiderBossType.GreenGoblin: a = new Color(.12f,.42f,.18f); b = new Color(.28f,.3f,.32f); c = new Color(.8f,.35f,.08f); break;
            case SpiderBossType.DoctorOctopus: a = new Color(.15f,.32f,.22f); b = new Color(.12f,.12f,.14f); c = new Color(.8f,.55f,.12f); break;
            case SpiderBossType.Venom: a = new Color(.025f,.025f,.035f); b = new Color(.08f,.08f,.1f); c = Color.white; break;
            case SpiderBossType.Electro: a = new Color(.12f,.2f,.32f); b = new Color(.08f,.12f,.2f); c = Color.cyan; break;
            case SpiderBossType.Rhino: a = new Color(.38f,.4f,.43f); b = new Color(.18f,.2f,.23f); c = new Color(.65f,.7f,.75f); break;
            case SpiderBossType.Mysterio: a = new Color(.18f,.28f,.2f); b = new Color(.12f,.18f,.15f); c = new Color(.2f,.85f,.5f); break;
            case SpiderBossType.Vulture: a = new Color(.18f,.32f,.22f); b = new Color(.1f,.14f,.12f); c = new Color(.75f,.72f,.48f); break;
            case SpiderBossType.Scorpion: a = new Color(.18f,.42f,.2f); b = new Color(.08f,.12f,.1f); c = new Color(.85f,.55f,.12f); break;
            case SpiderBossType.Kingpin: a = new Color(.72f,.72f,.75f); b = new Color(.12f,.14f,.2f); c = new Color(.55f,.12f,.18f); break;
        }
        Material ma = MakeMat(primary,a), mb = MakeMat(secondary,b), mc = MakeMat(accent,c);
        Part("Torso",PrimitiveType.Capsule,new Vector3(0,1.25f,0),new Vector3(.85f,1.25f,.48f),ma);
        Part("Head",PrimitiveType.Sphere,new Vector3(0,2.25f,0),new Vector3(.55f,.62f,.52f),mb);
        Part("LeftArm",PrimitiveType.Capsule,new Vector3(-.62f,1.35f,0),new Vector3(.28f,.85f,.3f),ma);
        Part("RightArm",PrimitiveType.Capsule,new Vector3(.62f,1.35f,0),new Vector3(.28f,.85f,.3f),ma);
        Part("LeftLeg",PrimitiveType.Capsule,new Vector3(-.25f,.35f,0),new Vector3(.3f,.8f,.35f),mb);
        Part("RightLeg",PrimitiveType.Capsule,new Vector3(.25f,.35f,0),new Vector3(.3f,.8f,.35f),mb);
        if (type == SpiderBossType.GreenGoblin) { Part("GoblinGlider",PrimitiveType.Cube,new Vector3(0,.45f,-1.25f),new Vector3(2.2f,.18f,.65f),mc); Part("GliderFin",PrimitiveType.Cube,new Vector3(0,.8f,-1.45f),new Vector3(.18f,.8f,.35f),mc); }
        if (type == SpiderBossType.DoctorOctopus)
        {
            for(int i=0;i<4;i++)
            {
                float side=i%2==0?-1f:1f; float z=i<2?-.5f:.5f;
                Transform segment=Part("TentacleSegment_"+i,PrimitiveType.Capsule,new Vector3(side*.72f,1.42f,z),new Vector3(.17f,.68f,.17f),mc).transform;
                segment.localRotation=Quaternion.Euler(0,0,side*68f);
                for(int j=1;j<3;j++)
                {
                    GameObject link=GameObject.CreatePrimitive(PrimitiveType.Capsule); link.name="TentacleSegment_"+i+"_"+j; link.transform.SetParent(segment,false);
                    link.transform.localPosition=new Vector3(side*.58f,0,0); link.transform.localRotation=Quaternion.Euler(0,0,side*18f);
                    link.transform.localScale=new Vector3(.14f,.62f-j*.06f,.14f); link.GetComponent<Renderer>().sharedMaterial=mc;
                }
            }
        }
        if (type == SpiderBossType.Venom) { Part("Jaw",PrimitiveType.Cube,new Vector3(0,1.98f,.42f),new Vector3(.48f,.16f,.12f),mc); Part("ChestMark",PrimitiveType.Cube,new Vector3(0,1.45f,.25f),new Vector3(.5f,.55f,.08f),mc); }
        if (type == SpiderBossType.Electro) { for(int i=0;i<5;i++) Part("ArcNode_"+i,PrimitiveType.Sphere,new Vector3(Mathf.Sin(i*1.25f)*.85f,1.2f+i*.28f,0),Vector3.one*.14f,mc); }
        if (type == SpiderBossType.Rhino) { Part("Horn",PrimitiveType.Cylinder,new Vector3(0,2.2f,.48f),new Vector3(.18f,.8f,.18f),mc).transform.localRotation=Quaternion.Euler(0,0,90); Part("ShoulderArmor",PrimitiveType.Cube,new Vector3(0,1.8f,0),new Vector3(1.55f,.42f,.65f),mb); }
        if (type == SpiderBossType.Mysterio) { Part("Helmet",PrimitiveType.Sphere,new Vector3(0,2.25f,0),new Vector3(.68f,.7f,.68f),mc); Part("Cape",PrimitiveType.Cube,new Vector3(0,1.25f,-.42f),new Vector3(1.1f,1.6f,.12f),mb); }
        if (type == SpiderBossType.Vulture) { Part("VultureWing_L",PrimitiveType.Cube,new Vector3(-1.2f,1.55f,-.1f),new Vector3(1.55f,.18f,.72f),mc).transform.localRotation=Quaternion.Euler(0,0,18); Part("VultureWing_R",PrimitiveType.Cube,new Vector3(1.2f,1.55f,-.1f),new Vector3(1.55f,.18f,.72f),mc).transform.localRotation=Quaternion.Euler(0,0,-18); Part("VultureGoggles",PrimitiveType.Cube,new Vector3(0,2.3f,.25f),new Vector3(.58f,.18f,.1f),mc); }
        if (type == SpiderBossType.Scorpion) { Part("ScorpionTailBase",PrimitiveType.Capsule,new Vector3(0,1.9f,-.55f),new Vector3(.2f,.85f,.2f),mc).transform.localRotation=Quaternion.Euler(35,0,0); Part("ScorpionStinger",PrimitiveType.Cylinder,new Vector3(0,2.65f,-.9f),new Vector3(.28f,.48f,.28f),mb); Part("ScorpionClaw_L",PrimitiveType.Cube,new Vector3(-.85f,1.15f,.2f),new Vector3(.38f,.28f,.55f),mc); Part("ScorpionClaw_R",PrimitiveType.Cube,new Vector3(.85f,1.15f,.2f),new Vector3(.38f,.28f,.55f),mc); }
        if (type == SpiderBossType.Kingpin) { Part("KingpinVest",PrimitiveType.Cube,new Vector3(0,1.4f,.28f),new Vector3(.95f,.95f,.25f),mb); Part("KingpinTie",PrimitiveType.Cube,new Vector3(0,1.65f,.43f),new Vector3(.12f,.65f,.08f),mc); Part("KingpinCigar",PrimitiveType.Cylinder,new Vector3(.25f,2.15f,.36f),new Vector3(.045f,.28f,.045f),mc).transform.localRotation=Quaternion.Euler(90,0,0); }

        // Extra silhouette accents make each archetype easier to read at VR viewing distance.
        if (type == SpiderBossType.GreenGoblin) { Part("GoblinEar_L",PrimitiveType.Cylinder,new Vector3(-.42f,2.55f,0),new Vector3(.22f,.5f,.2f),ma); Part("GoblinEar_R",PrimitiveType.Cylinder,new Vector3(.42f,2.55f,0),new Vector3(.22f,.5f,.2f),ma); Part("GoblinEye_L",PrimitiveType.Sphere,new Vector3(-.18f,2.3f,.25f),new Vector3(.13f,.08f,.05f),mc); Part("GoblinEye_R",PrimitiveType.Sphere,new Vector3(.18f,2.3f,.25f),new Vector3(.13f,.08f,.05f),mc); }
        if (type == SpiderBossType.DoctorOctopus) { Part("OckGoggle_L",PrimitiveType.Sphere,new Vector3(-.2f,2.3f,.24f),new Vector3(.17f,.12f,.07f),mc); Part("OckGoggle_R",PrimitiveType.Sphere,new Vector3(.2f,2.3f,.24f),new Vector3(.17f,.12f,.07f),mc); Part("Harness",PrimitiveType.Cube,new Vector3(0,1.55f,-.25f),new Vector3(1.05f,.35f,.25f),mb); }
        if (type == SpiderBossType.Venom) { Part("VenomEye_L",PrimitiveType.Cube,new Vector3(-.2f,2.34f,.22f),new Vector3(.27f,.12f,.07f),mc); Part("VenomEye_R",PrimitiveType.Cube,new Vector3(.2f,2.34f,.22f),new Vector3(.27f,.12f,.07f),mc); Part("VenomFang_L",PrimitiveType.Cylinder,new Vector3(-.16f,1.98f,.48f),new Vector3(.09f,.22f,.09f),mc); Part("VenomFang_R",PrimitiveType.Cylinder,new Vector3(.16f,1.98f,.48f),new Vector3(.09f,.22f,.09f),mc); }
        if (type == SpiderBossType.Electro) { Part("ElectroMask",PrimitiveType.Cube,new Vector3(0,2.25f,.22f),new Vector3(.55f,.22f,.1f),mc); Part("PowerCore",PrimitiveType.Sphere,new Vector3(0,1.45f,.3f),new Vector3(.28f,.28f,.12f),mc); }
        if (type == SpiderBossType.Rhino) { Part("RhinoVisor",PrimitiveType.Cube,new Vector3(0,2.2f,.25f),new Vector3(.48f,.18f,.1f),mc); Part("KneeArmor_L",PrimitiveType.Cube,new Vector3(-.25f,.55f,.2f),new Vector3(.4f,.38f,.2f),mb); Part("KneeArmor_R",PrimitiveType.Cube,new Vector3(.25f,.55f,.2f),new Vector3(.4f,.38f,.2f),mb); }
        if (type == SpiderBossType.Mysterio) { Part("MysterioCollar",PrimitiveType.Cylinder,new Vector3(0,1.95f,0),new Vector3(.72f,.22f,.72f),mc); Part("MysterioCapeShoulder",PrimitiveType.Cube,new Vector3(0,1.8f,-.42f),new Vector3(1.4f,.25f,.2f),mc); }
        // Layered silhouette details: armor, webbed seams, energy conduits and signature gear.
        if (type == SpiderBossType.GreenGoblin)
        {
            Part("GoblinChestArmor",PrimitiveType.Sphere,new Vector3(0,1.48f,.28f),new Vector3(.48f,.55f,.18f),mb);
            Part("GoblinBelt",PrimitiveType.Cube,new Vector3(0,.86f,.02f),new Vector3(.9f,.16f,.52f),mc);
            Part("GoblinBoot_L",PrimitiveType.Cube,new Vector3(-.25f,.05f,.12f),new Vector3(.42f,.22f,.58f),mb);
            Part("GoblinBoot_R",PrimitiveType.Cube,new Vector3(.25f,.05f,.12f),new Vector3(.42f,.22f,.58f),mb);
            for(int i=0;i<3;i++) Part("GliderThruster_"+i,PrimitiveType.Cylinder,new Vector3((i-1)*.58f,.34f,-1.5f),new Vector3(.14f,.32f,.14f),mb);
        }
        if (type == SpiderBossType.DoctorOctopus)
        {
            for(int side=-1;side<=1;side+=2)
            {
                Part("OckShoulderArmor_"+side,PrimitiveType.Sphere,new Vector3(side*.55f,1.78f,-.12f),new Vector3(.42f,.35f,.42f),mb);
                Part("OckForearmGauntlet_"+side,PrimitiveType.Cylinder,new Vector3(side*.78f,.9f,.05f),new Vector3(.24f,.42f,.24f),mc);
            }
            for(int i=0;i<4;i++)
            {
                float side=i%2==0?-1f:1f; float z=i<2?-.55f:.55f;
                GameObject tip=Part("TentacleClaw_"+i,PrimitiveType.Sphere,new Vector3(side*(1.75f+(i/2)*.35f),1.55f,z),new Vector3(.22f,.22f,.22f),mb);
            }
        }
        if (type == SpiderBossType.Venom)
        {
            Part("VenomShoulder_L",PrimitiveType.Sphere,new Vector3(-.53f,1.82f,.02f),new Vector3(.43f,.42f,.4f),ma);
            Part("VenomShoulder_R",PrimitiveType.Sphere,new Vector3(.53f,1.82f,.02f),new Vector3(.43f,.42f,.4f),ma);
            Part("VenomClaw_L",PrimitiveType.Cylinder,new Vector3(-.72f,.65f,.22f),new Vector3(.13f,.48f,.13f),mc);
            Part("VenomClaw_R",PrimitiveType.Cylinder,new Vector3(.72f,.65f,.22f),new Vector3(.13f,.48f,.13f),mc);
            Part("VenomBackSpine",PrimitiveType.Capsule,new Vector3(0,1.8f,-.38f),new Vector3(.28f,.7f,.2f),mb);
        }
        if (type == SpiderBossType.Electro)
        {
            Part("ElectroShoulder_L",PrimitiveType.Sphere,new Vector3(-.58f,1.75f,0),new Vector3(.35f,.4f,.34f),mc);
            Part("ElectroShoulder_R",PrimitiveType.Sphere,new Vector3(.58f,1.75f,0),new Vector3(.35f,.4f,.34f),mc);
            for(int i=0;i<4;i++) Part("ElectroConduit_"+i,PrimitiveType.Cylinder,new Vector3((i%2==0?-1:1)*.34f,1.25f+(i/2)*.3f,.29f),new Vector3(.045f,.5f,.045f),mc);
        }
        if (type == SpiderBossType.Rhino)
        {
            Part("RhinoChestPlate",PrimitiveType.Sphere,new Vector3(0,1.45f,.3f),new Vector3(.65f,.6f,.22f),mc);
            Part("RhinoShoulder_L",PrimitiveType.Cube,new Vector3(-.62f,1.75f,0),new Vector3(.52f,.48f,.62f),mb);
            Part("RhinoShoulder_R",PrimitiveType.Cube,new Vector3(.62f,1.75f,0),new Vector3(.52f,.48f,.62f),mb);
            Part("RhinoGauntlet_L",PrimitiveType.Cylinder,new Vector3(-.72f,.9f,.08f),new Vector3(.28f,.55f,.28f),mb);
            Part("RhinoGauntlet_R",PrimitiveType.Cylinder,new Vector3(.72f,.9f,.08f),new Vector3(.28f,.55f,.28f),mb);
        }
        if (type == SpiderBossType.Mysterio)
        {
            Part("MysterioOrbCore",PrimitiveType.Sphere,new Vector3(0,1.52f,.32f),new Vector3(.2f,.2f,.12f),mc);
            Part("MysterioShoulder_L",PrimitiveType.Sphere,new Vector3(-.58f,1.78f,-.12f),new Vector3(.38f,.28f,.38f),mc);
            Part("MysterioShoulder_R",PrimitiveType.Sphere,new Vector3(.58f,1.78f,-.12f),new Vector3(.38f,.28f,.38f),mc);
            for(int i=0;i<5;i++) Part("MysterioMistEmitter_"+i,PrimitiveType.Sphere,new Vector3(Mathf.Sin(i*1.25f)*.7f,1.1f+i*.23f,-.62f),Vector3.one*.12f,mc);
        }

        if (!GetComponent<ProceduralBossAnimator>()) gameObject.AddComponent<ProceduralBossAnimator>();
        BossDialogueCue cue = GetComponent<BossDialogueCue>();
        if (!cue) cue = gameObject.AddComponent<BossDialogueCue>();
        cue.bossName = type.ToString();
        switch(type)
        {
            case SpiderBossType.GreenGoblin:
                cue.introLines=new[]{"Well, well. Spider-Man. Time to turn this city into my playground."};
                cue.taunts=new[]{"Try dodging this, hero!","The whole city is my weapon!","I have more bombs where those came from!"};
                cue.defeatLines=new[]{"This is not the last laugh you will hear from me!"}; break;
            case SpiderBossType.DoctorOctopus:
                cue.introLines=new[]{"You have interrupted an experiment of historic importance."};
                cue.taunts=new[]{"My arms are faster than your reflexes.","Four limbs are better than two.","You cannot outthink my machines."};
                cue.defeatLines=new[]{"The equation... cannot end here."}; break;
            case SpiderBossType.Venom:
                cue.introLines=new[]{"We have been waiting for you, Spider-Man."};
                cue.taunts=new[]{"We are going to enjoy this.","You cannot escape the hunger.","We are stronger together."};
                cue.defeatLines=new[]{"We will find you again."}; break;
            case SpiderBossType.Electro:
                cue.introLines=new[]{"Feel the power surging through this city!"};
                cue.taunts=new[]{"You cannot fight the current!","Let us light up the skyline!","More power!"};
                cue.defeatLines=new[]{"The power... it is fading..."}; break;
            case SpiderBossType.Rhino:
                cue.introLines=new[]{"You stand in my way. That is your mistake."};
                cue.taunts=new[]{"Stand still and take it!","Nothing can stop the Rhino!","I am just getting warmed up!"};
                cue.defeatLines=new[]{"I will... get back up..."}; break;
            case SpiderBossType.Mysterio:
                cue.introLines=new[]{"Welcome to the greatest illusion of your life."};
                cue.taunts=new[]{"Which one of me is real?","Your senses are so easy to fool.","Look behind you!"};
                cue.defeatLines=new[]{"The illusion... is not over..."}; break;
        }
    }
    GameObject Part(string n,PrimitiveType p,Vector3 pos,Vector3 scale,Material m){ GameObject g=GameObject.CreatePrimitive(p); g.name=n; g.transform.SetParent(transform,false); g.transform.localPosition=pos; g.transform.localScale=scale; if(m)g.GetComponent<Renderer>().sharedMaterial=m; return g; }
    Material MakeMat(Material source,Color color){ if(source)return source; Shader shader = Shader.Find("Universal Render Pipeline/Lit"); if (!shader) shader = Shader.Find("Standard"); Material m=new Material(shader); m.color=color; return m; }
}
