using System.Collections;
using UnityEngine;

public class CalculoidTeleport : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;

    [Header("ATTRIBUTES")]
    public Vector2 teleportDurationRange = new(0.25f, 0.5f);

    public Vector2 teleportIntervalRange = new(5f, 50f);
    public float quickerTeleportMultiplier = 0.2f;

    Coroutine teleportRoutine;

    void Teleport()
    {
        if (teleportRoutine == null)
            teleportRoutine = StartCoroutine(TeleportRoutine());
    }

    IEnumerator TeleportRoutine()
    {
        // prepare to teleport
        calculoid.SetMovementMode(CalculoidAgent.MovementMode.Still);

        // roll for teleport duration
        yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

        // TODO: finally, teleport!
        // get a direction towards current destination and offset it very randomly, finally teleport. If that destination is the player, avoid getting on top of them by doubling the teleport distance when too close.
        calculoid.transform.position = Vector3.one;

        // little teleport cooldown
        yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

        // resume normal movement
        calculoid.SetMovementMode(CalculoidAgent.MovementMode.Walk);
    }

    // roll to teleport each time
    IEnumerator TeleportRollRoutine()
    {
        float teleportDelay = Chance.RandomInRange(teleportIntervalRange);

        // faster teleport during chase
        if (calculoid.IsChasing())
            teleportDelay *= quickerTeleportMultiplier;

        // attempt teleporting
        Teleport();

        yield return new WaitForSeconds(teleportDelay);

    }
}
