using System.Collections;
using TMPro;
using UnityEngine;

public class NumballGenerator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public NumberSequence sequence;             // custom number sequence for each generator
    public TextMeshPro sequenceText;            // text to display number sequence
    public Transform ejector;                   // where to spawn Numballs
    NumballManager numballManager;              // to spawn Numballs
    Clock clock;

    [Header("ATTRIBUTES")]
    public int numbersUnlocked = 5;                     // starting range of numbers in the sequence
    public float spawnInterval = 5f;                    // how much we wait before spawning a numball
    public float intervalUpgradeMultiplier = 0.9f;      // how much we multiply the interval duration for each upgrade
    public float ejectForce = 5f;                       // launch speed of Numballs when spawned
    public float maxAngleOffset = 5f;                   // apply random angle offset to Numballs being shot out

    int sequenceIndex = 0;                              // where we are in the sequence

    void Start()
    {
        // get additional dependencies
        numballManager = FindAnyObjectByType<NumballManager>();
        clock = FindAnyObjectByType<Clock>();

        // display generator's sequence
        sequenceText.text = GetSequenceString();

        // start spawning numbers
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while(true)
        {
            yield return new WaitForSeconds(spawnInterval * intervalUpgradeMultiplier);

            // if time is paused, do not spawn anything
            if (!clock.timePassing) continue;

            // get next value
            int value = sequence.GetNumber(sequenceIndex);

            // proceed in the sequence (with wrap-around)
            sequenceIndex++;
            if (sequenceIndex >= numbersUnlocked) sequenceIndex = 0;

            // offset direction randomly
            Vector3 offsetDirection = Quaternion.Euler(
                Random.Range(-15f, 15f), 
                Random.Range(-15f, 15f), 
                Random.Range(-15f, 15f)) 
                * ejector.forward;

            offsetDirection.Normalize();

            // finally, SPAWN THE NUMBALL!!!
            numballManager.SpawnNumball(value, ejector.position, offsetDirection, ejectForce);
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
        sequenceText.text = GetSequenceString();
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

    public string GetSequenceString()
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

        return sequenceString;
    }

    // get sequence in integers
    public int[] GetSequence()
    {
        int[] sequenceIntegers = new int[numbersUnlocked];
        for (int i = 0; i < numbersUnlocked; i++)
        {
            sequenceIntegers[i] = sequence.GetNumber(i);
        }

        return sequenceIntegers;
    }
}
