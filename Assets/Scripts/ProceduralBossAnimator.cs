using UnityEngine;
using System.Collections.Generic;

/// <summary>Procedural secondary motion and readable attack/hit poses for the generated boss rigs.</summary>
public class ProceduralBossAnimator : MonoBehaviour
{
    public float idleAmplitude = .035f, idleSpeed = 1.7f, attackRate = 5f;
    public float attackPoseDegrees = 48f, hitShakeDegrees = 12f;
    Transform torso, head, leftArm, rightArm, leftLeg, rightLeg, glider, cape, vultureWingLeft, vultureWingRight, scorpionTail;
    Transform[] tentacles;
    Transform[] signatureDetails;
    Vector3[] signatureDetailPositions;
    Quaternion[] signatureDetailRotations;
    Vector3 torsoBase, headBase;
    Quaternion leftBase, rightBase, leftLegBase, rightLegBase, torsoRotationBase, headRotationBase;
    float attackStartedAt = -10f, attackDuration = .85f, hitStartedAt = -10f, hitDuration = .28f;
    int attackSide = 1;

    void Start()
    {
        torso = transform.Find("Torso"); head = transform.Find("Head");
        leftArm = transform.Find("LeftArm"); rightArm = transform.Find("RightArm");
        leftLeg = transform.Find("LeftLeg"); rightLeg = transform.Find("RightLeg");
        glider = transform.Find("GoblinGlider"); cape = transform.Find("Cape");
        vultureWingLeft = transform.Find("VultureWing_L"); vultureWingRight = transform.Find("VultureWing_R"); scorpionTail = transform.Find("ScorpionTailBase");
        if (torso) { torsoBase = torso.localPosition; torsoRotationBase = torso.localRotation; }
        if (head) { headBase = head.localPosition; headRotationBase = head.localRotation; }
        if (leftArm) leftBase = leftArm.localRotation;
        if (rightArm) rightBase = rightArm.localRotation;
        if (leftLeg) leftLegBase = leftLeg.localRotation;
        if (rightLeg) rightLegBase = rightLeg.localRotation;
        List<Transform> found = new List<Transform>();
        foreach (Transform t in GetComponentsInChildren<Transform>())
            if (t.name.StartsWith("TentacleSegment_")) found.Add(t);
        tentacles = found.ToArray();

        // Cache signature silhouette pieces so gear animates with the boss.
        List<Transform> details = new List<Transform>();
        foreach (Transform t in GetComponentsInChildren<Transform>())
        {
            if (t == transform) continue;
            if (t.name.StartsWith("VultureFeather_") || t.name.StartsWith("ScorpionTailArmor_") ||
                t.name.StartsWith("ArcNode_") || t.name.StartsWith("GliderThruster_") ||
                t.name.StartsWith("OckShoulderArmor_") || t.name.StartsWith("MysterioCollarStud_"))
                details.Add(t);
        }
        signatureDetails = details.ToArray();
        signatureDetailPositions = new Vector3[signatureDetails.Length];
        signatureDetailRotations = new Quaternion[signatureDetails.Length];
        for (int i = 0; i < signatureDetails.Length; i++)
        {
            signatureDetailPositions[i] = signatureDetails[i].localPosition;
            signatureDetailRotations[i] = signatureDetails[i].localRotation;
        }
    }

    void Update()
    {
        float t = Time.time;
        float wave = Mathf.Sin(t * idleSpeed);
        if (torso) { torso.localPosition = torsoBase + Vector3.up * wave * idleAmplitude; torso.localRotation = torsoRotationBase * Quaternion.Euler(0, Mathf.Sin(t * .7f) * 2f, Mathf.Sin(t * 1.1f) * 1.5f); }
        if (head) { head.localPosition = headBase + Vector3.up * wave * idleAmplitude * .45f; head.localRotation = headRotationBase * Quaternion.Euler(Mathf.Sin(t * .63f) * 2.2f, Mathf.Sin(t * .42f) * 3.5f, Mathf.Sin(t * .9f) * 1.2f); }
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
        for (int i = 0; i < signatureDetails.Length; i++)
        {
            Transform detail = signatureDetails[i];
            if (!detail) continue;
            float phase = t * 2.1f + i * .83f;
            detail.localPosition = signatureDetailPositions[i] + Vector3.up * Mathf.Sin(phase) * .025f;
            if (detail.name.StartsWith("ArcNode_"))
                detail.localScale = Vector3.one * (.12f + (Mathf.Sin(phase * 2f) + 1f) * .035f);
            else if (detail.name.StartsWith("VultureFeather_"))
                detail.localRotation = signatureDetailRotations[i] * Quaternion.Euler(0, Mathf.Sin(phase) * 5f, Mathf.Sin(phase) * 3f);
            else if (detail.name.StartsWith("ScorpionTailArmor_"))
                detail.localRotation = signatureDetailRotations[i] * Quaternion.Euler(Mathf.Sin(phase) * 7f, 0, Mathf.Cos(phase) * 5f);
            else
                detail.localRotation = signatureDetailRotations[i] * Quaternion.Euler(0, Mathf.Sin(phase) * 4f, 0);
        }
        // A readable three-part strike: lean back, snap forward, then recover.
        float attackProgress = Mathf.Clamp01((t - attackStartedAt) / Mathf.Max(.05f, attackDuration));
        if (attackProgress < 1f)
        {
            float anticipation = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(attackProgress / .28f));
            float strike = Mathf.Sin(Mathf.Clamp01((attackProgress - .28f) / .34f) * Mathf.PI);
            float recovery = 1f - Mathf.SmoothStep(.62f, 1f, attackProgress);
            float pose = anticipation * (1f - Mathf.Clamp01((attackProgress - .28f) / .34f)) + strike * 1.15f;
            Transform arm = attackSide > 0 ? rightArm : leftArm;
            if (arm) arm.localRotation *= Quaternion.Euler(-pose * attackPoseDegrees, 0f, attackSide * pose * 17f);
            if (torso) torso.localRotation *= Quaternion.Euler(-strike * 9f + recovery * anticipation * 3f, attackSide * strike * 5f, attackSide * (anticipation * 7f - strike * 10f));
            if (head) head.localRotation *= Quaternion.Euler(strike * 4f, -attackSide * strike * 5f, 0f);
        }
        // Brief directional recoil with a damped follow-through when struck.
        float hitProgress = Mathf.Clamp01((t - hitStartedAt) / Mathf.Max(.05f, hitDuration));
        if (hitProgress < 1f)
        {
            float recoil = Mathf.Sin(hitProgress * Mathf.PI) * (1f - hitProgress * .35f);
            if (torso) torso.localRotation *= Quaternion.Euler(-recoil * hitShakeDegrees * .35f, 0f, Mathf.Sin(hitProgress * Mathf.PI * 2f) * hitShakeDegrees * .65f);
            if (head) head.localRotation *= Quaternion.Euler(recoil * 5f, 0f, -Mathf.Sin(hitProgress * Mathf.PI * 2f) * 3f);
        }
    }
    public void PlayAttack() { attackSide = Random.value > .5f ? 1 : -1; attackStartedAt = Time.time; attackDuration = .85f; }
    public void PlayAttack(float duration) { attackSide = Random.value > .5f ? 1 : -1; attackStartedAt = Time.time; attackDuration = Mathf.Max(.2f, duration); }
    public void PlayHit() { hitStartedAt = Time.time; hitDuration = .28f; }
}
