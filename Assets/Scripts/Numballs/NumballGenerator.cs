using System.Collections;
using TMPro;
using UnityEngine;

public class NumballGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    NumballManager numballManager;              // to spawn Numballs
    public NumberSequence sequence;             // custom number sequence for each generator
    public TextMeshPro sequenceText;            // text to display number sequence
    public Transform spawnPoint;                // where to spawn Numballs

    [Header("ATTRIBUTES")]
    public int numbersUnlocked = 5;                     // starting range of numbers in the sequence
    public float spawnInterval = 5f;                    // how much we wait before spawning a numball
    public float intervalUpgradeMultiplier = 0.9f;      // how much we multiply the interval duration for each upgrade
    public float ejectForce = 5f;                       // launch speed of Numballs when spawned

    int sequenceIndex = 0;                      // where we are in the sequence

    void Start()
    {
        // get additional dependencies
        numballManager = FindAnyObjectByType<NumballManager>();

        // display generator's sequence
        UpdateSequenceText();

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
            if (sequenceIndex >= numbersUnlocked) sequenceIndex = 0;

            // randomize direction upward
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);
            direction.Normalize();

            // finally, SPAWN THE NUMBALL!!!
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
        numbersUnlocked++;
        UpdateSequenceText();
    }

    void UpdateSequenceText()
    {
        // create string to display number sequence
        string sequenceString = "";
        for (int i = 0; i < numbersUnlocked; i++)
        {
            // gradually add numbers to string
            string number = sequence.GetNumber(i).ToString();
            sequenceString += number;

            // last character shouldn't be a space
            if (i != numbersUnlocked - 1)
            sequenceString += " ";
        }

        // update text in the world
        sequenceText.text = sequenceString;
    }

    // get a random number from the sequence
    public int GetRandomNumber()
    {
        return sequence.GetNumber(Random.Range(0, numbersUnlocked));
    }

    public int GetMaxNumber()
    {
        return sequence.GetNumber(numbersUnlocked - 1);
    }

    public int GetLockedNumber()
    {
        return sequence.GetNumber(numbersUnlocked);
    }

    public int GetMinNumber()
    {
        return sequence.GetNumber(0);
    }
}
