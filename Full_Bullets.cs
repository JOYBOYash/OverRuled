using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 80f;
    public float lifeTime = 5f;

    [Header("Impact Effects (Layer Based)")]
    public ImpactEffect[] impactEffects;

    [Header("Raycast Settings")]
    public LayerMask hitMask; // union of all hittable layers

    private Vector3 direction;
    private Vector3 previousPosition;
    private float timer;
    private bool initialized = false;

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

        Vector3 rayDir = nextPosition - previousPosition;
        float rayDistance = rayDir.magnitude;

        if (rayDistance > 0f &&
            Physics.Raycast(
                previousPosition,
                rayDir.normalized,
                out RaycastHit hit,
                rayDistance,
                hitMask
            ))
        {
            HandleImpact(hit);
            return;
        }

        transform.position = nextPosition;
        previousPosition = currentPosition;

        timer += Time.deltaTime;
        if (timer >= lifeTime)
            Destroy(gameObject);
    }

    // ----------------------------------------------------
    // IMPACT HANDLING (LAYER-DRIVEN)
    // ----------------------------------------------------
    void HandleImpact(RaycastHit hit)
    {
        int hitLayer = hit.collider.gameObject.layer;

        foreach (var effect in impactEffects)
        {
            if ((effect.layers.value & (1 << hitLayer)) != 0)
            {
                PlayImpactEffect(effect, hit);
                break; // only one effect per hit
            }
        }

        Destroy(gameObject);
    }

    // ----------------------------------------------------
    // VFX + AUDIO
    // ----------------------------------------------------
    void PlayImpactEffect(ImpactEffect effect, RaycastHit hit)
    {
        // VFX
        if (effect.impactVFX != null)
        {
            Quaternion rotation = Quaternion.LookRotation(hit.normal);
            GameObject vfx = Instantiate(
                effect.impactVFX,
                hit.point,
                rotation
            );

            Destroy(vfx, effect.vfxLifeTime);
        }

        // Audio
        if (effect.impactAudio != null)
        {
            AudioSource.PlayClipAtPoint(
                effect.impactAudio,
                hit.point,
                effect.audioVolume
            );
        }
    }
}
