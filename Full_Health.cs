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

    [Header("Broken State")]
    public GameObject brokenVFX;

    [Header("Script Disable Control")]
    [Tooltip("Scripts that should NOT be disabled on death")]
    public MonoBehaviour[] scriptsToKeepEnabled;

    [Header("Camera Shake")]
    public bool shakeOnDamage = false;
    public bool shakeOnDeath = false;
    public CameraShake cameraShake;
    public float shakeIntensity = 0.15f;
    public float shakeDuration = 0.2f;

    private float currentHealth;
    private bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;

        if (brokenVFX != null)
            brokenVFX.SetActive(false);
    }

    // --------------------------------------------------
    // DAMAGE ENTRY POINT
    // --------------------------------------------------
    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead || amount <= 0f) return;

        currentHealth -= amount;

        if (shakeOnDamage && cameraShake != null)
            cameraShake.Shake(shakeIntensity, shakeDuration);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die(hitPoint, hitNormal);
        }
    }

    // --------------------------------------------------
    // DEATH HANDLING
    // --------------------------------------------------
    void Die(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (isDead) return;
        isDead = true;

        DisableAllBehaviourScripts();

        if (brokenVFX != null)
            brokenVFX.SetActive(true);

        if (deathVFX != null)
        {
            Quaternion rot = Quaternion.LookRotation(hitNormal);
            GameObject vfx = Instantiate(deathVFX, hitPoint, rot);
            Destroy(vfx, deathVfxLifeTime);
        }

        if (deathSound != null)
        {
            AudioSource.PlayClipAtPoint(
                deathSound,
                hitPoint,
                deathVolume
            );
        }

        if (shakeOnDeath && cameraShake != null)
            cameraShake.Shake(shakeIntensity, shakeDuration);

        if (destroyOnDeath)
            StartCoroutine(DestroyAfterDelay());
    }

    // --------------------------------------------------
    // AUTO SCRIPT DISABLING (THE MAGIC)
    // --------------------------------------------------
    void DisableAllBehaviourScripts()
    {
        MonoBehaviour[] allScripts = GetComponents<MonoBehaviour>();

        foreach (var script in allScripts)
        {
            if (script == this) continue; // keep Health alive

            if (IsScriptWhitelisted(script)) continue;

            script.enabled = false;
        }
    }

    bool IsScriptWhitelisted(MonoBehaviour script)
    {
        if (scriptsToKeepEnabled == null) return false;

        foreach (var keep in scriptsToKeepEnabled)
        {
            if (script == keep)
                return true;
        }

        return false;
    }

    // --------------------------------------------------
    // DELAYED DESTROY
    // --------------------------------------------------
    IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}
