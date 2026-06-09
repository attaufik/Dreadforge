using System.Collections;
using UnityEngine;

/// <summary>
/// Efek ledakan prosedural saat roket kena target.
/// Warna menyesuaikan tipe roket: Plasma = oranye api, Cryo = biru es, Normal = kuning.
/// Tidak butuh prefab/asset apa pun — semua dibuat lewat kode.
///
/// CARA PAKAI: cukup panggil satu baris dari RocketProjectile.Explode():
///     RocketImpactFX.Spawn(transform.position, type, explosionRadius);
///
/// CATATAN PIPELINE: kalau partikelnya muncul KOTAK PINK = shader tidak ketemu
/// (biasanya di project URP). Lihat penjelasan di chat untuk perbaikannya.
/// Kilatan cahaya (Light) tetap jalan di pipeline apa pun.
/// </summary>
public class RocketImpactFX : MonoBehaviour
{
    public static void Spawn(Vector3 pos, RocketLauncher.RocketType type, float radius)
    {
        GameObject go = new GameObject("ImpactFX");
        go.transform.position = pos;
        go.AddComponent<RocketImpactFX>().Init(type, radius);
    }

    void Init(RocketLauncher.RocketType type, float radius)
    {
        Color col;
        switch (type)
        {
            case RocketLauncher.RocketType.Plasma: col = new Color(1f,   0.45f, 0.10f); break; // api
            case RocketLauncher.RocketType.Cryo:   col = new Color(0.40f, 0.75f, 1f);   break; // es
            default:                               col = new Color(1f,   0.85f, 0.40f); break; // kuning
        }

        // ---------- 1. Kilatan cahaya (selalu jalan, semua pipeline) ----------
        var lightGo = new GameObject("Flash");
        lightGo.transform.SetParent(transform, false);
        var flash = lightGo.AddComponent<Light>();
        flash.color     = col;
        flash.range     = radius * 4f;
        flash.intensity = 10f;
        StartCoroutine(FadeLight(flash));

        // ---------- 2. Ledakan partikel ----------
        var ps   = gameObject.AddComponent<ParticleSystem>();
        ps.Stop();

        var main = ps.main;
        main.duration        = 1f;
        main.loop            = false;
        main.startLifetime   = 0.9f;
        main.startSpeed      = radius * 2.5f;
        main.startSize       = radius * 0.35f;
        main.startColor      = col;
        main.maxParticles    = 250;
        main.gravityModifier = (type == RocketLauncher.RocketType.Cryo) ? 0.2f : -0.1f; // api naik, es turun

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, (short)80)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius    = radius * 0.25f;

        var colOverLife = ps.colorOverLifetime;
        colOverLife.enabled = true;
        Gradient grad = new Gradient();
        Color endCol = (type == RocketLauncher.RocketType.Plasma)
                       ? new Color(0.2f, 0.2f, 0.2f)   // api → asap gelap
                       : col;
        grad.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(col,    0.3f),
                new GradientColorKey(endCol, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colOverLife.color = grad;

        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.4f, 1f, 1.2f));

        // ---------- Material partikel (titik rawan kalau URP) ----------
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        Shader s = Shader.Find("Sprites/Default");
        if (s == null) s = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (s == null) s = Shader.Find("Particles/Standard Unlit");
        if (s == null) s = Shader.Find("Standard");
        if (s != null) renderer.material = new Material(s);

        ps.Play();
        Destroy(gameObject, 2.5f);
    }

    IEnumerator FadeLight(Light light)
    {
        float dur = 0.4f, t = 0f, start = light.intensity;
        while (t < dur)
        {
            t += Time.deltaTime;
            light.intensity = Mathf.Lerp(start, 0f, t / dur);
            yield return null;
        }
    }
}
