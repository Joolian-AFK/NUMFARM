using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidTeleport : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public ParticleSystem teleportParticles;

    [Header("ATTRIBUTES")]
    public Vector2 teleportDurationRange = new(0.25f, 0.5f);

    public Vector2 teleportIntervalRange = new(5f, 50f);
    public float chaseTeleportMultiplier = 0.2f;

    public float teleportDistance = 10f;
    public float teleportOffset = 5f;
    public float minDistanceFromPlayer = 10f;       // guards against teleporting on top of the player

    Coroutine teleportRoutine;

    void Start()
    {
        StartCoroutine(TeleportRollRoutine());
    }

    void Teleport()
    {
        if (teleportRoutine == null)
            teleportRoutine = StartCoroutine(TeleportRoutine());
    }

    IEnumerator TeleportRoutine()
    {
        // TELEPORT LOGIC 
        Vector3 teleportDestination;

        // get direction
        Vector3 directionTowardDestination = calculoid.agent.destination - calculoid.transform.position;
        directionTowardDestination.Normalize();
        Vector3 randomOffset = Random.insideUnitSphere * teleportOffset;
        Vector3 teleportMovement = directionTowardDestination * teleportDistance + randomOffset;

        // calculate destination based on current position and direction
        teleportDestination = calculoid.transform.position + teleportMovement;
        teleportDestination.y = calculoid.agent.destination.y;

        bool teleportCanceled = false;

        // during chase, teleporting is faster but not allowed on top of the player
        if (calculoid.IsChasing())
            if (Vector3.Distance(teleportDestination, calculoid.agent.destination) < minDistanceFromPlayer)
            {
                // too close, so try teleporting further to get far enough away from player
                teleportDestination += teleportMovement;

                // still not enough distance? Cancel teleport
                if (Vector3.Distance(teleportDestination, calculoid.agent.destination) < minDistanceFromPlayer)
                {
                    teleportCanceled = true;
                }
            }

        // now sample position. If position is valid, teleport routine is allowed to keep going!!!
        NavMeshHit hit;
        if (!teleportCanceled && NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas))
        {
            // prepare to teleport, so stand still
            calculoid.SetMovementMode(CalculoidAgent.MovementMode.Still);

            // TODO: set teleport animation
            teleportParticles.Play();

            // roll for teleport duration
            yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

            // now TELEPORT!
            teleportCanceled = !calculoid.agent.Warp(hit.position);

            // little teleport cooldown
            if (!teleportCanceled)
                yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

            // reenable now all movement
            calculoid.SetMovementMode(CalculoidAgent.MovementMode.Walk);
            teleportParticles.Stop();
        }

        // finally, end routine
        teleportRoutine = null;
    }

    // roll to teleport each time
    IEnumerator TeleportRollRoutine()
    {
        while (true)
        {
            // calculate delay from next teleport
            float teleportDelay = Chance.RandomInRange(teleportIntervalRange);

            // faster teleport during chase
            if (calculoid.IsChasing())
                teleportDelay *= chaseTeleportMultiplier;

            yield return new WaitForSeconds(teleportDelay);

            // now attempt teleporting
            Teleport();
        }
    }
}
