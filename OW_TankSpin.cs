using UnityEngine;

/// <summary>
/// Rotates the GameObject on the selected axes at the given speed.
/// - Enable the axes you want to rotate in the Inspector.
/// - `speed` is in degrees per second. Negative values reverse rotation.
/// - Choose `rotationSpace` to rotate in Local (Self) or World space.
/// </summary>
public class OW_TankSpin : MonoBehaviour
{
    [Header("Rotation Axes")]
    [Tooltip("Rotate around the X axis (degrees per second)")]
    public bool rotateX = false;
    [Tooltip("Rotate around the Y axis (degrees per second)")]
    public bool rotateY = true;
    [Tooltip("Rotate around the Z axis (degrees per second)")]
    public bool rotateZ = false;

    [Header("Speed")]
    [Tooltip("Rotation speed in degrees per second. Use negative to invert direction.")]
    public float speed = 90f;

    [Header("Space")]
    [Tooltip("Whether to rotate in Local (Self) or World space.")]
    public Space rotationSpace = Space.Self;

    void Update()
    {
        // If no axis selected, do nothing
        if (!rotateX && !rotateY && !rotateZ) return;

        float delta = speed * Time.deltaTime;

        // Rotate each axis independently so the same `speed` applies to each axis selected
        if (rotateX) transform.Rotate(Vector3.right * delta, rotationSpace);
        if (rotateY) transform.Rotate(Vector3.up * delta, rotationSpace);
        if (rotateZ) transform.Rotate(Vector3.forward * delta, rotationSpace);
    }
}
