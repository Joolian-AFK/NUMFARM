using UnityEngine;

public class PlayerHands : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform handsRoot;

    [Header("ANIMATION")]
    public float followSpeed = 10f;
    public float rotationSpeed = 5f;

    void Update()
    {
        // follow player and face their direction
        transform.SetPositionAndRotation
        (
            transform.position = Vector3.Lerp(transform.position, handsRoot.position, Time.deltaTime * followSpeed),
            transform.rotation = Quaternion.Lerp(transform.rotation, handsRoot.rotation, Time.deltaTime * rotationSpeed)
        );
    }
}
