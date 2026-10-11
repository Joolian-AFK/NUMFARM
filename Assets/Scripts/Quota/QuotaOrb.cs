using System.Collections;
using UnityEngine;

public class QuotaOrb : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Quota quota;

    [Header("ANIMATION")]
    public float scaleUpTime = 0.125f;
    public float scaleDownTime = 1.0f;
    public float numberToScaleIncrease = 0.01f;      // how much to increase scale based on number fed
    public float rotationSpeed = 0.125f;

    Vector3 originScale;
    Coroutine pulseRoutine;
    Transform player;

    void Start()
    {
        // to return to after we eat Numballs
        originScale = transform.localScale;
        player = FindAnyObjectByType<PlayerMovement>().transform;
    }

    void Update()
    {
        Quaternion targetRotation = Quaternion.LookRotation(player.position - transform.position);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    void OnTriggerEnter(Collider other)
    {
        // check for Numball hits
        Numball numball = other.GetComponent<Numball>();
        if (numball != null)
        {
            // remove Numball
            numball.Absorb(transform);

            // feed Numball value to quota
            int number = numball.Number;
            quota.Fill(number);

            // stronger animation the higher the Numball
            Pulse(number);
        }
    }

    // pulse whenever we eat a numball
    void Pulse(int number)
    {
        if (pulseRoutine != null) StopCoroutine(pulseRoutine);
        pulseRoutine = StartCoroutine(PulseRoutine(number));
    }

    // when we have fulfilled our quota
    public void Satisfy()
    {
        // WIP, just despawn for now
        gameObject.SetActive(false);
    }

    // coded in a way that makes the void increase as long as you keep feeding it Numballs!
    IEnumerator PulseRoutine(int number)
    {
        // scale up
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = transform.localScale + Vector3.one * numberToScaleIncrease;
        float time = 0f;

        while(time < scaleUpTime)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, targetScale, time / scaleUpTime);
            yield return null;
        }

        transform.localScale = targetScale;

        // scale back down
        startScale = transform.localScale;
        time = 0f;

        while (time < scaleDownTime)
        {
            time += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, originScale, time / scaleDownTime);
            yield return null;
        }

        // end routine always back at original scale
        transform.localScale = originScale;
        pulseRoutine = null;
    }
}
