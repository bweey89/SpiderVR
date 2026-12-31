using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Walk-up Boss Arena gate. Right controller Y near the beacon loads the target scene.</summary>
public class BossArenaPortal : MonoBehaviour
{
    public Transform player;
    public float interactionRange = 4f;
    public string targetScene = "BossArena";
    public bool isExit;

    public bool CanEnter => player && Vector3.Distance(player.position, transform.position) <= interactionRange;

    public void Enter()
    {
        if (!CanEnter) return;
        SceneManager.LoadScene(string.IsNullOrEmpty(targetScene) ? "BossArena" : targetScene);
    }
}
