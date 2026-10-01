using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAnimator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Animator animator;
    public Animator vacuumAnimator;         // to animate the vacuum gun of the Calculoid
    public NavMeshAgent agent;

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
            float velocity = agent.velocity.magnitude / agent.speed;
            animator.SetFloat("Velocity", velocity);

            // now wait
            yield return wait;
        }
    }

    public void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    public void SetStun(bool stun)
    {
        animator.SetBool("Stun", stun);
    }
}
