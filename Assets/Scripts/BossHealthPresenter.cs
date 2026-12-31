using UnityEngine;
using UnityEngine.UI;

/// <summary>Optional world/canvas UI binding for boss health, phase and name.</summary>
public class BossHealthPresenter : MonoBehaviour
{
    public BossCombatant boss;
    public Image fill;
    public Text bossNameLabel, phaseLabel;
    void Update()
    {
        if (!boss) return;
        if (fill) fill.fillAmount = boss.Health01;
        if (bossNameLabel) bossNameLabel.text = boss.bossType.ToString();
        if (phaseLabel) phaseLabel.text = "PHASE " + boss.Phase;
        if (boss.Defeated) gameObject.SetActive(false);
    }
}
