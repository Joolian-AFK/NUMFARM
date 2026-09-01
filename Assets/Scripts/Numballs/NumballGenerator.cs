using System.Collections;
using UnityEngine;

public class NumberGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballManager numballManager;

    [Header("ATTRIBUTES")]
    public Vector2Int numberRange;
    public Transform spawnPoint;
    public float spawnInterval;
    public float ejectForce;

    void Start()
    {
        // start spawning numbers
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        WaitForSeconds spawnWait = new(spawnInterval);

        while(true)
        {
            yield return spawnWait;

            // randomize value
            int value = Random.Range(numberRange.x, numberRange.y);

            // randomize direction upward
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);
            direction.Normalize();

            numballManager.SpawnNumball(spawnPoint.position, value, direction, ejectForce);
        }
    }
}
