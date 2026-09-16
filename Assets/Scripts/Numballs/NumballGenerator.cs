using System.Collections;
using UnityEngine;

public class NumballGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumberSequence sequence;             // custom number sequence for each generator
    public NumballManager numballManager;       // to spawn Numballs
    public Transform spawnPoint;                // where to spawn Numballs

    [Header("ATTRIBUTES")]
    public int sequenceUnlocked = 5;                   // starting range of numbers in the sequence
    public float spawnInterval = 5f;                   // how much we wait before spawning a numball
    public float intervalUpgradeMultiplier = 0.9f;     // how much we multiply the interval duration for each upgrade
    public float ejectForce = 5f;                      // launch speed of Numballs when spawned

    int sequenceIndex = 0;              // where we are in the sequence

    void Start()
    {
        // start spawning numbers
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(spawnInterval * intervalUpgradeMultiplier);

            // get next value
            int value = sequence.GetNumber(sequenceIndex);

            // proceed in the sequence (with wrap-around)
            sequenceIndex++;
            if (sequenceIndex >= sequenceUnlocked) sequenceIndex = 0;

            // randomize direction upward
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);
            direction.Normalize();

            numballManager.SpawnNumball(value, spawnPoint.position, direction, ejectForce);
        }
    }

    public void UpgradeSpeed()
    {
        // slightly decrease the spawn interval via multiplication
        spawnInterval *= intervalUpgradeMultiplier;
    }

    public void UpgradeSequence()
    {
        // increase range by a number in the sequence
        sequenceUnlocked++;
    }

    // get a random number from the sequence
    public int GetRandomNumber()
    {
        return sequence.GetNumber(Random.Range(0, sequenceUnlocked));
    }

    public int GetMaxNumber()
    {
        return sequence.GetNumber(sequenceUnlocked - 1);
    }

    public int GetMinNumber()
    {
        return sequence.GetNumber(0);
    }
}
