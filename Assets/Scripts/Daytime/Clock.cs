using System;
using UnityEngine;

public class Clock : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public float dayDuration = 600f;        // duration of day in seconds

    [Header("CONTROL")]
    public float currentTime = 0f;          // current time of day
    public bool timePassing = true;         // is time allowed to pass?

    // handle night time
    bool nightStarted = false;                  // call events when night hits
    public event Action NightStarted;       // other scripts can subscribe to trigger stuff when night hits

    // handle end of day
    public event Action NightEnded;

    // let any script grab day progress
    public float DayProgress { get; private set; }

    void Update()
    {
        if (!timePassing) return;

        // time proceeds
        currentTime += Time.deltaTime;
        DayProgress = currentTime / dayDuration;

        // detect when night begins
        if (!nightStarted && currentTime >= dayDuration / 2)
        {
            nightStarted = true;
            NightStarted?.Invoke();
            return;
        }

        // detect when night ends
        if (currentTime >= dayDuration)
        {
            NightEnded?.Invoke();

            // reset time and move on to the next day
            timePassing = false;
            currentTime = 0f;
            nightStarted = false;

            return;
        }
    }

    public void StartTime()
    {
        timePassing = true;
    }

    public void StopTime()
    {
        timePassing = false;
    }
}
