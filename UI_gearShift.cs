using UnityEngine;
using UnityEngine.UI;

public class GearShiftUI : MonoBehaviour
{
    [Header("Gear System Reference")]
    public GearSystem gearSystem;

    [Header("UI Gear Buttons")]
    public Button gear1Btn;
    public Button gear2Btn;
    public Button gear3Btn;
    public Button gear4Btn;

    [Header("Highlight Panels (for animation)")]
    public GameObject gear1Highlight;
    public GameObject gear2Highlight;
    public GameObject gear3Highlight;
    public GameObject gear4Highlight;

    [Header("Trails Per Gear")]
    public GameObject gear1Trail;
    public GameObject gear2Trail;
    public GameObject gear3Trail;
    public GameObject gear4Trail;

    [Header("Keyboard Settings")]
    public KeyCode cycleGearKey = KeyCode.G;

    [Header("Particle Simulation Control")]
    public ParticleSystem targetParticleSystem;

    [Header("Simulation Speed Per Gear")]
    public float gear1SimSpeed = 1f;
    public float gear2SimSpeed = 1.2f;
    public float gear3SimSpeed = 1.5f;
    public float gear4SimSpeed = 2f;

    private int currentGear = 1;
    private const int MAX_GEAR = 4;

    void Start()
    {
        gear1Btn.onClick.AddListener(() => SetGear(1));
        gear2Btn.onClick.AddListener(() => SetGear(2));
        gear3Btn.onClick.AddListener(() => SetGear(3));
        gear4Btn.onClick.AddListener(() => SetGear(4));

        SetGear(1);
    }

    void Update()
    {
        HandleKeyboardGearCycle();
    }

    // ----------------------------------------------------
    // 1️⃣ Keyboard Gear Cycling
    // ----------------------------------------------------
    void HandleKeyboardGearCycle()
    {
        if (Input.GetKeyDown(cycleGearKey))
        {
            int nextGear = currentGear + 1;
            if (nextGear > MAX_GEAR)
                nextGear = 1;

            SetGear(nextGear);
        }
    }

    // ----------------------------------------------------
    // 2️⃣ Core Gear Setter (Single Source of Truth)
    // ----------------------------------------------------
    public void SetGear(int g)
    {
        currentGear = Mathf.Clamp(g, 1, MAX_GEAR);

        gearSystem.SetGear(currentGear);
        ApplyParticleSimulationSpeed(currentGear);
        UpdateGearVisuals(currentGear);
    }

    // ----------------------------------------------------
    // 3️⃣ Particle Simulation Speed Logic
    // ----------------------------------------------------
    void ApplyParticleSimulationSpeed(int gear)
    {
        if (targetParticleSystem == null)
            return;

        var main = targetParticleSystem.main;

        float simSpeed = 1f;

        switch (gear)
        {
            case 1:
                simSpeed = gear1SimSpeed;
                break;
            case 2:
                simSpeed = gear2SimSpeed;
                break;
            case 3:
                simSpeed = gear3SimSpeed;
                break;
            case 4:
                simSpeed = gear4SimSpeed;
                break;
        }

        main.simulationSpeed = simSpeed;
    }

    // ----------------------------------------------------
    // 4️⃣ UI + Trail Updates (Unchanged)
    // ----------------------------------------------------
    void UpdateGearVisuals(int gear)
    {
        gear1Highlight.SetActive(gear == 1);
        gear2Highlight.SetActive(gear == 2);
        gear3Highlight.SetActive(gear == 3);
        gear4Highlight.SetActive(gear == 4);

        gear1Trail.SetActive(gear == 1);
        gear2Trail.SetActive(gear == 2);
        gear3Trail.SetActive(gear == 3);
        gear4Trail.SetActive(gear == 4);
    }
}
