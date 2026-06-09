using UnityEngine;
using System.Collections;

public class MenuCanvasAnchor : MonoBehaviour
{
    public float distanceFromPlayer = 2.5f;
    public float heightOffset = 0f;

    void Start()
    {
        StartCoroutine(PositionAfterDelay());
    }

    IEnumerator PositionAfterDelay()
    {
        // Tunggu beberapa frame sampai XR camera siap
        yield return new WaitForSeconds(0.5f);

        Camera cam = Camera.main;
        if (cam == null) yield break;

        Vector3 forward = cam.transform.forward;
        forward.y = 0;
        if (forward.sqrMagnitude < 0.01f)
            forward = Vector3.forward; // fallback kalau forward nol

        forward.Normalize();

        transform.position = cam.transform.position
            + forward * distanceFromPlayer
            + Vector3.up * heightOffset;

        transform.LookAt(cam.transform.position);
        transform.Rotate(0, 180, 0);
    }
}