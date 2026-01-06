using UnityEngine;
using System.Collections;   // 🔥 REQUIRED for IEnumerator

public class HoverCraftCannonShooter : MonoBehaviour
{
    [Header("Cannon Setup")]
    public Transform muzzlePoint;
    public GameObject bulletPrefab;

    [Header("Shooting Settings")]
    public float fireRate = 0.2f;

    [Header("Muzzle Flash Timing")]
    public float muzzleFlashDuration = 0.08f;

    [Header("VFX")]
    public GameObject muzzleFlash; // SCENE OBJECT (child of muzzlePoint)

    [Header("Audio (Optional)")]
    public AudioSource shootAudio;

    private float nextFireTime;

    void Start()
    {
        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            StartCoroutine(Shoot());
            nextFireTime = Time.time + fireRate;
        }
    }

    IEnumerator Shoot()
    {
        // -----------------------------
        // ENABLE MUZZLE FLASH FIRST
        // -----------------------------
        if (muzzleFlash != null)
            muzzleFlash.SetActive(true);

        // -----------------------------
        // Spawn bullet (CORRECT ROTATION)
        // -----------------------------
        GameObject bullet = Instantiate(
            bulletPrefab,
            muzzlePoint.position,
            muzzlePoint.rotation
        );

        BulletProjectile projectile = bullet.GetComponent<BulletProjectile>();

        // ✅ CORRECT DIRECTION
        projectile.Init(muzzlePoint.forward);

        // -----------------------------
        // Audio
        // -----------------------------
        if (shootAudio != null)
            shootAudio.Play();

        // -----------------------------
        // Wait → disable muzzle flash
        // -----------------------------
        yield return new WaitForSeconds(muzzleFlashDuration);

        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);
    }
}
