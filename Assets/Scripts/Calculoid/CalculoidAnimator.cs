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

    public void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    public void SetStun(bool stun)
    {
        animator.SetBool("Stun", stun);
    }
}
