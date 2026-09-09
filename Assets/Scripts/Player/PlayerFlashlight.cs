using System.Collections;
using UnityEngine;

public class PlayerFlashlight : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerInput input;
    public Transform playerCamera;
    public Light flashlight;

    [Header("ROTATION")]
    public float adjustSpeed = 10f;

    [Header("FLICKERING")]
    public Vector2 flickerDelay = new(0.1f, 0.2f);
    public Vector2Int flickerAmount = new(3, 6);
    Coroutine flickerRoutine;

    void Start()
    {
        // off by default
        flashlight.enabled = false;
    }

    void Update()
    {
        // flashlight follows camera and smoothly rotates
        transform.SetPositionAndRotation
        (
            playerCamera.position,
            Quaternion.Lerp(transform.rotation, playerCamera.rotation, Time.deltaTime * adjustSpeed)
        );
    }

    // toggle flashlight
    public void Toggle()
    {
        flashlight.enabled = !flashlight.enabled;
    }

    // toggle flashlight on and off randomly
    public void Flicker()
    {
        if (flickerRoutine != null) StopCoroutine(flickerRoutine);
        flickerRoutine = StartCoroutine(FlickerRoutine());
    }

    IEnumerator FlickerRoutine()
    {
        // decide how many flickers
        int numFlickers = Random.Range(flickerAmount.x, flickerAmount.y);

        // flicker flashlight on and off
        for (int i = 0; i < numFlickers; i++)
        {
            Toggle();

            // random wait between flickers
            float randomDelay = Random.Range(flickerDelay.x, flickerDelay.y);
            yield return new WaitForSeconds(randomDelay);
        }

        // end routine
        flickerRoutine = null;
    }

    // INPUT SUBSCRIPTION
    void OnEnable() { input.FlashlightFired += Toggle; }
    void OnDisable() { input.FlashlightFired -= Toggle; }
}
