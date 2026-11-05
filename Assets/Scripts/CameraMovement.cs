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

    [Header("Vertical Rotation Settings")]
    public float minVerticalAngle = 20f;
    public float maxVerticalAngle = 80f;

    private float currentVerticalAngle = 45f;

    [Header("Pan Settings")]
    public float panSpeed = 0.1f;

    private Vector3 lastMousePosition;

    void Update()
    {
        RotateCamera();
        ZoomCamera();
        //PanCamera();
    }

    void RotateCamera()
    {
        float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current.aKey.isPressed)
                horizontal = 1f;

            if (Keyboard.current.dKey.isPressed)
                horizontal = -1f;

            if (Keyboard.current.wKey.isPressed)
                vertical = -1f;

            if (Keyboard.current.sKey.isPressed)
                vertical = 1f;

            //horizontal rotation
            transform.Rotate(
                Vector3.up,
                horizontal * rotationSpeed * 50f * Time.deltaTime,
                Space.World
            );


            //vertical rotation
            currentVerticalAngle += vertical * rotationSpeed * 50f * Time.deltaTime;

            currentVerticalAngle = Mathf.Clamp(
                currentVerticalAngle,
                minVerticalAngle,
                maxVerticalAngle
            );

            cam.localRotation = Quaternion.Euler(
                currentVerticalAngle,
                0f,
                0f
            );

            // cam.Rotate(
            //     Vector3.right,
            //     -vertical * rotationSpeed * 50f * Time.deltaTime,
            //     Space.Self
            // );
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
