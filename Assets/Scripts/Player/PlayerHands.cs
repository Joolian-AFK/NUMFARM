using UnityEngine;

public class PlayerHands : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Transform player;
    public Transform handsRoot;

    [Header("ANIMATION")]
    public float adjustSpeed = 5f;

    void Update()
    {
        // follow player and face their direction
        transform.SetPositionAndRotation
        (
            transform.position = handsRoot.position,
            transform.rotation = Quaternion.Lerp(transform.rotation, player.rotation, Time.deltaTime * adjustSpeed)
        );

    }
}
