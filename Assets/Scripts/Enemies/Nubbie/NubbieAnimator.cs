using System.Collections;
using UnityEngine;

public class NubbieAnimator : MonoBehaviour
{
    [Header("REFERENCES")]
    public Animator animator;
    public NubbieAgent nubbie;
    public NubbieVacuum vacuum;
    public NubbieHemispheres hemispheres;
    public ParticleSystem vacuumParticles;
    public GameObject deathParticlesPrefab;

    Coroutine updateRoutine;

    WaitForSeconds updateWait = new(0.125f);
    
    void OnEnable()
    {
        updateRoutine = StartCoroutine(AnimationRoutine());

        vacuum.VacuumStarted += PlayVacuum;
        vacuum.VacuumStopped += StopVacuum;
        nubbie.Attacked += PlayAttack;
        nubbie.Died += DeathFX;
    }

    void OnDisable()
    {
        vacuum.VacuumStarted -= PlayVacuum;
        vacuum.VacuumStopped -= StopVacuum;
        nubbie.Attacked -= PlayAttack;
        nubbie.Died -= DeathFX;
    }

    void DeathFX(NubbieAgent nubbie)
    {
        Instantiate(deathParticlesPrefab, nubbie.transform.position, Quaternion.identity);
    }

    IEnumerator AnimationRoutine()
    {
        while(true)
        {
            animator.SetFloat("Velocity", nubbie.agent.velocity.magnitude / nubbie.agent.speed);
            yield return updateWait;
        }
    }

    void PlayAttack()
    {
        animator.SetTrigger("Attack");
    }

    void PlayVacuum()
    {
        hemispheres.Open();
        vacuumParticles.Play();
    }

    void StopVacuum()
    {
        hemispheres.Close();
        vacuumParticles.Stop();
    }
}
