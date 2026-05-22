using UnityEngine;
using UnityEditor;

public class CityPhysicsSetup : MonoBehaviour
{
    [Header("Tag Targets")]
    public string[] buildingKeywords = { "Building", "Blok" };
    public string[] vehicleKeywords  = { "Vehicle", "Car", "Truck", "Taxi", "SUV", "Bus" };

    [ContextMenu("Setup Physics")]
    void SetupPhysics()
    {
        GameObject[] all = FindObjectsOfType<GameObject>(true);

        foreach (GameObject go in all)
        {
            string name = go.name;

            if (MatchesKeyword(name, buildingKeywords))
                SetupBuilding(go);
            else if (MatchesKeyword(name, vehicleKeywords))
                SetupVehicle(go);
        }

        Debug.Log("Physics setup selesai!");
    }

    void SetupBuilding(GameObject go)
    {
        // Collider
        if (go.GetComponent<Collider>() == null)
            go.AddComponent<BoxCollider>();

        // Rigidbody — kinematic dulu, jadi tidak langsung jatuh
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;   // aktif non-kinematic saat dipukul
        rb.mass = 5000f;

        // Tag
        go.tag = "Building";
    }

    void SetupVehicle(GameObject go)
    {
        if (go.GetComponent<Collider>() == null)
            go.AddComponent<BoxCollider>();

        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;  // ubah dari false → true
        rb.mass = 1500f;

        go.tag = "Vehicle";
    }

    bool MatchesKeyword(string name, string[] keywords)
    {
        foreach (string k in keywords)
            if (name.Contains(k)) return true;
        return false;
    }
}