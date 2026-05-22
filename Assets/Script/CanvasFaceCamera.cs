using UnityEngine;

public class CanvasFaceCamera : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        // Posisikan canvas di depan spawn point
        transform.position = cam.position + cam.forward * 2f;
        transform.position = new Vector3(
            transform.position.x, 
            1.5f,  // ketinggian tetap
            transform.position.z);
    }

    void LateUpdate()
    {
        // Hadap ke kamera tapi tidak ikut bergerak
        Vector3 lookDir = transform.position - cam.position;
        lookDir.y = 0;
        if (lookDir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(lookDir);
    }
}