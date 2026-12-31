using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Simple menu flow. Assign panels and buttons in the Inspector.
/// UI button OnClick events can call Play, OpenSuits, OpenOptions or Quit.
/// </summary>
public class GameMenuController : MonoBehaviour
{
    public GameObject mainPanel;
    public GameObject suitPanel;
    public GameObject optionsPanel;
    public string gameplaySceneName = "CityPrototype";

    void Start() { Show(mainPanel); }

    public void Play()
    {
        if (!string.IsNullOrWhiteSpace(gameplaySceneName))
            SceneManager.LoadScene(gameplaySceneName);
    }

    public void OpenSuits() => Show(suitPanel);
    public void OpenOptions() => Show(optionsPanel);
    public void BackToMain() => Show(mainPanel);
    public void Quit() => Application.Quit();

    void Show(GameObject target)
    {
        if (mainPanel != null) mainPanel.SetActive(target == mainPanel);
        if (suitPanel != null) suitPanel.SetActive(target == suitPanel);
        if (optionsPanel != null) optionsPanel.SetActive(target == optionsPanel);
    }
}
