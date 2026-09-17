using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Calculoid : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform player;

    public float chaseDelay = 0.125f;     // set behavior every amount of seconds

    void Start()
    {
        StartCoroutine(ChaseRoutine());
    }

    // simple b-lining towards the player
    IEnumerator ChaseRoutine()
    {
        WaitForSeconds chaseWait = new(chaseDelay);

        while(true)
        {
            // find nearest point on NavMesh to the player
            if (NavMesh.SamplePosition(player.position, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            yield return chaseWait;
        }
    }
}
