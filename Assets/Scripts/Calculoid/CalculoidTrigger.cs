using UnityEngine;

public class CalculoidTrigger : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            calculoid.Attack(player);
        }
    }
}
