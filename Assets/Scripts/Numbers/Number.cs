using TMPro;
using UnityEngine;

public class Number : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Renderer render;
    public TextMeshPro number;

    public int Value { get; private set; }
    public float Weight { get; private set; }

    // called by Number Generator when creating a Number
    public void SetValue(int newValue)
    {
        // set value
        Value = newValue;
        number.text = Value.ToString();

        // value determines color, weight, and size
        transform.localScale = ValueToScale();
        render.material.SetColor("Whatever", ValueToColor());
        Weight = ValueToWeight();
    }

    // CONVERTING VALUE INTO PROPERTIES
    Vector3 ValueToScale()
    {
        return Vector3.one;
    }

    Color ValueToColor()
    {
        return Color.black;
    }

    float ValueToWeight()
    {
        return 1f;
    }
}
