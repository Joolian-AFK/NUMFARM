using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidDirector : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;                    // to direct the Calculoid somewhere
    public CalculoidTeleport teleport;                  // to teleport Calculoid into places
    public Clock clock;                                 // to manipulate Calculoid at specific day times
    public Transform calculoidSpawnParent;              // where the Calculoid can spawn
    PlayerMovement player;                              // aware of where player is
    NumballGenerator[] allGenerators;                   // aware of all generators in the map

    [Header("ATTRIBUTES")]
    public Vector2 hintDelayRange = new(15f, 30f);      // how long it takes for each hint given to the Calculoid
    public float maxHintErrorDistance = 100f;           // how far the hinted location can be from the player
    public float minPlayerDistanceFromSpawn = 100f;     // how far Calculoid needs to teleport after a crash
    int hintAttempts = 10;

    void Start()
    {
        // grab references
        player = FindAnyObjectByType<PlayerMovement>();
        allGenerators = FindObjectsByType<NumballGenerator>(FindObjectsSortMode.None);

        // no calculoid at the start of the game
        DespawnCalculoid();

        // start permanent hint routines
        StartCoroutine(PatrolHintRoutine());
    }

    IEnumerator PatrolHintRoutine()
    {
        while(true)
        {
            // wait random duration
            yield return new WaitForSeconds(Random.Range(hintDelayRange.x, hintDelayRange.y));

            // do nothing if not patrolling
            if (!calculoid.IsPatrolling()) continue;

            Vector3 positionNearPlayer;
            int attempts = 0;

            while (attempts < hintAttempts)
            {
                attempts++;

                // get random position around the player
                Vector3 randomLocation = player.GetPosition() + Random.Range(-maxHintErrorDistance, maxHintErrorDistance) * Random.insideUnitSphere;
                randomLocation.y = player.GetPosition().y;

                // check if position is valid
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomLocation, out hit, 5f, NavMesh.AllAreas))
                {
                    positionNearPlayer = hit.position;
                    calculoid.ReceiveHint(positionNearPlayer);
                    break;
                }
            }
        }
    }

    void SpawnCalculoid()
    {
        // pick a location of interest and spawn Calculoid there
        Transform spawnTransform = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount));
        calculoid.Spawn(spawnTransform.position);
    }

    void DespawnCalculoid()
    {
        // day has ended so despawn calculoid in some way
        calculoid.Despawn();
    }

    void TeleportAway()
    {
        Vector3 teleportLocation = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount)).position;

        // force teleport away from player
        while (Vector3.Distance(teleportLocation, player.GetPosition()) < minPlayerDistanceFromSpawn)
        {
            teleportLocation = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount)).position;
        }

        teleport.Teleport(teleportLocation);
    }

    void OnEnable() { clock.DayStarted += SpawnCalculoid; clock.DayEnded += DespawnCalculoid; calculoid.StoppedCrash += TeleportAway; }
    void OnDisable() { clock.DayStarted -= SpawnCalculoid; clock.DayEnded -= DespawnCalculoid; calculoid.StoppedCrash -= TeleportAway; }
}
