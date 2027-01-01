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
    int presses;
    bool leftWas, rightWas, active, completed, wasTrainMission;
    float trainDistance;
    Vector3 trainStartPosition, trainDirection;
    float finishMessageUntil;
    string status = " ";

    void Awake()
    {
        campaign = FindObjectOfType<StoryCampaignDirector>();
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
            if (l && !leftWas) RegisterPress();
            if (r && !rightWas) RegisterPress();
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
        status = "A runaway train! SPAM LEFT OR RIGHT TRIGGER!";
    }

    void RegisterPress()
    {
        presses = Mathf.Min(presses + 1, pressesRequired);
        status = "PULL! " + presses + " / " + pressesRequired;
        if (presses % 5 == 0)
        {
            Handheld.Vibrate();
            var driver=GetComponent<Quest2NativeXRDriver>();
            if (driver) driver.SendMessage("TrainStopHaptic", SendMessageOptions.DontRequireReceiver);
        }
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
        trainRoot=null; active=false;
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
