using System.Collections;
using UnityEngine;

public class CalculoidVisualCrash : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;
    public Transform[] crashingTransforms;
    public ParticleSystem crashParticles;

    [Header("ATTRIBUTES")]
    public Vector2 glitchDelayRange = new(0.05f, 0.25f);     // delay between each glitch
    public float maxGlitchTranslation = 0.5f;
    public float maxGlitchRotation = 90f;
    public float maxGlitchScale = 0.5f;

    bool isCrashing = false;

    // make the Calculoid literally fall apart
    void StartCrash()
    {
        isCrashing = true;
        crashParticles.Play();

        foreach (Transform crashingTransform in crashingTransforms)
        {
            // apply glitch on all transforms
            StartCoroutine(TranslationRoutine(crashingTransform));
            StartCoroutine(RotationRoutine(crashingTransform));
            StartCoroutine(ScaleRoutine(crashingTransform));
        }
    }

    void StopCrash()
    {
        crashParticles.Stop();
        isCrashing = false;     // this should stop all coroutines automatically
    }

    IEnumerator TranslationRoutine(Transform alteredTransform)
    {
        Vector3 initPosition = alteredTransform.localPosition;

        while (isCrashing)
        {
            // now glitch object out
            alteredTransform.Translate(
            Random.Range(-maxGlitchTranslation, maxGlitchTranslation),
            Random.Range(-maxGlitchTranslation, maxGlitchTranslation),
            Random.Range(-maxGlitchTranslation, maxGlitchTranslation)
            );

            // wait random amount
            yield return new WaitForSeconds(Chance.RandomInRange(glitchDelayRange));
        }

        // return to normal when done crashing
        alteredTransform.localPosition = initPosition;
    }

    IEnumerator RotationRoutine(Transform alteredTransform)
    {
        Quaternion initRotation = alteredTransform.localRotation;

        while (isCrashing)
        {
            alteredTransform.Rotate(
            Random.Range(-maxGlitchRotation, maxGlitchRotation),
            Random.Range(-maxGlitchRotation, maxGlitchRotation),
            Random.Range(-maxGlitchRotation, maxGlitchRotation)
            );

            // wait random amount
            yield return new WaitForSeconds(Chance.RandomInRange(glitchDelayRange));
        }

        // return to normal
        alteredTransform.localRotation = initRotation;
    }

    IEnumerator ScaleRoutine(Transform alteredTransform)
    {
        Vector3 initScale = alteredTransform.localScale;

        while (isCrashing)
        {
            alteredTransform.localScale += new Vector3(
            Random.Range(-maxGlitchScale, maxGlitchScale),
            Random.Range(-maxGlitchScale, maxGlitchScale),
            Random.Range(-maxGlitchScale, maxGlitchScale)
            );

            // wait random amount
            yield return new WaitForSeconds(Chance.RandomInRange(glitchDelayRange));
        }

        // return to normal
        alteredTransform.localScale = initScale;
    }

    // subscribe to crash-related events
    void OnEnable() { calculoid.StartedCrash += StartCrash; calculoid.StoppedCrash += StopCrash; }
    void OnDisable() { calculoid.StartedCrash -= StartCrash; calculoid.StoppedCrash -= StopCrash; }
}
