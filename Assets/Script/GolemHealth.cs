using UnityEngine;

public class GolemHealth : MonoBehaviour
{
    public float maxHealth = 500f;
    public float currentHealth;

    public bool isFrozen = false;
    public float freezeDamageMultiplier = 2f;

    private float dotDamage = 0f;
    private float dotTimer  = 0f;

    private bool isDead = false; // ← tambah ini

    private Animator anim;
    private GolemAI  ai;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        ai   = GetComponent<GolemAI>();
    }

    void Update()
    {
        if (isDead) return;
        if (dotTimer > 0f)
        {
            TakeDamage(dotDamage * Time.deltaTime);
            dotTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(float dmg)
    {
        if (isDead) return; // ← cegah multiple die
        if (isFrozen) dmg *= freezeDamageMultiplier;

        currentHealth -= dmg;
        if (currentHealth <= 0f) Die();
    }

    public void ApplyFreeze(float duration, float multiplier)
    {
        if (isDead) return;
        isFrozen = true;
        freezeDamageMultiplier = multiplier;
        if (ai != null) ai.SetFrozen(true);
        Invoke("UnFreeze", duration);
    }

    void UnFreeze()
    {
        isFrozen = false;
        if (ai != null) ai.SetFrozen(false);
    }

    public void ApplyDoT(float dmgPerSec, float duration)
    {
        if (isDead) return;
        dotDamage = dmgPerSec;
        dotTimer  = duration;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true; // ← set dulu sebelum apapun

        if (anim != null) anim.SetTrigger("Die");
        if (ai   != null) ai.enabled = false;

        if (GameManager.instance != null)
            GameManager.instance.AddGolemKill();

        GolemSpawner spawner = FindObjectOfType<GolemSpawner>();
        if (spawner != null) spawner.OnGolemKilled();

        Destroy(gameObject, 2f);
    }
}