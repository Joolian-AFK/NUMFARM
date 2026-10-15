using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidDirector : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;            // to direct the Calculoid somewhere
    public Transform farm;                      // aware of where the Numfarm is
    PlayerMovement player;                      // aware of where player is
    NumballGenerator[] allGenerators;           // aware of all generators in the map

    [Header("ATTRIBUTES")]
    public Vector2 hintDelayRange = new(15f, 30f);      // how long it takes for each hint given to the Calculoid
    public float maxPlayerDistance = 100f;              // 
    public int hintAttempts = 10;

    void Start()
    {
        // grab references
        player = FindAnyObjectByType<PlayerMovement>();
        allGenerators = FindObjectsByType<NumballGenerator>(FindObjectsSortMode.None);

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
                Vector3 randomLocation = player.GetPosition() + Random.Range(-maxPlayerDistance, maxPlayerDistance) * Random.insideUnitSphere;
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
}
