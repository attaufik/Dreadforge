using UnityEngine;

/// <summary>
/// Pusat semua suara game. Letakkan SATU script ini di GameObject kosong
/// bernama "AudioManager" di scene gameplay, lalu assign semua AudioClip
/// lewat Inspector.
///
/// Cara dapat file suara (gratis):
///   - freesound.org  (perlu daftar)
///   - pixabay.com/sound-effects  (tanpa login)
/// Format yang didukung Unity: .wav, .mp3, .ogg
///
/// Script lain memanggil lewat: AudioManager.Instance.PlayPunch(), dst.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("=== One-shot SFX (assign clip-nya) ===")]
    public AudioClip mechaPunch;     // pukulan mecha
    public AudioClip rocketFire;     // tembak roket
    public AudioClip rocketExplode;  // ledakan roket kena
    public AudioClip golemAttack;    // pukulan golem

    [Header("=== Suara gerak mecha (loop) ===")]
    public AudioClip mechaWalkLoop;  // langkah kaki, di-loop saat gerak

    [Header("=== Musik latar (loop) ===")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float musicVolume = 0.4f;

    [Header("=== Volume global SFX ===")]
    [Range(0f, 1f)] public float sfxVolume = 1f;

    // AudioSource internal (dibuat otomatis)
    private AudioSource sfxSource;     // untuk one-shot
    private AudioSource walkSource;    // loop langkah kaki
    private AudioSource musicSource;   // loop musik

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // SFX one-shot — 2D, nggak perlu spatial
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        // Walk loop
        walkSource = gameObject.AddComponent<AudioSource>();
        walkSource.clip        = mechaWalkLoop;
        walkSource.loop        = true;
        walkSource.playOnAwake = false;

        // Musik latar
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip        = backgroundMusic;
        musicSource.loop        = true;
        musicSource.volume      = musicVolume;
        musicSource.playOnAwake = false;
        if (backgroundMusic != null) musicSource.Play();
    }

    // ---------- One-shot SFX ----------
    public void PlayPunch()         { PlayOneShot(mechaPunch); }
    public void PlayRocketFire()    { PlayOneShot(rocketFire); }
    public void PlayRocketExplode() { PlayOneShot(rocketExplode); }
    public void PlayGolemAttack()   { PlayOneShot(golemAttack); }

    void PlayOneShot(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    /// <summary>
    /// Ledakan yang terdengar dari posisi tertentu (lebih realistis, suara
    /// dari jauh terdengar lebih pelan). Dipakai RocketImpactFX.
    /// </summary>
    public void PlayExplodeAt(Vector3 pos)
    {
        if (rocketExplode == null) return;
        AudioSource.PlayClipAtPoint(rocketExplode, pos, sfxVolume);
    }

    // ---------- Walk loop control ----------
    /// <summary>Nyalakan/matikan suara langkah. Panggil tiap frame dari MechaMovement.</summary>
    public void SetWalking(bool isWalking)
    {
        if (mechaWalkLoop == null) return;

        if (isWalking && !walkSource.isPlaying)
            walkSource.Play();
        else if (!isWalking && walkSource.isPlaying)
            walkSource.Pause();
    }
}
