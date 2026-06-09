using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

public class VRButton : MonoBehaviour
{
    private Button btn;
    private InputDevice rightDevice;

    void Start()
    {
        btn = GetComponent<Button>();
        rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    void Update()
    {
        if (!rightDevice.isValid)
            rightDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        rightDevice.TryGetFeatureValue(CommonUsages.triggerButton, out bool trigger);
        if (trigger && IsLookingAtButton())
            btn.onClick.Invoke();
    }

    bool IsLookingAtButton()
    {
        Camera cam = Camera.main;
        Vector3 screenPos = cam.WorldToScreenPoint(transform.position);
        float screenW = Screen.width;
        float screenH = Screen.height;

        RectTransform rt = GetComponent<RectTransform>();
        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        // Cek apakah center screen ada di dalam button
        Vector3 center = cam.WorldToScreenPoint(
            (corners[0] + corners[2]) / 2);

        float w = Mathf.Abs(cam.WorldToScreenPoint(corners[2]).x - 
                            cam.WorldToScreenPoint(corners[0]).x);
        float h = Mathf.Abs(cam.WorldToScreenPoint(corners[2]).y - 
                            cam.WorldToScreenPoint(corners[0]).y);

        return Mathf.Abs(Screen.width/2 - center.x) < w/2 &&
               Mathf.Abs(Screen.height/2 - center.y) < h/2;
    }
}