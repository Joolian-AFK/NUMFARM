using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Director : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;                    // to direct the Calculoid somewhere
    public CalculoidTeleport teleport;                  // to teleport Calculoid into places
    public Clock clock;                                 // to manipulate Calculoid at specific day times
    public Transform calculoidSpawnParent;              // where the Calculoid can spawn
    public NubbieAgent[] nubbies;                       // Nubbies in the map

    PlayerMovement player;                              // aware of where player is
    NumballGenerator[] allGenerators;                   // aware of all generators in the map

    [Header("ATTRIBUTES")]
    public Vector2 hintDelayRange = new(15f, 30f);      // how long it takes for each hint given to the Calculoid
    public float maxPlayerErrorDistance = 50f;          // how far the hinted location can be from the player
    public float maxGeneratorErrorDistance = 25f;       // how far the hinted location can be from a generator
    public float minPlayerDistanceFromSpawn = 100f;     // how far Calculoid needs to teleport after a crash
    int hintAttempts = 10;

    Coroutine calculoidHintRoutine;

    // all kinds of hints that the director can give to the Calculoid
    enum Hint
    {
        PlayerWhereabouts,          // lead Calculoid towards the player
        //PlayerNearArea,           // lead Calculoid to an area near the player
        CollectNumballsNearby,      // lead Calculoid to a nearby generator
        CollectNumballsNearPlayer   // lead Calculoid to a generator near the player
    }

    void Start()
    {
        // grab references
        player = FindAnyObjectByType<PlayerMovement>();
        allGenerators = FindObjectsByType<NumballGenerator>(FindObjectsSortMode.None);

        // start hints
        foreach (NubbieAgent nubbie in nubbies)
        {
            StartCoroutine(NubbieHintRoutine(nubbie));
        }

        // no enemies at the start of the game
        DespawnEnemies();
    }

    void CalculoidSuggestPatrol()
    {
        if (calculoidHintRoutine != null) StopCoroutine(calculoidHintRoutine);
        calculoidHintRoutine = StartCoroutine(CalculoidHintRoutine());
    }

    void RedirectNubbie(NubbieAgent nubbie)
    {
        Vector3 patrolLocation = GetClosestGeneratorTo(calculoid.transform.position).transform.position;
        nubbie.SuggestPatrol(patrolLocation);
    }

    IEnumerator CalculoidHintRoutine()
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

    IEnumerator NubbieHintRoutine(NubbieAgent nubbie)
    {
        while(true)
        {
            Vector3 patrolLocation = GetClosestGeneratorTo(calculoid.transform.position).transform.position;
            nubbie.SuggestPatrol(patrolLocation);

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
            Vector3 randomLocation = player.GetPosition() + Random.Range(-maxPlayerErrorDistance, maxPlayerErrorDistance) * Random.insideUnitSphere;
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
        NumballGenerator targetGenerator = GetClosestGeneratorTo(transform.position);

        while (attempts < hintAttempts)
        {
            attempts++;

            // get random position around the generator
            Vector3 randomLocation = targetGenerator.transform.position + Random.Range(-maxGeneratorErrorDistance, maxGeneratorErrorDistance) * Random.insideUnitSphere;
            randomLocation.y = targetGenerator.transform.position.y;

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
        NumballGenerator targetGenerator = GetClosestGeneratorTo(player.GetPosition());

        while (attempts < hintAttempts)
        {
            attempts++;

            // get random position around the generator
            Vector3 randomLocation = targetGenerator.transform.position + Random.Range(-maxGeneratorErrorDistance, maxGeneratorErrorDistance) * Random.insideUnitSphere;
            randomLocation.y = targetGenerator.transform.position.y;

            // check if position is valid
            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomLocation, out hit, 5f, NavMesh.AllAreas))
            {
                calculoid.ReceiveHint(hit.position, CalculoidAgent.PatrolBehavior.Collect);
                return;
            }
        }
    }

    NumballGenerator GetClosestGeneratorTo(Vector3 position)
    {
        // select closest generator
        float closestDistance = Mathf.Infinity;
        NumballGenerator closestGenerator = null;

        foreach (NumballGenerator generator in allGenerators)
        {
            float distance = (generator.transform.position - position).sqrMagnitude;
            if (distance < closestDistance)
            {
                closestGenerator = generator;
                closestDistance = distance;
            }
        }

        return closestGenerator;
    }

    void SpawnEnemies()
    {
        // pick a location of interest and spawn Calculoid there
        Transform spawnTransform = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount));
        calculoid.Spawn(spawnTransform.position);
        CalculoidSuggestPatrol();

        // same thing for all Nubbies
        foreach (NubbieAgent nubbie in nubbies)
        {
            spawnTransform = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount));
            nubbie.Spawn(spawnTransform.position);
        }
    }

    void DespawnEnemies()
    {
        // day has ended so despawn all enemies
        calculoid.Despawn();
        foreach (NubbieAgent nubbie in nubbies)
        {
            nubbie.Despawn();
        }
    }

    void TeleportAway()
    {
        Vector3 teleportLocation = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount)).position;

        // force teleport away from player
        while (Vector3.Distance(teleportLocation, player.GetPosition()) < minPlayerDistanceFromSpawn)
        {
            teleportLocation = calculoidSpawnParent.GetChild(Random.Range(0, calculoidSpawnParent.childCount)).position;
        }

        teleport.InstantTeleport(teleportLocation);
    }

    void RespawnNubbie(NubbieAgent nubbie)
    {
        Vector3 respawnLocation = GetClosestGeneratorTo(calculoid.transform.position).transform.position;
        nubbie.Spawn(respawnLocation);
    }

    // trigger all Nubbies to attack the player
    void StartNubbieChase()
    {
        foreach (NubbieAgent nubbie in nubbies)
        {
            nubbie.StartChase();
        }
    }

    void StopNubbieChase()
    {
        foreach (NubbieAgent nubbie in nubbies)
        {
            nubbie.StopChase();
        }
    }

    // event subscription
    void OnEnable() 
    { 
        clock.DayStarted += SpawnEnemies; 
        clock.DayEnded += DespawnEnemies;

        calculoid.StartedChase += StartNubbieChase;
        calculoid.StoppedChase += StopNubbieChase;
        calculoid.StoppedCrash += TeleportAway; 
        calculoid.PatrolDestinationReached += CalculoidSuggestPatrol;

        foreach (NubbieAgent nubbie in nubbies)
        {
            nubbie.Died += RespawnNubbie;
            nubbie.DestinationReached += RedirectNubbie;
        }
    }

    void OnDisable()
    {
        clock.DayStarted -= SpawnEnemies;
        clock.DayEnded -= DespawnEnemies;

        calculoid.StartedChase -= StartNubbieChase;
        calculoid.StoppedChase -= StopNubbieChase;
        calculoid.StoppedCrash -= TeleportAway;
        calculoid.PatrolDestinationReached -= CalculoidSuggestPatrol;

        foreach (NubbieAgent nubbie in nubbies)
        {
            nubbie.Died -= RespawnNubbie;
            nubbie.DestinationReached -= RedirectNubbie;
        }
    }
}
