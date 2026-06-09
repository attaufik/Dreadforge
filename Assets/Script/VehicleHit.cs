using UnityEngine;

public class VehicleHit : MonoBehaviour
{
    private Rigidbody rb;
    public bool isGrabbed = false; // ditambah

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
    }

    void Update()
    {
        if (transform.position.y < -50f)
            Destroy(gameObject);
    }

    public void GetHit(Vector3 hitDir, float force)
    {
        if (isGrabbed) return; // abaikan hit kalau sedang dipegang
        rb.isKinematic = false;
        rb.AddForce(hitDir * force, ForceMode.Impulse);
    }
}