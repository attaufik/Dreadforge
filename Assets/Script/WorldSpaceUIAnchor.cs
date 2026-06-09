using UnityEngine;

public class WorldSpaceUIAnchor : MonoBehaviour
{
    public float distanceFromPlayer = 3f;
    public float heightOffset = 0f;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 forward = cam.transform.forward;
        forward.y = 0;
        forward.Normalize();

        transform.position = cam.transform.position + forward * distanceFromPlayer + Vector3.up * heightOffset;
        transform.rotation = Quaternion.LookRotation(forward);
    }
}