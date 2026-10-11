using System.Collections;
using UnityEngine;

public class QuotaOrb : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Quota quota;
    public Clock clock;
    public Collider triggerCollider;

    [Header("ANIMATION")]
    public float scaleUpTime = 0.125f;
    public float scaleDownTime = 1.0f;
    public float numberToScaleIncrease = 0.01f;      // how much to increase scale based on number fed
    public float rotationSpeed = 0.125f;
    public float numballAbsorptionTime = 1f;

    Vector3 defaultScale;
    Coroutine pulseRoutine;
    Transform player;

    void Start()
    {
        triggerCollider.enabled = false;
        transform.localScale = Vector3.zero;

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
            numball.Absorb(transform, numballAbsorptionTime);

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
        float progress;

        while(time < scaleUpTime)
        {
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / scaleUpTime);
            transform.localScale = Vector3.Lerp(startScale, targetScale, progress);
            yield return null;
        }

        transform.localScale = targetScale;

        // scale back down
        startScale = transform.localScale;
        time = 0f;

        while (time < scaleDownTime)
        {
            time += Time.deltaTime;
            progress = Mathf.SmoothStep(0f, 1f, time / scaleDownTime);
            transform.localScale = Vector3.Lerp(startScale, defaultScale, progress);
            yield return null;
        }

        // end routine always back at original scale
        transform.localScale = defaultScale;
        pulseRoutine = null;
    }

    void Appear()
    {
        triggerCollider.enabled = true;
        defaultScale = Vector3.one;
        Pulse(1);
    }

    void Disappear()
    {
        triggerCollider.enabled = false;
        defaultScale = Vector3.zero;
        Pulse(1);
    }

    // subscribe to Clock events
    void OnEnable() { clock.DayStarted += Appear; clock.NightEnded += Disappear; }
    void OnDisable() { clock.DayStarted -= Appear; clock.NightEnded -= Disappear; }
}
