using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidTeleport : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;
    public ParticleSystem teleportParticles;

    [Header("ATTRIBUTES")]
    public Vector2 teleportDurationRange = new(0.25f, 0.5f);

    public Vector2 teleportIntervalRange = new(5f, 25f);
    public float chaseTeleportMultiplier = 0.2f;

    public float teleportDistance = 25f;
    public float teleportOffset = 25f;
    public float minDistanceFromPlayer = 25f;       // guards against teleporting on top of the player

    Coroutine forcedTeleportRoutine;                // forced teleport
    Coroutine randomTeleportRoutine;                // to teleport at random
    Coroutine rollRoutine;                          // to ROLL for teleport

    // called to set the frequency of teleports whenever we switch from patrol to chase, and viceversa
    void RefreshTeleportRoll()
    {
        if (rollRoutine != null) StopCoroutine(rollRoutine);
        rollRoutine = StartCoroutine(RandomTeleportRollRoutine());
    }

    // forced instant teleport
    public void InstantTeleport(Vector3 teleportDestination)
    {
        // validate teleport destination
        NavMeshHit hit;
        if (NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas))
        {
            calculoid.agent.Warp(teleportDestination);
        }
        else
        {
            Debug.LogError("Calculoid teleport destination wasn't valid. This should not occur.");
        }
    }

    // forced teleport to be called by other scripts
    public void Teleport(Vector3 teleportDestination)
    {
        // validate teleport destination
        NavMeshHit hit;
        if (NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas))
        {
            if (forcedTeleportRoutine != null) StopCoroutine(forcedTeleportRoutine);
            forcedTeleportRoutine = StartCoroutine(ForcedTeleportRoutine(hit.position));
        }
        else
        {
            Debug.LogError("Calculoid teleport destination wasn't valid. This should not occur.");
        }
    }

    IEnumerator ForcedTeleportRoutine(Vector3 teleportDestination)
    {
        calculoid.StopToTeleport();
        teleportParticles.Play();                                           // teleport animation

        // roll for teleport duration
        yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

        // now TELEPORT!
        calculoid.agent.Warp(teleportDestination);

        // little teleport cooldown
        yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

        // reenable now all movement
        calculoid.ResumeFromTeleport();
        teleportParticles.Stop();
    }

    void RandomTeleport()
    {
        if (randomTeleportRoutine == null)
            randomTeleportRoutine = StartCoroutine(RandomTeleportRoutine());
    }

    IEnumerator RandomTeleportRoutine()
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

        // now validate teleport destination. If destination is valid, teleport routine is allowed to keep going!
        NavMeshHit hit;
        NavMeshPath path = new();

        if (!NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas)) teleportCanceled = true;    // find spot on NavMesh
        else if (!calculoid.agent.CalculatePath(hit.position, path)) teleportCanceled = true;                        // ensure there is a path to the spot
        else if (path.status != NavMeshPathStatus.PathComplete) teleportCanceled = true;                             // ensure path is not blocked

        if (!teleportCanceled)
        {
            // teleport animation / sequence
            calculoid.StopToTeleport();
            teleportParticles.Play();

            // roll for teleport duration
            yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

            // now TELEPORT!
            calculoid.agent.Warp(hit.position);

            // little teleport cooldown
            yield return new WaitForSeconds(Chance.RandomInRange(teleportDurationRange));

            // reenable now all movement
            calculoid.ResumeFromTeleport();
            teleportParticles.Stop();
        }

        // finally, end routine
        randomTeleportRoutine = null;
    }

    // roll to teleport each time
    IEnumerator RandomTeleportRollRoutine()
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
            RandomTeleport();
        }
    }

    // subscribe to patrol-chase switching
    void OnEnable() 
    {
        calculoid.StartedChase += RefreshTeleportRoll; 
        calculoid.StartedPatrol += RefreshTeleportRoll;
        RefreshTeleportRoll();
    }

    void OnDisable() 
    {
        rollRoutine = null;
        calculoid.StartedChase -= RefreshTeleportRoll; 
        calculoid.StartedPatrol -= RefreshTeleportRoll; 
    }
}
