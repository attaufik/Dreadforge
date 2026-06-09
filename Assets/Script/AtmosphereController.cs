using UnityEngine;

/// <summary>
/// Mengubah SUASANA scene secara real-time berdasarkan sensor:
///   - Shadow Rage (LDR gelap) → kabut gelap pekat, cahaya redup, mencekam
///   - Panas (DHT > 28°C)      → kabut kemerahan/oranye
///   - Dingin (DHT <= 24°C)    → kabut kebiruan dingin
///   - Netral                  → kabut abu-abu normal
/// Letakkan di GameObject mana saja di scene (boleh nempel di SensorManager juga).
/// Semua transisi halus (lerp), jadi perubahannya nggak kaget.
///
/// CATATAN: di Quest/VR, kabut terlalu pekat bisa bikin pusing & nutupin gameplay.
/// Angka density sengaja aku buat modest — tinggal disetel kalau mau lebih dramatis.
/// </summary>
public class AtmosphereController : MonoBehaviour
{
    [Header("Directional Light / matahari (opsional, drag dari scene)")]
    public Light sunLight;

    [Header("Warna kabut per kondisi")]
    public Color normalFog = new Color(0.50f, 0.50f, 0.55f);
    public Color hotFog    = new Color(0.55f, 0.28f, 0.15f);  // panas → oranye-merah
    public Color coldFog   = new Color(0.30f, 0.45f, 0.65f);  // dingin → biru
    public Color rageFog   = new Color(0.12f, 0.04f, 0.10f);  // Shadow Rage → gelap pekat

    [Header("Kepekatan kabut")]
    public float normalFogDensity = 0.004f;
    public float rageFogDensity   = 0.012f;

    [Header("Cahaya saat Shadow Rage")]
    [Range(0f, 1f)] public float rageSunMultiplier = 0.3f;   // matahari diredupkan

    [Header("Kecepatan transisi (makin besar makin cepat)")]
    public float transitionSpeed = 2f;

    private float baseSunIntensity = 1f;

    void Start()
    {
        RenderSettings.fog     = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        if (sunLight != null) baseSunIntensity = sunLight.intensity;
    }

    void Update()
    {
        if (SensorManager.Instance == null) return;
        var sm = SensorManager.Instance;

        Color targetFog;
        float targetDensity = normalFogDensity;
        float targetSun     = baseSunIntensity;

        if (sm.ShadowRageActive)
        {
            targetFog     = rageFog;
            targetDensity = rageFogDensity;
            targetSun     = baseSunIntensity * rageSunMultiplier;
        }
        else
        {
            switch (sm.CurrentRocketType)
            {
                case RocketLauncher.RocketType.Plasma: targetFog = hotFog;  break;
                case RocketLauncher.RocketType.Cryo:   targetFog = coldFog; break;
                default:                               targetFog = normalFog; break;
            }
        }

        float t = Time.deltaTime * transitionSpeed;
        RenderSettings.fogColor     = Color.Lerp(RenderSettings.fogColor, targetFog, t);
        RenderSettings.fogDensity   = Mathf.Lerp(RenderSettings.fogDensity, targetDensity, t);
        RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, targetFog * 1.3f, t);
        if (sunLight != null)
            sunLight.intensity = Mathf.Lerp(sunLight.intensity, targetSun, t);
    }
}
