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

    public Vector2 teleportIntervalRange = new(5f, 50f);
    public float chaseTeleportMultiplier = 0.2f;

    public float teleportDistance = 10f;
    public float teleportOffset = 5f;
    public float minDistanceFromPlayer = 10f;       // guards against teleporting on top of the player

    Coroutine teleportRoutine;
    Coroutine randomTeleportRoutine;
    Coroutine teleportRollRoutine;

    void Start()
    {
        teleportRollRoutine = StartCoroutine(RandomTeleportRollRoutine());
    }

    // called to set the frequency of teleports whenever we switch from patrol to chase, and viceversa
    void RefreshTeleportRoll()
    {
        if (teleportRollRoutine != null) StopCoroutine(teleportRollRoutine);
        teleportRollRoutine = StartCoroutine(RandomTeleportRollRoutine());
    }

    // forced teleport to be called by other scripts
    public void Teleport(Vector3 teleportDestination)
    {
        // validate teleport destination
        NavMeshHit hit;
        if (NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas))
        {
            if (teleportRoutine != null) StopCoroutine(teleportRoutine);
            teleportRoutine = StartCoroutine(TeleportRoutine(hit.position));
        }
        else
        {
            Debug.LogError("Calculoid teleport destination wasn't valid. This should not occur.");
        }
    }

    IEnumerator TeleportRoutine(Vector3 teleportDestination)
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

        // now sample position. If position is valid, teleport routine is allowed to keep going!!!
        NavMeshHit hit;
        if (!teleportCanceled && NavMesh.SamplePosition(teleportDestination, out hit, 5f, NavMesh.AllAreas))
        {
            calculoid.StopToTeleport();
            teleportParticles.Play();                                       // teleport animation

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
        teleportRoutine = null;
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
    void OnEnable() { calculoid.StartedChase += RefreshTeleportRoll; calculoid.StartedPatrol += RefreshTeleportRoll; }
    void OnDisable() { calculoid.StartedChase -= RefreshTeleportRoll; calculoid.StartedPatrol -= RefreshTeleportRoll; }
}
