using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HoverForMovement : MonoBehaviour
{
    [Header("Hover Settings")]
    public float hoverHeight = 2f;
    public float rayLength = 4f;
    public float hoverForce = 250f;
    public float hoverSmoothTime = 0.15f;
    public LayerMask groundMask;

    [Header("Optional Tilt (does NOT affect yaw rotation)")]
    public bool tiltToGround = true;
    public float tiltSpeed = 5f;

    [Header("Debug")]
    public bool drawDebug = true;
    public Color rayColor = Color.green;
    public Color targetColor = Color.yellow;

    private Rigidbody rb;
    private float verticalVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        Hover();
    }

    void Hover()
    {
        Vector3 origin = transform.position;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, groundMask))
        {
            float distance = hit.distance;
            float error = hoverHeight - distance;

            // Smooth vertical hover correction
            float correctedVelocity = Mathf.SmoothDamp(
                rb.linearVelocity.y,
                error * 8f,
                ref verticalVelocity,
                hoverSmoothTime
            );

            rb.AddForce(Vector3.up * correctedVelocity * hoverForce, ForceMode.Acceleration);

            // Tilt to match terrain slope ***without interfering with yaw rotation***
            if (tiltToGround)
            {
                Vector3 currentUp = transform.up;
                Vector3 desiredUp = hit.normal;

                Quaternion tilt =
                    Quaternion.FromToRotation(currentUp, desiredUp) * rb.rotation;

                // Preserve yaw → only tilt pitch/roll
                Vector3 euler = tilt.eulerAngles;
                euler.y = rb.rotation.eulerAngles.y;

                Quaternion finalRot = Quaternion.Euler(euler);

                rb.MoveRotation(Quaternion.Slerp(rb.rotation, finalRot, Time.fixedDeltaTime * tiltSpeed));
            }
        }
        else
        {
            rb.AddForce(Physics.gravity * 1.2f, ForceMode.Acceleration);
        }
    }

    void OnDrawGizmos()
    {
        if (!drawDebug) return;

        Gizmos.color = rayColor;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * rayLength);

        Vector3 target = transform.position + Vector3.down * hoverHeight;

        Gizmos.color = targetColor;
        Gizmos.DrawSphere(target, 0.07f);
    }
}
