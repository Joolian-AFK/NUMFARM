using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAgent : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NavMeshAgent agent;
    public Transform player;
    public NumballManager numballManager;       // needed to shoot numballs

    [Header("ATTRIBUTES")]
    public float chaseDelay = 0.125f;           // run chase code every amount of seconds
    public int touchDamage = 50;                // damage when touching player

    // main behaviors
    enum Behavior 
    { 
        Inactive,           // when day is over
        Patrol,             // roam around the map
        Chase,              // chase the player
        Defeat,             // when health is depleted
        Rest,               // recover stamina and health
        Travel              // fast travel around map, force triggered when health is 0
    }

    // sub behaviors during patrol
    enum PatrolBehavior
    {
        Roam,               // roam towards a destination
        Vacuum,             // vacuum Numballs around
        Teleport            // glitch out and teleport closer to our destination
    }

    // sub behaviors during chase
    enum ChaseBehavior
    {
        Follow,             // slow walk, conserves stamina
        Run,                // dash to player, consumes stamina
        Vacuum,             // vacuum Numballs shot by the player
        Shoot,              // shoot Numballs at the player, consumes stamina
        Flash,              // blind the player if they are looking in our direction
        Teleport,           // glitch out and teleport closer to the player repeatedly
        Lunge,              // use the glitched arm to lunge from afar, consumes stamina
        Attack              // reached the player, so attack them with an animation
    }

    //Behavior behavior = Behavior.Rest;
    //Coroutine behaviorRoutine;                  // the current behavior running

    //// other state variables
    //int maxHealth = 100;
    //int health = 0;

    //int maxStamina = 100;
    //int stamina = 0;

    //List<Numball> numballs = new();             // numballs we have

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
