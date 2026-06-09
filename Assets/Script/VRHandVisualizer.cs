using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class VRHandVisualizer : MonoBehaviour
{
    [Header("Mecha Hand Bones")]
    public Transform mechaHandLeft;
    public Transform mechaHandRight;

    [Header("Settings")]
    public float positionScale = 5f;
    public float followSpeed = 25f;
    public float grabRadius = 6f;

    [Header("Axis Remap")]
    public bool flipX = true;
    public bool flipY = true;
    public bool flipZ = false;
    public int mapMechaX = 0;
    public int mapMechaY = 2;
    public int mapMechaZ = 1;

    private Vector3 defaultLocalPosL;
    private Vector3 defaultLocalPosR;

    private InputDevice leftDevice;
    private InputDevice rightDevice;

    private GameObject grabbedL;
    private GameObject grabbedR;

    void Start()
    {
        if (mechaHandLeft  != null) defaultLocalPosL = mechaHandLeft.localPosition;
        if (mechaHandRight != null) defaultLocalPosR = mechaHandRight.localPosition;
    }

    void RefreshDevices()
    {
        if (!leftDevice.isValid)
        {
            List<InputDevice> devices = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Left | InputDeviceCharacteristics.Controller, devices);
            if (devices.Count > 0) leftDevice = devices[0];
        }

        if (!rightDevice.isValid)
        {
            List<InputDevice> devices = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(
                InputDeviceCharacteristics.Right | InputDeviceCharacteristics.Controller, devices);
            if (devices.Count > 0) rightDevice = devices[0];
        }
    }

    void LateUpdate()
    {
        RefreshDevices();

        // DEBUG — hapus setelah confirmed working
        Debug.Log($"L valid:{leftDevice.isValid} name:{leftDevice.name} | R valid:{rightDevice.isValid} name:{rightDevice.name}");

        MoveHands();
        HandleGrab();
    }

    Vector3 RemapAxis(Vector3 pos)
    {
        float[] axes = { pos.x, pos.y, pos.z };
        float x = (flipX ? -1 : 1) * axes[Mathf.Clamp(mapMechaX, 0, 2)];
        float y = (flipY ? -1 : 1) * axes[Mathf.Clamp(mapMechaY, 0, 2)];
        float z = (flipZ ? -1 : 1) * axes[Mathf.Clamp(mapMechaZ, 0, 2)];
        return new Vector3(x, y, z) * positionScale;
    }

    void MoveHands()
    {
        leftDevice.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 leftPos);
        leftDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion leftRot);
        rightDevice.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 rightPos);
        rightDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rightRot);

        if (mechaHandLeft != null)
        {
            mechaHandLeft.localPosition = Vector3.Lerp(
                mechaHandLeft.localPosition,
                defaultLocalPosL + RemapAxis(leftPos),
                Time.deltaTime * followSpeed);
            mechaHandLeft.rotation = Quaternion.Lerp(
                mechaHandLeft.rotation, leftRot, Time.deltaTime * followSpeed);
        }

        if (mechaHandRight != null)
        {
            mechaHandRight.localPosition = Vector3.Lerp(
                mechaHandRight.localPosition,
                defaultLocalPosR + RemapAxis(rightPos),
                Time.deltaTime * followSpeed);
            mechaHandRight.rotation = Quaternion.Lerp(
                mechaHandRight.rotation, rightRot, Time.deltaTime * followSpeed);
        }
    }

    void HandleGrab()
    {
        leftDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool leftGrip);
        rightDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool rightGrip);

        bool isVR = leftDevice.isValid || rightDevice.isValid;
        if (!isVR)
        {
            leftGrip  = Input.GetKey(KeyCode.F);
            rightGrip = Input.GetKey(KeyCode.G);
        }

        if (leftGrip)  TryGrab(mechaHandLeft,  ref grabbedL);
        else           ReleaseGrab(ref grabbedL);

        if (rightGrip) TryGrab(mechaHandRight, ref grabbedR);
        else           ReleaseGrab(ref grabbedR);

        if (grabbedL != null) grabbedL.transform.position = Vector3.Lerp(
            grabbedL.transform.position, mechaHandLeft.position, Time.deltaTime * 20f);
        if (grabbedR != null) grabbedR.transform.position = Vector3.Lerp(
            grabbedR.transform.position, mechaHandRight.position, Time.deltaTime * 20f);
    }

    void TryGrab(Transform hand, ref GameObject grabbed)
    {
        if (grabbed != null) return;

        Debug.DrawRay(hand.position, Vector3.up * grabRadius, Color.green, 0.5f);
        Collider[] hits = Physics.OverlapSphere(hand.position, grabRadius);

        foreach (Collider col in hits)
        {
            if (col.CompareTag("Vehicle"))
            {
                grabbed = col.gameObject;

                VehicleHit vh = grabbed.GetComponent<VehicleHit>();
                if (vh != null) vh.isGrabbed = true;

                Rigidbody rb = grabbed.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                    rb.useGravity = false;
                }
                Debug.Log("GRABBED: " + grabbed.name);
                return;
            }
        }
    }

void ReleaseGrab(ref GameObject grabbed)
{
    if (grabbed == null) return;

    VehicleHit vh = grabbed.GetComponent<VehicleHit>();
    if (vh != null) vh.isGrabbed = false;

    Rigidbody rb = grabbed.GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        // Hitung velocity dari gerakan tangan untuk throw yang natural
        // Atau pakai force kecil kalau mau lempar
        Camera cam = Camera.main;
        if (cam != null)
            rb.AddForce(cam.transform.forward * 50f, ForceMode.Impulse); // 500 → 50
    }
    Debug.Log("RELEASED: " + grabbed.name);
    grabbed = null;
}
}