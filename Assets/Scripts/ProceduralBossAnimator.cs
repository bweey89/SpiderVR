using UnityEngine;
using System.Collections.Generic;

/// <summary>Procedural secondary motion and readable attack/hit poses for the generated boss rigs.</summary>
public class ProceduralBossAnimator : MonoBehaviour
{
    public float idleAmplitude = .035f, idleSpeed = 1.7f, attackRate = 5f;
    public float attackPoseDegrees = 48f, hitShakeDegrees = 12f;
    Transform torso, head, leftArm, rightArm, leftLeg, rightLeg, glider, cape, vultureWingLeft, vultureWingRight, scorpionTail;
    Transform[] tentacles;
    Vector3 torsoBase, headBase;
    Quaternion leftBase, rightBase, leftLegBase, rightLegBase, torsoRotationBase;
    float attackUntil, hitUntil;
    int attackSide = 1;

    void Start()
    {
        torso = transform.Find("Torso"); head = transform.Find("Head");
        leftArm = transform.Find("LeftArm"); rightArm = transform.Find("RightArm");
        leftLeg = transform.Find("LeftLeg"); rightLeg = transform.Find("RightLeg");
        glider = transform.Find("GoblinGlider"); cape = transform.Find("Cape");
        vultureWingLeft = transform.Find("VultureWing_L"); vultureWingRight = transform.Find("VultureWing_R"); scorpionTail = transform.Find("ScorpionTailBase");
        if (torso) { torsoBase = torso.localPosition; torsoRotationBase = torso.localRotation; }
        if (head) headBase = head.localPosition;
        if (leftArm) leftBase = leftArm.localRotation;
        if (rightArm) rightBase = rightArm.localRotation;
        if (leftLeg) leftLegBase = leftLeg.localRotation;
        if (rightLeg) rightLegBase = rightLeg.localRotation;
        List<Transform> found = new List<Transform>();
        foreach (Transform t in GetComponentsInChildren<Transform>())
            if (t.name.StartsWith("TentacleSegment_")) found.Add(t);
        tentacles = found.ToArray();
    }

    void Update()
    {
        float t = Time.time;
        float wave = Mathf.Sin(t * idleSpeed);
        if (torso) { torso.localPosition = torsoBase + Vector3.up * wave * idleAmplitude; torso.localRotation = torsoRotationBase * Quaternion.Euler(0, Mathf.Sin(t * .7f) * 2f, Mathf.Sin(t * 1.1f) * 1.5f); }
        if (head) head.localPosition = headBase + Vector3.up * wave * idleAmplitude * .45f;
        if (leftArm) leftArm.localRotation = leftBase * Quaternion.Euler(wave * 4f, 0, wave * 7f);
        if (rightArm) rightArm.localRotation = rightBase * Quaternion.Euler(-wave * 4f, 0, -wave * 7f);
        float step = Mathf.Sin(t * 2.2f) * 2.5f;
        if (leftLeg) leftLeg.localRotation = leftLegBase * Quaternion.Euler(step, 0, 0);
        if (rightLeg) rightLeg.localRotation = rightLegBase * Quaternion.Euler(-step, 0, 0);
        if (glider) glider.localRotation = Quaternion.Euler(Mathf.Sin(t * 2f) * 5f, Mathf.Sin(t) * 3f, Mathf.Sin(t * 1.4f) * 3f);
        if (cape) cape.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.8f) * 8f, 0, Mathf.Sin(t * 1.3f) * 6f);
        if (vultureWingLeft) vultureWingLeft.localRotation = Quaternion.Euler(0, 0, 18f + Mathf.Sin(t * 3f) * 9f);
        if (vultureWingRight) vultureWingRight.localRotation = Quaternion.Euler(0, 0, -18f - Mathf.Sin(t * 3f) * 9f);
        if (scorpionTail) scorpionTail.localRotation = Quaternion.Euler(35f + Mathf.Sin(t * 2f) * 14f, Mathf.Sin(t * 1.4f) * 18f, 0);
        for (int i = 0; i < tentacles.Length; i++)
        {
            float phase = t * 1.8f + i * 1.25f;
            tentacles[i].localRotation = Quaternion.Euler(Mathf.Sin(phase) * 18f, Mathf.Cos(phase) * 20f, Mathf.Sin(phase * .8f) * 24f);
        }
        if (t < attackUntil)
        {
            float pulse = Mathf.Sin((attackUntil - t) * attackRate * 2f) * attackPoseDegrees;
            Transform arm = attackSide > 0 ? rightArm : leftArm;
            if (arm) arm.localRotation *= Quaternion.Euler(-Mathf.Abs(pulse), 0, attackSide * pulse * .45f);
            if (torso) torso.localRotation *= Quaternion.Euler(-Mathf.Abs(pulse) * .12f, 0, attackSide * pulse * .12f);
        }
        if (t < hitUntil && torso) torso.localRotation *= Quaternion.Euler(0, 0, Mathf.Sin(t * 75f) * hitShakeDegrees);
    }
    public void PlayAttack() { attackSide = Random.value > .5f ? 1 : -1; attackUntil = Time.time + .72f; }
    public void PlayHit() { hitUntil = Time.time + .25f; }
}
