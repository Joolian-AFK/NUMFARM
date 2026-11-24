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
    NumballParticlesManager particlesManager;
    NumballManager manager;

    // main properties
    public int Number { get; private set; }
    public float Weight { get; private set; }

    // scaling
    Coroutine scaleRoutine;
    float scaleDuration = 0.125f;

    // color handling
    MaterialPropertyBlock material;

    // state variables
    public bool Absorbable {get; private set;}

    void Awake()
    {
        material = new();       // needs to be initialized here otherwise Unity dies
    }

    public void Spawn(Vector3 position, int number, Vector3 direction, float force, Rigidbody parent)
    {
        gameObject.SetActive(true);

        Teleport(position);
        SetNumber(number);
        Push(direction, force, parent);

        Absorbable = true;
    }

    public void Despawn()
    {
        Absorbable = false;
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

    public void Push(Vector3 direction, float force, Rigidbody parent = null)
    {
        direction.Normalize();

        if (!body.isKinematic)
        {
            if (parent != null) body.linearVelocity += parent.linearVelocity;   // inherit velocity of player
            body.AddForce(direction * force, ForceMode.Impulse);
        }
    }

    void SetNumber(int newNumber)
    {
        // set number
        Number = newNumber;
        content.text = Number.ToString();

        // number determines color, weight, and size
        SetScale(manager.NumberToScale(newNumber), scaleDuration);
        SetColor(manager.NumberToColor(newNumber));
        Weight = manager.NumberToWeight(newNumber);
    }

    // when Numball needs to get absorbed by something (like vacuum gun or places in the map)
    public void Absorb(Transform destination, float duration = 1f)
    {
        Absorbable = false;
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
            if (!body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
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

    // when Numball damages something
    public void Shatter()
    {
        particlesManager.Spawn(transform.position);
        Despawn();
    }

    // set manager without relying on public references
    public void SetManager(NumballManager newManager, NumballParticlesManager newParticlesManager)
    {
        manager = newManager;
        particlesManager = newParticlesManager;
    }
}
