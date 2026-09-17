using UnityEngine;

public class FacePlayer : MonoBehaviour
{
    [Header("ATTRIBUTES")]
    public float rotationSpeed = 2.5f;

    [Header("ALLOWED ROTATIONS")]
    public bool x = true;
    public bool y = true;
    public bool z = true;

    // always stare at the camera
    Transform playerCamera;

    void Start()
    {
        playerCamera = Camera.main.transform;
    }

    void Update()
    {
        // get direction to camera
        Vector3 direction = playerCamera.position - transform.position;

        // get rotation to apply
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Vector3 targetEuler = targetRotation.eulerAngles;

        // select axes to rotate (while keeping others the same)
        Vector3 currentEuler = transform.eulerAngles;
        if (x) currentEuler.x = targetEuler.x;
        if (y) currentEuler.y = targetEuler.y;
        if (z) currentEuler.z = targetEuler.z;

        // smoothly rotate towards player
        transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(currentEuler), Time.deltaTime * rotationSpeed);
    }
}