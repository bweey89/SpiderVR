using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// Plays a short, skippable campaign epilogue and credits when the saved main story ends.
/// Uses an in-headset screen overlay so it works without extra scene assets.
/// </summary>
public class StoryEndingSequence : MonoBehaviour
{
    public StoryCampaignDirector campaign;
    public float creditsDuration = 42f;
    float startedAt = -1f;
    bool finished;
    float finishedAt = -1f;
    InputDevice leftController, rightController;
    bool leftWasPressed, rightWasPressed;

    void Awake()
    {
        if (!campaign) campaign = FindObjectOfType<StoryCampaignDirector>();
    }

    void OnEnable() { }

    void OnDisable()
    {
        if (campaign && campaign.onCampaignCompleted != null)
            campaign.onCampaignCompleted.RemoveListener(BeginEnding);
    }

    void Start()
    {
        if (!campaign) campaign = FindObjectOfType<StoryCampaignDirector>();
        // Subscribe after the campaign's Awake has created its UnityEvent instances.
        if (campaign && campaign.onCampaignCompleted != null)
            campaign.onCampaignCompleted.AddListener(BeginEnding);
        if (campaign && campaign.CampaignComplete) BeginEnding();
    }

    public void BeginEnding()
    {
        if (startedAt >= 0f) return;
        startedAt = Time.unscaledTime;
        finished = false;
    }

    void Update()
    {
        if (startedAt < 0f) return;
        if (finished)
        {
            if (Time.unscaledTime - finishedAt >= 6f) enabled = false;
            return;
        }
        if (Time.unscaledTime - startedAt >= creditsDuration) FinishCredits();
        if (!leftController.isValid) leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!rightController.isValid) rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        bool leftPressed = false, rightPressed = false;
        if (leftController.isValid) leftController.TryGetFeatureValue(CommonUsages.primaryButton, out leftPressed);
        if (rightController.isValid) rightController.TryGetFeatureValue(CommonUsages.primaryButton, out rightPressed);
        // Any controller's primary button skips the credits; no legacy keyboard input is used
        // because the Quest build intentionally enables the new Input System only.
        if ((leftPressed && !leftWasPressed) || (rightPressed && !rightWasPressed))
            FinishCredits();
        leftWasPressed = leftPressed;
        rightWasPressed = rightPressed;
    }

    void FinishCredits()
    {
        if (finished) return;
        finished = true;
        finishedAt = Time.unscaledTime;
    }

    void OnGUI()
    {
        if (startedAt < 0f) return;
        float elapsed = Time.unscaledTime - startedAt;
        float fade = Mathf.Clamp01(Mathf.Min(elapsed / 1.5f, (creditsDuration - elapsed) / 1.5f));
        Color previous = GUI.color;
        GUI.color = new Color(0.015f, 0.025f, 0.055f, finished ? .92f : .88f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = new Color(1f, 1f, 1f, finished ? 1f : Mathf.Clamp01(fade));
        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontSize = Mathf.Clamp(Screen.height / 19, 26, 54);
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = new Color(.35f, .82f, 1f);
        GUI.Label(new Rect(0, Screen.height * .13f, Screen.width, 70), "SPIDERVR", title);

        if (!finished && elapsed < 11f)
        {
            GUIStyle story = new GUIStyle(GUI.skin.label);
            story.alignment = TextAnchor.MiddleCenter;
            story.wordWrap = true;
            story.fontSize = Mathf.Clamp(Screen.height / 34, 18, 30);
            story.normal.textColor = Color.white;
            string[] lines = {
                "The last threat has fallen. The city can finally breathe.",
                "The people you protected will remember the nights you kept watch.",
                "But a hero is not measured by one final battle.",
                "Every rescue, every choice, every person brought home mattered.",
                "Your story as Spider-Man continues whenever someone needs help."
            };
            int index = Mathf.Clamp(Mathf.FloorToInt(elapsed / 2.1f), 0, lines.Length - 1);
            GUI.Label(new Rect(Screen.width * .12f, Screen.height * .42f, Screen.width * .76f, 110), lines[index], story);
        }
        else if (!finished)
        {
            GUIStyle credits = new GUIStyle(GUI.skin.label);
            credits.alignment = TextAnchor.MiddleCenter;
            credits.fontSize = Mathf.Clamp(Screen.height / 38, 17, 26);
            credits.normal.textColor = Color.white;
            float roll = (elapsed - 11f) / Mathf.Max(1f, creditsDuration - 11f);
            string[] names = {
                "A CITY THAT NEVER STOPS",
                "A HERO WHO NEVER GIVES UP",
                "",
                "SPIDERVR",
                "A fan-made virtual reality project",
                "",
                "THANK YOU FOR PLAYING",
                "",
                "Keep your neighborhood safe."
            };
            float lineHeight = 38f;
            float total = names.Length * lineHeight;
            for (int i = 0; i < names.Length; i++)
            {
                float y = Screen.height * .82f - roll * (Screen.height + total) + i * lineHeight;
                GUI.Label(new Rect(0, y, Screen.width, lineHeight), names[i], credits);
            }
        }
        else
        {
            GUIStyle done = new GUIStyle(GUI.skin.label);
            done.alignment = TextAnchor.MiddleCenter;
            done.fontSize = Mathf.Clamp(Screen.height / 24, 22, 42);
            done.fontStyle = FontStyle.Bold;
            done.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height * .4f, Screen.width, 60), "THE END — THANK YOU, SPIDER-MAN", done);
            GUI.Label(new Rect(0, Screen.height * .53f, Screen.width, 44), "Your campaign progress is saved. Optional villain investigations remain open.", done);
        }
        GUI.color = previous;
    }
}
