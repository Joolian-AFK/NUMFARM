using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    [Header("REFERENCES")]
    public Image flash;

    [Header("ATTRIBUTES")]
    public Color flashColor;
    public float flashAppearDuration = 0.1f;
    public float flashDecayDuration = 0.5f;

    Color transparent = new(0f, 0f, 0f, 0f);
    Coroutine alphaRoutine;

    void Flash()
    {
        if (alphaRoutine != null) StopCoroutine(alphaRoutine);
        alphaRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float time = 0f;

        while(time < flashAppearDuration)
        {
            time += Time.deltaTime;
            flash.color = Color.Lerp(transparent, flashColor, time / flashAppearDuration);
            yield return null;
        }

        time = 0f;
        flash.color = flashColor;

        while(time < flashDecayDuration)
        {
            time += Time.deltaTime;
            flash.color = Color.Lerp(flashColor, transparent, time / flashDecayDuration);
            yield return null;
        }

        flash.color = transparent;
        alphaRoutine = null;
    }

    void OnEnable()
    {
        PlayerHealth health = FindAnyObjectByType<PlayerHealth>();
        health.Damaged += Flash;
    }

    void OnDisable()
    {
        PlayerHealth health = FindAnyObjectByType<PlayerHealth>();
        health.Damaged -= Flash;
    }
}
