using System.Collections;
using UnityEngine;

public class Fog : MonoBehaviour
{
    [Header("REFERENCES")]
    public Clock clock;

    [Header("ATTRIBUTES")]
    public Color dayFogColor;
    public Color nightFogColor;
    public float fadeDuration;

    Coroutine fadeRoutine;

    void Start()
    {
        RenderSettings.fogColor = nightFogColor;
    }

    public void SetDayFog()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(dayFogColor));
    }

    public void SetNightFog()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeRoutine(nightFogColor));
    }

    IEnumerator FadeRoutine(Color endColor)
    {
        Color startColor = RenderSettings.fogColor;
        float time = 0f;
        float progress;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / fadeDuration);
            RenderSettings.fogColor = Color.Lerp(startColor, endColor, progress);
            yield return null;
        }

        // end routine
        fadeRoutine = null;
        RenderSettings.fogColor = endColor;
    }

    // subscribe to day events
    void OnEnable() { clock.DayStarted += SetDayFog; clock.ReachedSunset += SetNightFog; }
    void OnDisable() { clock.DayStarted -= SetDayFog; clock.ReachedSunset -= SetNightFog; }
}
