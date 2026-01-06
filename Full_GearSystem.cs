using UnityEngine;

public class GearSystem : MonoBehaviour
{
    [Header("Gear Settings")]
    public int currentGear = 1; // Start at Gear 1
    public int maxGear = 4;     // Just 4 gears now

    [Header("Speed Per Gear")]
    public float[] gearSpeeds = new float[] 
    {
        0f,   // index 0 not used
        9f,   // Gear 1 -> Base cruising
        14f,  // Gear 2 -> sporty feel
        18f,  // Gear 3 -> aggressive
        22f   // Gear 4 -> WARP
    };

    [Header("Fuel Drain Multiplier Per Gear")]
    public float[] fuelDrainMultipliers = new float[]
    {
        0f,      // index 0 ignore
        1f,      // normal drain
        1.35f,   // moderate drain
        1.7f,    // noticeable drain
        2.2f     // drains FAST
    };

    public float GetSpeedForGear()
    {
        return gearSpeeds[Mathf.Clamp(currentGear, 1, maxGear)];
    }

    public float GetFuelMultiplierForGear()
    {
        return fuelDrainMultipliers[Mathf.Clamp(currentGear, 1, maxGear)];
    }

    public void SetGear(int gear)
    {
        currentGear = Mathf.Clamp(gear, 1, maxGear);
    }
}
