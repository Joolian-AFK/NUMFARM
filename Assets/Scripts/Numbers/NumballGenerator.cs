using System.Collections;
using UnityEngine;

public class NumberGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumballManager numballManager;

    [Header("ATTRIBUTES")]
    public Vector2Int valueRange;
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
            int value = Random.Range(valueRange.x, valueRange.y);

            // randomize direction upward
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);
            direction.Normalize();

            numballManager.SpawnNumball(transform.position, value, direction, ejectForce);
        }
    }
}
