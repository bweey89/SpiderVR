using UnityEngine;

public class CityWorldDetailSpawner : MonoBehaviour
{
    public int streetLightPairs = 8;
    public int rooftopDetails = 10;
    Material darkMetal, lampGlass, warmLight, concrete;

    void Start()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        darkMetal = Make(shader, new Color(.075f,.09f,.12f), .35f);
        lampGlass = Make(shader, new Color(.16f,.22f,.28f), .1f);
        warmLight = Make(shader, new Color(1f,.72f,.32f), 0f);
        if (warmLight.HasProperty("_EmissionColor"))
        {
            warmLight.EnableKeyword("_EMISSION");
            warmLight.SetColor("_EmissionColor", new Color(1f,.42f,.12f)*1.5f);
        }
        concrete = Make(shader, new Color(.32f,.36f,.4f), .05f);
        BuildStreetFurniture();
        BuildRooftopSilhouettes();
    }

    Material Make(Shader shader, Color color, float metallic)
    {
        Material m = new Material(shader);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
        return m;
    }

    void BuildStreetFurniture()
    {
        Vector3[] spots = {
            new Vector3(7,0,18), new Vector3(-7,0,18), new Vector3(7,0,-18), new Vector3(-7,0,-18),
            new Vector3(48,0,8), new Vector3(48,0,-8), new Vector3(-48,0,8), new Vector3(-48,0,-8),
            new Vector3(18,0,48), new Vector3(-18,0,48), new Vector3(18,0,-48), new Vector3(-18,0,-48),
            new Vector3(78,0,18), new Vector3(-78,0,-18), new Vector3(18,0,78), new Vector3(-18,0,-78)
        };
        int count = Mathf.Min(spots.Length, streetLightPairs * 2);
        for (int i=0; i<count; i++) BuildLamp(spots[i], i);
        for (int i=0; i<8; i++)
        {
            Vector3 p = spots[(i*2+1)%spots.Length] + new Vector3(2.2f,0,1.2f);
            BuildBench(p, i);
        }
    }

    void BuildLamp(Vector3 p, int index)
    {
        GameObject root = new GameObject("DetailedStreetLamp_"+index);
        root.transform.SetParent(transform, true);
        root.transform.position = p;
        Part(root.transform, "CastIronBase", PrimitiveType.Cylinder, new Vector3(0,.18f,0), new Vector3(.22f,.18f,.22f), darkMetal);
        Part(root.transform, "LampPost", PrimitiveType.Cylinder, new Vector3(0,2.05f,0), new Vector3(.075f,1.8f,.075f), darkMetal);
        Part(root.transform, "CurvedArm", PrimitiveType.Cylinder, new Vector3(.3f,2.92f,0), new Vector3(.045f,.42f,.045f), darkMetal).transform.localRotation = Quaternion.Euler(0,0,55f);
        Part(root.transform, "LanternHousing", PrimitiveType.Cube, new Vector3(.52f,3.12f,0), new Vector3(.38f,.16f,.25f), darkMetal);
        Part(root.transform, "GlowingLantern", PrimitiveType.Sphere, new Vector3(.52f,3.0f,0), new Vector3(.23f,.18f,.2f), warmLight);
    }

    void BuildBench(Vector3 p, int index)
    {
        GameObject root = new GameObject("SidewalkBench_"+index);
        root.transform.SetParent(transform, true);
        root.transform.position = p;
        Part(root.transform, "Seat", PrimitiveType.Cube, new Vector3(0,.48f,0), new Vector3(1.65f,.12f,.48f), darkMetal);
        Part(root.transform, "Back", PrimitiveType.Cube, new Vector3(0,.86f,-.2f), new Vector3(1.65f,.62f,.1f), concrete);
        for(int side=-1; side<=1; side+=2)
            Part(root.transform, "Leg_"+side, PrimitiveType.Cube, new Vector3(side*.62f,.23f,0), new Vector3(.1f,.46f,.42f), darkMetal);
    }

    void BuildRooftopSilhouettes()
    {
        Vector3[] roofs = {
            new Vector3(58,0,58), new Vector3(-58,0,58), new Vector3(58,0,-58), new Vector3(-58,0,-58),
            new Vector3(112,0,18), new Vector3(-112,0,18), new Vector3(18,0,112), new Vector3(18,0,-112),
            new Vector3(145,0,-55), new Vector3(-145,0,55), new Vector3(85,0,145), new Vector3(-85,0,-145)
        };
        for(int i=0;i<Mathf.Min(rooftopDetails, roofs.Length);i++)
        {
            RaycastHit[] hits = Physics.RaycastAll(roofs[i] + Vector3.up * 180f, Vector3.down, 190f);
            RaycastHit roofHit = new RaycastHit();
            bool foundRoof = false;
            float highest = -1f;
            for(int h=0;h<hits.Length;h++)
            {
                if(hits[h].collider && hits[h].collider.gameObject.name.StartsWith("Building_") && hits[h].point.y > highest)
                { roofHit = hits[h]; highest = hits[h].point.y; foundRoof = true; }
            }
            if(!foundRoof) continue;
            GameObject unit = new GameObject("RooftopHVAC_"+i);
            unit.transform.SetParent(transform, true);
            unit.transform.position = roofHit.point + Vector3.up * .18f;
            Part(unit.transform, "HVACBody", PrimitiveType.Cube, Vector3.zero, new Vector3(2.2f,1.25f,1.55f), concrete);
            Part(unit.transform, "VentGrille", PrimitiveType.Cube, new Vector3(0,0,.79f), new Vector3(1.55f,.68f,.06f), darkMetal);
            for(int fan=0;fan<2;fan++)
                Part(unit.transform, "FanHousing_"+fan, PrimitiveType.Cylinder, new Vector3((fan==0?-.62f:.62f),.67f,0), new Vector3(.48f,.08f,.48f), darkMetal);
        }
    }

    GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = localScale;
        Renderer r = go.GetComponent<Renderer>();
        if (r) r.sharedMaterial = material;
        Collider c = go.GetComponent<Collider>();
        if (c) Destroy(c);
        return go;
    }
}
