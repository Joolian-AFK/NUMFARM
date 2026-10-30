using System.Collections;
using TMPro;
using UnityEngine;

public class CalculoidFace : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public TextMeshPro faceText;

    [Header("ATTRIBUTES")]
    public string patrolFace = ":|";
    public string chaseFace = ":)";
    public string runFace = "=)";
    public string stunnedFace = ":/";
    public string crashedFace = ":(";

    Coroutine colorRoutine;

    public void SetText(string text)
    {
        faceText.text = text;
    }

    public void SetColor(Color color, float duration)
    {
        if (colorRoutine != null) StopCoroutine(colorRoutine);
        colorRoutine = StartCoroutine(ColorRoutine(color, duration));
    }

    IEnumerator ColorRoutine(Color toColor, float duration)
    {
        Color initColor = faceText.color;
        float time = 0f;

        while(time < duration)
        {
            time += Time.deltaTime;
            faceText.color = Color.Lerp(initColor, toColor, time / duration);
            yield return null;
        }

        faceText.color = toColor;
        colorRoutine = null;
    }
}
