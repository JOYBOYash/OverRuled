using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SpaceCraftDirectionalController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 12f;
    public float directionSmooth = 8f;
    public float rotationSpeed = 10f;
    public float inputDeadZone = 0.1f;
    public float deceleration = 5f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 3f;
    public float mouseLookDeadZone = 0.01f;

    [Header("Hover Settings")]
    [Tooltip("Desired distance between the CharacterController bottom and the ground.")]
    public float hoverHeight = 1.5f;

    [Tooltip("Maximum distance below the craft to search for the ground.")]
    public float groundCheckDistance = 6f;

    [Tooltip("Layer mask used to identify the ground.")]
    public LayerMask groundLayer;

    [Tooltip("How quickly the craft corrects its height toward the target hover height.")]
    public float hoverCorrectionSpeed = 12f;

    [Tooltip("Maximum upward/downward correction speed while maintaining hover height.")]
    public float maxHoverVerticalSpeed = 25f;

    [Tooltip("Extra ray distance used when moving quickly over a sudden drop.")]
    public float forwardGroundLookAhead = 2f;

    [Tooltip("How far ahead of the craft the look-ahead ray searches for lower terrain.")]
    public float lookAheadGroundCheckDistance = 8f;

    [Header("Slope Alignment")]
    public float slopeAlignSpeed = 10f;

    [Header("References")]
    public Transform cameraTransform;

    private CharacterController controller;
    private GearSystem gearSystem;
    private FuelSystem fuelSystem;

    private Vector3 smoothLookDirection;
    private Vector3 groundNormal = Vector3.up;
    private Vector3 currentVelocity = Vector3.zero;

    private bool hasGround;
    private RaycastHit groundHit;
    private float targetHoverWorldY;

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

    void HandleGroundAlignment()
    {
        Vector3 rayOrigin = GetGroundProbeOrigin();

        hasGround = Physics.Raycast(
            rayOrigin,
            Vector3.down,
            out groundHit,
            groundCheckDistance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        // If the craft is approaching a sharp drop, look ahead for the lower
        // surface so the hover controller starts descending before it reaches
        // the edge instead of becoming airborne.
        if (!hasGround && forwardGroundLookAhead > 0f)
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;

            if (flatForward.sqrMagnitude > 0.0001f)
            {
                flatForward.Normalize();
                Vector3 lookAheadOrigin = rayOrigin + flatForward * forwardGroundLookAhead;

                hasGround = Physics.Raycast(
                    lookAheadOrigin,
                    Vector3.down,
                    out groundHit,
                    lookAheadGroundCheckDistance,
                    groundLayer,
                    QueryTriggerInteraction.Ignore
                );
            }
        }

        if (hasGround)
        {
            float controllerBottomOffset = controller.height * 0.5f - controller.radius;

            // The primary ray is 0.25 units above the CharacterController
            // center, so convert the hit point into the desired controller
            // center height rather than using the ray distance directly.
            targetHoverWorldY =
                groundHit.point.y +
                controllerBottomOffset +
                hoverHeight;

            groundNormal = Vector3.Slerp(
                groundNormal,
                groundHit.normal,
                1f - Mathf.Exp(-slopeAlignSpeed * Time.deltaTime)
            );
        }
        else
        {
            targetHoverWorldY = float.NaN;

            groundNormal = Vector3.Slerp(
                groundNormal,
                Vector3.up,
                1f - Mathf.Exp(-slopeAlignSpeed * Time.deltaTime)
            );
        }
    }

    void HandleMovementAndRotation()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool hasMovementInput =
            Mathf.Abs(h) > inputDeadZone || Mathf.Abs(v) > inputDeadZone;

        if (fuelSystem != null && fuelSystem.isOutOfFuel)
        {
            currentVelocity.x = 0f;
            currentVelocity.z = 0f;
            currentVelocity.y = GetHoverVerticalVelocity();
            controller.Move(currentVelocity * Time.deltaTime);
            return;
        }

        Vector3 camForward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        camForward.y = 0f;
        camForward = camForward.sqrMagnitude > 0.0001f ? camForward.normalized : transform.forward;

        Vector3 camRight = cameraTransform != null ? cameraTransform.right : transform.right;
        camRight.y = 0f;
        camRight = camRight.sqrMagnitude > 0.0001f ? camRight.normalized : transform.right;

        Vector3 movementDirection = (camForward * v + camRight * h);
        if (movementDirection.sqrMagnitude > 1f)
            movementDirection.Normalize();

        float mouseX = Input.GetAxis("Mouse X");
        bool mouseActive = Mathf.Abs(mouseX) > mouseLookDeadZone;

        if (mouseActive)
        {
            Quaternion mouseRotation =
                Quaternion.AngleAxis(mouseX * mouseSensitivity, groundNormal);

            smoothLookDirection = mouseRotation * smoothLookDirection;
        }
        else if (hasMovementInput && movementDirection.sqrMagnitude > 0.0001f)
        {
            Vector3 desiredLookDirection = Vector3.ProjectOnPlane(movementDirection, groundNormal).normalized;

            smoothLookDirection = Vector3.Slerp(
                smoothLookDirection,
                desiredLookDirection,
                1f - Mathf.Exp(-directionSmooth * Time.deltaTime)
            );
        }

        if (smoothLookDirection.sqrMagnitude > 0.0001f)
        {
            Vector3 alignedLookDirection = Vector3.ProjectOnPlane(smoothLookDirection, groundNormal);

            if (alignedLookDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(
                    alignedLookDirection.normalized,
                    groundNormal
                );

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    1f - Mathf.Exp(-rotationSpeed * Time.deltaTime)
                );
            }
        }

        float gearSpeed = gearSystem != null ? gearSystem.GetSpeedForGear() : moveSpeed;

        Vector3 desiredHorizontalVelocity = hasMovementInput
            ? movementDirection * gearSpeed
            : Vector3.zero;

        Vector3 currentHorizontalVelocity = new Vector3(
            currentVelocity.x,
            0f,
            currentVelocity.z
        );

        float horizontalSmooth = hasMovementInput ? directionSmooth : deceleration;

        currentHorizontalVelocity = Vector3.Lerp(
            currentHorizontalVelocity,
            desiredHorizontalVelocity,
            1f - Mathf.Exp(-horizontalSmooth * Time.deltaTime)
        );

        currentVelocity.x = currentHorizontalVelocity.x;
        currentVelocity.z = currentHorizontalVelocity.z;
        currentVelocity.y = GetHoverVerticalVelocity();

        if (fuelSystem != null && gearSystem != null)
        {
            fuelSystem.DrainFuel(
                hasMovementInput,
                gearSystem.GetFuelMultiplierForGear()
            );
        }

        controller.Move(currentVelocity * Time.deltaTime);
    }

    float GetHoverVerticalVelocity()
    {
        if (!hasGround || float.IsNaN(targetHoverWorldY))
        {
            // Only fall when there is genuinely no terrain within the probe
            // range. This prevents the old fixed -4f velocity from making the
            // craft constantly lose altitude on normal terrain transitions.
            return Mathf.MoveTowards(
                currentVelocity.y,
                -9.81f,
                20f * Time.deltaTime
            );
        }

        float verticalError = targetHoverWorldY - transform.position.y;
        float targetVerticalVelocity = verticalError * hoverCorrectionSpeed;

        return Mathf.Clamp(
            targetVerticalVelocity,
            -maxHoverVerticalSpeed,
            maxHoverVerticalSpeed
        );
    }

    Vector3 GetGroundProbeOrigin()
    {
        // Start slightly above the craft center so the probe remains reliable
        // while cresting slopes or small terrain bumps.
        return transform.position + Vector3.up * 0.25f;
    }

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            return;

        Vector3 origin = GetGroundProbeOrigin();

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(origin, origin + Vector3.down * groundCheckDistance);

        if (forwardGroundLookAhead > 0f)
        {
            Vector3 flatForward = transform.forward;
            flatForward.y = 0f;

            if (flatForward.sqrMagnitude > 0.0001f)
            {
                flatForward.Normalize();
                Vector3 ahead = origin + flatForward * forwardGroundLookAhead;

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(
                    ahead,
                    ahead + Vector3.down * lookAheadGroundCheckDistance
                );
            }
        }
    }
}
