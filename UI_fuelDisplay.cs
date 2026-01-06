using UnityEngine;

public class FuelGaugeUI : MonoBehaviour
{
    [Header("Fuel System Reference")]
    public FuelSystem fuelSystem;

    [Header("UI Needle")]
    public RectTransform needle;  // the UI fuel needle object

    [Header("Needle Rotation Settings")]
    [Tooltip("Angle when fuel is FULL")]
    public float fullAngle = -30f;

    [Tooltip("Angle when fuel is EMPTY")]
    public float emptyAngle = -210f;

    [Tooltip("How smooth the needle moves")]
    public float needleSmooth = 8f;

    private float currentNeedleAngle;

    void Start()
    {
        currentNeedleAngle = fullAngle;
    }

    void Update()
    {
        if (fuelSystem == null || needle == null) return;

        // 1️⃣ Normalize fuel (0 to 1)
        float fuelPercent = fuelSystem.currentFuel / fuelSystem.maxFuel;

        // 2️⃣ Convert fuel percentage → angle
        float targetAngle = Mathf.Lerp(emptyAngle, fullAngle, fuelPercent);

        // 3️⃣ Smooth needle movement
        currentNeedleAngle = Mathf.Lerp(
            currentNeedleAngle,
            targetAngle,
            Time.deltaTime * needleSmooth
        );

        // 4️⃣ Apply rotation
        needle.localRotation = Quaternion.Euler(0f, 0f, currentNeedleAngle);
    }
}
