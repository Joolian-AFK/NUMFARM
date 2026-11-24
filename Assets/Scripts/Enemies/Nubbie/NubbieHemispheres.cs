using System.Collections;
using UnityEngine;

public class NubbieHemispheres : MonoBehaviour
{
    // to animate all hemispheres
    public Transform[] hemispheres;
    Vector3[] openPositions;
    Vector3[] closedPositions;

    public float closedPositionMultiplier = 0.75f;
    public float animationDuration = 0.5f;

    Coroutine hemisphereRoutine;

    void Start()
    {
        openPositions = new Vector3[hemispheres.Length];
        closedPositions = new Vector3[hemispheres.Length];

        for(int i = 0; i < hemispheres.Length; i++)
        {
            openPositions[i] = hemispheres[i].localPosition;
            closedPositions[i] = hemispheres[i].localPosition * closedPositionMultiplier;
        }
    }

    public void Close()
    {
        if (hemisphereRoutine != null) StopCoroutine(hemisphereRoutine);
        hemisphereRoutine = StartCoroutine(HemisphereRoutine(closedPositions, animationDuration));
    }

    public void Open()
    {
        if (hemisphereRoutine != null) StopCoroutine(hemisphereRoutine);
        hemisphereRoutine = StartCoroutine(HemisphereRoutine(openPositions, animationDuration));
    }

    IEnumerator HemisphereRoutine(Vector3[] toPositions, float duration)
    {
        // get initial positions
        Vector3[] initialPositions = new Vector3[hemispheres.Length];
        for(int i = 0; i < hemispheres.Length; i++)
        {
            initialPositions[i] = hemispheres[i].localPosition;
        }

        float time = 0f;
        float progress;

        while(time < duration)
        {
            // move hemispheres overtime
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / duration);

            for(int i = 0; i < hemispheres.Length; i++)
            {
                hemispheres[i].localPosition = Vector3.Lerp(initialPositions[i], toPositions[i], progress);
            }

            yield return null;
        }

        // end routine
        for (int i = 0; i < hemispheres.Length; i++)
        {
            hemispheres[i].localPosition = toPositions[i];
        }

        hemisphereRoutine = null;
    }
}
