// VehicleHit.cs — attach ke semua vehicle
using UnityEngine;

public class VehicleHit : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true; // diam dulu
    }

    public void GetHit(Vector3 hitDir, float force)
    {
        rb.isKinematic = false;          // aktif saat dipukul
        rb.AddForce(hitDir * force, ForceMode.Impulse); // terlempar
    }
}