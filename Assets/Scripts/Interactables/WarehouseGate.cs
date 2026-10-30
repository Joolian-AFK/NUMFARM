using System.Collections;
using UnityEngine;

public class WarehouseGate : Interactable
{
    [Header("DEPENDENCIES")]
    public Transform gate;
    public Vector3 openDestination;
    public Vector3 closeDestination;

    [Header("ATTRIBUTES")]
    public float openTime = 5f;        // open
    public float closeTime = 5f;       // close

    Coroutine movementRoutine;
    public bool Open { get; private set; } = false;

    public override void Interact()
    {
        // only control shutter if it has finished moving
        if (movementRoutine == null)
        {
            if (Open) movementRoutine = StartCoroutine(MovementRoutine(closeDestination, closeTime));
            else movementRoutine = StartCoroutine(MovementRoutine(openDestination, openTime));

            Open = !Open;
        }
    }

    IEnumerator MovementRoutine(Vector3 destination, float duration)
    {
        Vector3 start = gate.localPosition;
        float time = 0f;
        float progress;

        while(time < duration)
        {
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / duration);
            gate.localPosition = Vector3.Lerp(start, destination, progress);
            yield return null;
        }

        gate.localPosition = destination;
        movementRoutine = null;
    }
}
