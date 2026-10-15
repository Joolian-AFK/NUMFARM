using TMPro;
using UnityEngine;

public class CalculoidFace : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public TextMeshPro faceText;

    public void SetText(string text)
    {
        faceText.text = text;
    }
}
