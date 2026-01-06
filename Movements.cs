using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Movements : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 20f;
    public float acceleration = 12f;

    [Header("Rotation")]
    public float yawSensitivity = 5f;

    [Header("Boost")]
    public float boostMultiplier = 2.5f;
    public float maxBoostEnergy = 100f;
    public float boostDrainRate = 30f;
    public float boostRechargeRate = 15f;
    public float rechargeDelay = 1f;

    private Rigidbody rb;
    private Vector3 inputVector;

    private float currentBoost;
    private bool boosting = false;
    private float cooldown;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentBoost = maxBoostEnergy;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        inputVector = new Vector3(
            Input.GetAxisRaw("Horizontal"),
            0,
            Input.GetAxisRaw("Vertical")
        ).normalized;

        HandleBoostLogic();
    }

    void FixedUpdate()
    {
        Move();
        Rotate();
    }

    // ----------------------------
    // Movement
    // ----------------------------
    void Move()
    {
        float speed = boosting ? moveSpeed * boostMultiplier : moveSpeed;

        Vector3 desired = transform.TransformDirection(inputVector) * speed;

        Vector3 newVel = Vector3.Lerp(
            rb.linearVelocity,
            new Vector3(desired.x, rb.linearVelocity.y, desired.z),
            Time.fixedDeltaTime * acceleration
        );

        rb.linearVelocity = newVel;
    }

    // ----------------------------
    // Mouse Rotation (Yaw Only)
    // ----------------------------
    void Rotate()
    {
        float mouseX = Input.GetAxis("Mouse X");
        rb.AddTorque(Vector3.up * mouseX * yawSensitivity, ForceMode.Acceleration);
    }

    // ----------------------------
    // Boost Logic
    // ----------------------------
    void HandleBoostLogic()
    {
        if (Input.GetKey(KeyCode.Space) && cooldown <= 0f && currentBoost >= maxBoostEnergy)
        {
            boosting = true;
            currentBoost -= boostDrainRate * Time.deltaTime;

            if (currentBoost <= 0)
            {
                currentBoost = 0;
                boosting = false;
                cooldown = rechargeDelay;
            }
        }
        else
        {
            boosting = false;

            if (cooldown > 0)
                cooldown -= Time.deltaTime;

            if (cooldown <= 0 && currentBoost < maxBoostEnergy)
            {
                currentBoost += boostRechargeRate * Time.deltaTime;
                currentBoost = Mathf.Clamp(currentBoost, 0, maxBoostEnergy);
            }
        }
    }
}
