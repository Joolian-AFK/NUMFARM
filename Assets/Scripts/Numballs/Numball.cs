using System.Collections;
using TMPro;
using UnityEngine;

public class Numball : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Rigidbody body;
    public Renderer render;
    public TextMeshPro content;
    public Collider collision;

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

    // state variables
    public bool Grabbable {get; private set;}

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

        Grabbable = true;
    }

    public void Despawn()
    {
        Grabbable = false;
        gameObject.SetActive(false);
    }

    void Teleport(Vector3 position)
    {
        // turn off rigid body
        SetPhysics(false);

        // vanish
        transform.localScale = Vector3.zero;

        // teleport ball to position and reenable body
        transform.position = position;
        SetPhysics(true);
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

    // visual vacuum animation
    public void Absorb(Transform destination, float duration)
    {
        Grabbable = false;
        SetPhysics(false);

        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        StartCoroutine(AbsorbRoutine(destination, duration));
    }

    IEnumerator AbsorbRoutine(Transform destination, float duration)
    {
        Vector3 initPosition = transform.position;
        Vector3 initScale = transform.localScale;
        float time = 0f;
        float lerp;

        while(time < duration)
        {
            time += Time.deltaTime;
            lerp = time / duration;

            transform.position = Vector3.Lerp(initPosition, destination.position, lerp);
            transform.localScale = Vector3.Lerp(initScale, Vector3.zero, lerp);

            yield return null;
        }

        // end routine
        transform.position = destination.position;
        transform.localScale = Vector3.zero;
        Despawn();
    }

    public void SetPhysics(bool enabled)
    {
        // reset physics
        if (!enabled)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        // enable collision and rigid body
        collision.enabled = enabled;
        body.isKinematic = !enabled;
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

    // used by the inventory to display Numballs
    public Color GetColor()
    {
        return material.GetColor("_BaseColor");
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

    // CONVERTING NUMBER INTO VISUAL PROPERTIES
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
