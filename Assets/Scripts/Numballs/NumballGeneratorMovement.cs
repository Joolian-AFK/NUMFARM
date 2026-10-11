using System.Collections;
using UnityEngine;

public class NumballGeneratorMovement : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform root;
    Clock clock;

    [Header("ATTRIBUTES")]
    public Vector3 liftDestination;
    public Vector3 descentDestination;
    [Space(5)]
    public float descentTime = 1f;
    public float liftTime = 1f;
    [Space(5)]
    public Vector2 rotationSpeedRange = new(5f, 30f);

    float rotationSpeed;
    Coroutine movementRoutine;

    // keeping track of entities nearby
    PlayerMovement playerDetected;
    CalculoidAgent calculoidDetected;

    bool lifted;

    void Start()
    {
        clock = FindAnyObjectByType<Clock>();

        RandomizeRotationSpeed();
        Lift();
    }

    void Update()
    {
        // rotate when up in the air
        if (lifted && clock.timePassing)
        {
            root.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // detect entities entering the area
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null)
        {
            playerDetected = player;
            if (lifted) Descend();
        }

        CalculoidAgent calculoid = other.GetComponentInParent<CalculoidAgent>();
        if (calculoid != null)
        {
            calculoidDetected = calculoid;
            if (lifted) Descend();
        }
    }

    void OnTriggerExit(Collider other)
    {
        // detect entities leaving the area
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player != null)
        {
            playerDetected = null;
        }

        CalculoidAgent calculoid = other.GetComponentInParent<CalculoidAgent>();
        if (calculoid != null)
        {
            calculoidDetected = null;
        }

        if (!lifted && !AreEntitiesNearby()) Lift();
    }

    bool AreEntitiesNearby()
    {
        return playerDetected != null || calculoidDetected != null;
    }

    void Lift()
    {
        lifted = true;

        if (movementRoutine != null) StopCoroutine(movementRoutine);
        movementRoutine = StartCoroutine(MoveRoutine(liftDestination, liftTime));

        RandomizeRotationSpeed();
    }

    void Descend()
    {
        lifted = false;

        if (movementRoutine != null) StopCoroutine(movementRoutine);
        movementRoutine = StartCoroutine(MoveRoutine(descentDestination, descentTime));
    }

    IEnumerator MoveRoutine(Vector3 destination, float duration)
    {
        Vector3 start = root.localPosition;
        float time = 0f;
        float progress;

        while(time < duration)
        {
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / duration);
            root.localPosition = Vector3.Lerp(start, destination, progress);
            yield return null;
        }

        // end routine
        root.localPosition = destination;
        movementRoutine = null;
    }

    void RandomizeRotationSpeed()
    {
        rotationSpeed = Random.Range(rotationSpeedRange.x, rotationSpeedRange.y);

        // flip direction at random
        if (Coin.Flip()) rotationSpeed *= -1;            
    }
}
