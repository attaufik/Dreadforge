using UnityEngine;

public class MechaController : MonoBehaviour
{
    [Header("Punch")]
    public Transform handLeft;
    public Transform handRight;
    public float punchForce = 80000f;
    public float punchDamage = 250f;
    public float punchRadius = 3f;

    [Header("Health")]
    public float maxHealth = 1000f;
    public float currentHealth;

    private Vector3 prevPosL, prevPosR;
    private float velocityThreshold = 2.5f;
    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
        if (handLeft  != null) prevPosL = handLeft.position;
        if (handRight != null) prevPosR = handRight.position;
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (handLeft  != null) DetectPunch(handLeft,  ref prevPosL);
        if (handRight != null) DetectPunch(handRight, ref prevPosR);
    }

    void DetectPunch(Transform hand, ref Vector3 prevPos)
    {
        float speed = (hand.position - prevPos).magnitude / Time.deltaTime;
        if (speed > velocityThreshold) DoPunch(hand);
        prevPos = hand.position;
    }

    void DoPunch(Transform hand)
    {
        if (anim != null) anim.SetTrigger("Attack");

        Collider[] hits = Physics.OverlapSphere(hand.position, punchRadius);
        foreach (Collider col in hits)
        {
            DestructibleBuilding db = col.GetComponent<DestructibleBuilding>();
            if (db != null)
            {
                Vector3 dir = (col.transform.position - hand.position).normalized;
                db.TakeDamage(punchDamage, dir);
            }

            VehicleHit vh = col.GetComponent<VehicleHit>();
            if (vh != null && !vh.isGrabbed) // fix: skip kalau sedang di-grab
            {
                Vector3 dir = (col.transform.position - hand.position).normalized;
                vh.GetHit(dir, punchForce);
            }

            GolemHealth gh = col.GetComponent<GolemHealth>();
            if (gh != null) gh.TakeDamage(punchDamage);
        }

        Debug.Log("PUNCH dari: " + hand.name);
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        Debug.Log("Mecha HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("DEFEAT!");
        if (GameManager.instance != null)
            GameManager.instance.GameOver();
        else
            Debug.LogError("GameManager tidak ditemukan!");
    }
}