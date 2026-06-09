using UnityEngine;
using UnityEngine.XR;

public class MechaMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 60f;
    private Animator anim;
    private InputDevice leftDevice;
    private InputDevice rightDevice;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        if (!leftDevice.isValid)
            leftDevice  = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        if (!rightDevice.isValid)
            rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        // Keyboard test
        float kMoveZ = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
        float kMoveX = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        float kRotate = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);

        // VR — Left stick jalan, Right stick rotate
        leftDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 leftStick);
        rightDevice.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 rightStick);

        float moveZ  = kMoveZ  + (leftStick.magnitude  > 0.1f ? leftStick.y  : 0f);
        float moveX  = kMoveX  + (leftStick.magnitude  > 0.1f ? leftStick.x  : 0f);
        float rotate = kRotate + (Mathf.Abs(rightStick.x) > 0.1f ? rightStick.x : 0f);

        transform.position += (transform.forward * moveZ + transform.right * moveX)
                              * moveSpeed * Time.deltaTime;
        transform.Rotate(0f, rotate * rotateSpeed * Time.deltaTime, 0f);

        if (anim != null)
            anim.SetFloat("Speed", new Vector2(moveZ, moveX).magnitude);

        bool isMoving = new Vector2(moveZ, moveX).magnitude > 0.1f;
        if (AudioManager.Instance != null) AudioManager.Instance.SetWalking(isMoving);
    }
}