using System.Collections;
using TMPro;
using UnityEngine;

public class Numball : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Rigidbody body;
    public Renderer render;
    public TextMeshPro content;

    public int Number { get; private set; }
    public float Weight { get; private set; }

    Coroutine scaleRoutine;         // to scale ball up and down
    float scaleDuration = 0.25f;

    // CALLED BY NUMBER GENERATOR TO SPAWN NUMBALL!
    public void Spawn(Vector3 position, int number, Vector3 direction, float force)
    {
        Teleport(position);
        SetNumber(number);
        Push(direction, force);
    }

    void Teleport(Vector3 position)
    {
        // turn off rigid body
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;

        // vanish
        transform.localScale = Vector3.zero;

        // teleport ball to position and reenable body
        transform.position = position;
        body.isKinematic = false;
    }

    void Push(Vector3 direction, float force)
    {
        direction.Normalize();

        if (!body.isKinematic)
        {
            body.AddForce(direction * force, ForceMode.Impulse);
        }
    }

    void SetNumber(int newNumber)
    {
        // set number
        Number = newNumber;
        content.text = Number.ToString();

        // number determines color, weight, and size
        SetScale(NumberToScale(newNumber), scaleDuration);
        SetColor(NumberToColor(newNumber));
        Weight = NumberToWeight(newNumber);
    }

    // grabbed by the player
    public void Grab()
    {
        // Numball is disabled and returns to pool
        body.isKinematic = true;
        SetScale(Vector3.zero);
    }

    public void SetScale(Vector3 newScale)
    {
        transform.localScale = newScale;
    }

    public void SetScale(Vector3 newScale, float duration)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleRoutine(newScale, duration));
    }

    public void SetColor(Color newColor)
    {

    }

    // set scale overtime
    IEnumerator ScaleRoutine(Vector3 newScale, float duration)
    {
        // prepare to scale
        Vector3 initScale = transform.localScale;
        float time = 0f;

        // scaling loop
        while(time < duration)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.Lerp(initScale, newScale, time / duration);
            yield return null;
        }

        // end routine
        transform.localScale = newScale;
        scaleRoutine = null;
    }

    // CONVERTING NUMBER INTO PROPERTIES
    Vector3 NumberToScale(int number)
    {
        return Vector3.one;
    }

    Color NumberToColor(int number)
    {
        return Color.black;
    }

    float NumberToWeight(int number)
    {
        return 1f;
    }
}
