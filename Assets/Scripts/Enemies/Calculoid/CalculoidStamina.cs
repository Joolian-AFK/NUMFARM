using TMPro;
using UnityEngine;

public class CalculoidStamina : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public TextMeshPro staminaText;

    [Header("ATTRIBUTES")]
    public float maxStamina = 100f;
    public float staminaRecoverySpeed = 20f;        // per second
    public float staminaConsumptionSpeed = 25f;     // per second
    public float fatigueThreshold = 25f;
    float stamina = 0f;

    bool fatigued = false;

    void Update()
    {
        if (calculoid.IsRunning())
        {
            stamina -= staminaConsumptionSpeed * Time.deltaTime;            // consume stamina
            if (stamina <= 0f && !fatigued)                                 // trigger fatigue, making it impossible to run
            {
                fatigued = true;
                stamina = 0f;
            }
        }

        else
        {
            stamina += staminaRecoverySpeed * Time.deltaTime;                 // recover stamina
            if (fatigued && stamina > fatigueThreshold) fatigued = false;     // remove fatigue eventually
            if (stamina > maxStamina) stamina = maxStamina;                   // clamp to not go above max
        }

        UpdateText();
    }

    public bool IsAboveHalf()
    {
        return stamina > maxStamina / 2;
    }

    public bool IsFatigued()
    {
        return fatigued;
    }

    void UpdateText()
    {
        staminaText.text = $"Stamina: {(int) stamina}";
    }
}
