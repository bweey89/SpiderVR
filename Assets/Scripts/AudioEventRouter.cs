using UnityEngine;

/// <summary>Centralized audio hooks for web shots, swings, combat, UI and story cues.</summary>
public class AudioEventRouter : MonoBehaviour
{
    public AudioSource oneShotSource;
    public AudioSource ambienceSource;
    public AudioClip webShot, webAttach, webRelease, swingLoop, punchHit, bossWarning, missionComplete, suitUnlock;

    public void PlayWebShot() => Play(webShot);
    public void PlayWebAttach() => Play(webAttach);
    public void PlayWebRelease() => Play(webRelease);
    public void PlayPunchHit() => Play(punchHit);
    public void PlayBossWarning() => Play(bossWarning);
    public void PlayMissionComplete() => Play(missionComplete);
    public void PlaySuitUnlock() => Play(suitUnlock);

    void Play(AudioClip clip)
    {
        if (clip != null && oneShotSource != null) oneShotSource.PlayOneShot(clip);
    }

    public void StartSwingLoop()
    {
        if (swingLoop != null && ambienceSource != null && !ambienceSource.isPlaying)
        {
            ambienceSource.clip = swingLoop;
            ambienceSource.loop = true;
            ambienceSource.Play();
        }
    }

    public void StopSwingLoop()
    {
        if (ambienceSource != null) ambienceSource.Stop();
    }
}
