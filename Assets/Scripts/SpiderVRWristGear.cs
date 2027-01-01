using UnityEngine;

public class SpiderVRWristGear : MonoBehaviour
{
    public Transform leftAnchor, rightAnchor;
    Material shell, emitter;

    void Start()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        shell = new Material(shader);
        shell.color = new Color(.055f,.07f,.1f);
        emitter = new Material(shader);
        emitter.color = new Color(.72f,.82f,.92f);
        if (emitter.HasProperty("_EmissionColor"))
        {
            emitter.EnableKeyword("_EMISSION");
            emitter.SetColor("_EmissionColor", new Color(.12f,.45f,.8f));
        }
        Build(leftAnchor, "Left");
        Build(rightAnchor, "Right");
    }

    void Build(Transform anchor, string side)
    {
        if (!anchor) return;
        Transform gear = new GameObject(side+"WebShooter").transform;
        gear.SetParent(anchor, false);
        gear.localPosition = new Vector3(0, -.045f, .035f);
        Part(gear, "WristHousing", PrimitiveType.Cube, Vector3.zero, new Vector3(.17f,.09f,.2f), shell);
        Part(gear, "TopPlate", PrimitiveType.Cube, new Vector3(0,.052f,.015f), new Vector3(.13f,.025f,.13f), emitter);
        Part(gear, "WebNozzle", PrimitiveType.Cylinder, new Vector3(0,0,.14f), new Vector3(.045f,.075f,.045f), emitter).transform.localRotation = Quaternion.Euler(90,0,0);
        Part(gear, "Trigger", PrimitiveType.Cube, new Vector3(0,-.055f,-.035f), new Vector3(.055f,.025f,.08f), emitter);
    }

    GameObject Part(Transform parent, string name, PrimitiveType type, Vector3 p, Vector3 s, Material m)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name; go.transform.SetParent(parent,false);
        go.transform.localPosition = p; go.transform.localScale = s;
        go.GetComponent<Renderer>().sharedMaterial = m;
        Collider c = go.GetComponent<Collider>(); if (c) Destroy(c);
        return go;
    }
}
