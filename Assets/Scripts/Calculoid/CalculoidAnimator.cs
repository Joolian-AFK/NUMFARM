using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CalculoidAnimator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Animator animator;
    public NavMeshAgent agent;

    [Header("ATTRIBUTES")]
    public float animationDelay = 0.1f;     // to avoid feeding animator every frame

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
}
