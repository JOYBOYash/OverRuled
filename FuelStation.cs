using UnityEngine;

public class FuelStation : MonoBehaviour
{
    [Header("Refill Settings")]
    public float refillAmount = 9999f; // basically full tank

    [Header("UI Prompt")]
    public GameObject refillPrompt; // assign a UI panel (optional)

    private FuelSystem craftFuelSystem;
    private bool craftInRange = false;

    void Start()
    {
        if (refillPrompt != null)
            refillPrompt.SetActive(false);
    }

    void Update()
    {
        if (!craftInRange || craftFuelSystem == null) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            craftFuelSystem.Refuel(refillAmount);

            if (refillPrompt != null)
                refillPrompt.SetActive(false);

            craftInRange = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        craftFuelSystem = other.GetComponent<FuelSystem>();

        if (craftFuelSystem != null)
        {
            craftInRange = true;

            if (refillPrompt != null)
                refillPrompt.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (craftFuelSystem != null && other.GetComponent<FuelSystem>() != null)
        {
            craftInRange = false;

            if (refillPrompt != null)
                refillPrompt.SetActive(false);

            craftFuelSystem = null;
        }
    }
}
