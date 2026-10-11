using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAgent : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NavMeshAgent agent;
    public PlayerMovement player;
    public CalculoidAnimator animator;
    public CalculoidHealth health;

    [Header("ATTRIBUTES")]
    public float chaseDelay = 0.125f;           // run chase code every amount of seconds
    public int touchDamage = 50;                // damage when touching player
    public float numballToStunMult = 0.025f;    // multiply numball value by this number to get the stun time

    Coroutine stunRoutine;
    bool stunned = false;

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

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerMovement>();

        StartCoroutine(ChaseRoutine());
    }

    // simple b-lining towards the player
    IEnumerator ChaseRoutine()
    {
        WaitForSeconds chaseWait = new(chaseDelay);

        while(true)
        {
            // do nothing while stunned
            while (stunned) yield return null;

            // find nearest point on NavMesh to the player
            if (NavMesh.SamplePosition(player.transform.position, out NavMeshHit hit, 2.5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            yield return chaseWait;
        }
    }

    public void Attack(PlayerHealth player)
    {
        player.LoseHealth(touchDamage);
        animator.PlayAttack();
    }

    public void HitByNumball(Numball numball)
    {
        // lose health
        int healthLost = numball.Number;
        health.LoseHealth(healthLost);

        // get stunned briefly
        float stunDuration = (float) numball.Number * numballToStunMult;        
        Stun(stunDuration);
    }

    public void Stun(float duration)
    {
        if (stunRoutine != null) StopCoroutine(stunRoutine);
        stunRoutine = StartCoroutine(StunRoutine(duration));
    }

    IEnumerator StunRoutine(float duration)
    {
        // set stun
        stunned = true;
        agent.isStopped = true;
        animator.SetStun(true);

        yield return new WaitForSeconds(duration);

        // remove stun
        stunned = false;
        agent.isStopped = false;
        animator.SetStun(false);
    }

    // called when Calculoid loses all of its health
    public void Crash()
    {

    }
}
