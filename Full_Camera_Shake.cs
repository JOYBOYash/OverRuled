using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private Vector3 shakeStartLocalPos;
    private Coroutine shakeCoroutine;

    public void Shake(float intensity, float duration)
    {
        // Stop previous shake cleanly
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        // ✅ Capture CURRENT camera position
        shakeStartLocalPos = transform.localPosition;

        shakeCoroutine = StartCoroutine(
            ShakeRoutine(intensity, duration)
        );
    }

    IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            Vector3 offset = Random.insideUnitCircle * intensity;

            // 🔥 Shake relative to CURRENT position
            transform.localPosition = shakeStartLocalPos + offset;

            timer += Time.deltaTime;
            yield return null;
        }

        // ✅ Restore to the exact position before shake
        transform.localPosition = shakeStartLocalPos;
        shakeCoroutine = null;
    }
}
