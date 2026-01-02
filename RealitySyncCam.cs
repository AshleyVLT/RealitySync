using UnityEngine;

public class CarCameraController : MonoBehaviour
{
    [Header("Cible 👀")]
    public Transform target;

    [Header("Position caméra 🎥")]
    public float distance = 6f;
    public float height = 2f;
    public float followSpeed = 10f;

    [Header("Look Around 🫦")]
    public float mouseSensitivity = 3f;
    public float minY = -30f;
    public float maxY = 60f;

    [Header("Zoom Molette 🔎")]
    public float minFOV = 40f;
    public float maxFOV = 80f;
    public float zoomSpeed = 10f;

    [Header("Speed FOV 💨")]
    public float speedFOVBoost = 15f;
    public float maxSpeedForFOV = 40f;
    public float fovSmoothSpeed = 6f;

    private float currentX = 0f;
    private float currentY = 15f;

    private Camera cam;
    private Rigidbody carRb;
    private float baseFOV;
    private float targetFOV;

    void Start()
    {
        cam = GetComponent<Camera>();
        carRb = target.GetComponent<Rigidbody>();

        baseFOV = cam.fieldOfView;
        targetFOV = baseFOV;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        HandleInput();
        HandleZoom();
        HandleSpeedFOV();
        FollowTarget();
        UpdateFOV();
    }

    void HandleInput()
    {
        currentX += Input.GetAxis("Mouse X") * mouseSensitivity;
        currentY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        currentY = Mathf.Clamp(currentY, minY, maxY);
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            baseFOV -= scroll * zoomSpeed * 10f;
            baseFOV = Mathf.Clamp(baseFOV, minFOV, maxFOV);
        }
    }

    void HandleSpeedFOV()
    {
        if (!carRb) return;

        float speed = carRb.velocity.magnitude;
        float speedPercent = Mathf.Clamp01(speed / maxSpeedForFOV);

        float speedFOV = speedPercent * speedFOVBoost;
        targetFOV = baseFOV + speedFOV;
    }

    void UpdateFOV()
    {
        cam.fieldOfView = Mathf.Lerp(
            cam.fieldOfView,
            targetFOV,
            fovSmoothSpeed * Time.deltaTime
        );
    }

    void FollowTarget()
    {
        if (!target) return;

        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 offset = rotation * new Vector3(0, height, -distance);

        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * height);
    }
}
