using UnityEngine;

public class Oscillate : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform oscillatingTransform;

    [Header("ATTRIBUTES")]
    public bool oscillating = true;
    public float frequency = 0.5f;      // frequency of oscillation
    public float amplitude = 15f;       // amplitude of oscillation

    float time;
    float oscillation;

    void Update()
    {
        if (oscillating)
        {
            time += Time.deltaTime;
            oscillation = Mathf.Sin(time * frequency) * amplitude;

            Vector3 currentRotation = oscillatingTransform.localEulerAngles;
            oscillatingTransform.localRotation = Quaternion.Euler(currentRotation.x, currentRotation.y, oscillation);
        }
    }

    public void Enable(bool enabled)
    {
        oscillating = enabled;
    }
}
