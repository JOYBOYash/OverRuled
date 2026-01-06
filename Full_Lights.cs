using UnityEngine;

public class MovementLightsController : MonoBehaviour
{
    [Header("Lights to Control")]
    public Light[] craftLights;

    [Header("Joystick Reference (Optional)")]
    public Joystick joystick;

    [Header("Gear Reference")]
    public GearSystem gearSystem;

    [Header("Input Settings")]
    public float inputDeadZone = 0.01f;

    [Header("Gear Colors")]
    public Color gear1Color = Color.white;
    public Color gear2Color = Color.cyan;
    public Color gear3Color = new Color(0.3f, 0.3f, 1f); // soft blue
    public Color gear4Color = new Color(1f, 0f, 1f);     // purple/magenta

    void Start()
    {
        foreach (var light in craftLights)
        {
            if (light != null)
                light.enabled = false;
        }
    }

    void Update()
    {
        bool joystickMoving = false;

        // -------------------------------
        // Joystick input (if assigned)
        // -------------------------------
        if (joystick != null)
        {
            joystickMoving =
                Mathf.Abs(joystick.Horizontal) > inputDeadZone ||
                Mathf.Abs(joystick.Vertical) > inputDeadZone;
        }

        // -------------------------------
        // Keyboard (WASD) input
        // -------------------------------
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        bool keyboardMoving =
            Mathf.Abs(h) > inputDeadZone ||
            Mathf.Abs(v) > inputDeadZone;

        // -------------------------------
        // Final movement detection
        // -------------------------------
        bool isMoving = joystickMoving || keyboardMoving;

        foreach (var light in craftLights)
        {
            if (light == null) continue;

            light.enabled = isMoving;

            if (isMoving)
                UpdateLightColor(light);
        }
    }

    void UpdateLightColor(Light targetLight)
    {
        switch (gearSystem.currentGear)
        {
            case 1:
                targetLight.color = gear1Color;
                break;
            case 2:
                targetLight.color = gear2Color;
                break;
            case 3:
                targetLight.color = gear3Color;
                break;
            case 4:
                targetLight.color = gear4Color;
                break;
        }
    }
}
