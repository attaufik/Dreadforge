using UnityEngine;

public class DestructibleBuilding : MonoBehaviour
{
    public float health = 500f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void TakeDamage(float dmg, Vector3 hitDirection)
    {
        health -= dmg;

        if (health <= 0) Collapse(hitDirection);
    }

    void Collapse(Vector3 dir)
    {
        rb.isKinematic = false;              // aktifkan physics
        rb.AddForce(dir * 80000f, ForceMode.Impulse);   // arah roboh = arah pukulan
        rb.AddTorque(Random.insideUnitSphere * 50000f); // sedikit rotasi dramatis

        // Hancurkan setelah 5 detik supaya tidak membebani memori
        Destroy(gameObject, 5f);
    }
}