using System.Collections;
using UnityEngine;

public class CalculoidGlitch : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform glitchedParent;

    [Header("ATTRIBUTES")]
    public float maxGlitchTranslation = 0.25f;
    public float maxGlitchRotation = 45f;
    public float maxGlitchScale = 0.25f;

    public Vector2 delayRange = new(0.5f, 5f);
    public bool isGlitching = true;

    void Start()
    {
        // take all children
        for (int i = 0; i < glitchedParent.childCount; i++)
        {
            Transform child = glitchedParent.GetChild(i);

            // apply glitch on all transforms
            StartCoroutine(TranslationRoutine(child));
            StartCoroutine(RotationRoutine(child));
            StartCoroutine(ScaleRoutine(child));
        }
    }

    IEnumerator TranslationRoutine(Transform alteredTransform)
    {
        Vector3 initPosition = alteredTransform.localPosition;

        while (true)
        {
            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // now glitch object out
            if (isGlitching)
            {
                alteredTransform.Translate(
                Random.Range(-maxGlitchTranslation, maxGlitchTranslation),
                Random.Range(-maxGlitchTranslation, maxGlitchTranslation),
                Random.Range(-maxGlitchTranslation, maxGlitchTranslation)
                );
            }

            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // return to normal
            alteredTransform.localPosition = initPosition;
        }
    }

    IEnumerator RotationRoutine(Transform alteredTransform)
    {
        Quaternion initRotation = alteredTransform.localRotation;

        while(true)
        {
            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // now glitch object out
            if (isGlitching)
            {
                alteredTransform.Rotate(
                Random.Range(-maxGlitchRotation, maxGlitchRotation),
                Random.Range(-maxGlitchRotation, maxGlitchRotation),
                Random.Range(-maxGlitchRotation, maxGlitchRotation)
                );
            }

            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // return to normal
            alteredTransform.localRotation = initRotation;
        }
    }

    IEnumerator ScaleRoutine(Transform alteredTransform)
    {
        Vector3 initScale = alteredTransform.localScale;

        while (true)
        {
            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // now glitch object out
            if (isGlitching)
            {
                alteredTransform.localScale += new Vector3(
                Random.Range(-maxGlitchScale, maxGlitchScale),
                Random.Range(-maxGlitchScale, maxGlitchScale),
                Random.Range(-maxGlitchScale, maxGlitchScale)
                );
            }

            // wait random amount
            yield return new WaitForSeconds(Random.Range(delayRange.x, delayRange.y));

            // return to normal
            alteredTransform.localScale = initScale;
        }
    }
}
