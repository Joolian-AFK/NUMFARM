using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Director : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;                    // to direct the Calculoid somewhere
    public CalculoidTeleport calculoidTeleport;         // to teleport Calculoid into places
    public Clock clock;                                 // to manipulate Calculoid at specific day times
    public Transform spawnPointParent;                  // where the Calculoid can spawn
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
    bool hintRoutinesStarted = false;

    public CalculoidHint[] calculoidHints;              // hints the director can give to the Calculoid
    public NubbieHint[] nubbieHints;                    // hints the director can give to all Nubbies

    void Start()
    {
        // grab references
        player = FindAnyObjectByType<PlayerMovement>();
        allGenerators = FindObjectsByType<NumballGenerator>(FindObjectsSortMode.None);

        // no enemies at the start of the game
        DespawnEnemies();

        // map spawn points to NavMesh so enemies spawn on NavMesh
        foreach (Transform spawnPoint in spawnPointParent)
        {
            if (NavMesh.SamplePosition(spawnPoint.position, out NavMeshHit hit, 10f, NavMesh.AllAreas))
            {
                spawnPoint.position = hit.position;
            }
            else
            {
                Debug.LogError($"Spawn point {spawnPoint.name} could not find a NavMesh!");
            }
        }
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

            CalculoidHint hint = GetCalculoidHint();
            if (hint == null)
            {
                Debug.LogError("Hint was null. This should never occur.");
                yield return new WaitForSeconds(1);
                continue;
            }

            switch(hint.type)
            {
                // go towards player
                case CalculoidHintType.PlayerWhereabouts:
                    PlayerLocationHint();
                    break;

                case CalculoidHintType.CollectNumballsNearby:
                    CollectNearbyNumballsHint();
                    break;

                case CalculoidHintType.CollectNumballsNearPlayer:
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
            // wait if we are not patrolling
            if (!nubbie.IsPatrolling())
            {
                yield return new WaitForSeconds(1);
                continue;
            }

            // get hint to give to Nubbie
            NubbieHint hint = GetNubbieHint();
            if (hint == null)
            {
                Debug.LogError("Hint was null. This should never occur.");
                yield return new WaitForSeconds(1);
                continue;
            }

            // now suggest patrolling hint
            Vector3 patrolSuggestion;
            switch (hint.type)
            {
                case NubbieHintType.GeneratorNearMe:

                    patrolSuggestion = GetClosestGeneratorTo(nubbie.transform.position).transform.position;
                    nubbie.SuggestPatrol(patrolSuggestion);
                    break;

                case NubbieHintType.GeneratorNearCalculoid:

                    patrolSuggestion = GetClosestGeneratorTo(calculoid.transform.position).transform.position;
                    nubbie.SuggestPatrol(patrolSuggestion);
                    break;

                case NubbieHintType.GeneratorNearPlayer:

                    patrolSuggestion = GetClosestGeneratorTo(player.transform.position).transform.position;
                    nubbie.SuggestPatrol(patrolSuggestion);
                    break;
            }



            // wait random duration
            yield return new WaitForSeconds(Random.Range(hintDelayRange.x, hintDelayRange.y));
        }
    }

    CalculoidHint GetCalculoidHint()
    {
        // calculate sum of chances (should be 100 but this is more dynamic)
        int maxChance = 0;
        foreach (CalculoidHint hint in calculoidHints)
        {
            maxChance += hint.chance;
        }

        // now roll for hint chance
        float roll = Random.Range(0, maxChance + 1);
        int cumulativeChance = 0;

        // get which hint we rolled
        foreach (CalculoidHint hint in calculoidHints)
        {
            cumulativeChance += hint.chance;
            if (roll <= cumulativeChance)
            {
                return hint;
            }
        }

        // no hint found
        return null;
    }

    NubbieHint GetNubbieHint()
    {
        // calculate sum of chances (should be 100 but this is more dynamic)
        int maxChance = 0;
        foreach (NubbieHint hint in nubbieHints)
        {
            maxChance += hint.chance;
        }

        // now roll for hint chance
        float roll = Random.Range(0, maxChance + 1);
        int cumulativeChance = 0;

        // get which hint we rolled
        foreach (NubbieHint hint in nubbieHints)
        {
            cumulativeChance += hint.chance;
            if (roll <= cumulativeChance)
            {
                return hint;
            }
        }

        // no hint found
        return null;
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
        Transform spawnTransform = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount));
        calculoid.Spawn(spawnTransform.position);
        CalculoidSuggestPatrol();

        // same thing for all Nubbies
        foreach (NubbieAgent nubbie in nubbies)
        {
            spawnTransform = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount));
            nubbie.Spawn(spawnTransform.position);
        }

        // start giving hints to Nubbies
        if (!hintRoutinesStarted)
        {
            foreach (NubbieAgent nubbie in nubbies)
            {
                StartCoroutine(NubbieHintRoutine(nubbie));
            }

            hintRoutinesStarted = true;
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
        Vector3 teleportLocation = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount)).position;

        // force respawn away from player
        while (Vector3.Distance(teleportLocation, player.GetPosition()) < minPlayerDistanceFromSpawn)
        {
            teleportLocation = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount)).position;
        }

        calculoidTeleport.InstantTeleport(teleportLocation);
    }

    void RespawnNubbie(NubbieAgent nubbie)
    {
        Vector3 respawnLocation = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount)).position;

        // force respawn away from player
        while (Vector3.Distance(respawnLocation, player.GetPosition()) < minPlayerDistanceFromSpawn)
        {
            respawnLocation = spawnPointParent.GetChild(Random.Range(0, spawnPointParent.childCount)).position;
        }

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
