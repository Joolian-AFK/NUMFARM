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

    public void SetText(string text)
    {
        faceText.text = text;
    }
}
