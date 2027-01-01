using UnityEngine;
using System.Collections.Generic;

public class BossSignatureMotion : MonoBehaviour
{
    Transform[] movingParts;
    Quaternion[] baseRotations;
    Vector3[] baseScales;
    string[] partNames;
    bool cached;

    void Start() { CacheParts(); }

    void CacheParts()
    {
        List<Transform> found = new List<Transform>();
        foreach(Transform t in GetComponentsInChildren<Transform>(true))
        {
            string n = t.name;
            if (n.Contains("TentacleSegment_") || n.Contains("ScorpionTail") ||
                n.Contains("VultureWing") || n.Contains("VultureFeather") ||
                n.Contains("GoblinGlider") || n.Contains("ArcNode_") ||
                n.Contains("MistEmitter_") || n.Contains("HydroWave_"))
                found.Add(t);
        }
        movingParts = found.ToArray();
        baseRotations = new Quaternion[movingParts.Length];
        baseScales = new Vector3[movingParts.Length];
        partNames = new string[movingParts.Length];
        for(int i=0;i<movingParts.Length;i++)
        {
            baseRotations[i] = movingParts[i].localRotation;
            baseScales[i] = movingParts[i].localScale;
            partNames[i] = movingParts[i].name;
        }
        cached = movingParts.Length > 0;
    }

    void Update()
    {
        // BossVisualBuilder creates its primitive attachments during Start; cache once on
        // the first frame if Unity happened to invoke this component's Start first.
        if (!cached) CacheParts();
        float time = Time.time;
        for(int i=0;i<movingParts.Length;i++)
        {
            Transform t = movingParts[i];
            if (!t) continue;
            float phase = time*1.7f + i*.83f;
            float amount = partNames[i].Contains("Tentacle") ? 9f :
                           partNames[i].Contains("ScorpionTail") ? 7f :
                           partNames[i].Contains("Vulture") || partNames[i].Contains("Glider") ? 5f : 3f;
            t.localRotation = baseRotations[i] * Quaternion.Euler(Mathf.Sin(phase)*amount, 0f, Mathf.Cos(phase*.8f)*amount);
            if (partNames[i].Contains("ArcNode") || partNames[i].Contains("MistEmitter") || partNames[i].Contains("HydroWave"))
            {
                float pulse = 1f + Mathf.Sin(time*3f+i)*.09f;
                t.localScale = baseScales[i]*pulse;
            }
        }
    }
}
