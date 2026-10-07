using System.Collections;
using UnityEngine;

public class InteractionIcon : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public float showTime = 0.25f;
    public float hideTime = 0.25f;

    Coroutine scaleRoutine;

    void Start()
    {
        transform.localScale = Vector3.zero;
    }

    public void Show()
    {
        SetScaleOvertime(Vector3.one, showTime);
    }   
    
    public void Hide()
    {
        SetScaleOvertime(Vector3.zero, hideTime);
    }

    void SetScaleOvertime(Vector3 scale, float duration)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleRoutine(scale, duration));
    }

    IEnumerator ScaleRoutine(Vector3 targetScale, float duration)
    {
        Vector3 initScale = transform.localScale;
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initScale, targetScale, time / duration);
            yield return null;
        }

        // end routine
        transform.localScale = targetScale;
        scaleRoutine = null;
    }
}
