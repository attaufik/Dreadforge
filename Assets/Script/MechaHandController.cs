using UnityEngine;
using UnityEngine.XR;

public class MechaHandController : MonoBehaviour
{
    [Header("Mecha Hands")]
    public Transform mechaHandLeft;
    public Transform mechaHandRight;

    [Header("VR Controller Anchors")]
    public Transform vrLeftAnchor;
    public Transform vrRightAnchor;

    [Header("Hand Movement Scale")]
    public float handMoveScale = 3f;
    public float handFollowSpeed = 15f;

    [Header("Punch Settings")]
    public float punchVelocityThreshold = 1.5f;
    public float punchDamage = 250f;
    public float punchRadius = 4f;
    public float punchForce = 80000f;

    [Header("Grab Settings")]
    public float grabRadius = 6f;

    [Header("PC Test Settings")]
    public float mouseHandSpeed = 5f;      // kecepatan tangan ikut mouse
    public float keyboardHandRange = 3f;   // jarak max tangan bergerak

    private Vector3 prevPosL, prevPosR;
    private float velocityL, velocityR;

    private GameObject grabbedObjectL;
    private GameObject grabbedObjectR;

    private InputDevice leftDevice;
    private InputDevice rightDevice;

    // Posisi lokal default tangan saat start
    private Vector3 defaultLocalPosL;
    private Vector3 defaultLocalPosR;

    // Posisi mouse test untuk tangan
    private Vector3 mouseHandOffset = Vector3.zero;

    void Start()
    {
        prevPosL = vrLeftAnchor != null ? vrLeftAnchor.position : Vector3.zero;
        prevPosR = vrRightAnchor != null ? vrRightAnchor.position : Vector3.zero;

        leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        // Simpan posisi default tangan
        if (mechaHandLeft  != null) defaultLocalPosL = mechaHandLeft.localPosition;
        if (mechaHandRight != null) defaultLocalPosR = mechaHandRight.localPosition;
    }

    void Update()
    {
        if (!leftDevice.isValid)
            leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!rightDevice.isValid)
            rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        bool isVRActive = leftDevice.isValid || rightDevice.isValid;

        if (isVRActive)
        {
            MoveHands();
            DetectPunch();
            HandleGrab();
        }
        else
        {
            // Mode PC
            PCHandControl();
            PCPunchDetect();
            PCGrabControl();
        }
    }

    // ===================== VR MODE =====================

    void MoveHands()
    {
        Vector3 targetL = vrLeftAnchor.localPosition  * handMoveScale;
        Vector3 targetR = vrRightAnchor.localPosition * handMoveScale;

        mechaHandLeft.localPosition  = Vector3.Lerp(
            mechaHandLeft.localPosition,  targetL, Time.deltaTime * handFollowSpeed);
        mechaHandRight.localPosition = Vector3.Lerp(
            mechaHandRight.localPosition, targetR, Time.deltaTime * handFollowSpeed);

        mechaHandLeft.rotation  = Quaternion.Lerp(
            mechaHandLeft.rotation,  vrLeftAnchor.rotation,  Time.deltaTime * handFollowSpeed);
        mechaHandRight.rotation = Quaternion.Lerp(
            mechaHandRight.rotation, vrRightAnchor.rotation, Time.deltaTime * handFollowSpeed);
    }

    void DetectPunch()
    {
        velocityL = (vrLeftAnchor.position  - prevPosL).magnitude / Time.deltaTime;
        velocityR = (vrRightAnchor.position - prevPosR).magnitude / Time.deltaTime;

        if (velocityL > punchVelocityThreshold) DoPunch(mechaHandLeft);
        if (velocityR > punchVelocityThreshold) DoPunch(mechaHandRight);

        prevPosL = vrLeftAnchor.position;
        prevPosR = vrRightAnchor.position;
    }

    void HandleGrab()
    {
        leftDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool leftGrip);
        if (leftGrip) TryGrab(mechaHandLeft,  ref grabbedObjectL);
        else          ReleaseGrab(ref grabbedObjectL);

        rightDevice.TryGetFeatureValue(CommonUsages.gripButton, out bool rightGrip);
        if (rightGrip) TryGrab(mechaHandRight, ref grabbedObjectR);
        else           ReleaseGrab(ref grabbedObjectR);

        if (grabbedObjectL != null)
            grabbedObjectL.transform.position = mechaHandLeft.position;
        if (grabbedObjectR != null)
            grabbedObjectR.transform.position = mechaHandRight.position;
    }

    // ===================== PC MODE =====================

    void PCHandControl()
    {
        // Mouse gerakkan tangan kanan (X = kiri/kanan, Y = atas/bawah)
        float mouseX = Input.GetAxis("Mouse X") * mouseHandSpeed * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseHandSpeed * Time.deltaTime;

        // Tangan kanan ikut mouse
        Vector3 targetR = mechaHandRight.localPosition + new Vector3(mouseX, mouseY, 0f);
        targetR.x = Mathf.Clamp(targetR.x, defaultLocalPosR.x - keyboardHandRange, defaultLocalPosR.x + keyboardHandRange);
        targetR.y = Mathf.Clamp(targetR.y, defaultLocalPosR.y - keyboardHandRange, defaultLocalPosR.y + keyboardHandRange);
        mechaHandRight.localPosition = Vector3.Lerp(mechaHandRight.localPosition, targetR, Time.deltaTime * handFollowSpeed);

        // Tangan kiri pakai IJKL
        // I = maju, K = mundur, J = kiri, L = kanan, U = naik, O = turun
        Vector3 leftDir = Vector3.zero;
        if (Input.GetKey(KeyCode.I)) leftDir += Vector3.forward;
        if (Input.GetKey(KeyCode.K)) leftDir += Vector3.back;
        if (Input.GetKey(KeyCode.J)) leftDir += Vector3.left;
        if (Input.GetKey(KeyCode.L)) leftDir += Vector3.right;
        if (Input.GetKey(KeyCode.U)) leftDir += Vector3.up;
        if (Input.GetKey(KeyCode.O)) leftDir += Vector3.down;

        Vector3 targetL = mechaHandLeft.localPosition + leftDir * mouseHandSpeed * Time.deltaTime;
        targetL.x = Mathf.Clamp(targetL.x, defaultLocalPosL.x - keyboardHandRange, defaultLocalPosL.x + keyboardHandRange);
        targetL.y = Mathf.Clamp(targetL.y, defaultLocalPosL.y - keyboardHandRange, defaultLocalPosL.y + keyboardHandRange);
        mechaHandLeft.localPosition = Vector3.Lerp(mechaHandLeft.localPosition, targetL, Time.deltaTime * handFollowSpeed);
    }

    void PCPunchDetect()
    {
        // Klik kiri = punch kanan, Klik kanan = punch kiri
        if (Input.GetMouseButtonDown(0)) DoPunch(mechaHandRight);
        if (Input.GetMouseButtonDown(1)) DoPunch(mechaHandLeft);
    }

    void PCGrabControl()
    {
        // G = grab/release kanan, F = grab/release kiri
        if (Input.GetKeyDown(KeyCode.G)) TryGrab(mechaHandRight, ref grabbedObjectR);
        if (Input.GetKeyUp(KeyCode.G))   ReleaseGrab(ref grabbedObjectR);

        if (Input.GetKeyDown(KeyCode.F)) TryGrab(mechaHandLeft, ref grabbedObjectL);
        if (Input.GetKeyUp(KeyCode.F))   ReleaseGrab(ref grabbedObjectL);

        if (grabbedObjectL != null)
            grabbedObjectL.transform.position = mechaHandLeft.position;
        if (grabbedObjectR != null)
            grabbedObjectR.transform.position = mechaHandRight.position;
    }

    // ===================== SHARED =====================

    void DoPunch(Transform hand)
    {
        Collider[] hits = Physics.OverlapSphere(hand.position, punchRadius);
        foreach (Collider col in hits)
        {
            DestructibleBuilding db = col.GetComponent<DestructibleBuilding>();
            if (db != null)
            {
                Vector3 dir = (col.transform.position - hand.position).normalized;
                db.TakeDamage(punchDamage, dir);
            }

            VehicleHit vh = col.GetComponent<VehicleHit>();
            if (vh != null)
            {
                Vector3 dir = (col.transform.position - hand.position).normalized;
                vh.GetHit(dir, punchForce);
            }

            // GolemHealth gh = col.GetComponent<GolemHealth>();
            // if (gh != null) gh.TakeDamage(punchDamage);
        }
        Debug.Log("PUNCH dari: " + hand.name);
    }

    void TryGrab(Transform hand, ref GameObject grabbed)
    {
        if (grabbed != null) return;

        Collider[] hits = Physics.OverlapSphere(hand.position, grabRadius);
        foreach (Collider col in hits)
        {
            if (col.CompareTag("Vehicle"))
            {
                grabbed = col.gameObject;
                Rigidbody rb = grabbed.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true;
                Debug.Log("GRAB: " + grabbed.name);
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
            rb.AddForce(transform.forward * 20f, ForceMode.Impulse);
        }

        Debug.Log("RELEASE: " + grabbed.name);
        grabbed = null;
    }
}