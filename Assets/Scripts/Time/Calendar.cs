using UnityEngine;

public class Calendar : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Clock clock;                 // to turn the clock on or off

    int daysPassed = 0;                 // count the days passed
    public int daysAvailable = 30;      // 30 days to complete the game

    public void DayPassed()
    {
        daysPassed += 1;

        // TODO: update text or something like that to display number of days
    }
}
