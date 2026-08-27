using UnityEngine;

public class NumballManager : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject numballPrefab;

    [Header("ATTRIBUTES")]
    public int maxNumballs = 100000;    // number of maximum allowed balls

    void Start()
    {
        // spawn pool of inactive Numballs

    }

    public void SpawnNumball(Vector3 position, int value, Vector3 direction, float force)
    {
        // take last numball from pool, activate it, and spawn it at the generator
    }
}
