using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 80f;
    public float lifeTime = 5f;

    [Header("Impact Effects (Layer Based)")]
    public ImpactEffect[] impactEffects;

    [Header("Raycast Settings")]
    public LayerMask hitMask;

    [Header("Damage Settings")]
    public DamageByTag[] damageByTags;

    private Vector3 direction;
    private Vector3 previousPosition;
    private float timer;
    private bool initialized = false;

    // -----------------------------
    // Damage data
    // -----------------------------
    [System.Serializable]
    public class DamageByTag
    {
        public string tag;
        public float damage;
    }

    // -----------------------------
    // Get damage based on hit object
    // -----------------------------
    public float GetDamageFor(GameObject hitObject)
    {
        foreach (var entry in damageByTags)
        {
            if (hitObject.CompareTag(entry.tag))
                return entry.damage;
        }

        return 0f;
    }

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

        Vector3 nextPosition = transform.position + direction * speed * Time.deltaTime;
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
        previousPosition = transform.position;

        timer += Time.deltaTime;
        if (timer >= lifeTime)
            Destroy(gameObject);
    }

    // ----------------------------------------------------
    // IMPACT HANDLING
    // ----------------------------------------------------
    void HandleImpact(RaycastHit hit)
    {
        int hitLayer = hit.collider.gameObject.layer;

        // 1️⃣ Impact VFX + audio
        foreach (var effect in impactEffects)
        {
            if ((effect.layers.value & (1 << hitLayer)) != 0)
            {
                PlayImpactEffect(effect, hit);
                break;
            }
        }

        // 2️⃣ Damage
        Health health = hit.collider.GetComponentInParent<Health>();
        if (health != null)
        {
            float damage = GetDamageFor(hit.collider.gameObject);
            health.TakeDamage(
                damage,
                hit.point,
                hit.normal
            );
        }

        Destroy(gameObject);
    }

    // ----------------------------------------------------
    // VFX + AUDIO
    // ----------------------------------------------------
    void PlayImpactEffect(ImpactEffect effect, RaycastHit hit)
    {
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
