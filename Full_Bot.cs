using UnityEngine;

public class BotShooterAI : MonoBehaviour
{
    [Header("Target Settings")]
    public string playerTag = "Player";
    public float detectionRadius = 40f;
    public float rotationSpeed = 6f;

    [Header("Facing Offset (MODEL ALIGNMENT)")]
    [Tooltip("Yaw offset in degrees to fix model forward direction")]
    public float facingYawOffset = 0f;

    public Animator animator;

    [Header("Shooting Settings")]
    public Transform muzzlePoint;
    public GameObject bulletPrefab;
    public float fireRate = 0.4f;

    [Header("Recoil Settings")]
    public float recoilDistance = 0.12f;
    public float recoilReturnSpeed = 12f;
    public float recoilKickSpeed = 1f; // strength multiplier

    [Header("Muzzle VFX (IN-SCENE OBJECT)")]
    public GameObject muzzleFlashObject;
    public float muzzleFlashDuration = 0.05f;

    [Header("SFX")]
    public AudioSource shootAudio;

    [Header("Line of Sight")]
    public LayerMask obstructionMask;

    private Transform player;
    private float nextFireTime;

    // recoil state
    private Vector3 originalLocalPosition;
    private Vector3 recoilOffset;

    // cached facing rotation
    private Quaternion currentFacingRotation;

    void Start()
    {
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
            player = playerObj.transform;

        originalLocalPosition = transform.localPosition;

        if (muzzleFlashObject != null)
            muzzleFlashObject.SetActive(false);
    }

  void Update()
{
    if (player == null)
    {
        SetInZone(false);
        return;
    }

    float distance = Vector3.Distance(transform.position, player.position);

    if (distance > detectionRadius)
    {
        SetInZone(false);
        return;
    }

    SetInZone(true);

    RotateTowardsPlayer();
    HandleRecoilReturn();

    if (HasLineOfSight() && Time.time >= nextFireTime)
    {
        Shoot();
        nextFireTime = Time.time + fireRate;
    }
}


void SetInZone(bool value)
{
    if (animator != null)
        animator.SetBool("InZone", value);
}

    // --------------------------------------------------
    // ROTATION WITH FIXED FACING OFFSET
    // --------------------------------------------------
    void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        Quaternion offsetRotation = Quaternion.Euler(0f, facingYawOffset, 0f);

        currentFacingRotation = lookRotation * offsetRotation;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            currentFacingRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    // --------------------------------------------------
    // LINE OF SIGHT
    // --------------------------------------------------
    bool HasLineOfSight()
    {
        if (obstructionMask == 0) return true;

        Vector3 origin = muzzlePoint.position;
        Vector3 dir = (player.position - origin).normalized;

        if (Physics.Raycast(origin, dir, out RaycastHit hit, detectionRadius, obstructionMask))
            return hit.collider.CompareTag(playerTag);

        return true;
    }

    // --------------------------------------------------
    // SHOOTING
    // --------------------------------------------------
    void Shoot()
    {
        // Bullet
        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzlePoint.position,
            Quaternion.identity
        );

        BulletProjectile projectile = bullet.GetComponent<BulletProjectile>();
        if (projectile != null)
            projectile.Init(muzzlePoint.forward);

        // Muzzle VFX (SET ACTIVE / INACTIVE)
        if (muzzleFlashObject != null)
        {
            StopAllCoroutines();
            muzzleFlashObject.SetActive(true);
            Invoke(nameof(DisableMuzzleFlash), muzzleFlashDuration);
        }

        // SFX
        if (shootAudio != null)
            shootAudio.Play();

        // Recoil
        ApplyRecoil();
    }

    void DisableMuzzleFlash()
    {
        if (muzzleFlashObject != null)
            muzzleFlashObject.SetActive(false);
    }

    // --------------------------------------------------
    // RECOIL LOGIC (OPPOSITE TO FACING OFFSET)
    // --------------------------------------------------
    void ApplyRecoil()
    {
        // true visual forward (after offset)
        Vector3 visualForward = currentFacingRotation * Vector3.forward;

        // recoil opposite to where the bot is facing
        Vector3 recoilDir = -visualForward;

        recoilOffset += recoilDir * recoilDistance * recoilKickSpeed;
        recoilOffset = Vector3.ClampMagnitude(recoilOffset, recoilDistance);
    }

    void HandleRecoilReturn()
    {
        recoilOffset = Vector3.Lerp(
            recoilOffset,
            Vector3.zero,
            recoilReturnSpeed * Time.deltaTime
        );

        transform.localPosition = originalLocalPosition + recoilOffset;
    }

    // --------------------------------------------------
    // DEBUG
    // --------------------------------------------------
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
