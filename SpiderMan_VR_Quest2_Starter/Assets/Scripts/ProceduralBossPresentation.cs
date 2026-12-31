using UnityEngine;
using UnityEngine.Events;

/// <summary>Connects boss phase/telegraph/damage/defeat events to readable prototype presentation.</summary>
public class ProceduralBossPresentation : MonoBehaviour
{
    public BossCombatant boss;
    public Transform player;
    public UnityEvent<string> onSubtitle;
    public AudioSource audioSource;
    public bool synthesizePlaceholderAudio = true;
    float lastSubtitle;
    void Awake()
    {
        if (!boss) boss = GetComponent<BossCombatant>();
        if(onSubtitle==null)onSubtitle=new UnityEvent<string>();
        if (!audioSource) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = .75f; audioSource.playOnAwake = false;
        if (boss) { boss.onTelegraph.AddListener(Telegraph); boss.onPhaseChanged.AddListener(PhaseChanged); boss.onDamaged.AddListener(Damaged); boss.onDefeated.AddListener(Defeated); }
    }
    void OnDestroy() { if (boss) { boss.onTelegraph.RemoveListener(Telegraph); boss.onPhaseChanged.RemoveListener(PhaseChanged); boss.onDamaged.RemoveListener(Damaged); boss.onDefeated.RemoveListener(Defeated); } }
    public void PlayIntroduction()
    {
        string line = boss ? boss.bossType + ": You picked the wrong day to show up, Spider-Man." : "A threat approaches.";
        onSubtitle?.Invoke(line); PlayTone(180f, .32f);
    }
    void Telegraph() { if (Time.time-lastSubtitle > 1.2f) { onSubtitle?.Invoke((boss ? boss.bossType.ToString() : "Enemy") + " is preparing an attack!"); lastSubtitle = Time.time; } ProceduralCombatVFX.Burst(transform.position + Vector3.up*1.5f, Color.yellow, 1.4f); PlayTone(520f,.12f); }
    void PhaseChanged() { onSubtitle?.Invoke("The fight is escalating!"); ProceduralCombatVFX.Burst(transform.position+Vector3.up, BossColor(), 2f); PlayTone(260f,.28f); }
    void Damaged() { ProceduralCombatVFX.Burst(transform.position+Vector3.up, BossColor(), .8f); }
    void Defeated() { onSubtitle?.Invoke((boss ? boss.bossType.ToString() : "Boss") + " defeated!"); ProceduralCombatVFX.Burst(transform.position+Vector3.up, Color.white, 2.5f); PlayTone(90f,.6f); }
    Color BossColor() { if (!boss) return Color.white; switch (boss.bossType) { case SpiderBossType.Electro:return Color.cyan; case SpiderBossType.Venom:return new Color(.3f,1f,.4f); case SpiderBossType.Mysterio:return new Color(.3f,1f,.7f); case SpiderBossType.GreenGoblin:return new Color(.4f,1f,.25f); case SpiderBossType.DoctorOctopus:return new Color(1f,.5f,.12f); case SpiderBossType.Vulture:return new Color(.75f,.72f,.48f); case SpiderBossType.Scorpion:return new Color(.85f,.55f,.12f); case SpiderBossType.Kingpin:return new Color(.65f,.12f,.18f); default:return Color.gray; } }
    void PlayTone(float frequency, float duration)
    {
        if (!synthesizePlaceholderAudio || !audioSource) return;
        int rate=22050, count=Mathf.CeilToInt(rate*duration); float[] samples=new float[count];
        for(int i=0;i<count;i++) { float envelope=1f-(float)i/count; samples[i]=Mathf.Sin(2*Mathf.PI*frequency*i/rate)*envelope*.12f; }
        AudioClip clip=AudioClip.Create("GeneratedPrototypeTone",count,1,rate,false); clip.SetData(samples,0); audioSource.PlayOneShot(clip); Destroy(clip,duration+0.1f);
    }
}
