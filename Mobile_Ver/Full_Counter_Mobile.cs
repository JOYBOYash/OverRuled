using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SpaceCraftDirectionalControllerMobile : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float directionSmooth = 8f;
    public float rotationSpeed = 10f;
    public float inputDeadZone = 0.1f;

    [Header("Slope Alignment")]
    public float slopeAlignSpeed = 10f;   // how fast craft rotates to match slope
    public float groundCheckDistance = 2f;
    public LayerMask groundLayer;

    [Header("References")]
    public Joystick joystick;
    public Transform cameraTransform;
    private GearSystem gearSystem;


    private CharacterController controller;
    private Vector3 smoothInputDirection = Vector3.forward;
    private Vector3 groundNormal = Vector3.up;

    private Vector3 currentVelocity = Vector3.zero;
    public float deceleration = 5f;   // how fast the craft slows down
    
    private FuelSystem fuelSystem;


    void Start()
    {   
        fuelSystem = GetComponent<FuelSystem>();
        controller = GetComponent<CharacterController>();
        gearSystem = GetComponent<GearSystem>();

        smoothInputDirection = transform.forward;
    }

    void Update()
    {
        HandleGroundAlignment();
        HandleMovementAndRotation();
    }

    // -------------------------------------------------------------------
    // 1️⃣ Slope detection and normal smoothing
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
            // fallback to upright
            groundNormal = Vector3.Lerp(
                groundNormal,
                Vector3.up,
                Time.deltaTime * slopeAlignSpeed
            );
        }
    }

    // -------------------------------------------------------------------
    // 2️⃣ Movement + Rotation
    // -------------------------------------------------------------------
void HandleMovementAndRotation()
{
    float h = joystick.Horizontal;
    float v = joystick.Vertical;

    bool hasInput = Mathf.Abs(h) > inputDeadZone || Mathf.Abs(v) > inputDeadZone;

    if (fuelSystem.isOutOfFuel)
    {
        // No fuel → cannot move, just apply gravity
        controller.Move(Vector3.down * 4f * Time.deltaTime);
        return;
    }


    // -------------------------------------------------------------------
    // 1️⃣ CAMERA-RELATIVE DIRECTION (unchanged)
    // -------------------------------------------------------------------
    Vector3 camForward = cameraTransform.forward;
    camForward.y = 0;
    camForward.Normalize();

    Vector3 camRight = cameraTransform.right;
    camRight.y = 0;
    camRight.Normalize();

    Vector3 rawDirection = (camForward * v + camRight * h).normalized;

    // -------------------------------------------------------------------
    // 2️⃣ Smooth input direction (unchanged)
    // -------------------------------------------------------------------
    if (hasInput)
    {
        smoothInputDirection = Vector3.Lerp(
            smoothInputDirection,
            rawDirection,
            Time.deltaTime * directionSmooth
        );
    }
    else
    {
        // No joystick input → direction fades out, but VERY smoothly
        smoothInputDirection = Vector3.Lerp(
            smoothInputDirection,
            Vector3.zero,
            Time.deltaTime * deceleration
        );
    }

    // -------------------------------------------------------------------
    // If direction nearly zero, just apply downward force (no hard stop)
    // -------------------------------------------------------------------
    if (smoothInputDirection.sqrMagnitude < 0.0001f)
    {
        // Apply gravity only
        currentVelocity = Vector3.Lerp(
            currentVelocity,
            Vector3.down * 4f,
            Time.deltaTime * deceleration
        );

        controller.Move(currentVelocity * Time.deltaTime);
        return;
    }

    // -------------------------------------------------------------------
    // 3️⃣ ROTATION (unchanged) – still aligns to ground slope
    // -------------------------------------------------------------------
    Quaternion targetRotation = Quaternion.LookRotation(smoothInputDirection, groundNormal);

    transform.rotation = Quaternion.Slerp(
        transform.rotation,
        targetRotation,
        rotationSpeed * Time.deltaTime
    );

    // -------------------------------------------------------------------
    // 4️⃣ MOVEMENT WITH INERTIA / DRIFT (NEW)
    // -------------------------------------------------------------------
    float gearSpeed = gearSystem.GetSpeedForGear();
    Vector3 targetVelocity = transform.forward * gearSpeed;

    targetVelocity.y = -4f;

    // Smoothly blend toward or away from movement
    currentVelocity = Vector3.Lerp(
        currentVelocity,
        targetVelocity,
        Time.deltaTime * (hasInput ? directionSmooth : deceleration)
    );

    float fuelMultiplier = gearSystem.GetFuelMultiplierForGear();
    fuelSystem.DrainFuel(hasInput, fuelMultiplier);
    controller.Move(currentVelocity * Time.deltaTime);
}

}