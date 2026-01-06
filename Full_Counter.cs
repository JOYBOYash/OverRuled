using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SpaceCraftDirectionalController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float directionSmooth = 8f;
    public float rotationSpeed = 10f;
    public float inputDeadZone = 0.1f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 3f;
    public float mouseLookDeadZone = 0.01f;

    [Header("Slope Alignment")]
    public float slopeAlignSpeed = 10f;
    public float groundCheckDistance = 2f;
    public LayerMask groundLayer;

    [Header("References")]
    public Transform cameraTransform;

    private CharacterController controller;
    private GearSystem gearSystem;
    private FuelSystem fuelSystem;

    private Vector3 smoothLookDirection;
    private Vector3 groundNormal = Vector3.up;
    private Vector3 currentVelocity = Vector3.zero;

    public float deceleration = 5f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        gearSystem = GetComponent<GearSystem>();
        fuelSystem = GetComponent<FuelSystem>();

        smoothLookDirection = transform.forward;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleGroundAlignment();
        HandleMovementAndRotation();
    }

    // -------------------------------------------------------------------
    // 1️⃣ Ground alignment (unchanged)
    // -------------------------------------------------------------------
    void HandleGroundAlignment()
    {
        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, groundCheckDistance, groundLayer))
        {
            groundNormal = Vector3.Lerp(
                groundNormal,
                hit.normal,
                Time.deltaTime * slopeAlignSpeed
            );
        }
        else
        {
            groundNormal = Vector3.Lerp(
                groundNormal,
                Vector3.up,
                Time.deltaTime * slopeAlignSpeed
            );
        }
    }

    // -------------------------------------------------------------------
    // 2️⃣ Movement + Rotation (Mouse + WASD)
    // -------------------------------------------------------------------
    void HandleMovementAndRotation()
    {
        // -------------------------------
        // WASD INPUT
        // -------------------------------
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool hasMovementInput =
            Mathf.Abs(h) > inputDeadZone || Mathf.Abs(v) > inputDeadZone;

        if (fuelSystem.isOutOfFuel)
        {
            controller.Move(Vector3.down * 4f * Time.deltaTime);
            return;
        }

        // -------------------------------
        // CAMERA-RELATIVE BASIS
        // -------------------------------
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 movementDirection =
            (camForward * v + camRight * h).normalized;

        // -------------------------------
        // MOUSE LOOK (RAW DELTA)
        // -------------------------------
        float mouseX = Input.GetAxis("Mouse X");

        bool mouseActive = Mathf.Abs(mouseX) > mouseLookDeadZone;

        if (mouseActive)
        {
            // Rotate direction using mouse delta
            Quaternion mouseRotation =
                Quaternion.AngleAxis(mouseX * mouseSensitivity, groundNormal);

            smoothLookDirection = mouseRotation * smoothLookDirection;
        }
        else if (hasMovementInput)
        {
            // No mouse → WASD controls facing direction
            smoothLookDirection = Vector3.Lerp(
                smoothLookDirection,
                movementDirection,
                Time.deltaTime * directionSmooth
            );
        }

        // -------------------------------
        // ROTATION (SLOPE ALIGNED)
        // -------------------------------
        if (smoothLookDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(smoothLookDirection, groundNormal);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // -------------------------------
        // MOVEMENT WITH INERTIA
        // -------------------------------
        float gearSpeed = gearSystem.GetSpeedForGear();

        Vector3 targetVelocity = hasMovementInput
            ? movementDirection * gearSpeed
            : Vector3.zero;

        targetVelocity.y = -4f;

        currentVelocity = Vector3.Lerp(
            currentVelocity,
            targetVelocity,
            Time.deltaTime * (hasMovementInput ? directionSmooth : deceleration)
        );

        float fuelMultiplier = gearSystem.GetFuelMultiplierForGear();
        fuelSystem.DrainFuel(hasMovementInput, fuelMultiplier);

        controller.Move(currentVelocity * Time.deltaTime);
    }
}
