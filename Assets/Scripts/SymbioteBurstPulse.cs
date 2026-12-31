using UnityEngine;

/// <summary>One-shot scale-up and fade for symbiote burst spheres.</summary>
public class SymbioteBurstPulse : MonoBehaviour
{
    public float life = 0.6f;
    public float grow = 3f;
    float t;
    Vector3 startScale;
    Renderer rend;

    void Start()
    {
        startScale = transform.localScale;
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        t += Time.deltaTime;
        float n = Mathf.Clamp01(t / life);
        transform.localScale = startScale * (1f + n * grow);
        if (rend && rend.material.HasProperty("_Color"))
        {
            Color c = rend.material.color;
            c.a = 1f - n;
            rend.material.color = c;
        }
        if (t >= life) Destroy(gameObject);
    }
}
