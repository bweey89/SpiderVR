#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using System.IO;

public static class SpiderVRSceneBuilder
{
    [MenuItem("Spider VR/Build Starter Scenes")]
    public static void BuildScenes()
    {
        Directory.CreateDirectory("Assets/Scenes");
        EnsureLayer("WebAnchor", 8);
        CreateBossPrefabs();
        CreateSuitCatalog();
        BuildCity();
        BuildBossArena();
        BuildMenu();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        // Boot directly into the Quest-ready city. The prototype menu uses a desktop
        // camera and OnGUI, so it is not a reliable first scene for a tracked VR headset.
        // Keep the menu in the build as an optional scene, but make CityPrototype index 0.
        EditorBuildSettings.scenes = new[]{
            new EditorBuildSettingsScene("Assets/Scenes/CityPrototype.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/BossArena.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity",true)
        };
        Debug.Log("Spider VR scenes generated. Editor keyboard playtest is ready; enable OpenXR Android/Quest loader to use native headset tracking and controllers.");
    }

    static void EnsureLayer(string layerName,int layerIndex)
    {
        var tagManager= new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers=tagManager.FindProperty("layers");
        if(layers!=null && layerIndex<layers.arraySize && string.IsNullOrEmpty(layers.GetArrayElementAtIndex(layerIndex).stringValue))
        { layers.GetArrayElementAtIndex(layerIndex).stringValue=layerName; tagManager.ApplyModifiedProperties(); }
    }
    static void BaseScene(string name)
    {
        var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        s.name=name;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.48f,.52f,.58f);
        var light=new GameObject("Sun",typeof(Light));
        var sun=light.GetComponent<Light>();
        sun.type=LightType.Directional;
        sun.color=new Color(1f,.91f,.78f);
        sun.intensity=1.25f;
        sun.shadows=LightShadows.Soft;
        sun.shadowStrength=.78f;
        light.transform.rotation=Quaternion.Euler(42,-28,0);
        RenderSettings.sun=sun;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.48f,.66f,.9f);
        RenderSettings.ambientEquatorColor=new Color(.72f,.74f,.76f);
        RenderSettings.ambientGroundColor=new Color(.30f,.32f,.36f);
    }
    static Material MakeCityMaterial(string materialName, Color color, float metallic = 0f)
    {
        Shader shader = Shader.Find("Standard");
        if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Sprites/Default");
        var material = new Material(shader);
        material.name = materialName;
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.32f);
        return material;
    }

    static void AddSuitRoster(PlayerProgression progression)
    {
        progression.suits.Add(new PlayerProgression.Suit { id="classic", displayName="Classic Suit", unlockLevel=1, unlocked=true });
        progression.suits.Add(new PlayerProgression.Suit { id="advanced", displayName="Advanced Suit", unlockLevel=2, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="black", displayName="Black Suit", unlockLevel=3, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="symbiote", displayName="Symbiote Suit", unlockLevel=99, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="brand_new_day", displayName="Brand New Day Suit", unlockLevel=99, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="doomsday", displayName="Doomsday-Inspired Suit", unlockLevel=5, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="iron_spider", displayName="Iron Spider", unlockLevel=6, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="future_foundation", displayName="Future Foundation", unlockLevel=7, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="spider_armor", displayName="Spider-Armor", unlockLevel=8, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="stealth", displayName="Stealth Suit", unlockLevel=9, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="scarlet_classic", displayName="Scarlet Spider", unlockLevel=10, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="scarlet_hood", displayName="Scarlet Spider Hood", unlockLevel=11, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="2099", displayName="2099 Suit", unlockLevel=12, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="noir", displayName="Noir Suit", unlockLevel=13, unlocked=false });
        progression.suits.Add(new PlayerProgression.Suit { id="velocity", displayName="Velocity Suit", unlockLevel=14, unlocked=false });
    }

    static void BuildCity()
    {
        BaseScene("CityPrototype");
        Material cityAsphalt = MakeCityMaterial("City_Asphalt", new Color(.065f,.082f,.105f), .12f);
        Material citySidewalk = MakeCityMaterial("City_Sidewalk", new Color(.34f,.37f,.40f));
        Material cityGlass = MakeCityMaterial("City_Glass", new Color(.045f,.105f,.17f), .42f);
        Material cityBrick = MakeCityMaterial("City_Brick", new Color(.31f,.135f,.115f));
        Material cityConcrete = MakeCityMaterial("City_Concrete", new Color(.31f,.35f,.40f));
        Material cityWindows = MakeCityMaterial("City_Windows", new Color(.075f,.23f,.34f), .28f);
        if (cityWindows.HasProperty("_EmissionColor"))
        {
            cityWindows.EnableKeyword("_EMISSION");
            cityWindows.SetColor("_EmissionColor", new Color(.08f,.19f,.28f));
        }
        Material cityMarkings = MakeCityMaterial("City_RoadMarkings", new Color(.86f,.88f,.84f));
        Material cityProps = MakeCityMaterial("City_StreetProps", new Color(.14f,.18f,.22f));
        var ground=GameObject.CreatePrimitive(PrimitiveType.Cube); ground.name="CityGround"; ground.transform.position=new Vector3(0,-.55f,0); ground.transform.localScale=new Vector3(540,1,540); ground.GetComponent<Renderer>().sharedMaterial=citySidewalk;
        var gen=new GameObject("CityGenerator");
        var city=gen.AddComponent<PlayableCityEnvironment>();
        city.generateOnStart=false;
        // A denser, taller Manhattan-style district with broad avenues and varied skyline.
        city.blocksX=7;
        city.blocksZ=8;
        city.blockSize=54f;
        city.roadWidth=14f;
        city.sidewalkWidth=2.8f;
        city.buildingHeight=new Vector2(34f,132f);
        city.buildingWidth=new Vector2(17f,24f);
        city.buildingDepth=new Vector2(17f,24f);
        city.asphalt=cityAsphalt; city.sidewalk=citySidewalk; city.glass=cityGlass; city.brick=cityBrick;
        city.concrete=cityConcrete; city.windowMaterial=cityWindows; city.roadMarking=cityMarkings; city.propMaterial=cityProps;
        var expansion=new GameObject("CityDistrictExpansion"); expansion.transform.SetParent(gen.transform,false);
        var district=expansion.AddComponent<CityDistrictExpansion>();
        district.blocksPerSide=3;
        district.blockSpacing=126f;
        district.seed=127;
        var population = new GameObject("CityAmbientPopulation").AddComponent<CityAmbientSpawner>();
        population.pedestrianCount = 20;
        population.vehicleCount = 16;
        var props=new GameObject("StreetProps"); var propSpawner=props.AddComponent<CityPropSpawner>();
        propSpawner.trashCanCount=48;
        propSpawner.sewerLidCount=30;
        propSpawner.streetDetailCount=64;
        propSpawner.cityBounds=new Vector2(205f,230f);
        var checkpoint=new GameObject("PlayerCheckpoint"); checkpoint.transform.position=Vector3.zero;
        var game=new GameObject("CitySystems");
        game.AddComponent<CityRescueRegistry>();
        var progression=game.AddComponent<PlayerProgression>();
        AddSuitRoster(progression);
        var save=game.AddComponent<ProgressSaveSystem>(); save.progression=progression;
        game.AddComponent<Quest2PerformanceBootstrap>();
        game.AddComponent<ProceduralCombatVFX>();
        game.AddComponent<StoryCampaignDirector>();
        var ending = game.AddComponent<StoryEndingSequence>(); ending.campaign = game.GetComponent<StoryCampaignDirector>();
        game.AddComponent<Quest2XRInputBootstrap>();
        game.AddComponent<CityWorldDetailSpawner>();
        game.AddComponent<CityStreetLifeSpawner>();
        var evt=new GameObject("SampleCivilianDanger"); evt.transform.position=new Vector3(8,0,8);
        var danger=evt.AddComponent<CityDangerEvent>(); danger.activateOnStart=false;
        var camera=new GameObject("XR_Player_Rig"); camera.transform.position=Vector3.zero;
        var missionActivities=game.AddComponent<CityMissionActivitySystem>(); missionActivities.player=camera.transform; missionActivities.campaign=game.GetComponent<StoryCampaignDirector>();
        camera.tag="Player";
        var motor=camera.AddComponent<CharacterController>(); motor.height=1.8f; motor.radius=.28f; motor.center=new Vector3(0,.9f,0); motor.stepOffset=.25f;
        camera.AddComponent<PlayerCombatHealth>();
        var defeat=camera.AddComponent<PlayerDefeatHandler>(); defeat.health=camera.GetComponent<PlayerCombatHealth>(); defeat.checkpoint=checkpoint.transform;
        var head=new GameObject("TrackedHead"); head.transform.SetParent(camera.transform,false); head.transform.localPosition=new Vector3(0,1.65f,0);
        var hmdCamera=head.AddComponent<Camera>(); hmdCamera.tag="MainCamera"; hmdCamera.nearClipPlane=.06f; hmdCamera.farClipPlane=450f; hmdCamera.fieldOfView=78f; hmdCamera.allowHDR=false; hmdCamera.allowMSAA=true; head.AddComponent<AudioListener>();
        var recovery=camera.AddComponent<PlayerFallRecovery>(); recovery.rigRoot=camera.transform; recovery.head=head.transform; recovery.checkpoint=checkpoint.transform;
        var leftHand=new GameObject("LeftControllerAnchor"); leftHand.transform.SetParent(camera.transform,false); leftHand.transform.localPosition=new Vector3(-.28f,1.15f,.35f);
        var rightHand=new GameObject("RightControllerAnchor"); rightHand.transform.SetParent(camera.transform,false); rightHand.transform.localPosition=new Vector3(.28f,1.15f,.35f);
        // One coherent first-person suit rig only. The old scene stacked three separate
        // arm/wrist builders, which made the hands look like bulky guns and duplicated cuffs.
        var blockoutSuit=camera.AddComponent<ProceduralSpiderSuitBuilder>(); blockoutSuit.buildOnStart=true; blockoutSuit.buildTrackedArms=false; blockoutSuit.leftAnchor=leftHand.transform; blockoutSuit.rightAnchor=rightHand.transform; blockoutSuit.playerCamera=hmdCamera;
        var gloveBuilder=camera.AddComponent<TrackedSpiderGloveBuilder>(); gloveBuilder.leftAnchor=leftHand.transform; gloveBuilder.rightAnchor=rightHand.transform;
        var suitSelector=camera.AddComponent<VRSuitSelector>(); suitSelector.progression=progression;
        var symbiote=camera.AddComponent<SymbioteVRAbility>(); symbiote.progression=progression;
        var desktop=camera.AddComponent<PrototypePlayerController>(); desktop.view=head.transform;
        camera.AddComponent<TrainStopSequence>();
        var xr=camera.AddComponent<Quest2NativeXRDriver>(); xr.head=head.transform; xr.leftHand=leftHand.transform; xr.rightHand=rightHand.transform; xr.webAnchorMask=LayerMask.GetMask("WebAnchor");
        var voice=camera.AddComponent<QuestVoiceInteraction>(); voice.playerHead=head.transform; xr.voiceInteraction=voice;
        var tricks=camera.AddComponent<AerialTrickController>(); tricks.motor=motor; tricks.head=head.transform; tricks.leftHand=leftHand.transform; tricks.rightHand=rightHand.transform; xr.aerialTricks=tricks;
        var leftWeb=new GameObject("LeftWebLine").AddComponent<LineRenderer>(); leftWeb.transform.SetParent(camera.transform,false); leftWeb.useWorldSpace=true; leftWeb.positionCount=2; leftWeb.startWidth=.004f; leftWeb.endWidth=.0025f; leftWeb.material=new Material(Shader.Find("Sprites/Default")); leftWeb.startColor=Color.white; leftWeb.endColor=Color.white; leftWeb.enabled=false; var leftBraid=leftWeb.gameObject.AddComponent<BraidedWebRenderer>(); leftBraid.braidRadius=.0045f; leftBraid.strandWidth=.0018f; leftBraid.twistsPerMeter=14f;
        var rightWeb=new GameObject("RightWebLine").AddComponent<LineRenderer>(); rightWeb.transform.SetParent(camera.transform,false); rightWeb.useWorldSpace=true; rightWeb.positionCount=2; rightWeb.startWidth=.004f; rightWeb.endWidth=.0025f; rightWeb.material=new Material(Shader.Find("Sprites/Default")); rightWeb.startColor=Color.white; rightWeb.endColor=Color.white; rightWeb.enabled=false; var rightBraid=rightWeb.gameObject.AddComponent<BraidedWebRenderer>(); rightBraid.braidRadius=.0045f; rightBraid.strandWidth=.0018f; rightBraid.twistsPerMeter=14f;
        xr.leftWeb=leftWeb; xr.rightWeb=rightWeb;
        var combat=camera.GetComponent<SpiderVRCombat>(); if(!combat)combat=camera.AddComponent<SpiderVRCombat>(); combat.leftHand=leftHand.transform; combat.rightHand=rightHand.transform; combat.head=head.transform; combat.enemyMask=~0;
        var propBinder=game.AddComponent<VRPropInputBinder>(); propBinder.leftHand=leftHand.transform; propBinder.rightHand=rightHand.transform;
        propSpawner.inputBinder=propBinder;
        propSpawner.Spawn();
        var activities=game.AddComponent<CityActivitySpawner>(); activities.player=camera.transform; activities.progression=progression;
        city.playerSpawn=camera.transform;
        // Bake the procedural district into the scene before saving. This avoids relying on
        // runtime Start ordering for the entire visible world on Quest standalone builds.
        city.Generate();
        city.generateOnStart=false;
        // Keep fall recovery and the first street event aligned with the new avenue spawn.
        checkpoint.transform.position=camera.transform.position;
        evt.transform.position=camera.transform.position+new Vector3(7f,0f,7f);
        var fightUI=game.AddComponent<PrototypeBossFightUI>(); fightUI.player=camera.transform; fightUI.campaign=game.GetComponent<StoryCampaignDirector>();
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),"Assets/Scenes/CityPrototype.unity");
    }

    static void BuildBossArena()
    {
        BaseScene("BossArena");
        new GameObject("RuntimeVFX").AddComponent<ProceduralCombatVFX>();
        var floor=GameObject.CreatePrimitive(PrimitiveType.Cube); floor.name="ArenaFloor"; floor.transform.position=new Vector3(0,-.5f,0); floor.transform.localScale=new Vector3(36,1,36);
        var game=new GameObject("ArenaSystems"); game.AddComponent<StoryCampaignDirector>(); game.AddComponent<Quest2PerformanceBootstrap>();
        var progression=game.AddComponent<PlayerProgression>();
        AddSuitRoster(progression);
        var save=game.AddComponent<ProgressSaveSystem>(); save.progression=progression;
        var checkpoint=new GameObject("ArenaCheckpoint"); checkpoint.transform.position=new Vector3(0,0,-6);
        var player=new GameObject("XR_Player_Rig"); player.transform.position=new Vector3(0,0,-6); player.tag="Player";
        var motor=player.AddComponent<CharacterController>(); motor.height=1.8f; motor.radius=.28f; motor.center=new Vector3(0,.9f,0);
        player.AddComponent<PlayerCombatHealth>();
        var arenaDefeat=player.AddComponent<PlayerDefeatHandler>(); arenaDefeat.health=player.GetComponent<PlayerCombatHealth>(); arenaDefeat.checkpoint=checkpoint.transform;
        var head=new GameObject("TrackedHead"); head.transform.SetParent(player.transform,false); head.transform.localPosition=new Vector3(0,1.65f,0); var cam=head.AddComponent<Camera>(); cam.tag="MainCamera"; head.AddComponent<AudioListener>();
        var left=new GameObject("LeftControllerAnchor").transform; left.SetParent(player.transform,false); left.localPosition=new Vector3(-.28f,1.15f,.35f);
        var right=new GameObject("RightControllerAnchor").transform; right.SetParent(player.transform,false); right.localPosition=new Vector3(.28f,1.15f,.35f);
        // Use one coherent tracked suit rig in the arena; don't stack the old weapon-like arm builder.
        var blockoutSuit=player.AddComponent<ProceduralSpiderSuitBuilder>(); blockoutSuit.buildOnStart=true; blockoutSuit.buildTrackedArms=false; blockoutSuit.leftAnchor=left; blockoutSuit.rightAnchor=right; blockoutSuit.playerCamera=cam;
        var gloveBuilder=player.AddComponent<TrackedSpiderGloveBuilder>(); gloveBuilder.leftAnchor=left; gloveBuilder.rightAnchor=right;
        var suitSelector=player.AddComponent<VRSuitSelector>(); suitSelector.progression=progression;
        var symbiote=player.AddComponent<SymbioteVRAbility>(); symbiote.progression=progression;
        var fall=player.AddComponent<PlayerFallRecovery>(); fall.rigRoot=player.transform; fall.head=head.transform; fall.checkpoint=checkpoint.transform; fall.fallHeight=-8f;
        var desktop=player.AddComponent<PrototypePlayerController>(); desktop.view=head.transform;
        var xr=player.AddComponent<Quest2NativeXRDriver>(); xr.head=head.transform; xr.leftHand=left; xr.rightHand=right; xr.webAnchorMask=LayerMask.GetMask("WebAnchor");
        var voice=player.AddComponent<QuestVoiceInteraction>(); voice.playerHead=head.transform; xr.voiceInteraction=voice;
        var tricks=player.AddComponent<AerialTrickController>(); tricks.motor=motor; tricks.head=head.transform; tricks.leftHand=left; tricks.rightHand=right; xr.aerialTricks=tricks;
        var combat=player.GetComponent<SpiderVRCombat>(); if(!combat)combat=player.AddComponent<SpiderVRCombat>(); combat.leftHand=left; combat.rightHand=right; combat.head=head.transform;
        var ui=game.AddComponent<PrototypeBossFightUI>(); ui.player=player.transform; ui.campaign=game.GetComponent<StoryCampaignDirector>();
        // Exit portal back to the city
        var exitGo=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        exitGo.name="EXIT TO CITY";
        exitGo.transform.position=new Vector3(0,0.05f,-14f);
        exitGo.transform.localScale=new Vector3(2f,0.12f,2f);
        exitGo.GetComponent<Collider>().isTrigger=true;
        var exitRb=exitGo.AddComponent<Rigidbody>(); exitRb.isKinematic=true;
        var exitMat=new Material(Shader.Find("Standard")); exitMat.color=new Color(0.2f,0.85f,0.35f); exitMat.EnableKeyword("_EMISSION"); exitMat.SetColor("_EmissionColor",new Color(0.2f,0.85f,0.35f));
        exitGo.GetComponent<Renderer>().sharedMaterial=exitMat;
        var exitBeam=GameObject.CreatePrimitive(PrimitiveType.Cylinder); exitBeam.name="ExitBeam"; exitBeam.transform.SetParent(exitGo.transform,false); exitBeam.transform.localPosition=Vector3.up*(6f/0.12f); exitBeam.transform.localScale=new Vector3(0.06f,6f/0.12f,0.06f); exitBeam.GetComponent<Collider>().enabled=false; exitBeam.GetComponent<Renderer>().sharedMaterial=exitMat;
        var exitPortal=exitGo.AddComponent<BossArenaPortal>(); exitPortal.player=player.transform; exitPortal.targetScene="CityPrototype"; exitPortal.isExit=true; exitPortal.interactionRange=3.5f;
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),"Assets/Scenes/BossArena.unity");
    }

    static void CreateBossPrefabs()
    {
        Directory.CreateDirectory("Assets/Prefabs/Bosses");
        foreach (SpiderBossType type in System.Enum.GetValues(typeof(SpiderBossType)))
        {
            string path="Assets/Prefabs/Bosses/"+type+"_Prototype.prefab";
            GameObject root=GameObject.CreatePrimitive(PrimitiveType.Capsule); root.name=type+"_BossPrototype";
            root.GetComponent<Renderer>().enabled=false;
            BossCombatant combat=root.AddComponent<BossCombatant>(); combat.bossType=type;
            BossVisualBuilder visual=root.AddComponent<BossVisualBuilder>(); visual.type=type; visual.buildOnStart=true;
            root.AddComponent<ProceduralBossAnimator>(); root.AddComponent<ProceduralBossPresentation>(); root.AddComponent<BossSignatureMotion>(); root.AddComponent<BossDialogueCue>();
            PrefabUtility.SaveAsPrefabAsset(root,path); Object.DestroyImmediate(root);
        }
    }

    static void CreateSuitCatalog()
    {
        Directory.CreateDirectory("Assets/Data");
        if (AssetDatabase.LoadAssetAtPath<SuitCatalog>("Assets/Data/DefaultSuitCatalog.asset") != null) return;
        var catalog=ScriptableObject.CreateInstance<SuitCatalog>();
        AssetDatabase.CreateAsset(catalog,"Assets/Data/DefaultSuitCatalog.asset");
    }

    static void BuildMenu()
    {
        BaseScene("MainMenu");
        var cam=new GameObject("MenuCamera",typeof(Camera),typeof(AudioListener)); cam.tag="MainCamera";
        var manager=new GameObject("MenuController");
        manager.AddComponent<GameMenuController>();
        manager.AddComponent<PrototypeMainMenu>();
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(),"Assets/Scenes/MainMenu.unity");
    }
}
#endif
