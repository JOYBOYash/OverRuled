using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 80f;
    public float lifeTime = 5f;

    [Header("Impact VFX")]
    public GameObject groundImpactVFX;
    public float vfxLifeTime = 2f;

    [Header("Raycast Settings")]
    public LayerMask groundLayer;

    private Vector3 direction;
    private Vector3 previousPosition;
    private float timer;
    private bool initialized = false;

    public AudioSource impactAudio;

    // 🔹 CALLED BY SHOOTER
    public void Init(Vector3 shootDirection)
    {
        direction = shootDirection.normalized;
        previousPosition = transform.position;
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        Vector3 currentPosition = transform.position;
        Vector3 nextPosition = currentPosition + direction * speed * Time.deltaTime;

        Vector3 rayDirection = nextPosition - previousPosition;
        float rayDistance = rayDirection.magnitude;

        if (Physics.Raycast(
            previousPosition,
            rayDirection.normalized,
            out RaycastHit hit,
            rayDistance,
            groundLayer
        ))
        {
            HandleImpact(hit);
            return;
        }

        transform.position = nextPosition;
        previousPosition = currentPosition;

        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    void HandleImpact(RaycastHit hit)
    {
        if (groundImpactVFX != null)
        {
            Quaternion rotation = Quaternion.LookRotation(hit.normal);
            GameObject vfx = Instantiate(
                groundImpactVFX,
                hit.point,
                rotation
            );

            Destroy(vfx, vfxLifeTime);
        }

           if (impactAudio != null)
            impactAudio.Play();

        Destroy(gameObject);
    }
}
