using UnityEngine;

/// <summary>
/// Ultra-stable TPS camera that stays behind the craft with NO jitter.
/// It uses a clean follow + yaw align system.
/// </summary>
public class TPSStableCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Offsets")]
    public float distance = 10f;
    public float height = 4f;
    public float shoulderOffset = 0f;

    [Header("Smoothing")]
    public float positionSmooth = 8f;
    public float rotationSmooth = 8f;

    [Header("Look At")]
    public Vector3 lookOffset = new Vector3(0, 1f, 0);

    private float currentYaw;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("TPSStableCamera: No target assigned.");
            enabled = false;
            return;
        }

        // Camera yaw starts synced to craft yaw
        currentYaw = target.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (!target) return;

        // -------------------------
        // 1. Read target Y rotation
        // -------------------------
        float targetYaw = target.eulerAngles.y;

        // -------------------------------------------
        // 2. Smoothly MATCH camera yaw to craft yaw
        //    (rotation follows ONE variable ONLY)
        // -------------------------------------------
        currentYaw = Mathf.LerpAngle(currentYaw, targetYaw, rotationSmooth * Time.deltaTime);

        Quaternion camRotation = Quaternion.Euler(0f, currentYaw, 0f);

        // -------------------------------------------
        // 3. Compute target position BEHIND the craft
        // -------------------------------------------
        Vector3 targetPos =
            target.position
            - camRotation * Vector3.forward * distance    // behind
            + Vector3.up * height                         // above
            + target.right * shoulderOffset;              // shoulder offset (optional)

        // -------------------------------------------
        // 4. Smooth the camera movement (but NOT twice)
        // -------------------------------------------
        transform.position = Vector3.Lerp(
            transform.position,
            targetPos,
            positionSmooth * Time.deltaTime
        );

        // -------------------------------------------
        // 5. Look at the craft (with offset)
        // -------------------------------------------
        Vector3 lookPoint = target.position + lookOffset;

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            Quaternion.LookRotation(lookPoint - transform.position),
            rotationSmooth * Time.deltaTime
        );
    }
}
