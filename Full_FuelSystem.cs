using UnityEngine;

public class FuelSystem : MonoBehaviour
{
    [Header("Fuel Settings")]
    public float maxFuel = 100f;
    public float currentFuel = 100f;
    public float fuelDrainRate = 5f; // fuel per second while moving

    [Header("Status")]
    public bool isOutOfFuel => currentFuel <= 0.01f;

    public void DrainFuel(bool craftIsMoving, float multiplier = 1f)
    {
        if (!craftIsMoving || isOutOfFuel) return;

        currentFuel -= (fuelDrainRate * multiplier) * Time.deltaTime;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }


    public void Refuel(float amount)
    {
        currentFuel += amount;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }

    public void RefuelFull()
    {
        currentFuel = maxFuel;
    }

}
