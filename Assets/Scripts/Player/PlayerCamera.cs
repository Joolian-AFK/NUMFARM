using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform playerViewpoint;

    [Header("ROTATION")]
    public float cameraDamp = 10f;          // adjust smoothness of camera rotation

    void LateUpdate()
    {
        // follow eyes of player
        transform.SetPositionAndRotation
        (
            playerViewpoint.position,
            Quaternion.Lerp(transform.rotation, playerViewpoint.rotation, Time.deltaTime * cameraDamp)
        );
    }
}
