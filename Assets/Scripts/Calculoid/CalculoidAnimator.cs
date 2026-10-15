using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAnimator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public Animator animator;
    public Animator vacuumAnimator;         // to animate the vacuum gun of the Calculoid
    public NavMeshAgent agent;
    public CalculoidFace face;              // control the Calculoid's face

    [Header("ATTRIBUTES")]
    public float animationDelay = 0.1f;     // feeding animator only some times

    void Start()
    {
        StartCoroutine(AnimatorRoutine());
    }

    IEnumerator AnimatorRoutine()
    {
        WaitForSeconds wait = new(animationDelay);

        while (true)
        {
            // always feed how fast agent is going
            float velocity = agent.velocity.magnitude / calculoid.normalSpeed;
            animator.SetFloat("Velocity", velocity);

            // now wait
            yield return wait;
        }
    }

    public void PlayChase()
    {
        face.SetText(face.chaseFace);
    }

    public void PlayPatrol()
    {
        face.SetText(face.patrolFace);
    }

    public void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    public void PlayCrash()
    {
        animator.SetBool("Crash", true);
        face.SetText(face.crashedFace);
    }

    public void PlayStun()
    {
        animator.SetBool("Stun", true);
        face.SetText(face.stunnedFace);
    }

    public void StopCrash()
    {
        animator.SetBool("Crash", false);

        // update face
        if (calculoid.IsChasing()) face.SetText(face.chaseFace);
        if (calculoid.IsPatrolling()) face.SetText(face.patrolFace);
    }

    public void StopStun()
    {
        animator.SetBool("Stun", false);

        // update face
        if (calculoid.IsChasing()) face.SetText(face.chaseFace);
        if (calculoid.IsPatrolling()) face.SetText(face.patrolFace);
    }

    void OnEnable()
    {
        calculoid.StartedChase += PlayChase;
        calculoid.StartedPatrol += PlayPatrol;
        calculoid.Stunned += PlayStun;
        calculoid.RecoveredFromStun += StopStun;
        calculoid.Crashed += PlayCrash;
    }

    void OnDisable()
    {
        calculoid.StartedChase -= PlayChase;
        calculoid.StartedPatrol -= PlayPatrol;
        calculoid.Stunned -= PlayStun;
        calculoid.RecoveredFromStun -= StopStun;
        calculoid.Crashed -= PlayCrash;
    }
}
