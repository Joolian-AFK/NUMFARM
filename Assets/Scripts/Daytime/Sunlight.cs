using UnityEngine;

public class Sunlight : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Light sunlight;
    public Clock clock;

    [Header("ATTRIBUTES")]
    public float sunAdjustSpeed = 5f;           // time for Sun to adjust to clock
    public float maxSunlightIntensity = 2f;     // maximum sunlight intensity

    void Update()
    {
        RotateSun();

        FadeLight();
    }

    void RotateSun()
    {
        // convert clock time into target rotation
        Quaternion targetRotation = Quaternion.Euler(clock.DayProgress * 360f, 0f, 0f);

        // always lerp towards the clock's current time
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * sunAdjustSpeed);
    }

    void FadeLight()
    {
        float angle = Mathf.Lerp(0f, 2*Mathf.PI, clock.DayProgress);
        float lightIntensity = Mathf.Max(0f, Mathf.Sin(angle));         // prevent negative light intensity

        lightIntensity = Mathf.Sqrt(lightIntensity);                    // faster light increase + slower light decrease = longer sunlight

        // create true darkness by editing light intensity of these parameters
        RenderSettings.ambientIntensity = lightIntensity;
        RenderSettings.reflectionIntensity = lightIntensity;
        sunlight.intensity = lightIntensity * maxSunlightIntensity;

    }
}
