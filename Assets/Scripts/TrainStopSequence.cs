using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Trigger-mashing train rescue sequence. Attach to the XR player; it activates only
/// when the campaign reaches the train mission. Either controller trigger counts.
/// </summary>
public class TrainStopSequence : MonoBehaviour
{
    public int pressesRequired = 45;
    public float trainStartDistance = 34f;
    public float trainSpeed = 5.5f;
    public float interactionDistance = 15f;
    StoryCampaignDirector campaign;
    InputDevice left, right;
    Transform trainRoot;
    Transform leftHand, rightHand;
    LineRenderer leftWeb, rightWeb;
    float leftWebUntil, rightWebUntil;
    int presses;
    bool leftWas, rightWas, active, completed, wasTrainMission;
    float trainDistance;
    Vector3 trainStartPosition, trainDirection;
    float finishMessageUntil;
    string status = " ";

    void Awake()
    {
        campaign = FindObjectOfType<StoryCampaignDirector>();
        var driver = GetComponent<Quest2NativeXRDriver>();
        if (driver) { leftHand = driver.leftHand; rightHand = driver.rightHand; }
        RefreshDevices();
    }

    void RefreshDevices()
    {
        left = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        if (!left.isValid || !right.isValid) RefreshDevices();
        if (!campaign) campaign = FindObjectOfType<StoryCampaignDirector>();
        bool trainMission = campaign && campaign.MissionActive && campaign.CurrentMission != null &&
            campaign.CurrentMission.id == "epilogue_14_train";
        if (!trainMission)
        {
            if (active) CleanupTrain();
            wasTrainMission = false;
            completed = false;
            return;
        }
        if (!wasTrainMission)
        {
            completed = false;
            presses = 0;
            wasTrainMission = true;
        }
        if (completed) return;
        if (!active) BeginTrain();

        bool l=false, r=false;
        if (left.isValid) left.TryGetFeatureValue(CommonUsages.triggerButton, out l);
        if (right.isValid) right.TryGetFeatureValue(CommonUsages.triggerButton, out r);
        bool inRange = Vector3.Distance(transform.position, trainRoot.position) <= interactionDistance;
        if (inRange)
        {
            if (l && !leftWas) RegisterPress(true);
            if (r && !rightWas) RegisterPress(false);
        }
        leftWas=l; rightWas=r;

        trainDistance -= trainSpeed * Time.deltaTime * (1f - Mathf.Clamp01((float)presses / pressesRequired) * .92f);
        trainDistance = Mathf.Max(3.1f, trainDistance);
        // Keep the train on a fixed world-space track instead of making it follow the player's head.
        trainRoot.position = trainStartPosition + trainDirection * (trainStartDistance - trainDistance);
        trainRoot.rotation = Quaternion.LookRotation(-trainDirection, Vector3.up);
        if (trainDistance <= 3.1f && presses < pressesRequired)
        {
            status = "The train is too close! Keep pulling the triggers!";
            trainDistance = 3.1f;
        }
        UpdateWebLine(leftWeb, leftHand, true);
        UpdateWebLine(rightWeb, rightHand, false);
        if (presses >= pressesRequired) FinishTrain();
    }

    void BeginTrain()
    {
        active=true; presses=0; trainDistance=trainStartDistance;
        leftWas=rightWas=false;
        trainDirection = -transform.forward;
        trainDirection.y = 0f;
        if (trainDirection.sqrMagnitude < .01f) trainDirection = Vector3.back;
        trainDirection.Normalize();
        trainStartPosition = transform.position - trainDirection * trainStartDistance + Vector3.down * 1.2f;
        trainRoot = new GameObject("SpiderVR_RescueTrain").transform;
        trainRoot.position = trainStartPosition;
        trainRoot.rotation = Quaternion.LookRotation(-trainDirection, Vector3.up);
        BuildTrain(trainRoot);
        leftWeb = CreateWebLine("LeftTrainWeb");
        rightWeb = CreateWebLine("RightTrainWeb");
        status = "A runaway train! SPAM LEFT OR RIGHT TRIGGER!";
    }

    void RegisterPress(bool fromLeft)
    {
        presses = Mathf.Min(presses + 1, pressesRequired);
        if (fromLeft) leftWebUntil = Time.time + .32f;
        else rightWebUntil = Time.time + .32f;
        status = "PULL! " + presses + " / " + pressesRequired;
        if (presses % 5 == 0)
        {
            InputDevice source = fromLeft ? left : right;
            if (source.isValid) source.SendHapticImpulse(0u, .65f, .12f);
        }
    }

    LineRenderer CreateWebLine(string objectName)
    {
        GameObject go = new GameObject(objectName);
        go.transform.SetParent(transform, false);
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.startWidth = .045f;
        line.endWidth = .018f;
        Shader shader = Shader.Find("Sprites/Default");
        if (!shader) shader = Shader.Find("Unlit/Color");
        line.material = new Material(shader);
        line.startColor = Color.white;
        line.endColor = new Color(.75f, .9f, 1f, .85f);
        line.enabled = false;
        return line;
    }

    void UpdateWebLine(LineRenderer line, Transform hand, bool isLeft)
    {
        if (!line) return;
        float until = isLeft ? leftWebUntil : rightWebUntil;
        bool visible = active && Time.time < until && trainRoot;
        line.enabled = visible;
        if (!visible) return;
        Vector3 origin = hand ? hand.position : transform.position + (isLeft ? -transform.right : transform.right) * .28f + Vector3.up * 1.35f;
        Vector3 anchor = trainRoot.TransformPoint(0f, 1.55f, -4.58f);
        line.SetPosition(0, origin);
        line.SetPosition(1, anchor);
        float pulse = .5f + .5f * Mathf.Sin(Time.time * 28f);
        line.startWidth = Mathf.Lerp(.025f, .065f, pulse);
        line.endWidth = line.startWidth * .55f;
    }

    void FinishTrain()
    {
        completed=true;
        finishMessageUntil = Time.unscaledTime + 5f;
        status="TRAIN STOPPED! Everyone is safe.";
        if (campaign) campaign.CompleteCurrentMission();
        if (trainRoot) trainRoot.localScale *= .98f;
    }

    void BuildTrain(Transform root)
    {
        MakePart(root, "TrainBody", new Vector3(0,1.35f,0), new Vector3(4.2f,2.5f,9f), new Color(.72f,.08f,.08f));
        MakePart(root, "FrontWindow", new Vector3(0,2.05f,-4.53f), new Vector3(2.8f,.85f,.08f), new Color(.08f,.16f,.22f));
        MakePart(root, "LowerFront", new Vector3(0,.65f,-4.58f), new Vector3(2.5f,.35f,.08f), new Color(.18f,.18f,.18f));
        for(int side=-1;side<=1;side+=2)
        for(int i=0;i<4;i++)
            MakePart(root,"SideWindow",new Vector3(side*2.12f,1.9f,-3f+i*2f),new Vector3(.06f,.85f,1.25f),new Color(.06f,.18f,.24f));
        MakePart(root,"Roof",new Vector3(0,2.65f,0),new Vector3(3.9f,.18f,8.7f),new Color(.25f,.25f,.27f));
    }

    void MakePart(Transform parent,string part,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name=part; go.transform.SetParent(parent,false);
        go.transform.localPosition=pos; go.transform.localScale=scale;
        var renderer=go.GetComponent<Renderer>();
        renderer.material=new Material(Shader.Find("Standard")); renderer.material.color=color;
        var collider=go.GetComponent<Collider>(); if(collider) Destroy(collider);
    }

    void CleanupTrain()
    {
        if(trainRoot) Destroy(trainRoot.gameObject);
        if(leftWeb) Destroy(leftWeb.gameObject);
        if(rightWeb) Destroy(rightWeb.gameObject);
        leftWeb=null; rightWeb=null; trainRoot=null; active=false;
    }

    void OnGUI()
    {
        if (Time.unscaledTime < finishMessageUntil)
        {
            GUIStyle success = new GUIStyle(GUI.skin.box);
            success.fontSize = 26;
            success.fontStyle = FontStyle.Bold;
            success.alignment = TextAnchor.MiddleCenter;
            success.normal.textColor = new Color(.35f, 1f, .55f);
            GUI.Box(new Rect(Screen.width * .5f - 240f, Screen.height - 170f, 480f, 110f),
                "TRAIN STOPPED!\nEveryone is safe. Mission complete!", success);
            return;
        }
        if(!active || completed) return;
        GUIStyle style=new GUIStyle(GUI.skin.box);
        style.fontSize=24; style.alignment=TextAnchor.MiddleCenter;
        style.normal.textColor=Color.white;
        GUI.Box(new Rect(20,Screen.height-150,430,115),
            "RUNAWAY TRAIN\nSPAM EITHER TRIGGER!\n"+presses+" / "+pressesRequired,style);
    }
}
