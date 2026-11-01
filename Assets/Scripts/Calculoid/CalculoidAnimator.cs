using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAnimator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public CalculoidMovement movement;
    public Animator animator;
    public Animator vacuumAnimator;         // to animate the vacuum gun of the Calculoid
    public ParticleSystem vacuumParticles;
    public NavMeshAgent agent;
    public CalculoidFace face;              // control the Calculoid's face

    [Header("ATTRIBUTES")]
    public float animationDelay = 0.1f;                                             // feeding animator only some times
    public float[] animatorSpeeds = {0f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 2f };      // pick at random between these speeds every animation tick

    IEnumerator AnimatorRoutine()
    {
        WaitForSeconds wait = new(animationDelay);

        while (true)
        {
            // always feed how fast agent is going
            float velocity = agent.velocity.magnitude / movement.normalSpeed;
            animator.SetFloat("Velocity", velocity);

            // randomly set animator speed to make this thing look absolutely broken
            animator.speed = animatorSpeeds[Random.Range(0, animatorSpeeds.Length)];

            // now wait
            yield return wait;
        }
    }

    void PlayChase()
    {
        face.SetText(face.chaseFace);
    }

    void PlayPatrol()
    {
        face.SetText(face.patrolFace);
    }

    void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    void PlayCrash()
    {
        animator.enabled = false;
        face.SetText(face.crashedFace);
    }

    void PlayStun()
    {
        animator.SetBool("Stun", true);
        face.SetText(face.stunnedFace);
    }

    void PlayRun()
    {
        face.SetText(face.runFace);
    }

    void PlayAim()
    {
        vacuumAnimator.SetBool("Aim", true);
    }

    void StopAim()
    {
        vacuumAnimator.SetBool("Aim", false);
    }

    void PlayVacuum()
    {
        vacuumAnimator.SetBool("Vacuum", true);
        vacuumParticles.Play();
    }

    void StopVacuum()
    {
        vacuumAnimator.SetBool("Vacuum", false);
        vacuumParticles.Stop();
    }

    void StopRun()
    {
        face.SetText(face.chaseFace);
    }

    void StopCrash()
    {
        animator.enabled = true;
        face.SetText(face.patrolFace);
    }

    void StopStun()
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
        calculoid.StartedRun += PlayRun;
        calculoid.StoppedRun += StopRun;
        calculoid.StartedCrash += PlayCrash;
        calculoid.StoppedCrash += StopCrash;
        calculoid.Attacked += PlayAttack;
        calculoid.StartedVacuum += PlayVacuum;
        calculoid.StoppedVacuum += StopVacuum;

        // restart animation routine
        StartCoroutine(AnimatorRoutine());
    }

    void OnDisable()
    {
        calculoid.StartedChase -= PlayChase;
        calculoid.StartedPatrol -= PlayPatrol;
        calculoid.Stunned -= PlayStun;
        calculoid.RecoveredFromStun -= StopStun;
        calculoid.StartedRun -= PlayRun;
        calculoid.StoppedRun -= StopRun;
        calculoid.StartedCrash -= PlayCrash;
        calculoid.StoppedCrash -= StopCrash;
        calculoid.Attacked -= PlayAttack;
        calculoid.StartedVacuum -= PlayVacuum;
        calculoid.StoppedVacuum -= StopVacuum;
    }
}
