using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NubbieAgent : MonoBehaviour
{
    // Roam behavior: roam, see and collect objectives, flee from player.
    // Chase behavior: go towards player and attack.

    [Header("REFERENCES")]
    public NavMeshAgent agent;
    public EnemyVision vision;
    public NumballDetector frontDetector;
    public NubbieVacuum vacuum;
    public EnemyInventory inventory;
    NumballManager numballManager;
    PlayerMovement player;

    [Header("SPEED")]
    public float speed = 10f;
    public float speedToAccelerationMult = 1.5f;

    [Header("HEALTH")]
    public int maxHealth = 10;
    int health;

    [Header("INVENTORY")]
    public float numballDropForce = 5f;

    [Header("ATTACK")]
    bool attacking = false;
    public float attackCooldown = 2.5f;
    public int damage = 20;

    [Header("FLEE")]
    float fleeTimer = 0f;
    public float fleeDuration = 5f;
    public float fleeDistanceThreshold = 25f;       // keep fleeing when closer than this distance

    Vector3 suggestedRoamLocation;
    float destinationReachedThreshold = 1f;
    public Vector3 deathPosition { get; private set; }

    // events
    public event System.Action<NubbieAgent> DestinationReached;
    public event System.Action Attacked;
    public event System.Action<NubbieAgent> Died;

    public enum Behavior
    {
        Patrol,     // roams around the map directed by Director.
        Collect,    // absorb Numballs around the area.
        Flee,       // if it sees player, flees away while absorbing.
        Chase,      // during Calculoid's chase, we attack the player.
        Dead
    }

    Behavior behavior;
    Coroutine behaviorRoutine;

    WaitForSeconds behaviorUpdateWait = new(0.25f);
    
    WaitForSeconds destinationReachedInterval = new(5f);    // to avoid spamming director with notifications that nubbies have reached destination
    Coroutine destinationReachedCooldown;

    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>();
        numballManager = FindAnyObjectByType<NumballManager>();
    }

    void SetSpeed(float newSpeed)
    {
        agent.speed = newSpeed;
        agent.acceleration = newSpeed * speedToAccelerationMult;
    }

    public void SuggestPatrol(Vector3 position)
    {
        suggestedRoamLocation = position;
    }

    bool CanSwitchBehavior(Behavior newBehavior)
    {
        // if behavior is the same, do nothing
        if (behavior == newBehavior) return false;

        // if we are dead do nothing
        if (behavior == Behavior.Dead) return false;

        // all checks passed, we can switch behavior
        return true;
    }

    void SwitchBehavior(Behavior newBehavior, bool forced = false)
    {
        // can we even switch behaviors?
        if (isActiveAndEnabled && !forced && !CanSwitchBehavior(newBehavior))
            return;

        ClearOldBehavior();
        ApplyNewBehavior(newBehavior);
    }

    void ClearOldBehavior()
    {
        // clean up previous behavior first
        if (behaviorRoutine != null) StopCoroutine(behaviorRoutine);


        switch (behavior)
        {
            case Behavior.Collect:
                vacuum.Deactivate();
                break;

            case Behavior.Dead:
                agent.isStopped = false;
                break;
        }
    }

    void ApplyNewBehavior(Behavior newBehavior)
    {
        // apply new behavior
        behavior = newBehavior;

        switch (newBehavior)
        {
            case Behavior.Patrol:
                behaviorRoutine = StartCoroutine(PatrolRoutine());
                break;

            case Behavior.Collect:
                behaviorRoutine = StartCoroutine(CollectRoutine());
                break;

            case Behavior.Flee:
                behaviorRoutine = StartCoroutine(FleeRoutine());
                break;

            case Behavior.Chase:
                behaviorRoutine = StartCoroutine(ChaseRoutine());
                break;

            case Behavior.Dead:
                agent.isStopped = true;
                break;
        }
    }

    IEnumerator PatrolRoutine()
    {
        while(true)
        {
            // detect when we arrive at destination
            if (destinationReachedCooldown == null && !agent.pathPending && agent.remainingDistance <= destinationReachedThreshold)
            {
                DestinationReached?.Invoke(this);   // allows Director to redirect Nubbie agent
                destinationReachedCooldown = StartCoroutine(DestinationReachedCooldown());
            }

            // if our destination has switched, set new destination
            if (agent.destination != suggestedRoamLocation)
            {
                SetDestination(suggestedRoamLocation);
            }

            // if player is spotted in front of us, start fleeing away
            if (vision.IsPlayerSeen)
            {
                SwitchBehavior(Behavior.Flee);
                yield break;
            }

            // if we see a numball, go and collect it
            if (frontDetector.GetClosestNumball(transform.position) != null)
            {
                SwitchBehavior(Behavior.Collect);
                yield break;
            }

            yield return behaviorUpdateWait;
        }
    }

    IEnumerator FleeRoutine()
    {
        fleeTimer = 0f;

        while(true)
        {
            // flight logic
            Vector3 fleeDirection = (transform.position - player.GetPosition()).normalized;
            Vector3 fleeDestination = transform.position + fleeDirection * fleeDistanceThreshold;
            SetDestination(fleeDestination);

            // if player is too close, keep fleeing
            if (Vector3.Distance(player.GetPosition(), transform.position) < fleeDistanceThreshold)
            {
                // flight resets
                fleeTimer = 0f;
            }

            else
            {
                // keep fleeing until timer is over
                fleeTimer += Time.deltaTime;
                if (fleeTimer > fleeDuration)
                {
                    SwitchBehavior(Behavior.Patrol);
                    yield break;
                }
            }

            yield return behaviorUpdateWait;
        }
    }

    IEnumerator CollectRoutine()
    {
        vacuum.Activate();

        while(true)
        {
            yield return behaviorUpdateWait;

            // go to nearest Numball visible
            Numball numball = frontDetector.GetClosestNumball(transform.position);

            // if we see the player, prioritize fleeing
            if (vision.IsPlayerSeen)
            {
                SwitchBehavior(Behavior.Flee);
                yield break;
            }

            // if numball does not exist or we fail to pathfind
            if (numball == null || !SetDestination(numball.transform.position, false))
            {
                // switch back to patrol
                SwitchBehavior(Behavior.Patrol);
                yield break;
            }
        }
    }

    IEnumerator ChaseRoutine()
    {
        while(true)
        {
            SetDestination(player.GetPosition());

            yield return behaviorUpdateWait;
        }
    }

    public void HitByNumball(Numball numball)
    {
        health -= numball.Number;
        if (health <= 0) Die();
    }

    void Die()
    {
        if (behavior == Behavior.Dead) return;

        SwitchBehavior(Behavior.Dead);
        DropNumballs();
        deathPosition = transform.position;
        Died?.Invoke(this);
    }

    void DropNumballs()
    {
        // drop all numballs
        int[] numballInventory = inventory.PopAll();
        foreach (int numball in numballInventory)
        {
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);

            numballManager.SpawnNumball(numball, transform.position, direction, numballDropForce);
        }
    }

    bool SetDestination(Vector3 destination, bool allowBlockedPath = true)
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(destination, out hit, 5f, NavMesh.AllAreas))
        {
            NavMeshPath path = new();
            if (!agent.CalculatePath(hit.position, path)) return false;

            switch (path.status)
            {
                case NavMeshPathStatus.PathComplete:

                    agent.SetPath(path);
                    return true;

                case NavMeshPathStatus.PathPartial:

                    if (allowBlockedPath)
                    {
                        agent.SetDestination(path.corners[path.corners.Length - 1]);
                        return true;
                    }

                    else return false;

                case NavMeshPathStatus.PathInvalid:
                    return false;
            }            
        }

        return false;
    }

    public void Attack(PlayerHealth playerHealth)
    {
        if (behavior == Behavior.Chase && !attacking)
        {
            attacking = true;
            playerHealth.LoseHealth(damage);
            agent.isStopped = true;
            Attacked?.Invoke();

            StartCoroutine(AttackCooldown());
        }
    }

    IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(attackCooldown);
        attacking = false;
        agent.isStopped = false;
    }

    public void StartChase()
    {
        SwitchBehavior(Behavior.Chase);
    }

    public void StopChase()
    {
        SwitchBehavior(Behavior.Patrol);
    }

    public void Spawn(Vector3 spawnPosition)
    {
        // set position
        agent.enabled = false;
        transform.position = spawnPosition;
        agent.enabled = true;

        // reset state
        attacking = false;
        health = maxHealth;
        SetSpeed(speed);
        gameObject.SetActive(true);

        // restart patrol
        agent.isStopped = false;
        SwitchBehavior(Behavior.Patrol, true);
        DestinationReached?.Invoke(this);           // this lets Director immediately give a destination to the Nubbie
    }

    public void Despawn()
    {
        destinationReachedCooldown = null;   // when disabling nubbie, clear cooldown as well
        vacuum.Deactivate();
        agent.enabled = false;
        gameObject.SetActive(false);
    }

    // cooldown so director does not get spammed with notifications
    IEnumerator DestinationReachedCooldown()
    {
        yield return destinationReachedInterval;
        destinationReachedCooldown = null;
    }

    public bool IsPatrolling() { return behavior == Behavior.Patrol; }
}
