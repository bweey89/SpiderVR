using UnityEngine;

/// <summary>Generates recognizable low-poly prototype silhouettes for the full villain roster.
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
            default:
                float hue = (((int)type * .137f) % 1f);
                a = Color.HSVToRGB(hue, .62f, .72f);
                b = Color.HSVToRGB(hue, .45f, .22f);
                c = Color.HSVToRGB((hue + .42f) % 1f, .7f, 1f);
                break;
        }
        Material ma = MakeMat(primary,a), mb = MakeMat(secondary,b), mc = MakeMat(accent,c);
        // Prefer a real skinned Humanoid mesh; retain the primitive body as a safe fallback.
        RiggedCharacterVisual rigged = gameObject.AddComponent<RiggedCharacterVisual>();
        string characterModel = (type == SpiderBossType.BlackCat || type == SpiderBossType.MadameWeb)
            ? "CharacterModels/QuaterniusFemale" : "CharacterModels/QuaterniusMale";
        bool hasRiggedBody = rigged.BuildNow(characterModel, a, b, 1.25f, false);
        if (!hasRiggedBody)
        {
            Destroy(rigged);
            Part("Torso",PrimitiveType.Capsule,new Vector3(0,1.25f,0),new Vector3(.85f,1.25f,.48f),ma);
            Part("Head",PrimitiveType.Sphere,new Vector3(0,2.25f,0),new Vector3(.55f,.62f,.52f),mb);
            Part("LeftArm",PrimitiveType.Capsule,new Vector3(-.62f,1.35f,0),new Vector3(.28f,.85f,.3f),ma);
            Part("RightArm",PrimitiveType.Capsule,new Vector3(.62f,1.35f,0),new Vector3(.28f,.85f,.3f),ma);
            Part("LeftLeg",PrimitiveType.Capsule,new Vector3(-.25f,.35f,0),new Vector3(.3f,.8f,.35f),mb);
            Part("RightLeg",PrimitiveType.Capsule,new Vector3(.25f,.35f,0),new Vector3(.3f,.8f,.35f),mb);
        }
        else
        {
            Animator rigAnimator = GetComponentInChildren<Animator>();
            BossCombatant combatant = GetComponent<BossCombatant>();
            if (combatant && rigAnimator) combatant.animator = rigAnimator;
        }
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
        if (type == SpiderBossType.Rhino) { Part("Horn",PrimitiveType.Cylinder,new Vector3(0,2.2f,.48f),new Vector3(.18f,.8f,.18f),mc).transform.localRotation=Quaternion.Euler(90,0,0); Part("ShoulderArmor",PrimitiveType.Cube,new Vector3(0,1.8f,0),new Vector3(1.55f,.42f,.65f),mb); }
        if (type == SpiderBossType.Mysterio) { Part("Helmet",PrimitiveType.Sphere,new Vector3(0,2.25f,0),new Vector3(.68f,.7f,.68f),mc); Part("Cape",PrimitiveType.Cube,new Vector3(0,1.25f,-.42f),new Vector3(1.1f,1.6f,.12f),mb); }
        if (type == SpiderBossType.Vulture) { Part("VultureWing_L",PrimitiveType.Cube,new Vector3(-1.2f,1.55f,-.1f),new Vector3(1.55f,.18f,.72f),mc).transform.localRotation=Quaternion.Euler(0,0,18); Part("VultureWing_R",PrimitiveType.Cube,new Vector3(1.2f,1.55f,-.1f),new Vector3(1.55f,.18f,.72f),mc).transform.localRotation=Quaternion.Euler(0,0,-18); Part("VultureGoggles",PrimitiveType.Cube,new Vector3(0,2.3f,.25f),new Vector3(.58f,.18f,.1f),mc); }
        if (type == SpiderBossType.Vulture)
        {
            // Layered feather panels make the winged silhouette readable from below in VR.
            for (int side = -1; side <= 1; side += 2)
            for (int feather = 0; feather < 5; feather++)
            {
                float x = side * (1.05f + feather * .27f);
                float y = 1.48f - feather * .035f;
                Transform panel = Part("VultureFeather_" + side + "_" + feather, PrimitiveType.Cube,
                    new Vector3(x, y, -.28f), new Vector3(.34f, .12f, .92f - feather * .055f), mb).transform;
                panel.localRotation = Quaternion.Euler(0, 0, -side * (12f + feather * 5f));
            }
            Part("VultureWingHarness", PrimitiveType.Cube, new Vector3(0, 1.62f, -.32f),
                new Vector3(.92f, .48f, .38f), mb);
            Part("VultureChestArmor", PrimitiveType.Sphere, new Vector3(0, 1.55f, .28f),
                new Vector3(.72f, .62f, .32f), ma);
        }
        if (type == SpiderBossType.Scorpion) { Part("ScorpionTailBase",PrimitiveType.Capsule,new Vector3(0,1.9f,-.55f),new Vector3(.2f,.85f,.2f),mc).transform.localRotation=Quaternion.Euler(35,0,0); Part("ScorpionStinger",PrimitiveType.Cylinder,new Vector3(0,2.65f,-.9f),new Vector3(.28f,.48f,.28f),mb); Part("ScorpionClaw_L",PrimitiveType.Cube,new Vector3(-.85f,1.15f,.2f),new Vector3(.38f,.28f,.55f),mc); Part("ScorpionClaw_R",PrimitiveType.Cube,new Vector3(.85f,1.15f,.2f),new Vector3(.38f,.28f,.55f),mc); }
        if (type == SpiderBossType.Scorpion)
        {
            // Three overlapping armor links make the tail read as a segmented appendage.
            for (int i=0;i<3;i++)
            {
                float t=i/2f;
                Transform link=Part("ScorpionTailArmor_"+i,PrimitiveType.Sphere,
                    new Vector3(0,2.02f+t*.48f,-.68f-t*.25f),
                    new Vector3(.32f,.34f,.34f),mc).transform;
                link.localRotation=Quaternion.Euler(22f+i*9f,0,0);
            }
            Part("ScorpionStingerTip",PrimitiveType.Cylinder,new Vector3(0,2.94f,-1.08f),
                new Vector3(.2f,.42f,.2f),mb);
        }
        if (type == SpiderBossType.Mysterio)
        {
            // A bright inner globe and collar ring help identify the illusionist at a distance.
            Part("MysterioGlobeCore",PrimitiveType.Sphere,new Vector3(0,2.25f,.04f),
                new Vector3(.32f,.34f,.32f),ma);
            for(int i=0;i<6;i++)
            {
                float angle=i*Mathf.PI/3f;
                Part("MysterioCollarStud_"+i,PrimitiveType.Sphere,
                    new Vector3(Mathf.Cos(angle)*.48f,1.94f,Mathf.Sin(angle)*.48f),
                    Vector3.one*.09f,mc);
            }
        }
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


        // Distinct low-poly signature silhouettes for the extended campaign roster.
        switch (type)
        {
            case SpiderBossType.Carnage:
                for(int i=0;i<5;i++) Part("CarnageBlade_"+i,PrimitiveType.Cylinder,new Vector3((i-2)*.28f,1.85f,-.42f),new Vector3(.07f,.9f,.07f),mc).transform.localRotation=Quaternion.Euler(0,0,(i-2)*18f);
                Part("CarnageJaw",PrimitiveType.Cube,new Vector3(0,2f,.4f),new Vector3(.5f,.2f,.12f),mc); break;
            case SpiderBossType.Hobgoblin: Part("HobgoblinGlider",PrimitiveType.Cube,new Vector3(0,.45f,-1.3f),new Vector3(2.3f,.18f,.7f),mc); Part("BombSatchel",PrimitiveType.Sphere,new Vector3(.5f,1.1f,-.3f),Vector3.one*.38f,mc); break;
            case SpiderBossType.Sandman: Part("SandGiantFist_L",PrimitiveType.Sphere,new Vector3(-1.1f,1f,.2f),Vector3.one*.9f,ma); Part("SandGiantFist_R",PrimitiveType.Sphere,new Vector3(1.1f,1f,.2f),Vector3.one*.9f,ma); break;
            case SpiderBossType.Kraven: Part("KravenFur",PrimitiveType.Cube,new Vector3(0,1.85f,-.12f),new Vector3(1.2f,.42f,.7f),mc); Part("HunterSpear",PrimitiveType.Cylinder,new Vector3(.9f,1.4f,.25f),new Vector3(.06f,1.5f,.06f),mb); break;
            case SpiderBossType.Lizard: Part("LizardSnout",PrimitiveType.Cube,new Vector3(0,2.12f,.38f),new Vector3(.62f,.3f,.5f),ma); Part("LizardTail",PrimitiveType.Capsule,new Vector3(0,.75f,-1f),new Vector3(.28f,1.4f,.28f),ma); break;
            case SpiderBossType.Shocker: Part("ShockerGauntlet_L",PrimitiveType.Cylinder,new Vector3(-.8f,1.1f,.15f),new Vector3(.32f,.48f,.32f),mc); Part("ShockerGauntlet_R",PrimitiveType.Cylinder,new Vector3(.8f,1.1f,.15f),new Vector3(.32f,.48f,.32f),mc); break;
            case SpiderBossType.Morbius: Part("MorbiusCape",PrimitiveType.Cube,new Vector3(0,1.25f,-.45f),new Vector3(1.25f,1.55f,.12f),mc); Part("MorbiusWing_L",PrimitiveType.Cube,new Vector3(-1.15f,1.4f,-.1f),new Vector3(1.1f,.12f,.55f),ma); Part("MorbiusWing_R",PrimitiveType.Cube,new Vector3(1.15f,1.4f,-.1f),new Vector3(1.1f,.12f,.55f),ma); break;
            case SpiderBossType.BlackCat: Part("BlackCatHair",PrimitiveType.Sphere,new Vector3(0,2.45f,-.05f),new Vector3(.68f,.48f,.58f),mc); Part("BlackCatClaw_L",PrimitiveType.Cylinder,new Vector3(-.75f,1.1f,.2f),new Vector3(.05f,.6f,.05f),mc); Part("BlackCatClaw_R",PrimitiveType.Cylinder,new Vector3(.75f,1.1f,.2f),new Vector3(.05f,.6f,.05f),mc); break;
            case SpiderBossType.Chameleon: Part("ChameleonMask",PrimitiveType.Sphere,new Vector3(0,2.25f,.22f),new Vector3(.55f,.62f,.38f),mc); break;
            case SpiderBossType.MisterNegative: Part("NegativeEnergyBlade_L",PrimitiveType.Cube,new Vector3(-.9f,1.25f,.25f),new Vector3(.12f,1.3f,.12f),mc); Part("NegativeEnergyBlade_R",PrimitiveType.Cube,new Vector3(.9f,1.25f,.25f),new Vector3(.12f,1.3f,.12f),mc); break;
            case SpiderBossType.Tombstone: case SpiderBossType.Hammerhead: case SpiderBossType.Silvermane: Part("HeavyShoulder_L",PrimitiveType.Cube,new Vector3(-.65f,1.75f,0),new Vector3(.55f,.55f,.65f),mc); Part("HeavyShoulder_R",PrimitiveType.Cube,new Vector3(.65f,1.75f,0),new Vector3(.55f,.55f,.65f),mc); break;
            case SpiderBossType.Prowler: Part("ProwlerHood",PrimitiveType.Cube,new Vector3(0,2.35f,-.08f),new Vector3(.72f,.65f,.62f),mb); Part("ProwlerClaw_L",PrimitiveType.Cylinder,new Vector3(-.78f,1f,.2f),new Vector3(.08f,.55f,.08f),mc); Part("ProwlerClaw_R",PrimitiveType.Cylinder,new Vector3(.78f,1f,.2f),new Vector3(.08f,.55f,.08f),mc); break;
            case SpiderBossType.HydroMan: Part("HydroWave_L",PrimitiveType.Capsule,new Vector3(-.9f,1.2f,0),new Vector3(.3f,1.25f,.3f),mc); Part("HydroWave_R",PrimitiveType.Capsule,new Vector3(.9f,1.2f,0),new Vector3(.3f,1.25f,.3f),mc); break;
            case SpiderBossType.MoltenMan: Part("MoltenCore",PrimitiveType.Sphere,new Vector3(0,1.5f,.3f),new Vector3(.55f,.65f,.18f),mc); break;
            case SpiderBossType.Beetle: Part("BeetleWing_L",PrimitiveType.Cube,new Vector3(-1.15f,1.6f,-.2f),new Vector3(1.2f,.12f,.7f),mc); Part("BeetleWing_R",PrimitiveType.Cube,new Vector3(1.15f,1.6f,-.2f),new Vector3(1.2f,.12f,.7f),mc); break;
            case SpiderBossType.Taskmaster: Part("TaskmasterSkullMask",PrimitiveType.Sphere,new Vector3(0,2.25f,.24f),new Vector3(.58f,.62f,.3f),mc); Part("TaskmasterShield",PrimitiveType.Cylinder,new Vector3(-.95f,1.35f,.2f),new Vector3(.48f,.12f,.65f),mc); break;
            case SpiderBossType.Morlun: Part("MorlunChestGem",PrimitiveType.Sphere,new Vector3(0,1.55f,.34f),Vector3.one*.24f,mc); break;
            case SpiderBossType.Swarm: for(int i=0;i<8;i++) Part("SwarmNode_"+i,PrimitiveType.Sphere,new Vector3(Mathf.Sin(i*.8f)*.8f,1.1f+i*.16f,Mathf.Cos(i*.8f)*.5f),Vector3.one*.13f,mc); break;
            case SpiderBossType.TheSpot: for(int i=0;i<7;i++) Part("SpotPortal_"+i,PrimitiveType.Cylinder,new Vector3(Mathf.Sin(i*.9f)*.8f,1.2f+i*.18f,-.35f),new Vector3(.22f,.035f,.22f),mc); break;
            case SpiderBossType.MadameWeb: Part("PsychicHalo",PrimitiveType.Sphere,new Vector3(0,2.8f,0),new Vector3(1.2f,.08f,1.2f),mc); break;
            case SpiderBossType.Jackal: Part("JackalSnout",PrimitiveType.Cube,new Vector3(0,2.1f,.35f),new Vector3(.5f,.28f,.45f),mc); Part("JackalEar_L",PrimitiveType.Cube,new Vector3(-.35f,2.65f,0),new Vector3(.18f,.5f,.18f),ma); Part("JackalEar_R",PrimitiveType.Cube,new Vector3(.35f,2.65f,0),new Vector3(.18f,.5f,.18f),ma); break;
            case SpiderBossType.SinEater: Part("SinEaterHood",PrimitiveType.Cube,new Vector3(0,2.35f,-.08f),new Vector3(.72f,.62f,.65f),mb); Part("SinEaterBaton",PrimitiveType.Cylinder,new Vector3(.85f,1.2f,.2f),new Vector3(.07f,.85f,.07f),mc); break;
            case SpiderBossType.JackOLantern: Part("LanternHead",PrimitiveType.Sphere,new Vector3(0,2.25f,.05f),new Vector3(.62f,.65f,.6f),mc); break;
            case SpiderBossType.Tarantula: Part("TarantulaLeg_L",PrimitiveType.Capsule,new Vector3(-1.05f,1.2f,-.2f),new Vector3(.13f,1.1f,.13f),mc); Part("TarantulaLeg_R",PrimitiveType.Capsule,new Vector3(1.05f,1.2f,-.2f),new Vector3(.13f,1.1f,.13f),mc); break;
            case SpiderBossType.BigWheel: Part("BigWheelFrame",PrimitiveType.Cylinder,new Vector3(0,1.2f,0),new Vector3(1.5f,.2f,1.5f),mc); break;
            case SpiderBossType.Overdrive: Part("OverdriveHelmet",PrimitiveType.Cube,new Vector3(0,2.3f,.2f),new Vector3(.7f,.35f,.4f),mc); Part("OverdriveThruster_L",PrimitiveType.Cylinder,new Vector3(-.7f,.7f,-.5f),new Vector3(.18f,.5f,.18f),mc); Part("OverdriveThruster_R",PrimitiveType.Cylinder,new Vector3(.7f,.7f,-.5f),new Vector3(.18f,.5f,.18f),mc); break;
            case SpiderBossType.Doppelganger: Part("DoppelgangerExtraArm_L",PrimitiveType.Capsule,new Vector3(-1.05f,1.3f,0),new Vector3(.2f,.9f,.2f),mc); Part("DoppelgangerExtraArm_R",PrimitiveType.Capsule,new Vector3(1.05f,1.3f,0),new Vector3(.2f,.9f,.2f),mc); break;
        }

        AddExtendedVillainFinish(ma, mb, mc);

        // Shared high-readability costume pass: layered armor, gloves, boots, eye lenses and chest insignia.
        Part("ShoulderArmor_L",PrimitiveType.Sphere,new Vector3(-.66f,1.82f,0),new Vector3(.34f,.28f,.36f),mb);
        Part("ShoulderArmor_R",PrimitiveType.Sphere,new Vector3(.66f,1.82f,0),new Vector3(.34f,.28f,.36f),mb);
        Part("ChestArmor",PrimitiveType.Cube,new Vector3(0,1.48f,.36f),new Vector3(.62f,.48f,.12f),ma);
        Part("BeltDetail",PrimitiveType.Cylinder,new Vector3(0,.72f,.02f),new Vector3(.46f,.1f,.46f),mc);
        Part("Boot_L",PrimitiveType.Cube,new Vector3(-.25f,.02f,.12f),new Vector3(.34f,.22f,.48f),mb);
        Part("Boot_R",PrimitiveType.Cube,new Vector3(.25f,.02f,.12f),new Vector3(.34f,.22f,.48f),mb);
        Part("EyeLens_L",PrimitiveType.Sphere,new Vector3(-.16f,2.3f,.235f),new Vector3(.12f,.075f,.045f),mc);
        Part("EyeLens_R",PrimitiveType.Sphere,new Vector3(.16f,2.3f,.235f),new Vector3(.12f,.075f,.045f),mc);
        string archetype=type.ToString();
        if(archetype.Contains("Goblin"))
        {
            Part("GoblinEar_L",PrimitiveType.Cylinder,new Vector3(-.43f,2.48f,0),new Vector3(.18f,.52f,.16f),ma);
            Part("GoblinEar_R",PrimitiveType.Cylinder,new Vector3(.43f,2.48f,0),new Vector3(.18f,.52f,.16f),ma);
            Part("GoblinBombSatchel",PrimitiveType.Sphere,new Vector3(.48f,1.05f,-.22f),Vector3.one*.22f,mc);
        }
        if(archetype.Contains("Venom")||archetype.Contains("Carnage")||archetype.Contains("Doppelganger"))
        {
            Part("SymbioteJaw",PrimitiveType.Cube,new Vector3(0,1.98f,.34f),new Vector3(.48f,.16f,.14f),mc);
            for(int i=0;i<4;i++) Part("SymbioteTendril_"+i,PrimitiveType.Capsule,new Vector3((i-1.5f)*.32f,1.35f,-.52f),new Vector3(.07f,.62f,.07f),mc);
        }
        if(archetype.Contains("Rhino")||archetype.Contains("Tombstone")||archetype.Contains("Juggernaut"))
            Part("HeavyArmorChest",PrimitiveType.Cube,new Vector3(0,1.55f,.4f),new Vector3(1.02f,.7f,.22f),mb);
        if(archetype.Contains("Electro")||archetype.Contains("Shocker")||archetype.Contains("Overdrive"))
        {
            for(int i=0;i<6;i++) Part("EnergyConduit_"+i,PrimitiveType.Sphere,new Vector3(Mathf.Sin(i*1.05f)*.62f,1.1f+i*.23f,.3f),Vector3.one*.1f,mc);
        }
        if(archetype.Contains("Mysterio")||archetype.Contains("Chameleon")||archetype.Contains("TheSpot"))
            Part("IllusionEmitter",PrimitiveType.Sphere,new Vector3(0,2.65f,0),Vector3.one*.18f,mc);
        if(archetype.Contains("Scorpion")||archetype.Contains("Tarantula"))
        {
            Part("TailArmorBase",PrimitiveType.Capsule,new Vector3(0,1.75f,-.58f),new Vector3(.16f,.72f,.16f),mc).transform.localRotation=Quaternion.Euler(38,0,0);
            Part("TailStinger",PrimitiveType.Cylinder,new Vector3(0,2.38f,-.88f),new Vector3(.22f,.42f,.22f),mb);
        }
        if(archetype.Contains("Vulture")||archetype.Contains("Beetle")||archetype.Contains("Prowler"))
        {
            Part("BackRig_L",PrimitiveType.Cube,new Vector3(-.9f,1.55f,-.32f),new Vector3(.85f,.16f,.6f),mc);
            Part("BackRig_R",PrimitiveType.Cube,new Vector3(.9f,1.55f,-.32f),new Vector3(.85f,.16f,.6f),mc);
        }

        AddBossModelFinish(ma, mb, mc);

        AttachCostumeDetailsToRig();

        // Give each archetype a distinct in-world stature instead of one shared capsule scale.
        float stature = 1f;
        switch (type)
        {
            case SpiderBossType.Sandman: stature = 1.85f; break;
            case SpiderBossType.BigWheel: stature = 1.55f; break;
            case SpiderBossType.Kingpin: stature = 1.32f; break;
            case SpiderBossType.Rhino:
            case SpiderBossType.Venom:
            case SpiderBossType.Carnage:
            case SpiderBossType.Morlun: stature = 1.18f; break;
            case SpiderBossType.Lizard:
            case SpiderBossType.HydroMan: stature = 1.12f; break;
            case SpiderBossType.Swarm:
            case SpiderBossType.TheSpot:
            case SpiderBossType.Mysterio: stature = .92f; break;
        }
        transform.localScale = Vector3.one * stature;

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
            case SpiderBossType.Vulture:
                cue.introLines=new[]{"You picked the wrong airspace, Spider-Man. The sky belongs to me."};
                cue.taunts=new[]{"Try keeping up when the ground is a thousand feet below!","These wings make me untouchable!","Look up, bug. Way up!"};
                cue.defeatLines=new[]{"My wings... they're not finished yet..."}; break;
            case SpiderBossType.Scorpion:
                cue.introLines=new[]{"I've waited a long time to put you down, Spider-Man."};
                cue.taunts=new[]{"Keep dancing. My tail never misses twice!","One sting and this fight is over!","You can't dodge forever, bug!"};
                cue.defeatLines=new[]{"You haven't seen the last of me..."}; break;
            default:
                cue.introLines=new[]{"You should have stayed out of this, Spider-Man. This ends now."};
                cue.taunts=new[]{type+" is just getting started!","You cannot keep up with me!","Try and stop this!"};
                cue.defeatLines=new[]{"This is not over, Spider-Man..."}; break;
        }
    }


    // Final silhouette pass for the six campaign headline villains. These are
    // original, Quest-friendly low-poly costume details layered over the rig.
    void AddBossModelFinish(Material suit, Material armor, Material signature)
    {
        switch (type)
        {
            case SpiderBossType.Vulture:
                Part("VultureFlightHarness", PrimitiveType.Cube, new Vector3(0,1.58f,-.38f), new Vector3(.82f,.42f,.34f), armor);
                Part("VultureChestPlate", PrimitiveType.Sphere, new Vector3(0,1.48f,.31f), new Vector3(.68f,.58f,.24f), suit);
                Part("VultureBelt", PrimitiveType.Cube, new Vector3(0,.92f,0), new Vector3(.86f,.16f,.48f), armor);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("VultureForearmGuard_"+side, PrimitiveType.Cube, new Vector3(side*.76f,1.08f,.08f), new Vector3(.22f,.52f,.34f), signature);
                    Part("VultureWingHinge_"+side, PrimitiveType.Sphere, new Vector3(side*.82f,1.62f,-.34f), Vector3.one*.22f, signature);
                    for(int feather=0;feather<3;feather++)
                        Part("VultureTailFeather_"+side+"_"+feather, PrimitiveType.Cube,
                            new Vector3(side*(.28f+feather*.22f),.9f,-.55f-feather*.12f),
                            new Vector3(.18f,.08f,.58f), armor).transform.localRotation=Quaternion.Euler(0,0,side*12f);
                }
                break;
            case SpiderBossType.Scorpion:
                Part("ScorpionReinforcedHarness", PrimitiveType.Cube, new Vector3(0,1.52f,-.28f), new Vector3(1.05f,.38f,.36f), armor);
                Part("ScorpionChestEmblem", PrimitiveType.Sphere, new Vector3(0,1.48f,.36f), new Vector3(.34f,.38f,.12f), signature);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("ScorpionShoulderShell_"+side, PrimitiveType.Sphere, new Vector3(side*.67f,1.82f,-.02f), new Vector3(.48f,.34f,.43f), suit);
                    Part("ScorpionForearmShell_"+side, PrimitiveType.Cube, new Vector3(side*.77f,1.03f,.08f), new Vector3(.3f,.55f,.42f), armor);
                    Part("ScorpionLegShell_"+side, PrimitiveType.Cube, new Vector3(side*.3f,.42f,-.02f), new Vector3(.38f,.28f,.42f), signature);
                }
                for(int segment=0;segment<4;segment++)
                {
                    float t=segment/3f;
                    Part("ScorpionTailPlating_"+segment, PrimitiveType.Sphere,
                        new Vector3(0,2.04f+t*.38f,-.7f-t*.24f),
                        new Vector3(.35f-.035f*segment,.25f,.34f-.025f*segment), signature);
                }
                Part("ScorpionStingerBarb_L", PrimitiveType.Cylinder, new Vector3(-.09f,2.92f,-1.12f), new Vector3(.12f,.34f,.12f), armor);
                Part("ScorpionStingerBarb_R", PrimitiveType.Cylinder, new Vector3(.09f,2.92f,-1.12f), new Vector3(.12f,.34f,.12f), armor);
                break;
            case SpiderBossType.Electro:
                Part("ElectroChestReactor", PrimitiveType.Sphere, new Vector3(0,1.48f,.38f), new Vector3(.4f,.44f,.16f), signature);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("ElectroShoulderArc_"+side, PrimitiveType.Cube, new Vector3(side*.68f,1.78f,0), new Vector3(.32f,.46f,.38f), signature);
                    Part("ElectroGauntlet_"+side, PrimitiveType.Cylinder, new Vector3(side*.78f,.94f,.12f), new Vector3(.24f,.5f,.24f), armor);
                    for(int bolt=0;bolt<3;bolt++)
                        Part("ElectroBackFin_"+side+"_"+bolt, PrimitiveType.Cube,
                            new Vector3(side*(.42f+bolt*.19f),1.62f,-.42f),
                            new Vector3(.12f,.42f,.08f), signature).transform.localRotation=Quaternion.Euler(0,0,side*(18f+bolt*12f));
                }
                break;
            case SpiderBossType.DoctorOctopus:
                Part("OckReactorHarness", PrimitiveType.Cylinder, new Vector3(0,1.56f,-.28f), new Vector3(.72f,.2f,.72f), signature);
                Part("OckChestArmor", PrimitiveType.Cube, new Vector3(0,1.48f,.34f), new Vector3(.7f,.62f,.2f), armor);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("OckArmBrace_"+side, PrimitiveType.Cylinder, new Vector3(side*.78f,1.12f,.05f), new Vector3(.25f,.22f,.25f), signature);
                    Part("OckHarnessBolt_"+side, PrimitiveType.Sphere, new Vector3(side*.5f,1.72f,-.36f), Vector3.one*.13f, suit);
                }
                break;
            case SpiderBossType.Mysterio:
                Part("MysterioLayeredCollar", PrimitiveType.Cylinder, new Vector3(0,1.94f,-.02f), new Vector3(.78f,.2f,.78f), signature);
                Part("MysterioChestOrb", PrimitiveType.Sphere, new Vector3(0,1.48f,.39f), new Vector3(.3f,.34f,.14f), signature);
                Part("MysterioCapeOuter", PrimitiveType.Cube, new Vector3(0,1.28f,-.52f), new Vector3(1.3f,1.48f,.12f), armor);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("MysterioShoulderMantle_"+side, PrimitiveType.Sphere, new Vector3(side*.64f,1.78f,-.16f), new Vector3(.46f,.28f,.4f), signature);
                    Part("MysterioMistCanister_"+side, PrimitiveType.Cylinder, new Vector3(side*.56f,1.12f,-.48f), new Vector3(.12f,.34f,.12f), suit);
                }
                break;
            case SpiderBossType.Rhino:
                Part("RhinoLayeredChestPlate", PrimitiveType.Cube, new Vector3(0,1.5f,.38f), new Vector3(1.08f,.72f,.24f), armor);
                Part("RhinoBrowGuard", PrimitiveType.Cube, new Vector3(0,2.23f,.22f), new Vector3(.72f,.2f,.34f), signature);
                for(int side=-1;side<=1;side+=2)
                {
                    Part("RhinoShoulderShell_"+side, PrimitiveType.Cube, new Vector3(side*.7f,1.78f,-.02f), new Vector3(.58f,.48f,.68f), suit);
                    Part("RhinoForearmPlate_"+side, PrimitiveType.Cube, new Vector3(side*.76f,1.04f,.08f), new Vector3(.38f,.55f,.46f), armor);
                    Part("RhinoKneePlate_"+side, PrimitiveType.Cube, new Vector3(side*.28f,.46f,.18f), new Vector3(.42f,.34f,.34f), signature);
                }
                break;
        }
    }


    void AddExtendedVillainFinish(Material suit, Material armor, Material signature)
    {
        // Extra signature surfaces for the extended roster. These remain lightweight
        // primitive blockout details so the Quest 2 build stays within its budget.
        switch (type)
        {
            case SpiderBossType.Carnage:
                Part("CarnageChestRib_L",PrimitiveType.Cube,new Vector3(-.22f,1.48f,.34f),new Vector3(.18f,.5f,.1f),signature);
                Part("CarnageChestRib_R",PrimitiveType.Cube,new Vector3(.22f,1.48f,.34f),new Vector3(.18f,.5f,.1f),signature);
                break;
            case SpiderBossType.Hobgoblin:
                Part("HobgoblinVisor",PrimitiveType.Cube,new Vector3(0,2.28f,.27f),new Vector3(.5f,.16f,.08f),signature);
                Part("HobgoblinShoulder_L",PrimitiveType.Sphere,new Vector3(-.62f,1.8f,0),new Vector3(.38f,.32f,.38f),armor);
                Part("HobgoblinShoulder_R",PrimitiveType.Sphere,new Vector3(.62f,1.8f,0),new Vector3(.38f,.32f,.38f),armor);
                break;
            case SpiderBossType.Sandman:
                for(int side=-1;side<=1;side+=2)
                    Part("SandstonePlate_"+side,PrimitiveType.Sphere,new Vector3(side*.48f,1.55f,.18f),new Vector3(.42f,.58f,.3f),suit);
                break;
            case SpiderBossType.Kraven:
                Part("KravenChestHarness",PrimitiveType.Cube,new Vector3(0,1.5f,.34f),new Vector3(.78f,.22f,.12f),armor);
                Part("KravenBeltPouch",PrimitiveType.Cube,new Vector3(.42f,.92f,.28f),new Vector3(.24f,.25f,.18f),signature);
                break;
            case SpiderBossType.Lizard:
                for(int i=0;i<5;i++)
                    Part("LizardDorsalSpine_"+i,PrimitiveType.Cylinder,new Vector3(0,1.45f+i*.16f,-.32f),new Vector3(.18f,.28f,.16f),signature);
                break;
            case SpiderBossType.Shocker:
                Part("ShockerChestPlate",PrimitiveType.Cube,new Vector3(0,1.48f,.34f),new Vector3(.72f,.55f,.18f),armor);
                Part("ShockerVisor",PrimitiveType.Cube,new Vector3(0,2.25f,.25f),new Vector3(.54f,.16f,.1f),signature);
                break;
            case SpiderBossType.Morbius:
                Part("MorbiusChestEmblem",PrimitiveType.Sphere,new Vector3(0,1.48f,.34f),new Vector3(.32f,.42f,.12f),signature);
                break;
            case SpiderBossType.BlackCat:
                Part("BlackCatChestHarness",PrimitiveType.Cube,new Vector3(0,1.48f,.31f),new Vector3(.62f,.3f,.1f),armor);
                break;
            case SpiderBossType.Chameleon:
                Part("ChameleonCollar",PrimitiveType.Cylinder,new Vector3(0,1.88f,0),new Vector3(.55f,.16f,.55f),armor);
                Part("ChameleonChestPlate",PrimitiveType.Sphere,new Vector3(0,1.45f,.3f),new Vector3(.5f,.42f,.16f),suit);
                break;
            case SpiderBossType.MisterNegative:
                Part("NegativeChestCore",PrimitiveType.Sphere,new Vector3(0,1.5f,.36f),new Vector3(.3f,.42f,.12f),signature);
                break;
            case SpiderBossType.Tombstone:
            case SpiderBossType.Hammerhead:
            case SpiderBossType.Silvermane:
                Part("HeavyChestPlate",PrimitiveType.Cube,new Vector3(0,1.48f,.34f),new Vector3(.9f,.62f,.2f),armor);
                Part("HeavyBeltBuckle",PrimitiveType.Cube,new Vector3(0,.9f,.3f),new Vector3(.24f,.2f,.1f),signature);
                break;
            case SpiderBossType.Prowler:
                Part("ProwlerChestCore",PrimitiveType.Sphere,new Vector3(0,1.5f,.34f),new Vector3(.36f,.42f,.15f),signature);
                for(int side=-1;side<=1;side+=2)
                    Part("ProwlerForearmArmor_"+side,PrimitiveType.Cube,new Vector3(side*.72f,.98f,.12f),new Vector3(.28f,.4f,.3f),armor);
                break;
            case SpiderBossType.HydroMan:
                Part("HydroManChestWave",PrimitiveType.Sphere,new Vector3(0,1.48f,.34f),new Vector3(.58f,.55f,.18f),signature);
                break;
            case SpiderBossType.MoltenMan:
                for(int i=0;i<5;i++)
                    Part("MoltenVent_"+i,PrimitiveType.Sphere,new Vector3((i-2)*.17f,1.25f,.39f),Vector3.one*.09f,signature);
                break;
            case SpiderBossType.Beetle:
                Part("BeetleChestReactor",PrimitiveType.Sphere,new Vector3(0,1.5f,.34f),new Vector3(.32f,.36f,.16f),signature);
                break;
            case SpiderBossType.Taskmaster:
                Part("TaskmasterChestArmor",PrimitiveType.Cube,new Vector3(0,1.48f,.34f),new Vector3(.78f,.52f,.18f),armor);
                break;
            case SpiderBossType.Morlun:
                Part("MorlunShoulder_L",PrimitiveType.Sphere,new Vector3(-.62f,1.78f,0),new Vector3(.4f,.35f,.38f),suit);
                Part("MorlunShoulder_R",PrimitiveType.Sphere,new Vector3(.62f,1.78f,0),new Vector3(.4f,.35f,.38f),suit);
                break;
            case SpiderBossType.Swarm:
                Part("SwarmChestCluster",PrimitiveType.Sphere,new Vector3(0,1.5f,.35f),new Vector3(.5f,.5f,.18f),signature);
                break;
            case SpiderBossType.TheSpot:
                for(int i=0;i<5;i++)
                    Part("SpotSuitMark_"+i,PrimitiveType.Sphere,new Vector3(Mathf.Sin(i*1.2f)*.34f,1.25f+i*.15f,.37f),Vector3.one*.09f,signature);
                break;
            case SpiderBossType.MadameWeb:
                Part("MadameWebChestGem",PrimitiveType.Sphere,new Vector3(0,1.5f,.34f),new Vector3(.25f,.32f,.12f),signature);
                break;
            case SpiderBossType.Jackal:
                Part("JackalChestHarness",PrimitiveType.Cube,new Vector3(0,1.48f,.3f),new Vector3(.72f,.42f,.15f),armor);
                break;
            case SpiderBossType.SinEater:
                Part("SinEaterChestBadge",PrimitiveType.Cube,new Vector3(0,1.5f,.34f),new Vector3(.32f,.38f,.12f),signature);
                break;
            case SpiderBossType.JackOLantern:
                Part("LanternEye_L",PrimitiveType.Sphere,new Vector3(-.16f,2.3f,.31f),new Vector3(.12f,.09f,.05f),suit);
                Part("LanternEye_R",PrimitiveType.Sphere,new Vector3(.16f,2.3f,.31f),new Vector3(.12f,.09f,.05f),suit);
                break;
            case SpiderBossType.Tarantula:
                for(int side=-1;side<=1;side+=2)
                    Part("TarantulaShoulder_"+side,PrimitiveType.Sphere,new Vector3(side*.58f,1.76f,0),new Vector3(.36f,.3f,.36f),armor);
                break;
            case SpiderBossType.BigWheel:
                Part("BigWheelChestHarness",PrimitiveType.Cube,new Vector3(0,1.48f,.3f),new Vector3(.82f,.5f,.18f),armor);
                break;
            case SpiderBossType.Overdrive:
                Part("OverdriveChestBattery",PrimitiveType.Cube,new Vector3(0,1.48f,.35f),new Vector3(.48f,.48f,.16f),signature);
                break;
            case SpiderBossType.Doppelganger:
                Part("DoppelgangerChestMark",PrimitiveType.Cube,new Vector3(0,1.5f,.35f),new Vector3(.52f,.48f,.12f),signature);
                break;
        }
    }

    void AttachCostumeDetailsToRig()
    {
        Animator rig = GetComponentInChildren<Animator>();
        if (!rig || !rig.isHuman) return;
        Transform head = rig.GetBoneTransform(HumanBodyBones.Head);
        Transform chest = rig.GetBoneTransform(HumanBodyBones.Chest);
        if (!chest) chest = rig.GetBoneTransform(HumanBodyBones.Spine);
        Transform hips = rig.GetBoneTransform(HumanBodyBones.Hips);
        Transform leftArm = rig.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        Transform rightArm = rig.GetBoneTransform(HumanBodyBones.RightUpperArm);
        Transform leftLeg = rig.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
        Transform rightLeg = rig.GetBoneTransform(HumanBodyBones.RightLowerLeg);
        Transform[] parts = new Transform[transform.childCount];
        for (int i=0;i<parts.Length;i++) parts[i]=transform.GetChild(i);
        foreach (Transform part in parts)
        {
            if (!part || part.name == "RiggedCharacterMesh") continue;
            string n = part.name.ToLowerInvariant();
            Transform bone = null;
            if (n.Contains("eye") || n.Contains("lens") || n.Contains("mask") ||
                n.Contains("goggle") || n.Contains("helmet") || n.Contains("ear") ||
                n.Contains("jaw") || n.Contains("fang") || n.Contains("snout") ||
                n.Contains("hair") || n.Contains("halo"))
                bone = head;
            else if (n.Contains("shoulder") || n.Contains("arm") || n.Contains("claw") ||
                     n.Contains("gauntlet") || n.Contains("glove"))
                bone = n.Contains("_l") || n.Contains("left") ? leftArm : rightArm;
            else if (n.Contains("boot") || n.Contains("knee") || n.Contains("leg"))
                bone = n.Contains("_l") || n.Contains("left") ? leftLeg : rightLeg;
            else if (n.Contains("chest") || n.Contains("harness") || n.Contains("belt") ||
                     n.Contains("tie") || n.Contains("core") || n.Contains("backrig") ||
                     n.Contains("spine"))
                bone = n.Contains("belt") ? hips : chest;
            if (bone) part.SetParent(bone, true);
        }
    }

    GameObject Part(string n,PrimitiveType p,Vector3 pos,Vector3 scale,Material m){ GameObject g=GameObject.CreatePrimitive(p); g.name=n; g.transform.SetParent(transform,false); g.transform.localPosition=pos; g.transform.localScale=scale; if(m)g.GetComponent<Renderer>().sharedMaterial=m; return g; }
    Material MakeMat(Material source,Color color){ if(source)return source; Shader shader = Shader.Find("Universal Render Pipeline/Lit"); if (!shader) shader = Shader.Find("Standard"); Material m=new Material(shader); m.color=color; return m; }
}
