using UnityEngine;

public class RocketProjectile : MonoBehaviour
{
    [Header("Rocket Settings")]
    public RocketLauncher.RocketType type = RocketLauncher.RocketType.Normal;
    public float speed = 30f;
    public float damage = 300f;
    public float explosionRadius = 8f;

    [Header("DoT Settings (Plasma)")]
    public float dotDamage = 20f;
    public float dotDuration = 3f;

    [Header("Freeze Settings (Cryo)")]
    public float freezeDuration = 3f;
    public float freezeDamageMultiplier = 2f;

    private bool exploded = false;

    void Start()
    {
        Destroy(gameObject, 8f);
        Debug.Log("Roket spawn di: " + transform.position + " arah: " + transform.forward);
    }

    void Update()
    {
        // Gerak ke arah forward roket di world space
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
    }

    void OnCollisionEnter(Collision col)
    {
        if (exploded) return;
        if (col.gameObject.CompareTag("Mecha")) return; // jangan meledak kena mecha sendiri
        Explode();
    }

    void OnTriggerEnter(Collider col)
    {
        if (exploded) return;
        if (col.gameObject.CompareTag("Mecha")) return;
        Explode();
    }

void Explode()
    {
        exploded = true;
        RocketImpactFX.Spawn(transform.position, type, explosionRadius);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplodeAt(transform.position);  // ← pindah ke sini, di luar foreach

        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider col in hits)
        {
            DestructibleBuilding db = col.GetComponent<DestructibleBuilding>();
            if (db != null)
            {
                Vector3 dir = (col.transform.position - transform.position).normalized;
                db.TakeDamage(damage, dir);
            }

            VehicleHit vh = col.GetComponent<VehicleHit>();
            if (vh != null)
            {
                Vector3 dir = (col.transform.position - transform.position).normalized;
                vh.GetHit(dir, damage * 100f);
            }

            GolemHealth gh = col.GetComponent<GolemHealth>();
            if (gh != null)
            {
                switch (type)
                {
                    case RocketLauncher.RocketType.Plasma:
                        gh.ApplyDoT(dotDamage, dotDuration);
                        break;
                    case RocketLauncher.RocketType.Cryo:
                        gh.ApplyFreeze(freezeDuration, freezeDamageMultiplier);
                        break;
                    default:
                        gh.TakeDamage(damage);
                        break;
                }
            }
        }

        switch (type)
        {
            case RocketLauncher.RocketType.Plasma:
                Debug.Log("PLASMA meledak di: " + transform.position);
                break;
            case RocketLauncher.RocketType.Cryo:
                Debug.Log("CRYO meledak di: " + transform.position);
                break;
            default:
                Debug.Log("NORMAL meledak di: " + transform.position);
                break;
        }

        Destroy(gameObject);
    }
}