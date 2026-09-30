using UnityEngine;

public class CalculoidTrigger : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public CalculoidAgent calculoid;
    public CalculoidAnimator animator;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.LoseHealth(calculoid.touchDamage);
            animator.PlayAttack();
        }
    }
}
