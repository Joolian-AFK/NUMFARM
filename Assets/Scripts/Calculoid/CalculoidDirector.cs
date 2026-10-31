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
    public float maxHintErrorDistance = 50f;            // how far the hinted location can be from the player
    public float minPlayerDistanceFromSpawn = 100f;     // how far Calculoid needs to teleport after a crash
    int hintAttempts = 10;

    Coroutine patrolHintRoutine;

    // all kinds of hints that the director can give to the Calculoid
    enum Hint
    {
        PlayerWhereabouts,          // lead Calculoid towards the player
        //PlayerNearArea,             // lead Calculoid to an area near the player
        CollectNumballsNearby,      // lead Calculoid to a nearby generator
        CollectNumballsNearPlayer   // lead Calculoid to a generator near the player
    }

    void Start()
    {
        // grab references
        player = FindAnyObjectByType<PlayerMovement>();
        allGenerators = FindObjectsByType<NumballGenerator>(FindObjectsSortMode.None);

        // no calculoid at the start of the game
        DespawnCalculoid();

        // start guiding the Calculoid
        GivePatrolHint();
    }

    void GivePatrolHint()
    {
        if (patrolHintRoutine != null) StopCoroutine(patrolHintRoutine);
        patrolHintRoutine = StartCoroutine(PatrolHintRoutine());
    }

    IEnumerator PatrolHintRoutine()
    {
        while(true)
        {
            // do nothing if not patrolling
            if (!calculoid.IsPatrolling())
            {
                yield return new WaitForSeconds(1);
                continue;
            }

            // apply random hint
            Hint hint = RollHint();

            switch(hint)
            {
                // go towards player
                case Hint.PlayerWhereabouts:
                    PlayerLocationHint();
                    break;

                //case Hint.PlayerNearArea:
                //    break;

                case Hint.CollectNumballsNearby:
                    CollectNearbyNumballsHint();
                    break;

                case Hint.CollectNumballsNearPlayer:
                    CollectNumballsNearPlayerHint();
                    break;
            }

            // wait random duration
            yield return new WaitForSeconds(Random.Range(hintDelayRange.x, hintDelayRange.y));
        }
    }

    Hint RollHint()
    {
        // get random hint
        System.Array hints = System.Enum.GetValues(typeof(Hint));
        return (Hint) hints.GetValue(Random.Range(0, hints.Length));
    }

    void PlayerLocationHint()
    {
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
                calculoid.ReceiveHint(hit.position, CalculoidAgent.PatrolBehavior.Search);
                return;
            }
        }
    }

    void CollectNearbyNumballsHint()
    {
        int attempts = 0;

        // select closest generator
        float closestDistance = Mathf.Infinity;
        NumballGenerator closestGenerator = null;
        foreach(NumballGenerator generator in allGenerators)
        {
            float distance = (generator.transform.position - calculoid.transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestGenerator = generator;
                closestDistance = distance;
            }
        }

        while (attempts < hintAttempts)
        {
            attempts++;

            // get random position around the generator
            Vector3 randomLocation = closestGenerator.transform.position + Random.Range(-maxHintErrorDistance, maxHintErrorDistance) * Random.insideUnitSphere;
            randomLocation.y = closestGenerator.transform.position.y;

            // check if position is valid
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomLocation, out hit, 5f, NavMesh.AllAreas))
            {
                calculoid.ReceiveHint(hit.position, CalculoidAgent.PatrolBehavior.Collect);
                return;
            }
        }
    }

    void CollectNumballsNearPlayerHint()
    {
        int attempts = 0;

        // select closest generator to player
        float closestDistance = Mathf.Infinity;
        NumballGenerator closestGenerator = null;
        foreach (NumballGenerator generator in allGenerators)
        {
            float distance = (generator.transform.position - player.transform.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestGenerator = generator;
                closestDistance = distance;
            }
        }

        while (attempts < hintAttempts)
        {
            attempts++;

            // get random position around the generator
            Vector3 randomLocation = closestGenerator.transform.position + Random.Range(-maxHintErrorDistance, maxHintErrorDistance) * Random.insideUnitSphere;
            randomLocation.y = closestGenerator.transform.position.y;

            // check if position is valid
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomLocation, out hit, 5f, NavMesh.AllAreas))
            {
                calculoid.ReceiveHint(hit.position, CalculoidAgent.PatrolBehavior.Collect);
                return;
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

    void OnEnable() { clock.DayStarted += SpawnCalculoid; clock.DayEnded += DespawnCalculoid; calculoid.StoppedCrash += TeleportAway; calculoid.PatrolDestinationReached += GivePatrolHint; }
    void OnDisable() { clock.DayStarted -= SpawnCalculoid; clock.DayEnded -= DespawnCalculoid; calculoid.StoppedCrash -= TeleportAway; calculoid.PatrolDestinationReached -= GivePatrolHint; }
}
