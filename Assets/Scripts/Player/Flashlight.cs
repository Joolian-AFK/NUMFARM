using UnityEngine;

public class Flashlight : MonoBehaviour
{
    public Transform playerCamera;
    public float adjustSpeed = 10f;

    void Update()
    {
        transform.position = playerCamera.position;
        transform.rotation = Quaternion.Lerp(transform.rotation, playerCamera.rotation, Time.deltaTime * adjustSpeed);
    }
}
