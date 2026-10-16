using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    PlayerMovement movement;            // to understand if we are running or not

    [Header("ATTRIBUTES")]
    public float maxStamina = 100f;
    public float cooldownBeforeRecovery = 2.0f;     // after running, we wait this amount of seconds before recovering stamina
    public float recoverySpeed = 40f;
    public float depletionSpeed = 20f;              
    public float fatigueThreshold = 50f;            // player needs to recover this amount of stamina to remove fatigue

    public float Stamina { get; private set; }
    public bool Fatigued { get; private set; } = false;    // when player is recovering from fatigue

    public event Action StaminaDepleted;        // called when stamina is depleted
    public event Action FatigueHealed;          // called when fatigue ends

    float cooldownTimer = 0f;

    void Start()
    {
        // get dependencies
        movement = GetComponent<PlayerMovement>();

        Stamina = maxStamina;
    }

    void Update()
    {
        // when running, deplete stamina
        if (movement.Running)
        {
            Deplete();
            cooldownTimer = 0f;     // set cooldown automatically
        }

        // recover stamina
        else
        {
            // increment cooldown
            if (cooldownTimer < cooldownBeforeRecovery) 
                cooldownTimer += Time.deltaTime;

            // once cooldown is over, recover stamina instead
            else Recover();
        }
    }

    void Recover()
    {
        // recover stamina overtime
        Stamina += Time.deltaTime * recoverySpeed;
        if (Stamina > maxStamina) Stamina = maxStamina;

        // stop fatigue when needed
        if (Fatigued && Stamina > fatigueThreshold)
        {
            Fatigued = false;
            FatigueHealed?.Invoke();
        }
    }

    void Deplete()
    {
        // deplete stamina overtime
        Stamina -= Time.deltaTime * depletionSpeed;

        // trigger fatigue
        if (Stamina < 0f)
        {
            Stamina = 0f;
            Fatigued = true;
            StaminaDepleted?.Invoke();
        }
    }

    // determine when we have enough stamina to run
    public bool CanRun()
    {
        return !Fatigued && Stamina > 0f;
    }
}
