using UnityEngine;

public class Stare : MonoBehaviour
{
    // always stare at player for now
    public Transform player;

    private void Update()
    {
        transform.LookAt(player);
    }
}
