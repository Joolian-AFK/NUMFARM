using System.Collections;
using TMPro;
using UnityEngine;

public class Numball : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Rigidbody body;
    public Renderer render;
    public TextMeshPro content;

    // converting value into attributes
    Vector2Int numberRange = new(1, 100);
    Vector2 scaleRange = new(0.5f, 2.5f);
    Vector2 weightRange = new(0f, 1f);

    // main properties
    public int Number { get; private set; }
    public float Weight { get; private set; }

    // scaling
    Coroutine scaleRoutine;
    float scaleDuration = 0.25f;

    // color handling
    MaterialPropertyBlock material;

    void Awake()
    {
        material = new();       // needs to be initialized here otherwise Unity dies
    }

    public void Spawn(Vector3 position, int number, Vector3 direction, float force)
    {
        gameObject.SetActive(true);

        Teleport(position);
        SetNumber(number);
        Push(direction, force);
    }

    public void Despawn()
    {
        gameObject.SetActive(false);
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
        Despawn();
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
        material.SetColor("_BaseColor", newColor);
        render.SetPropertyBlock(material);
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
        float scale = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        float scaleValue = Mathf.Lerp(scaleRange.x, scaleRange.y, scale);
        return new(scaleValue, scaleValue, scaleValue);
    }

    Color NumberToColor(int number)
    {
        float hue = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        return Color.HSVToRGB(hue, 0.5f, 0.5f);
    }

    float NumberToWeight(int number)
    {
        float weight = Mathf.InverseLerp(numberRange.x, numberRange.y, number);
        float weightValue = Mathf.Lerp(weightRange.x, weightRange.y, weight);
        return weightValue;
    }
}
