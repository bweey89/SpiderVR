using UnityEngine;

/// <summary>Lightweight runtime VFX primitives suitable for a prototype and mobile budgets.</summary>
public class ProceduralCombatVFX : MonoBehaviour
{
    public static ProceduralCombatVFX Instance { get; private set; }
    public int maxLiveEffects = 24;
    int live;
    Material particleMaterial;
    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }
    public static void Burst(Vector3 position, Color color, float scale = 1f)
    {
        if (Instance) Instance.CreateBurst(position, color, scale);
    }
    void CreateBurst(Vector3 position, Color color, float scale)
    {
        ProceduralShockwaveVFX.Spawn(position, color, Mathf.Max(.7f, scale * 1.8f));
        if (live >= maxLiveEffects) return;
        GameObject go = new GameObject("RuntimeImpactVFX"); go.transform.position = position; live++;
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main; main.duration = .35f; main.loop = false; main.startLifetime = new ParticleSystem.MinMaxCurve(.18f,.42f); main.startSpeed = new ParticleSystem.MinMaxCurve(2f,5f); main.startSize = new ParticleSystem.MinMaxCurve(.035f*scale,.11f*scale); main.maxParticles = 32; main.startColor = color; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[]{new ParticleSystem.Burst(0, 18)});
        var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Sphere; shape.radius = .12f*scale;
        var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.renderMode = ParticleSystemRenderMode.Billboard;
        if (!particleMaterial) particleMaterial = new Material(Shader.Find("Sprites/Default"));
        renderer.sharedMaterial = particleMaterial;
        ps.Play(); Destroy(go, 1.1f); StartCoroutine(ReleaseAfter(1.15f));
    }
    System.Collections.IEnumerator ReleaseAfter(float seconds) { yield return new WaitForSeconds(seconds); live = Mathf.Max(0, live-1); }
}
