using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public bool destroyOnDeath = true;
    public float destroyDelay = 2.5f;

    [Header("Death Feedback")]
    public GameObject deathVFX;
    public float deathVfxLifeTime = 2f;
    public AudioClip deathSound;
    public float deathVolume = 1f;

    [Header("Camera Shake")]
    public bool shakeOnDamage = false;
    public bool shakeOnDeath = false;
    public CameraShake cameraShake;
    public float shakeIntensity = 0.15f;
    public float shakeDuration = 0.2f;

    public Animator animator;

    private float currentHealth;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead || amount <= 0f) return;

        currentHealth -= amount;

        if (shakeOnDamage && cameraShake != null)
            cameraShake.Shake(shakeIntensity, shakeDuration);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            StartCoroutine(DieRoutine(hitPoint, hitNormal));
        }
    }

    // --------------------------------------------------
    // DEATH SEQUENCE (ORDERED & SAFE)
    // --------------------------------------------------
    IEnumerator DieRoutine(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead) yield break;
        isDead = true;

        // 1️⃣ Trigger death animation FIRST
        if (animator != null)
            animator.SetTrigger("Dead");

        // 2️⃣ Death VFX
        if (deathVFX != null)
        {
            Quaternion rot = Quaternion.LookRotation(hitNormal);
            GameObject vfx = Instantiate(deathVFX, hitPoint, rot);
            Destroy(vfx, deathVfxLifeTime);
        }

        // 3️⃣ Death SFX
        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, hitPoint, deathVolume);

        // 4️⃣ Camera shake
        if (shakeOnDeath && cameraShake != null)
            cameraShake.Shake(shakeIntensity, shakeDuration);

        // 🔥 Wait ONE frame so Animator processes trigger
        yield return null;

        // 5️⃣ Disable other scripts (Animator stays alive)
        DisableAllOtherScripts();

        // 6️⃣ Destroy after delay
        if (destroyOnDeath)
            yield return new WaitForSeconds(destroyDelay);

        Destroy(gameObject);
    }

    void DisableAllOtherScripts()
    {
        MonoBehaviour[] scripts = GetComponents<MonoBehaviour>();

        foreach (var script in scripts)
        {
            if (script == this) continue;
            if (script == animator) continue; // 🔥 keep animator alive
            script.enabled = false;
        }
    }
}
