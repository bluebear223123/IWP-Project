using UnityEngine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    //instance of the camera
    public static CameraMovement Instance;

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


    [Header("Following Settings")]
    public float followSpeed = 5f;
    private Transform target;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        RotateCamera();
        ZoomCamera();
    }

    void LateUpdate()
    {
        FollowTarget();
    }

    // Called when a new player's turn begins
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void FollowTarget()
    {
        if (target == null)
            return;

        Vector3 targetPosition = target.position;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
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

        transform.Rotate(
            Vector3.up,
            horizontal * rotationSpeed * 50f * Time.deltaTime,
            Space.World
        );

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
}
