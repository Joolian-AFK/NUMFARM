using System.Collections;
using UnityEngine;

public class GateButton : Interactable
{
    [Header("DEPENDENCIES")]
    public Gate gate;

    [Header("ANIMATION")]
    public Transform button;
    public Vector3 pressPosition;

    public float pressDuration = 0.25f;
    public float releaseDuration = 0.25f;

    public ParticleSystem particles;
    public int numberOfParticles;

    Vector3 idlePosition;
    Coroutine buttonRoutine;

    public override void Start()
    {
        base.Start();

        idlePosition = button.localPosition;
    }

    public override void Interact()
    {
        gate.Toggle();

        particles.Emit(numberOfParticles);

        if (buttonRoutine != null) StopCoroutine(buttonRoutine);
        buttonRoutine = StartCoroutine(ButtonRoutine(pressDuration, releaseDuration));
    }

    // animation of the button
    IEnumerator ButtonRoutine(float pressDuration, float releaseDuration)
    {
        // press
        Vector3 initPosition = button.localPosition;
        float time = 0f;

        while(time < pressDuration)
        {
            time += Time.deltaTime;
            if (time > pressDuration) time = pressDuration;     // clamp otherwise button overshoots
            button.localPosition = Vector3.Lerp(initPosition, pressPosition, time / pressDuration);
            yield return null;
        }

        // release
        time = 0f;
        while (time < releaseDuration)
        {
            time += Time.deltaTime;
            if (time > releaseDuration) time = releaseDuration;     // clamp otherwise button overshoots
            button.localPosition = Vector3.Lerp(pressPosition, idlePosition, time / releaseDuration);
            yield return null;
        }

        // end routine
        button.localPosition = idlePosition;
        buttonRoutine = null;
    }
}
