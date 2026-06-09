using UnityEngine;
using UnityEngine.XR;

public class RocketLauncher : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform rocketSpawnL;
    public Transform rocketSpawnR;

    [Header("Rocket Prefabs")]
    public GameObject rocketNormal;
    public GameObject rocketPlasma;
    public GameObject rocketCryo;

    [Header("Settings")]
    public float fireCooldown = 0.5f;
    private float lastFireTime;
    private bool triggerWasPressed = false;

    public enum RocketType { Normal, Plasma, Cryo }
    public static RocketType currentType = RocketType.Normal;

    void Update()
{
    if (Input.GetKeyDown(KeyCode.Space)) Fire();

    InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    rightHand.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerPressed);

    // Hanya fire saat trigger BARU ditekan (bukan saat ditahan)
    if (triggerPressed && !triggerWasPressed) Fire();
    triggerWasPressed = triggerPressed;
}
        

    public void Fire()
    {
        Debug.Log("FIRE dipanggil oleh: " + gameObject.name + " | waktu: " + Time.time);  // ← TAMBAH baris ini paling atas
        if (Time.time - lastFireTime < fireCooldown) return;
        lastFireTime = Time.time;

        GameObject prefab = currentType == RocketType.Plasma ? rocketPlasma :
                            currentType == RocketType.Cryo   ? rocketCryo   :
                            rocketNormal;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayRocketFire();

        if (prefab == null) { Debug.LogWarning("Rocket prefab belum diassign!"); return; }

        Camera mainCam = Camera.main;
        Vector3 fireDirection = mainCam.transform.forward;
        
        fireDirection.Normalize();
        Quaternion rocketRotation = Quaternion.LookRotation(fireDirection);

        if (rocketSpawnL != null)
        {
            Instantiate(prefab, rocketSpawnL.position, rocketRotation);
            Debug.Log("Roket L spawn, arah: " + fireDirection);
        }
        if (rocketSpawnR != null)
        {
            Instantiate(prefab, rocketSpawnR.position, rocketRotation);
            Debug.Log("Roket R spawn, arah: " + fireDirection);
        }
    }
}