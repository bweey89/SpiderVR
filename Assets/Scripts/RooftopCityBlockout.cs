using UnityEngine;

/// <summary>
/// Generates a lightweight original city blockout with a dense skyscraper canyon.
/// This is greybox geometry for layout and swing testing, not a finished art environment.
/// Put generated buildings on the WebAnchor layer and ensure that layer exists.
/// </summary>
public class RooftopCityBlockout : MonoBehaviour
{
    [Header("Layout")]
    public int blocksX = 7;
    public int blocksZ = 9;
    public float blockSpacing = 34f;
    public float roadWidth = 14f;
    public Vector2 buildingHeightRange = new Vector2(22f, 115f);
    public Vector2 buildingFootprint = new Vector2(13f, 23f);

    [Header("Materials")]
    public Material glassMaterial;
    public Material brickMaterial;
    public Material roofMaterial;

    [Header("Generation")]
    public int seed = 41;
    public bool generateOnStart = false;

    void Start()
    {
        if (generateOnStart) Generate();
    }

    [ContextMenu("Generate City Blockout")]
    public void Generate()
    {
        Random.InitState(seed);
        for (int x = 0; x < blocksX; x++)
        for (int z = 0; z < blocksZ; z++)
        {
            Vector3 center = new Vector3(
                (x - (blocksX - 1) * 0.5f) * blockSpacing,
                0f,
                (z - (blocksZ - 1) * 0.5f) * blockSpacing);

            // Leave street corridors between blocks.
            float width = Random.Range(buildingFootprint.x, buildingFootprint.y);
            float depth = Random.Range(buildingFootprint.x, buildingFootprint.y);
            float height = Random.Range(buildingHeightRange.x, buildingHeightRange.y);

            // A few taller towers create the vertical street-canyon silhouette.
            if ((x == blocksX / 2 || z == blocksZ / 2) && Random.value > 0.35f)
                height *= Random.Range(1.15f, 1.55f);

            GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
            building.name = $"Building_{x}_{z}";
            building.transform.SetParent(transform, false);
            building.transform.position = center + Vector3.up * (height * 0.5f);
            building.transform.localScale = new Vector3(width, height, depth);

            Renderer renderer = building.GetComponent<Renderer>();
            bool glass = height > 55f || Random.value > 0.48f;
            if (renderer != null)
                renderer.sharedMaterial = glass ? glassMaterial : brickMaterial;

            int anchorLayer = LayerMask.NameToLayer("WebAnchor");
            if (anchorLayer >= 0) building.layer = anchorLayer;

            // Flat rooftop cap gives a readable roof edge in the greybox.
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "RoofCap";
            roof.transform.SetParent(building.transform, false);
            roof.transform.localPosition = new Vector3(0f, 0.505f, 0f);
            roof.transform.localScale = new Vector3(1.02f, 0.025f, 1.02f);
            Renderer roofRenderer = roof.GetComponent<Renderer>();
            if (roofRenderer != null && roofMaterial != null)
                roofRenderer.sharedMaterial = roofMaterial;
            Destroy(roof.GetComponent<Collider>());
        }
    }
}
