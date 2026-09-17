using UnityEngine;

public class Stare : MonoBehaviour
{
    // always stare at the camera
    Transform player;

    void Start()
    {
        player = Camera.main.transform;
    }

    void Update()
    {
        transform.LookAt(player);
    }
}
