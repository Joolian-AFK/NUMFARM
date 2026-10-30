using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidMovement : MonoBehaviour
{
    [Header("REFERENCES")]
    public NavMeshAgent agent;      // to control speed and movement of agent

    [Header("SPEEDS")]
    public float normalSpeed = 7.5f;                // speed while walking without consuming stamina
    public float vacuumSpeed = 5f;                  // speed while using vacuum
    public float runSpeed = 12.5f;                  // speed while using stamina to move
    public float speedToAcceleration = 1.5f;        // deriving acceleration of agent from any speed

    // how are we moving? Used to determine how fast Calculoid should go
    public enum Mode
    {
        Inactive,
        Walk,
        Run,
        Vacuum
    }

    public Mode CurrentMode { get; private set; } = Mode.Inactive;

    // ----------------------------------

    public enum Restriction
    {
        Stun,
        Attack,
        Teleport,
        Crash
    }

    HashSet<Restriction> restrictions = new();       // restrictions currently active on the calculoid
    public bool IsRestricted => restrictions.Count > 0;     // all restrictions need to be removed before Calculoid can move

    // -----------------------------------

    public void AddRestriction(Restriction restriction)
    {
        restrictions.Add(restriction);
        if (IsRestricted)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    public void RemoveRestriction(Restriction restriction)
    {
        restrictions.Remove(restriction);
        if (!IsRestricted)
        {
            agent.isStopped = false;
        }
    }

    // -----------------------------------

    public void SetMode(Mode newMode)
    {
        // set new mode and attributes associated with it
        CurrentMode = newMode;
        switch (CurrentMode)
        {
            case Mode.Walk:
                agent.speed = normalSpeed;
                break;

            case Mode.Run:
                agent.speed = runSpeed;
                break;

            case Mode.Vacuum:
                agent.speed = vacuumSpeed;
                break;
        }

        RefreshAcceleration();
    }

    void RefreshAcceleration()
    {
        // derive acceleration from speed
        agent.acceleration = agent.speed * speedToAcceleration;
    }
}
