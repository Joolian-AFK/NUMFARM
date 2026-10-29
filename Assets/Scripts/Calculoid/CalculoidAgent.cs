using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAgent : MonoBehaviour
{
    [Header("REFERENCES")]
    public NavMeshAgent agent;
    public CalculoidDirector director;
    public CalculoidAnimator animator;
    public CalculoidHealth health;
    public CalculoidVision vision;
    public CalculoidStamina stamina;
    public CalculoidStare stare;
    public CalculoidTeleport teleport;

    [Header("SPEEDS")]
    public float normalSpeed = 7.5f;                // speed while walking without consuming stamina
    public float vacuumSpeed = 5f;                  // speed while using vacuum
    public float runSpeed = 12.5f;                  // speed while using stamina to move
    public float speedToAcceleration = 1.5f;        // deriving acceleration of agent from any speed
    public float normalTurnSpeed = 120f;            // how quickly Calculoid rotates

    [Header("DURATIONS")]
    public Vector2 runDurationRange = new(1.0f, 4.0f);      // how long Calculoid can run for

    [Header("PATROL")]
    public float maxPatrolDistance = 50f;           // max distance to next patrol spot
    public float locationReachedThreshold = 1.0f;   // distance at which we switch to another patrol location
    Vector3 patrolDestination;                      // store hints from the director

    [Header("CHASE")]
    public float chaseRetentionTime = 5.0f;         // how long Calculoid keeps chasing after losing sight of player
    float chaseRetentionTimer;
    Coroutine runRoutine;

    [Header("ATTACK")]
    public float attackCooldownDuration = 2.0f;
    public float attackTurnSpeed = 1200f;           // massive turning speed for when we need to attack
    bool attackOnCooldown = false;
    Coroutine attackRoutine;

    [Header("CRASH")]
    public Vector2 crashDurationRange = new(2.0f, 3.0f);        // amount of time for crash to end
    public Vector2 restDurationRange = new(15.0f, 30.0f);       // amount of time before Calculoid resumes movement after health is depleted

    [Header("CHANCES")]
    public float chanceToRun = 0.1f;                // chance to run during chase per second
    public float chanceToSwitchPatrol = 0.1f;       // chance to switch patrol location per second

    [Header("UPDATES")]
    public float patrolDelay = 0.2f;                // run patrol code every amount of seconds
    public float chaseDelay = 0.1f;                 // run chase code every amount of seconds

    [Header("DAMAGE")]
    public int touchDamage = 50;                    // damage when touching player
    public float numballToStunMult = 0.025f;        // multiply numball value by this number to get the stun time    

    Coroutine stunRoutine;
    float stunTimer = 0f;                           // track length of stun

    // any events related to the Calculoid
    public event System.Action Stunned;
    public event System.Action RecoveredFromStun;
    public event System.Action StartedPatrol;
    public event System.Action StartedChase;
    public event System.Action StartedCrash;
    public event System.Action StoppedCrash;
    public event System.Action RecoveredFromCrash;
    public event System.Action Attacked;
    public event System.Action Despawned;

    // main behaviors
    enum Behavior 
    { 
        Inactive,           // when day is over
        Patrol,             // roam around the map
        Chase,              // chase the player
        Crash               // when health is depleted, teleport away
    }

    // how are we moving? Used to determine how fast Calculoid should go
    public enum MovementMode
    {
        Walk,
        Run,
        Still,
        Vacuum
    }

    Behavior behavior = Behavior.Inactive;
    MovementMode movement = MovementMode.Walk;

    Coroutine behaviorRoutine;                  // the current behavior running

    public void ReceiveHint(Vector3 hintedLocation)
    {
        // keep the patrol location closest to player / discard hint if unnecessary
        if (Vector3.Distance(hintedLocation, Camera.main.transform.position) < Vector3.Distance(patrolDestination, Camera.main.transform.position))
            patrolDestination = hintedLocation;
    }

    void SetBehavior(Behavior newBehavior)
    {
        // stop current behavior
        if (behaviorRoutine != null) StopCoroutine(behaviorRoutine);

        // now set new behavior
        behavior = newBehavior;
        switch (behavior)
        {
            case Behavior.Patrol:
                behaviorRoutine = StartCoroutine(PatrolRoutine());
                break;

            case Behavior.Chase:                
                behaviorRoutine = StartCoroutine(ChaseRoutine());
                break;

            case Behavior.Crash:
                behaviorRoutine = StartCoroutine(CrashRoutine());
                break;
        }
    }

    IEnumerator PatrolRoutine()
    {
        // prepare patrol routine
        WaitForSeconds patrolWait = new(patrolDelay);
        SetMovementMode(MovementMode.Walk);
        stare.isStaring = false;
        StartedPatrol?.Invoke();

        while (true)
        {
            // do nothing while stunned
            while (IsStunned()) yield return null;

            // if we have reached patrol destination, roll dice to move to next spot
            if (agent.remainingDistance < locationReachedThreshold)
            {
                float chance = chanceToSwitchPatrol * patrolDelay;
                if (Chance.Roll(chance))
                    patrolDestination = GetNearbyPosition(transform.position, maxPatrolDistance);
            }

            agent.SetDestination(patrolDestination);

            // check if we see the player -> start chase
            if (vision.IsPlayerSeen)
            {
                SetBehavior(Behavior.Chase);
            }

            yield return patrolWait;
        }
    }

    // chasing the player
    IEnumerator ChaseRoutine()
    {
        // prepare chase routine
        WaitForSeconds chaseWait = new(chaseDelay);
        chaseRetentionTimer = chaseRetentionTime;
        SetMovementMode(MovementMode.Walk);
        stare.isStaring = true;
        StartedChase?.Invoke();

        while (true)
        {
            // do nothing while stunned
            while (IsStunned()) yield return null;

            // chance to run
            if (!IsRunning() && !stamina.IsFatigued() &&  RollToRun())
            {
                StartRunning();
            }

            // when to stop running prematurely
            if (IsRunning() && stamina.IsFatigued())
            {
                StopRunning();
            }

            // go to nearest point on NavMesh to the player
            if (NavMesh.SamplePosition(Camera.main.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            // player visibility makes us more likely to keep chasing
            if (vision.IsPlayerSeen)
            {
                chaseRetentionTimer += chaseDelay;
                if (chaseRetentionTimer > chaseRetentionTime) chaseRetentionTimer = chaseRetentionTime;
            }

            // player not visible so gradually lose chase
            else
            {
                chaseRetentionTimer -= chaseDelay;
                if (chaseRetentionTimer <= 0f) StopChaseToPatrol();
            }

            yield return chaseWait;
        }
    }

    void StopChaseToPatrol()
    {
        StopRunning();
        SetBehavior(Behavior.Patrol);
    }

    public void SetMovementMode(MovementMode newMode)
    {
        // same mode, no need to set anything
        if (movement == newMode) return;

        // clean up previous movement
        if (movement == MovementMode.Still)
        {
            agent.isStopped = false;
        }

        // set new mode and attributes associated with it
        movement = newMode;
        switch (movement)
        {
            case MovementMode.Walk:
                agent.speed = normalSpeed;
                break;

            case MovementMode.Run:
                agent.speed = runSpeed;
                break;

            case MovementMode.Vacuum:
                agent.speed = vacuumSpeed;
                break;

            case MovementMode.Still:
                agent.velocity = Vector3.zero;
                agent.speed = 0f;
                agent.isStopped = true;
                break;
        }

        // derive acceleration from speed
        agent.acceleration = agent.speed * speedToAcceleration;
    }

    bool RollToRun()
    {
        float chance = chanceToRun * chaseDelay;
        return Chance.Roll(chance);
    }

    void StartRunning()
    {
        if (runRoutine != null) StopCoroutine(runRoutine);
        runRoutine = StartCoroutine(RunRoutine());
    }

    void StopRunning()
    {
        if (runRoutine != null) StopCoroutine(runRoutine);
        SetMovementMode(MovementMode.Walk);
    }

    IEnumerator RunRoutine()
    {
        // set run
        SetMovementMode(MovementMode.Run);

        // random run duration
        float runDuration = Random.Range(runDurationRange.x, runDurationRange.y);
        yield return new WaitForSeconds(runDuration);

        // stop running
        runRoutine = null;
        SetMovementMode(MovementMode.Walk);
    }

    // called when Calculoid loses all of its health
    public void Crash()
    {
        SetBehavior(Behavior.Crash);
    }

    IEnumerator CrashRoutine()
    {
        // crash!!!
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        stare.isStaring = false;
        StartedCrash?.Invoke();

        yield return new WaitForSeconds(Chance.RandomInRange(crashDurationRange));

        StoppedCrash?.Invoke();

        // now teleport away and rest
        // teleport.Teleport()

        yield return new WaitForSeconds(Chance.RandomInRange(restDurationRange));

        // resume our behavior
        health.SetHealth(health.maxHealth);
        SetBehavior(Behavior.Patrol);
        agent.isStopped = false;
        RecoveredFromCrash?.Invoke();
    }

    public void PlayerTouched(PlayerHealth player)
    {
        // start chase immediately
        if (behavior == Behavior.Patrol)
        {
            SetBehavior(Behavior.Chase);
        }

        // attack player
        if (behavior == Behavior.Chase)
        {
            if (!attackOnCooldown)
            {
                attackOnCooldown = true;
                if (attackRoutine != null) StopCoroutine(attackRoutine);
                attackRoutine = StartCoroutine(AttackRoutine(player));
            }
        }
    }

    IEnumerator AttackRoutine(PlayerHealth player)
    {
        // visuals
        Attacked?.Invoke();
        agent.angularSpeed = attackTurnSpeed;           // crank up turning speed to make a quick turn

        player.LoseHealth(touchDamage);                 // player loses health
        SetMovementMode(MovementMode.Still);            // force Calculoid to stand still

        // wait briefly
        yield return new WaitForSeconds(attackCooldownDuration * 0.5f);

        // movement allowed again
        SetMovementMode(MovementMode.Walk);
        agent.angularSpeed = normalTurnSpeed;

        // wait for full attack cooldown to end
        yield return new WaitForSeconds(attackCooldownDuration * 0.5f);

        // now we can attack again
        attackOnCooldown = false;
        attackRoutine = null;
    }

    // clear attack manually when needed
    public void ClearAttack()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;

            SetMovementMode(MovementMode.Walk);
            agent.angularSpeed = normalTurnSpeed;
            attackOnCooldown = false;
        }
    }

    public void HitByNumball(Numball numball)
    {
        // lose health
        int healthLost = numball.Number;
        health.LoseHealth(healthLost);

        // get stunned briefly
        float stunDuration = numball.Number * numballToStunMult;        
        Stun(stunDuration);
    }

    public void Stun(float duration)
    {
        if (!CanBeStunned()) return;

        // apply stun
        stunTimer += duration;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
        Stunned?.Invoke();

        // recover from stun
        if (stunRoutine == null)
            stunRoutine = StartCoroutine(StunRecoveryRoutine());
    }

    IEnumerator StunRecoveryRoutine()
    {
        // deplete stun overtime
        while(stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            yield return null;
        }

        // remove stun
        if (CanResumeMovement()) agent.isStopped = false;
        RecoveredFromStun?.Invoke();

        // end routine
        stunTimer = 0f;
        stunRoutine = null;
    }

    Vector3 GetNearbyPosition(Vector3 origin, float maxDistance)
    {
        int attempt = 0;
        while (attempt < 10)
        {
            attempt++;

            Vector2 randomOffset = Random.insideUnitCircle * maxDistance;
            Vector3 randomLocation = new(origin.x + randomOffset.x, origin.y, origin.z + randomOffset.y);

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomLocation, out hit, 5f, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }

        return transform.position;
    }

    public void StopToTeleport()
    {
        SetMovementMode(MovementMode.Still);   // prepare to teleport, so stand still
    }

    public void ResumeFromTeleport()
    {
        SetMovementMode(MovementMode.Walk);   // resume movement
    }

    // disable calculoid from the game
    public void Despawn()
    {
        Despawned?.Invoke();

        SetBehavior(Behavior.Inactive);
        gameObject.SetActive(false);
    }

    public void Spawn(Vector3 spawnLocation)
    {
        transform.position = spawnLocation;
        gameObject.SetActive(true);

        // go to the center of the world at first
        patrolDestination = GetNearbyPosition(Vector3.zero, maxPatrolDistance);
        SetBehavior(Behavior.Patrol);
    }

    bool CanResumeMovement() { return behavior != Behavior.Crash; }
    bool CanBeStunned() { return behavior != Behavior.Crash; }
    bool IsStunned() { return stunTimer > 0f; }
    public bool IsPatrolling() { return behavior == Behavior.Patrol; }
    public bool IsChasing() { return behavior == Behavior.Chase; }
    public bool IsRunning() { return movement == MovementMode.Run; }
    public bool CanTeleport() { return !attackOnCooldown; }
}
