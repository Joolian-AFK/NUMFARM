using System.Collections;
using UnityEngine;

public class NumberGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public GameObject numberPrefab;

    [Header("ATTRIBUTES")]
    public Vector2Int numberRange;
    public float spawnInterval;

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

            // create number and assign value
            GameObject numberObject = Instantiate(numberPrefab, transform.position, Quaternion.identity);
            Number number = numberObject.GetComponent<Number>();
            number.SetValue(Random.Range(numberRange.x, numberRange.y));
        }
    }
}
