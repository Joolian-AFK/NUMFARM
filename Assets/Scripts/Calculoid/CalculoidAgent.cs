using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAgent : MonoBehaviour
{
    [Header("REFERENCES")]
    public NavMeshAgent agent;
    public CalculoidMovement movement;
    public CalculoidVacuum vacuum;
    public CalculoidHealth health;
    public CalculoidVision vision;
    public CalculoidStamina stamina;
    public CalculoidTeleport teleport;
    public NumballDetector detector;

    public float normalTurnSpeed = 120f;            // how quickly Calculoid rotates

    [Header("DURATIONS")]
    public Vector2 runDurationRange = new(1.0f, 4.0f);      // how long Calculoid can run for

    [Header("PATROL")]
    public float locationReachedThreshold = 2.0f;   // distance at which we switch to another patrol location
    Vector3 patrolDestination;                      // store hints from the director

    [Header("CHASE")]
    public float chaseRetentionTime = 5.0f;         // how long Calculoid keeps chasing after losing sight of player
    float chaseRetentionTimer;
    Coroutine runRoutine;

    [Header("ATTACK")]
    public float attackCooldownDuration = 3.0f;
    public float attackTurnSpeed = 2400f;           // massive turning speed for when we need to attack
    bool attackOnCooldown = false;
    Coroutine attackRoutine;

    [Header("CRASH")]
    public Vector2 crashDurationRange = new(2.0f, 3.0f);        // amount of time for crash to end

    [Header("CHANCES")]
    public float chanceToRun = 0.1f;                // chance to run during chase per second

    [Header("UPDATES")]
    public float patrolDelay = 0.2f;                // run patrol code every amount of seconds
    public float chaseDelay = 0.2f;                 // run chase code every amount of seconds

    [Header("DAMAGE")]
    public int touchDamage = 50;                    // damage when touching player
    public float numballToStunMult = 0.025f;        // multiply numball value by this number to get the stun time    

    Coroutine stunRoutine;
    float stunTimer = 0f;                           // track length of stun

    // any events related to the Calculoid
    public event System.Action Stunned;
    public event System.Action RecoveredFromStun;
    public event System.Action StartedPatrol;
    public event System.Action StoppedPatrol;
    public event System.Action StartedChase;
    public event System.Action StoppedChase;
    public event System.Action StartedCrash;
    public event System.Action StoppedCrash;
    public event System.Action StartedRun;
    public event System.Action StoppedRun;
    public event System.Action StartedVacuum;
    public event System.Action StoppedVacuum;
    public event System.Action Attacked;
    public event System.Action RecoveredFromAttack;
    public event System.Action Despawned;
    public event System.Action PatrolDestinationReached;

    // main behaviors
    public enum Behavior 
    { 
        Inactive,           // when day has not begun yet
        Patrol,             // roam around the map
        Chase,              // chase the player
        Crash               // health is depleted, so teleport away
    }

    public enum PatrolBehavior
    {
        Search,             // search for player
        Collect             // focus on collecting Numballs
    }

    Behavior behavior = Behavior.Inactive;
    Coroutine behaviorRoutine;                  // the current behavior running

    PatrolBehavior patrolBehavior = PatrolBehavior.Collect;

    // Director influences behavior of Calculoid during Patrol
    public void ReceiveHint(Vector3 hintedLocation, PatrolBehavior behaviorSuggested)
    {
        // keep the patrol location closest to player / discard hint if unnecessary
        //if (Vector3.Distance(hintedLocation, Camera.main.transform.position) < Vector3.Distance(patrolDestination, Camera.main.transform.position))
        
        patrolDestination = hintedLocation;
        SetPatrolBehavior(behaviorSuggested);
    }

    void SetBehavior(Behavior newBehavior)
    {
        // stop current behavior
        if (behaviorRoutine != null) StopCoroutine(behaviorRoutine);

        // clean up vacuum
        StopVacuum();

        // clean up current behavior
        switch (behavior)
        {
            case Behavior.Chase:
                StopRunning();
                StoppedChase?.Invoke();
                break;

            case Behavior.Patrol:
                StoppedPatrol?.Invoke();
                break;

            case Behavior.Crash:
                StoppedCrash?.Invoke();
                health.UpgradeMaxHealth();
                health.SetHealth(health.maxHealth);
                movement.RemoveRestriction(CalculoidMovement.Restriction.Crash);
                break;
        }   
        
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

    void SetPatrolBehavior(PatrolBehavior newPatrolBehavior)
    {
        // clean up previous behavior
        if (patrolBehavior == PatrolBehavior.Collect) StopVacuum();

        patrolBehavior = newPatrolBehavior;
    }

    void ResetState()
    {
        StopVacuum();
        FinishAttack();
        StopRunning();
        EndStun();
    }

    IEnumerator PatrolRoutine()
    {
        // movement attributes
        movement.SetMode(CalculoidMovement.Mode.Walk);

        // prepare patrol routine
        WaitForSeconds patrolWait = new(patrolDelay);
        StartedPatrol?.Invoke();

        while (true)
        {
            // do nothing while stunned
            while (IsStunned()) yield return null;

            switch(patrolBehavior)
            {
                case PatrolBehavior.Search:

                    // simply patrol where Director leads us
                    UpdateAgentDestination(patrolDestination);
                    break;

                // HOW DO WE GET THIS GUY TO COLLECT BALLS?????????
                case PatrolBehavior.Collect:

                    Numball targetNumball = detector.GetClosestNumball(transform.position);
                    if (targetNumball != null)
                    {
                        bool inVacuumRange = Vector3.Distance(targetNumball.transform.position, vacuum.raycastOrigin.position) < vacuum.vacuumDistance;

                        // absorb closest Numball
                        if (inVacuumRange) StartVacuum();
                        else StopVacuum();

                        // go towards closest Numball too just in case
                        NavMeshHit hit;
                        if (NavMesh.SamplePosition(targetNumball.transform.position, out hit, 5f, NavMesh.AllAreas))
                        {
                            UpdateAgentDestination(hit.position);
                        }
                    }

                    // no Numball, so simply patrol instead
                    else
                    {
                        StopVacuum();
                        UpdateAgentDestination(patrolDestination);
                    }

                    break;
            }

            // if we have reached our patrol destination, notify the director so that we can get more orders
            if (agent.remainingDistance < locationReachedThreshold)
            {
                PatrolDestinationReached?.Invoke();
            }

            // check if we see the player -> start chase
            if (vision.IsPlayerSeen)
            {
                SetBehavior(Behavior.Chase);
            }

            yield return patrolWait;
        }
    }

    void UpdateAgentDestination(Vector3 destination)
    {
        // before setting destination, calculate if path is reachable
        NavMeshPath path = new();
        bool pathFound = agent.CalculatePath(destination, path);

        if (pathFound)
        {
            switch (path.status)
            {
                // path is reachable, so our destination can be pursued normally
                case NavMeshPathStatus.PathComplete:
                    agent.SetDestination(destination);
                    break;

                // path is blocked, so our destination will be the path blocker instead
                case NavMeshPathStatus.PathPartial:
                    agent.SetDestination(path.corners[path.corners.Length - 1]);
                    break;
            }
        }
    }

    // chasing the player
    IEnumerator ChaseRoutine()
    {
        // prepare chase routine
        WaitForSeconds chaseWait = new(chaseDelay);
        chaseRetentionTimer = chaseRetentionTime;
        StartedChase?.Invoke();

        while (true)
        {
            // do nothing while stunned
            while (IsStunned()) yield return null;

            // chance to run
            if (!IsRunning() && !stamina.IsFatigued() && RollToRun())
                StartRunning();

            // when to stop running prematurely
            if (IsRunning() && stamina.IsFatigued())
                StopRunning();

            // go to nearest point on NavMesh to the player
            if (NavMesh.SamplePosition(Camera.main.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                UpdateAgentDestination(hit.position);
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
                if (chaseRetentionTimer <= 0f) SetBehavior(Behavior.Patrol);
            }

            yield return chaseWait;
        }
    }

    bool RollToRun()
    {
        float chance = chanceToRun * chaseDelay;
        return Chance.Roll(chance);
    }

    void StartVacuum()
    {
        if (!vacuum.IsAbsorbing)
        {
            StartedVacuum?.Invoke();
            vacuum.StartVacuum();
        }
    }

    void StopVacuum()
    {
        if (vacuum.IsAbsorbing)
        {
            StoppedVacuum?.Invoke();
            vacuum.StopVacuum();
        }
    }

    void StartRunning()
    {
        if (IsRunning()) return;

        // start running
        movement.SetMode(CalculoidMovement.Mode.Run);
        StartedRun?.Invoke();

        // wait for run to end
        if (runRoutine != null) StopCoroutine(runRoutine);
        runRoutine = StartCoroutine(RunDurationRoutine());
    }

    void StopRunning()
    {
        if (!IsRunning()) return;

        // stop running completely
        if (runRoutine != null) StopCoroutine(runRoutine);
        runRoutine = null;

        movement.SetMode(CalculoidMovement.Mode.Walk);
        StoppedRun?.Invoke();
    }

    IEnumerator RunDurationRoutine()
    {
        // random run duration
        float runDuration = Random.Range(runDurationRange.x, runDurationRange.y);
        yield return new WaitForSeconds(runDuration);

        StopRunning();
    }

    // called when Calculoid loses all of its health
    public void Crash()
    {
        if (behavior != Behavior.Crash)
        {
            SetBehavior(Behavior.Crash);
        }        
    }

    IEnumerator CrashRoutine()
    {
        // crash!!!
        movement.AddRestriction(CalculoidMovement.Restriction.Crash);
        StartedCrash?.Invoke();

        yield return new WaitForSeconds(Chance.RandomInRange(crashDurationRange));

        // only now do we switch behavior back
        SetBehavior(Behavior.Patrol);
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
                attackRoutine = StartCoroutine(AttackRoutine(player));
            }
        }
    }

    IEnumerator AttackRoutine(PlayerHealth player)
    {
        // visuals
        Attacked?.Invoke();
        agent.angularSpeed = attackTurnSpeed;                               // crank up turning speed to make a quick turn

        player.LoseHealth(touchDamage);                                     // player loses health
        movement.AddRestriction(CalculoidMovement.Restriction.Attack);      // force Calculoid to stand still

        // wait briefly
        yield return new WaitForSeconds(attackCooldownDuration * 0.75f);

        // movement allowed again
        movement.RemoveRestriction(CalculoidMovement.Restriction.Attack);
        agent.angularSpeed = normalTurnSpeed;

        // wait for full attack cooldown to end
        yield return new WaitForSeconds(attackCooldownDuration * 0.25f);

        // now we can attack again
        FinishAttack();
    }

    // clear attack manually when needed
    public void FinishAttack()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;

            movement.RemoveRestriction(CalculoidMovement.Restriction.Attack);
            agent.angularSpeed = normalTurnSpeed;
            attackOnCooldown = false;
            RecoveredFromAttack?.Invoke();
        }
    }

    public void HitByNumball(Numball numball)
    {
        // get stunned briefly
        float stunDuration = numball.Number * numballToStunMult;        
        Stun(stunDuration);

        // lose health
        int healthLost = numball.Number;
        health.LoseHealth(healthLost);
    }

    public void Stun(float duration)
    {
        if (!CanBeStunned()) return;

        // interrupt any running
        if (IsRunning()) StopRunning();

        // immediately trigger chase
        if (IsPatrolling()) SetBehavior(Behavior.Chase);

        // apply stun
        stunTimer += duration;
        movement.AddRestriction(CalculoidMovement.Restriction.Stun);
        Stunned?.Invoke();

        // recover from stun later
        if (stunRoutine == null)
            stunRoutine = StartCoroutine(StunRecoveryRoutine());
    }

    IEnumerator StunRecoveryRoutine()
    {
        // deplete stun overtime
        while (stunTimer > 0f)
        {
            stunTimer -= Time.deltaTime;
            yield return null;
        }

        EndStun();
    }

    void EndStun()
    {
        if (stunRoutine != null)
        {
            StopCoroutine(stunRoutine);
            stunRoutine = null;

            // remove stun
            movement.RemoveRestriction(CalculoidMovement.Restriction.Stun);
            RecoveredFromStun?.Invoke();

            // end routine
            stunTimer = 0f;
        }
    }

    public void StopToTeleport()
    {
        movement.AddRestriction(CalculoidMovement.Restriction.Teleport);      // prepare to teleport, so stand still
    }

    public void ResumeFromTeleport()
    {
        movement.RemoveRestriction(CalculoidMovement.Restriction.Teleport);   // resume movement
    }

    // disable calculoid from the game
    public void Despawn()
    {
        ResetState();

        Despawned?.Invoke();
        SetBehavior(Behavior.Inactive);

        gameObject.SetActive(false);
    }

    public void Spawn(Vector3 spawnLocation)
    {
        transform.position = spawnLocation;
        gameObject.SetActive(true);

        // go to the center of the world at first
        // patrolDestination = GetNearbyPosition(Vector3.zero, maxPatrolDistance);
        SetBehavior(Behavior.Patrol);
    }

    bool CanBeStunned() { return behavior != Behavior.Crash; }
    bool IsStunned() { return stunTimer > 0f; }
    public bool IsPatrolling() { return behavior == Behavior.Patrol; }
    public bool IsChasing() { return behavior == Behavior.Chase; }
    public bool IsRunning() { return movement.CurrentMode == CalculoidMovement.Mode.Run; }
    public bool CanTeleport() { return !attackOnCooldown; }
    public bool CanInteract() { return !IsStunned() && behavior != Behavior.Crash && behavior != Behavior.Inactive; }
}
