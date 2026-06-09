using UnityEngine;

/// <summary>
/// Menerapkan efek sensor ke mecha:
///  - Shadow Rage (ruangan gelap): gerak lebih cepat + damage pukulan berlipat
///  - Health drain (ruangan terang): HP berkurang pelan
/// Bekerja dengan mengubah field publik yang SUDAH ADA di script kamu, jadi
/// MechaController / MechaMovement / MechaHandController TIDAK perlu diedit.
/// Letakkan script ini di root GameObject mecha.
/// </summary>
public class MechaSensorEffects : MonoBehaviour
{
    [Header("Referensi Komponen Mecha (auto-cari kalau dikosongkan)")]
    public MechaController    mechaController;
    public MechaMovement      mechaMovement;
    public MechaHandController handController;   // boleh null kalau kamu pakai sistem pukulan lain

    [Header("Shadow Rage — pengali saat ruangan GELAP")]
    public float rageSpeedMultiplier  = 1.8f;
    public float rageDamageMultiplier = 2f;

    [Header("Health Drain — saat ruangan TERANG")]
    [Tooltip("HP mecha berkurang sebanyak ini per detik selama ruangan terang")]
    public float brightDrainPerSecond = 15f;

    [Header("Efek Visual (opsional)")]
    public ParticleSystem shadowParticles;   // partikel gelap saat Shadow Rage, boleh dikosongkan

    // nilai dasar yang disimpan saat Start
    private float baseMoveSpeed;
    private float baseCtrlPunchDamage;
    private float baseHandPunchDamage;
    private bool  hasMovement, hasCtrl, hasHand;

    private bool rageApplied = false;

    void Start()
    {
        if (mechaController == null) mechaController = GetComponentInChildren<MechaController>();
        if (mechaMovement   == null) mechaMovement   = GetComponentInChildren<MechaMovement>();
        if (handController  == null) handController  = GetComponentInChildren<MechaHandController>();

        hasCtrl     = mechaController != null;
        hasMovement = mechaMovement   != null;
        hasHand     = handController  != null;

        if (hasMovement) baseMoveSpeed       = mechaMovement.moveSpeed;
        if (hasCtrl)     baseCtrlPunchDamage = mechaController.punchDamage;
        if (hasHand)     baseHandPunchDamage = handController.punchDamage;
    }

    void Update()
    {
        if (SensorManager.Instance == null) return;
        var sm = SensorManager.Instance;

        // ---- Shadow Rage on/off ----
        if (sm.ShadowRageActive && !rageApplied)      EnableRage();
        else if (!sm.ShadowRageActive && rageApplied) DisableRage();

        // ---- Health drain saat ruangan terang ----
        if (sm.RoomTooBright && hasCtrl)
            mechaController.TakeDamage(brightDrainPerSecond * Time.deltaTime);
    }

    void EnableRage()
    {
        rageApplied = true;
        if (hasMovement) mechaMovement.moveSpeed     = baseMoveSpeed       * rageSpeedMultiplier;
        if (hasCtrl)     mechaController.punchDamage = baseCtrlPunchDamage * rageDamageMultiplier;
        if (hasHand)     handController.punchDamage  = baseHandPunchDamage * rageDamageMultiplier;
        if (shadowParticles != null) shadowParticles.Play();
        Debug.Log("[SHADOW RAGE] AKTIF — mecha mengamuk!");
    }

    void DisableRage()
    {
        rageApplied = false;
        if (hasMovement) mechaMovement.moveSpeed     = baseMoveSpeed;
        if (hasCtrl)     mechaController.punchDamage = baseCtrlPunchDamage;
        if (hasHand)     handController.punchDamage  = baseHandPunchDamage;
        if (shadowParticles != null) shadowParticles.Stop();
        Debug.Log("[SHADOW RAGE] nonaktif");
    }
}
