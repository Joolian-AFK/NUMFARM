using System.Collections;
using UnityEngine;

public class FarmGate : Interactable
{
    [Header("DEPENDENCIES")]
    public Transform leftGate;
    public Transform rightGate;

    [Header("POSITIONS")]
    public Vector3 leftOpenPosition;
    public Vector3 rightOpenPosition;
    Vector3 leftClosedPosition;
    Vector3 rightClosedPosition;

    [Header("ATTRIBUTES")]
    public float openDuration = 1f;
    public float closeDuration = 1f;

    public bool Open { get; private set; } = false;
    Coroutine gateRoutine;

    protected override void Start()
    {
        // get initial positions
        leftClosedPosition = leftGate.localPosition;
        rightClosedPosition = rightGate.localPosition;
    }

    // what happens when button interacts with us
    public override void Interact()
    {
        Toggle();
    }

    public void Toggle()
    {
        Open = !Open;

        if (gateRoutine != null) StopCoroutine(gateRoutine);

        if (Open) gateRoutine = StartCoroutine(GateRoutine(leftOpenPosition, rightOpenPosition, openDuration));
        else gateRoutine = StartCoroutine(GateRoutine(leftClosedPosition, rightClosedPosition, closeDuration));
    } 

    IEnumerator GateRoutine(Vector3 leftDestination, Vector3 rightDestination, float duration)
    {
        // get initial positions to move from
        Vector3 leftOrigin = leftGate.localPosition;
        Vector3 rightOrigin = rightGate.localPosition;

        // set up smooth lerp
        float time = 0f;
        float progress;
        float smoothProgress;

        while(time < duration)
        {
            // calculate progress with smoothing
            time += Time.deltaTime;
            progress = time / duration;
            smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            // interpolate to new position
            leftGate.localPosition = Vector3.Lerp(leftOrigin, leftDestination, smoothProgress);
            rightGate.localPosition = Vector3.Lerp(rightOrigin, rightDestination, smoothProgress);

            // wait for 1 frame
            yield return null;
        }

        // end routine
        leftGate.localPosition = leftDestination;
        rightGate.localPosition = rightDestination;
        gateRoutine = null;
    }
}
