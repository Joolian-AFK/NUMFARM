using UnityEngine;

public class CalculoidStare : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;

    [Header("ATTRIBUTES")]
    public float rotationSpeed = 1f;
    public Transform body;
    public Transform rotatingTransform;
    Transform target;

    public bool isStaring = false;

    void Start()
    {
        target = Camera.main.transform;
    }

    void Update()
    {
        if (isStaring)
        {
            // get direction to camera
            Vector3 direction = target.position - rotatingTransform.position;

            // get rotation to apply
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Vector3 targetEuler = targetRotation.eulerAngles;

            // select axes to rotate (while keeping others the same)
            Vector3 currentEuler = transform.eulerAngles;
            currentEuler.x = targetEuler.x;
            currentEuler.y = targetEuler.y;
            currentEuler.z = targetEuler.z;

            // smoothly rotate towards player
            rotatingTransform.rotation = Quaternion.Lerp(rotatingTransform.rotation, Quaternion.Euler(currentEuler), Time.deltaTime * rotationSpeed);
        }

        else
        {
            // just stare at nothing
            rotatingTransform.rotation = Quaternion.Lerp(rotatingTransform.rotation, body.rotation, Time.deltaTime * rotationSpeed);
        }
    }

    void StartStaring() { isStaring = true; }
    void StopStaring() { isStaring = false; }

    void OnEnable() { calculoid.StartedChase += StartStaring; calculoid.StoppedChase += StopStaring; }
    void OnDisable() { calculoid.StartedChase -= StartStaring; calculoid.StoppedChase -= StopStaring; }
}
