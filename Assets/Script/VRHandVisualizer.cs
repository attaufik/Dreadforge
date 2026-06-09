using UnityEngine;
using UnityEngine.XR;

public class VRHandVisualizer : MonoBehaviour
{
    [Header("Mecha Hand Bones")]
    public Transform mechaHandLeft;
    public Transform mechaHandRight;

    [Header("Settings")]
    public float positionScale = 5f;
    public float followSpeed = 25f;
    public float grabRadius = 6f;

    [Header("Axis Remap — Sesuaikan sampai benar")]
    public bool flipX = true;
    public bool flipY = true;
    public bool flipZ = false;
    // Mapping: pilih axis device mana yang jadi X/Y/Z mecha
    // 0 = X device, 1 = Y device, 2 = Z device
    public int mapMechaX = 0;  // default: X device → X mecha
    public int mapMechaY = 2;  // default: Z device → Y mecha
    public int mapMechaZ = 1;  // default: Y device → Z mecha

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

        leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void LateUpdate()
    {
        if (!leftDevice.isValid)
            leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!rightDevice.isValid)
            rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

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
        // --- VR: grip button ---
        leftDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool leftGrip);
        rightDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool rightGrip);

        // --- PC: F (kiri) & G (kanan) ditahan ---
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

        if (grabbedL != null) grabbedL.transform.position = mechaHandLeft.position;
        if (grabbedR != null) grabbedR.transform.position = mechaHandRight.position;
    }

    void TryGrab(Transform hand, ref GameObject grabbed)
    {
        if (grabbed != null) return;
        Collider[] hits = Physics.OverlapSphere(hand.position, grabRadius);
        Debug.Log("TryGrab jalan. Objek terdeteksi dalam radius: " + hits.Length);  // ← TAMBAH

        foreach (Collider col in hits)
        {
            Debug.Log("  - ketemu: " + col.name + " | tag: " + col.tag);            // ← TAMBAH
            if (col.CompareTag("Vehicle"))
            {
                grabbed = col.gameObject;
                Rigidbody rb = grabbed.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
                Debug.Log("GRAB BERHASIL: " + grabbed.name);                        // ← TAMBAH
                return;
            }
        }
    }

    void ReleaseGrab(ref GameObject grabbed)
    {
        if (grabbed == null) return;
        Rigidbody rb = grabbed.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(transform.forward * 30f, ForceMode.Impulse);
        }
        grabbed = null;
    }
}