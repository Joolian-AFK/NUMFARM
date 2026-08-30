using UnityEngine;

public class NumballManager : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject numballPrefab;

    [Header("ATTRIBUTES")]
    public int maxNumballs = 100;    // number of maximum allowed balls

    // pooling
    Numball[] numballPool;
    int poolIndex = -1;

    void Start()
    {
        numballPool = new Numball[maxNumballs];

        // spawn pool of inactive Numballs
        for (int i = 0; i < maxNumballs; i++)
        {
            GameObject numballObject = Instantiate(numballPrefab, transform.position, Quaternion.identity, transform);
            numballPool[i] = numballObject.GetComponent<Numball>();
            numballPool[i].Despawn();
        }
    }

    public void SpawnNumball(Vector3 position, int value, Vector3 direction, float force)
    {
        // advance index and wrap-around
        poolIndex += 1;
        if (poolIndex >= maxNumballs) poolIndex = 0;

        // spawn numball
        numballPool[poolIndex].Spawn(position, value, direction, force);
    }
}
