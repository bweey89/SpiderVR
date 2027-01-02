using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generates an original, walkable/swingable city district at runtime or from the Inspector.
/// Uses simple combined facade meshes per building to keep draw calls lower than one GameObject
/// per window. Buildings have simple box colliders and are assigned to the WebAnchor layer.
/// This is procedural prototype art, not a final authored city.
/// </summary>
public class PlayableCityEnvironment : MonoBehaviour
{
    [Header("District footprint")]
    [Min(2)] public int blocksX = 6;
    [Min(2)] public int blocksZ = 7;
    [Min(24f)] public float blockSize = 42f;
    [Min(8f)] public float roadWidth = 13f;
    public float sidewalkWidth = 2.2f;
    public Vector2 buildingHeight = new Vector2(24f, 105f);
    public Vector2 buildingWidth = new Vector2(17f, 27f);
    public Vector2 buildingDepth = new Vector2(17f, 27f);
    public int randomSeed = 19;

    [Header("Materials (assign in Inspector)")]
    public Material asphalt;
    public Material sidewalk;
    public Material glass;
    public Material brick;
    public Material concrete;
    public Material windowMaterial;
    public Material roadMarking;
    public Material propMaterial;

    [Header("Generation")]
    public bool generateOnStart = false;
    public bool clearPreviousGenerated = true;
    public Transform playerSpawn;
    [Header("Quest-friendly city atmosphere")]
    public bool configureAtmosphere = true;
    public Color daylightFog = new Color(.58f,.69f,.79f);
    [Range(0f,0.02f)] public float fogDensity = .0028f;

    readonly List<GameObject> generated = new List<GameObject>();

    [ContextMenu("Generate Playable City")]
    public void Generate()
    {
        if (clearPreviousGenerated) ClearGenerated();
        if (configureAtmosphere) ConfigureDaylightAtmosphere();
        Random.InitState(randomSeed);
        int anchorLayer = LayerMask.NameToLayer("WebAnchor");

        float totalX = blocksX * blockSize + (blocksX + 1) * roadWidth;
        float totalZ = blocksZ * blockSize + (blocksZ + 1) * roadWidth;

        MakeCube("CityGround", new Vector3(0, -0.65f, 0),
            new Vector3(totalX + 30f, 1f, totalZ + 30f), sidewalk, true);

        // Roads and sidewalks: a grid with continuous street corridors.
        for (int x = 0; x <= blocksX; x++)
        {
            float px = -totalX * 0.5f + roadWidth * 0.5f + x * (blockSize + roadWidth);
            MakeCube("Road_NS", new Vector3(px, -0.08f, 0),
                new Vector3(roadWidth, 0.16f, totalZ), asphalt, true);
            MakeCube("Sidewalk_NS_L", new Vector3(px - roadWidth * 0.5f - sidewalkWidth * 0.5f, 0.08f, 0),
                new Vector3(sidewalkWidth, 0.32f, totalZ), sidewalk, true);
            MakeCube("Sidewalk_NS_R", new Vector3(px + roadWidth * 0.5f + sidewalkWidth * 0.5f, 0.08f, 0),
                new Vector3(sidewalkWidth, 0.32f, totalZ), sidewalk, true);
            for (int z = 0; z < blocksZ; z++)
            {
                float cz = -totalZ * 0.5f + roadWidth + blockSize * 0.5f + z * (blockSize + roadWidth);
                MakeCube("LaneDash", new Vector3(px, 0.015f, cz),
                    new Vector3(0.16f, 0.025f, 3.5f), roadMarking, false);
            }
        }

        for (int z = 0; z <= blocksZ; z++)
        {
            float pz = -totalZ * 0.5f + roadWidth * 0.5f + z * (blockSize + roadWidth);
            MakeCube("Road_EW", new Vector3(0, -0.08f, pz),
                new Vector3(totalX, 0.16f, roadWidth), asphalt, true);
            MakeCube("Sidewalk_EW_L", new Vector3(0, 0.08f, pz - roadWidth * 0.5f - sidewalkWidth * 0.5f),
                new Vector3(totalX, 0.32f, sidewalkWidth), sidewalk, true);
            MakeCube("Sidewalk_EW_R", new Vector3(0, 0.08f, pz + roadWidth * 0.5f + sidewalkWidth * 0.5f),
                new Vector3(totalX, 0.32f, sidewalkWidth), sidewalk, true);
        }

        BuildRoadPaint(totalX,totalZ);

        // Buildings, rooftop details, street furniture and trees.
        for (int x = 0; x < blocksX; x++)
        for (int z = 0; z < blocksZ; z++)
        {
            float cx = -totalX * 0.5f + roadWidth + blockSize * 0.5f + x * (blockSize + roadWidth);
            float cz = -totalZ * 0.5f + roadWidth + blockSize * 0.5f + z * (blockSize + roadWidth);
            // Two or three separated towers per block create a fuller skyline without
            // stacking buildings on top of one another.
            int count = Random.Range(2, 4);
            for (int b = 0; b < count; b++)
            {
                float w = Random.Range(buildingWidth.x, buildingWidth.y);
                float d = Random.Range(buildingDepth.x, buildingDepth.y);
                float h = Random.Range(buildingHeight.x, buildingHeight.y);
                if (x == blocksX / 2 && z == blocksZ / 2) h *= 1.35f;

                float slotX = (b == 1 ? 0.25f : -0.25f) * blockSize;
                float slotZ = (b == 2 ? 0.25f : -0.25f) * blockSize;
                Vector3 pos = new Vector3(
                    cx + slotX + Random.Range(-1.8f, 1.8f),
                    h * 0.5f,
                    cz + slotZ + Random.Range(-1.8f, 1.8f));

                Material shell = h > 58f ? glass : (Random.value > 0.5f ? brick : concrete);
                GameObject building = MakeCube("Building_" + x + "_" + z + "_" + b,
                    pos, new Vector3(w, h, d), shell, true);
                if (anchorLayer >= 0) building.layer = anchorLayer;

                AddFacade(building.transform, w, h, d, shell);
                AddRoofDetails(building.transform, w, h, d);
                AddArchitecturalDetails(building.transform,w,h,d,shell);
            }

            // Trees and lamps on block corners / sidewalks.
            Vector3 corner = new Vector3(cx - blockSize * 0.34f, 0f, cz - blockSize * 0.34f);
            if (Random.value > 0.35f) AddTree(corner);
            AddStreetLamp(new Vector3(cx + blockSize * 0.34f, 0f, cz - blockSize * 0.34f));
        }

        // Start on a real avenue intersection, not inside the middle of a building block.
        // The old origin was surrounded by tower footprints and produced a cramped blue alley.
        if (playerSpawn != null)
        {
            float avenueX = -totalX * 0.5f + roadWidth * 0.5f + (blocksX / 2) * (blockSize + roadWidth);
            float avenueZ = -totalZ * 0.5f + roadWidth * 0.5f + (blocksZ / 2) * (blockSize + roadWidth);
            playerSpawn.position = new Vector3(avenueX, 0f, avenueZ);
        }
    }

    // Combined road paint keeps the extra city detail to one renderer on Quest.
    void BuildRoadPaint(float totalX,float totalZ)
    {
        var vertices=new List<Vector3>(); var triangles=new List<int>();
        float halfX=totalX*.5f, halfZ=totalZ*.5f;
        for(int x=0;x<=blocksX;x++)
        {
            float px=-halfX+roadWidth*.5f+x*(blockSize+roadWidth);
            for(int z=0;z<=blocksZ;z++)
            {
                float pz=-halfZ+roadWidth*.5f+z*(blockSize+roadWidth);
                for(int side=-1;side<=1;side+=2)
                for(int stripe=-3;stripe<=3;stripe++)
                {
                    float offset=stripe*.82f;
                    float center=pz+side*(roadWidth*.5f+1.9f)+offset;
                    AddPaintQuad(vertices,triangles,new Vector3(px-roadWidth*.36f,.018f,center),new Vector3(px+roadWidth*.36f,.018f,center),new Vector3(px+roadWidth*.36f,.018f,center+.38f),new Vector3(px-roadWidth*.36f,.018f,center+.38f));
                    center=px+side*(roadWidth*.5f+1.9f)+offset;
                    AddPaintQuad(vertices,triangles,new Vector3(center,.018f,pz-roadWidth*.36f),new Vector3(center+.38f,.018f,pz-roadWidth*.36f),new Vector3(center+.38f,.018f,pz+roadWidth*.36f),new Vector3(center,.018f,pz+roadWidth*.36f));
                }
            }
        }
        for(int x=0;x<=blocksX;x++)
        {
            float px=-halfX+roadWidth*.5f+x*(blockSize+roadWidth);
            for(float z=-halfZ+4f;z<halfZ-2f;z+=9f)
                AddPaintQuad(vertices,triangles,new Vector3(px-.07f,.019f,z),new Vector3(px+.07f,.019f,z),new Vector3(px+.07f,.019f,z+3.8f),new Vector3(px-.07f,.019f,z+3.8f));
        }
        for(int z=0;z<=blocksZ;z++)
        {
            float pz=-halfZ+roadWidth*.5f+z*(blockSize+roadWidth);
            for(float x=-halfX+4f;x<halfX-2f;x+=9f)
                AddPaintQuad(vertices,triangles,new Vector3(x,.019f,pz-.07f),new Vector3(x+3.8f,.019f,pz-.07f),new Vector3(x+3.8f,.019f,pz+.07f),new Vector3(x,.019f,pz+.07f));
        }
        if(vertices.Count==0)return;
        GameObject paint=new GameObject("UnifiedRoadMarkings"); paint.transform.SetParent(transform,false);
        Mesh mesh=new Mesh(); mesh.name="CityRoadPaint";
        mesh.indexFormat=vertices.Count>65000?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals();
        paint.AddComponent<MeshFilter>().sharedMesh=mesh;
        MeshRenderer renderer=paint.AddComponent<MeshRenderer>(); renderer.sharedMaterial=roadMarking;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; renderer.receiveShadows=false;
        generated.Add(paint);
    }

    static void AddPaintQuad(List<Vector3> vertices,List<int> triangles,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
    {
        int i=vertices.Count; vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
        triangles.Add(i);triangles.Add(i+2);triangles.Add(i+1);triangles.Add(i);triangles.Add(i+3);triangles.Add(i+2);
    }

    void AddArchitecturalDetails(Transform building,float width,float height,float depth,Material shell)
    {
        Material trim=concrete!=null?concrete:shell;
        Material glazing=windowMaterial!=null?windowMaterial:glass;
        var trimV=new List<Vector3>(); var trimT=new List<int>();
        var glassV=new List<Vector3>(); var glassT=new List<int>();

        // A continuous ground-floor podium and recessed shop glazing.
        float baseY=-height*.5f+2.9f;
        AddBoxGeometry(trimV,trimT,new Vector3(0,-height*.5f+2.9f,0),new Vector3(width+.65f,5.8f,depth+.65f));
        AddBoxGeometry(glassV,glassT,new Vector3(0,baseY,depth*.505f+.34f),new Vector3(width*.88f,3.45f,.055f));
        AddBoxGeometry(trimV,trimT,new Vector3(0,-height*.5f+5.05f,depth*.505f+.40f),new Vector3(width*.94f,.38f,.18f));
        AddBoxGeometry(trimV,trimT,new Vector3(0,-height*.5f+.28f,depth*.505f+.34f),new Vector3(width+.3f,.38f,.28f));

        int bays=Mathf.Clamp(Mathf.RoundToInt(width/4.2f),3,5);
        for(int i=0;i<=bays;i++)
        {
            float x=-width*.44f+i*(width*.88f/bays);
            AddBoxGeometry(trimV,trimT,new Vector3(x,baseY,depth*.505f+.39f),new Vector3(.075f,3.45f,.09f));
        }

        // Side shop windows and corner piers.
        for(int side=-1;side<=1;side+=2)
        {
            AddBoxGeometry(glassV,glassT,new Vector3(side*(width*.505f+.34f),baseY,0),new Vector3(.055f,3.45f,depth*.78f));
            AddBoxGeometry(trimV,trimT,new Vector3(side*(width*.5f-.22f),0,depth*.505f),new Vector3(.36f,height,.18f));
            AddBoxGeometry(trimV,trimT,new Vector3(side*(width*.505f),0,0),new Vector3(.14f,height,depth+.12f));
        }

        // Floor bands and fins are combined into one facade mesh, not thousands of objects.
        int floors=Mathf.Clamp(Mathf.FloorToInt(height/18f),2,7);
        for(int floor=1;floor<floors;floor++)
        {
            float y=-height*.5f+floor*(height/floors);
            AddBoxGeometry(trimV,trimT,new Vector3(0,y,depth*.505f),new Vector3(width+.12f,.10f,.16f));
            AddBoxGeometry(trimV,trimT,new Vector3(0,y,-depth*.505f),new Vector3(width+.12f,.10f,.16f));
        }
        for(int fin=-1;fin<=1;fin+=2)
            AddBoxGeometry(trimV,trimT,new Vector3(fin*width*.30f,0,depth*.505f+.035f),new Vector3(.11f,height,.14f));

        // Stepped crown and parapet create a recognizable roofline.
        float crownHeight=Mathf.Clamp(height*.055f,2.4f,7f);
        AddBoxGeometry(trimV,trimT,new Vector3(0,height*.5f+crownHeight*.35f,0),new Vector3(width*.76f,crownHeight,depth*.76f));
        AddBoxGeometry(trimV,trimT,new Vector3(0,height*.5f+crownHeight*.88f,0),new Vector3(width*.82f,.30f,depth*.82f));
        AddBoxGeometry(trimV,trimT,new Vector3(0,height*.5f+.30f,depth*.48f),new Vector3(width,.6f,.36f));
        AddBoxGeometry(trimV,trimT,new Vector3(width*.48f,height*.5f+.30f,0),new Vector3(.36f,.6f,depth));

        CreateCombinedDetailMesh(building,"ArchitecturalTrimMesh",trimV,trimT,trim);
        CreateCombinedDetailMesh(building,"StorefrontGlassMesh",glassV,glassT,glazing);
    }

    static void AddBoxGeometry(List<Vector3> vertices,List<int> triangles,Vector3 center,Vector3 size)
    {
        Vector3 h=size*.5f;
        Vector3 p0=center+new Vector3(-h.x,-h.y,-h.z),p1=center+new Vector3(h.x,-h.y,-h.z);
        Vector3 p2=center+new Vector3(h.x,-h.y,h.z),p3=center+new Vector3(-h.x,-h.y,h.z);
        Vector3 p4=center+new Vector3(-h.x,h.y,-h.z),p5=center+new Vector3(h.x,h.y,-h.z);
        Vector3 p6=center+new Vector3(h.x,h.y,h.z),p7=center+new Vector3(-h.x,h.y,h.z);
        // Reverse each face winding so the combined box mesh faces outward.
        AddQuad(vertices,triangles,p0,p4,p5,p1); AddQuad(vertices,triangles,p2,p6,p7,p3);
        AddQuad(vertices,triangles,p1,p5,p6,p2); AddQuad(vertices,triangles,p3,p7,p4,p0);
        AddQuad(vertices,triangles,p4,p7,p6,p5); AddQuad(vertices,triangles,p3,p0,p1,p2);
    }

    static void CreateCombinedDetailMesh(Transform parent,string objectName,List<Vector3> vertices,List<int> triangles,Material material)
    {
        if(vertices.Count==0||material==null)return;
        GameObject go=new GameObject(objectName); go.transform.SetParent(parent,false);
        Mesh mesh=new Mesh(); mesh.name=objectName;
        mesh.indexFormat=vertices.Count>65000?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        MeshRenderer renderer=go.AddComponent<MeshRenderer>(); renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void ConfigureDaylightAtmosphere()
    {
        // Soft blue distance haze gives the skyline depth while remaining inexpensive on Quest.
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(.48f,.62f,.82f);
        RenderSettings.ambientEquatorColor = new Color(.68f,.70f,.72f);
        RenderSettings.ambientGroundColor = new Color(.28f,.30f,.34f);
        RenderSettings.ambientLight = new Color(.62f,.68f,.76f);
        Light sun = RenderSettings.sun;
        if (!sun)
        {
            GameObject sunObject = GameObject.Find("SpiderVR_Daylight");
            if (!sunObject) sunObject = new GameObject("SpiderVR_Daylight");
            sun = sunObject.GetComponent<Light>();
            if (!sun) sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sunObject.transform.rotation = Quaternion.Euler(42f,-32f,0f);
            sunObject.transform.position = new Vector3(0f,80f,0f);
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = .72f;
            sun.intensity = 1.05f;
            sun.color = new Color(1f,.93f,.82f);
            RenderSettings.sun = sun;
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = daylightFog;
        RenderSettings.fogDensity = fogDensity;
    }

    void AddFacade(Transform parent, float width, float height, float depth, Material shell)
    {
        if (windowMaterial == null) return;
        GameObject facade = new GameObject("FacadeWindows");
        facade.transform.SetParent(parent, false);
        MeshFilter mf = facade.AddComponent<MeshFilter>();
        MeshRenderer mr = facade.AddComponent<MeshRenderer>();
        mr.sharedMaterial = windowMaterial;

        var verts = new List<Vector3>();
        var tris = new List<int>();
        float stepY = 4.2f, stepX = 3.4f;
        int cols = Mathf.Max(2, Mathf.FloorToInt(width / stepX));
        int rows = Mathf.Max(2, Mathf.FloorToInt(height / stepY));
        float winW = Mathf.Min(1.8f, width / (cols + 1) * 0.65f);
        float winH = 2.2f;
        // One combined mesh gives every side of each building visible windows.
        for (int side = 0; side < 4; side++)
        for (int row = 0; row < rows; row++)
        for (int col = 0; col < cols; col++)
        {
            float x = -width * 0.5f + (col + 1) * width / (cols + 1);
            float z = -depth * 0.5f + (col + 1) * depth / (cols + 1);
            float y = -height * 0.5f + 2.2f + row * stepY;
            float front = depth * 0.501f, sideX = width * 0.501f;
            if (side == 0)
                AddQuad(verts,tris,new Vector3(x-winW/2,y-winH/2,front),new Vector3(x+winW/2,y-winH/2,front),new Vector3(x+winW/2,y+winH/2,front),new Vector3(x-winW/2,y+winH/2,front));
            else if (side == 1)
                AddQuad(verts,tris,new Vector3(x+winW/2,y-winH/2,-front),new Vector3(x-winW/2,y-winH/2,-front),new Vector3(x-winW/2,y+winH/2,-front),new Vector3(x+winW/2,y+winH/2,-front));
            else if (side == 2)
                AddQuad(verts,tris,new Vector3(sideX,y-winH/2,z+winW/2),new Vector3(sideX,y-winH/2,z-winW/2),new Vector3(sideX,y+winH/2,z-winW/2),new Vector3(sideX,y+winH/2,z+winW/2));
            else
                AddQuad(verts,tris,new Vector3(-sideX,y-winH/2,z-winW/2),new Vector3(-sideX,y-winH/2,z+winW/2),new Vector3(-sideX,y+winH/2,z+winW/2),new Vector3(-sideX,y+winH/2,z-winW/2));
        }
        Mesh mesh = new Mesh();
        mesh.name = "FourSidedWindowFacade";
        mesh.indexFormat = verts.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals();
        mf.sharedMesh = mesh;

        // Add a readable skyline edge and rooftop parapets with lightweight geometry.
        Material trim = shell != null ? shell : concrete;
        for (int side = -1; side <= 1; side += 2)
        {
            MakeChildCube(parent,"FacadeCornerPier",new Vector3(side*(width*.5f-.28f),0,depth*.505f),new Vector3(.42f,height,.12f),trim);
            MakeChildCube(parent,"FacadeSidePier",new Vector3(width*.505f,0,side*(depth*.5f-.28f)),new Vector3(.12f,height,.42f),trim);
        }
        MakeChildCube(parent,"RoofParapetFront",new Vector3(0,height*.5f+.32f,depth*.48f),new Vector3(width,.64f,.42f),trim);
        MakeChildCube(parent,"RoofParapetSide",new Vector3(width*.48f,height*.5f+.32f,0),new Vector3(.42f,.64f,depth),trim);
    }

    void AddRoofDetails(Transform building, float w, float h, float d)
    {
        float y = h * 0.5f + 0.8f;
        if (Random.value > 0.35f)
        {
            MakeChildCube(building, "RooftopUtility", new Vector3(0, y, 0),
                new Vector3(w * 0.25f, 1.6f, d * 0.22f), concrete);
            MakeChildCube(building, "RooftopHVAC_A", new Vector3(-w * .22f, y + .35f, d * .2f),
                new Vector3(1.8f, .8f, 1.4f), propMaterial != null ? propMaterial : concrete);
            MakeChildCube(building, "RooftopHVAC_B", new Vector3(w * .2f, y + .25f, -d * .18f),
                new Vector3(1.25f, .6f, 1.1f), concrete);
        }
        if (Random.value > 0.55f)
            MakeChildCube(building, "WaterTank", new Vector3(w * 0.22f, y + 1.4f, d * 0.2f),
                new Vector3(2.2f, 2.8f, 2.2f), propMaterial);

        if (Random.value > .62f)
        {
            GameObject mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mast.name = "RooftopAntenna";
            mast.transform.SetParent(building, false);
            mast.transform.localPosition = new Vector3(-w * .28f, h * .5f + 2.1f, -d * .24f);
            mast.transform.localScale = new Vector3(.055f, 2.1f, .055f);
            if (concrete) mast.GetComponent<Renderer>().sharedMaterial = concrete;
            Collider mastCollider = mast.GetComponent<Collider>();
            if (mastCollider) Destroy(mastCollider);
        }

        if (Random.value > .48f && h > 18f)
        {
            Material awning = propMaterial != null ? propMaterial : brick;
            MakeChildCube(building, "StorefrontAwning", new Vector3(0, -h * .5f + 3.5f, d * .515f),
                new Vector3(w * .72f, .28f, 1.15f), awning);
            MakeChildCube(building, "StorefrontCanopySupport_L", new Vector3(-w * .32f, -h * .5f + 2.65f, d * .49f),
                new Vector3(.09f, 1.5f, .09f), concrete);
            MakeChildCube(building, "StorefrontCanopySupport_R", new Vector3(w * .32f, -h * .5f + 2.65f, d * .49f),
                new Vector3(.09f, 1.5f, .09f), concrete);
        }
    }

    void AddTree(Vector3 p)
    {
        GameObject tree = new GameObject("StreetTree");
        tree.transform.SetParent(transform, false);
        tree.transform.position = p;
        MakeChildCube(tree.transform, "Trunk", new Vector3(0, 1.3f, 0), new Vector3(0.35f, 2.6f, 0.35f), brick);
        GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = "Canopy"; crown.transform.SetParent(tree.transform, false);
        crown.transform.localPosition = new Vector3(0, 3.2f, 0);
        crown.transform.localScale = Vector3.one * 2.4f;
        if (propMaterial != null) crown.GetComponent<Renderer>().sharedMaterial = propMaterial;
        Destroy(crown.GetComponent<Collider>());
        generated.Add(tree);
    }

    void AddStreetLamp(Vector3 p)
    {
        GameObject lamp = new GameObject("StreetLamp");
        lamp.transform.SetParent(transform, false);
        lamp.transform.position = p;
        MakeChildCube(lamp.transform, "Pole", new Vector3(0, 2.4f, 0), new Vector3(0.12f, 4.8f, 0.12f), concrete);
        MakeChildCube(lamp.transform, "Arm", new Vector3(0.65f, 4.65f, 0), new Vector3(1.3f, 0.12f, 0.12f), concrete);
        MakeChildCube(lamp.transform, "Light", new Vector3(1.25f, 4.55f, 0), new Vector3(0.5f, 0.16f, 0.5f), windowMaterial);
        generated.Add(lamp);
    }

    GameObject MakeCube(string objectName, Vector3 position, Vector3 scale, Material material, bool collider)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(transform, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null && material != null) r.sharedMaterial = material;
        if (!collider)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null) Destroy(c);
        }
        generated.Add(go);
        return go;
    }

    void MakeChildCube(Transform parent, string objectName, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = localScale;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null && material != null) r.sharedMaterial = material;
        Collider c = go.GetComponent<Collider>();
        if (c != null) Destroy(c);
    }

    static void AddQuad(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int i = v.Count;
        v.Add(a); v.Add(b); v.Add(c); v.Add(d);
        t.Add(i); t.Add(i + 1); t.Add(i + 2);
        t.Add(i); t.Add(i + 2); t.Add(i + 3);
    }

    [ContextMenu("Clear Generated City")]
    public void ClearGenerated()
    {
        for (int i = generated.Count - 1; i >= 0; i--)
            if (generated[i] != null) DestroyImmediate(generated[i]);
        generated.Clear();
    }

    void Start()
    {
        // Editor-generated city geometry is normally serialized into the scene. If a
        // cloud/headset build contains only the CityGenerator component, regenerate it
        // at runtime instead of leaving the player on an empty gray floor.
        bool hasBakedGeometry = false;
        for (int i = 0; i < transform.childCount; i++)
        {
            string childName = transform.GetChild(i).name;
            if (childName == "CityGround" || childName.StartsWith("Road_NS") ||
                childName.StartsWith("Road_EW") || childName.StartsWith("Building_"))
            {
                hasBakedGeometry = true;
                break;
            }
        }
        if (generateOnStart || !hasBakedGeometry)
            Generate();
    }
}
