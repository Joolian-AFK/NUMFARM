using UnityEngine;

public class PlayerHands : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform playerCamera;

    [Header("ANIMATION")]
    public float followSpeed = 10f;
    public float rotationSpeed = 5f;

    void Update()
    {
        // follow player and face their direction
        transform.SetPositionAndRotation
        (
            transform.position = Vector3.Lerp(transform.position, playerCamera.position, Time.deltaTime * followSpeed),
            transform.rotation = Quaternion.Lerp(transform.rotation, playerCamera.rotation, Time.deltaTime * rotationSpeed)
        );
    }
}
