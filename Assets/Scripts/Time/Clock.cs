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
    bool nightStarted = false;              // call events when night hits

    // for time-related events
    public event Action DayStarted;
    public event Action NightStarted;       // other scripts can subscribe to trigger stuff when night hits
    public event Action NightEnded;

    // let any script grab day progress
    public float DayProgress { get; private set; } = 1f;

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

            // stop time at end of day
            timePassing = false;
            currentTime = 0f;
            nightStarted = false;
            return;
        }
    }

    public void StartDay()
    {
        currentTime = 0f;
        timePassing = true;
        DayStarted?.Invoke();
    }

    public void EndDay()
    {
        currentTime = dayDuration;
        timePassing = false;
    }

    public void StartTime()
    {
        timePassing = true;
    }

    public void StopTime()
    {
        timePassing = false;
    }

    public bool IsNight()
    {
        return currentTime >= dayDuration / 2;
    }

    public bool IsDay()
    {
        return currentTime < dayDuration / 2;
    }

    public void SetTime(float time0To1)
    {
        currentTime = Mathf.Lerp(0f, dayDuration, time0To1);
    }
}
