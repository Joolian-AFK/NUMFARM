using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerVacuum vacuum;         // when using vacuum, we do not recover stamina
    PlayerMovement movement;            // to understand if we are running or not

    [Header("ATTRIBUTES")]
    public float maxStamina = 100f;
    public float recoverySpeed = 5f;
    public float depletionSpeed = 10f;
    public float fatigueThreshold = 25f;    // player needs to recover this amount of stamina to remove fatigue

    public float Stamina { get; private set; }
    public bool Fatigued { get; private set; } = false;    // when player is recovering from fatigue

    public event Action StaminaDepleted;        // called when stamina is depleted
    public event Action FatigueHealed;          // called when fatigue ends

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
            return;
        }

        // when vacuum is being used, do not recover
        else if (vacuum.InUse())
        {
            return;
        }

        // recover stamina
        else
        {
            Recover();
            return;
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
