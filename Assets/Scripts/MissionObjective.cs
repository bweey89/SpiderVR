using UnityEngine;
using UnityEngine.Events;

public class MissionObjective : MonoBehaviour
{
    public string objectiveId;
    public int requiredCount = 1;
    public int currentCount;
    public UnityEvent onProgress;
    public UnityEvent onCompleted;
    bool complete;

    public void AddProgress(int amount = 1)
    {
        if (complete) return;
        currentCount = Mathf.Clamp(currentCount + amount, 0, requiredCount);
        onProgress?.Invoke();
        if (currentCount >= requiredCount)
        {
            complete = true;
            onCompleted?.Invoke();
        }
    }

    public void ResetObjective()
    {
        currentCount = 0;
        complete = false;
    }
}
