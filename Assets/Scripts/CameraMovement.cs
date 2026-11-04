using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform cam;
    public float rotationSpeed = 5f;
    public float zoomSpeed = 5f;
    public float minZoom = 8f;
    public float maxZoom = 25f;

    [Header("Pan Settings")]
    public float panSpeed = 0.1f;

    private Vector3 lastMousePosition;

    void Update()
    {
        RotateCamera();
        ZoomCamera();
        PanCamera();
    }

    void RotateCamera()
    {
        if (Mouse.current.rightButton.isPressed)
        {
            float mouseX = Mouse.current.delta.x.ReadValue();

            transform.Rotate(
                Vector3.up,
                mouseX * rotationSpeed,
                Space.World
            );
        }
    }

    void ZoomCamera()
    {
        float scroll = Mouse.current.scroll.y.ReadValue();

        if (scroll != 0)
        {
            Vector3 direction = cam.localPosition.normalized;

            float distance = cam.localPosition.magnitude;
            distance -= scroll * zoomSpeed * 10f;

            distance = Mathf.Clamp(distance, minZoom, maxZoom);

            cam.localPosition = direction * distance;
        }
    }

    void PanCamera()
    {
        if (Mouse.current.middleButton.wasPressedThisFrame)
        {
            lastMousePosition = Mouse.current.position.ReadValue();
        }

        if (Mouse.current.middleButton.isPressed)
        {
            Vector3 MouseValue = Mouse.current.position.ReadValue();
            Vector3 delta = MouseValue - lastMousePosition;

            Vector3 move = new Vector3(
                -delta.x,
                0,
                -delta.y
            ) * panSpeed;

            transform.Translate(move, Space.Self);

            lastMousePosition = MouseValue;
        }
    }
}
