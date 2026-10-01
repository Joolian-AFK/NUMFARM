using UnityEngine;

public class NumballParticlesManager : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject shatterParticlesPrefab;

    [Header("ATTRIBUTES")]
    public int poolSize;
    ParticleSystem[] pool;

    int poolIndex = 0;

    void Start()
    {
        pool = new ParticleSystem[poolSize];

        // create a number of inactive numball particles
        for (int i = 0; i < poolSize; i++)
        {
            GameObject shatterParticles = Instantiate(shatterParticlesPrefab, transform);
            pool[i] = shatterParticles.GetComponent<ParticleSystem>();
        }
    }

    public void Spawn(Vector3 position)
    {
        // set position of particle effect
        pool[poolIndex].transform.position = position;

        // now play particle effect
        pool[poolIndex].gameObject.SetActive(true);
        pool[poolIndex].Play();

        // go to next particle later
        poolIndex += 1;
        if (poolIndex >= poolSize) poolIndex = 0;
    }
}
