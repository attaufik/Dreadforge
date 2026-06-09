using UnityEngine;

public class MenuCanvasAnchor : MonoBehaviour
{
    public float distanceFromPlayer = 2.5f;
    public float heightOffset = 0f;

    private bool positioned = false;

    void Update()
    {
        if (!positioned)
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            // Posisi tetap di depan pemain saat scene load
            Vector3 forward = cam.transform.forward;
            forward.y = 0;
            forward.Normalize();

            transform.position = cam.transform.position 
                + forward * distanceFromPlayer 
                + Vector3.up * heightOffset;

            // Hadap ke pemain — tapi TIDAK update setiap frame
            transform.LookAt(cam.transform.position);
            transform.Rotate(0, 180, 0);

            positioned = true; // set sekali saja, tidak update lagi
        }
    }

    
}