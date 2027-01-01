using UnityEngine;

/// <summary>Animates a short-lived boss attack warning ring to make dodge timing readable in VR.</summary>
public class BossAttackTelegraph : MonoBehaviour
{
    LineRenderer line;
    Color tint;
    float duration = .8f;
    float elapsed;

    public void Initialize(LineRenderer renderer, Color color, float life)
    {
        line = renderer;
        tint = color;
        duration = Mathf.Max(.1f, life);
        elapsed = 0f;
    }

    void Update()
    {
        if (!line) { Destroy(this); return; }
        elapsed += Time.deltaTime;
        float pulse = .5f + .5f * Mathf.Sin(elapsed * 18f);
        float width = Mathf.Lerp(.045f, .12f, pulse);
        line.startWidth = width;
        line.endWidth = width;
        float alpha = Mathf.Lerp(.55f, 1f, pulse);
        Color c = new Color(tint.r, tint.g, tint.b, alpha);
        line.startColor = c;
        line.endColor = c;
    }
}
