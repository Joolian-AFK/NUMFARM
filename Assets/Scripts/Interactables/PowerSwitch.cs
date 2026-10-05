using UnityEngine;

public class PowerSwitch : Interactable
{
    [Header("DEPENDENCIES")]
    public Transform switchPivot;
    public Clock clock;

    [Header("ATTRIBUTES")]
    public bool interactable = true;
    public float animationSpeed = 5f;           // how quickly we move rotate from one position to another

    // switch lerps between two rotations
    public Quaternion rotationUp;               // switch fully up
    public Quaternion rotationDown;             // switch was just pulled down

    // track rotation we are supposed to be at
    Quaternion targetRotation;

    void Update()
    {
        // switch just follows clock time to dynamically animate
        targetRotation = Quaternion.Lerp(rotationUp, rotationDown, clock.DayProgress);

        // smooth animation
        switchPivot.localRotation = Quaternion.Lerp(switchPivot.localRotation, targetRotation, animationSpeed * Time.deltaTime);
    }

    public override void Interact()
    {
        if (interactable)
        {
            Trigger();
        }
    }

    void Trigger()
    {
        // end night prematurely
        if (clock.IsNight())
            clock.SetTime(1.0f);

        // start a new day
        else if (!clock.timePassing)
            clock.StartDay();
    }

    void SetInteractable() { interactable = true; }
    void SetNotInteractable() { interactable = false; }

    // daytime = not interactable; night time = interactable. 
    void OnEnable() { clock.DayStarted += SetNotInteractable; clock.NightStarted += SetInteractable; }
    void OnDisable() { clock.DayStarted -= SetNotInteractable; clock.NightStarted -= SetInteractable; }
}
