using UnityEngine;

public class CalculoidTrigger : MonoBehaviour
{
    [Header("REFERENCES")]
    public CalculoidAgent calculoid;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            calculoid.PlayerTouched(player);
        }
    }
}
