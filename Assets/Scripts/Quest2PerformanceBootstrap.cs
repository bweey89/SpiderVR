using UnityEngine;

/// <summary>Conservative runtime defaults for mobile VR. Profile on-device before release.</summary>
public class Quest2PerformanceBootstrap : MonoBehaviour
{
    public int targetFrameRate = 72;
    public bool disableVSync = true;
    public float fixedDelta = .02f;
    void Awake()
    {
        Application.targetFrameRate = targetFrameRate;
        if (disableVSync) QualitySettings.vSyncCount = 0;
        Time.fixedDeltaTime = fixedDelta;
        QualitySettings.antiAliasing = 2;
        QualitySettings.shadowDistance = 35f;
        QualitySettings.pixelLightCount = 1;
    }
}
