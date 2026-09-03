using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Animator animator;
    public Player player;

    // helpers
    Vector2 horizontalVelocity;
    float velocity;

    void FixedUpdate()
    {
        // determine all animations based on rigid body velocity
        horizontalVelocity = new(player.body.linearVelocity.x, player.body.linearVelocity.z);

        // calculate amount of velocity from 0 to 1
        velocity = horizontalVelocity.magnitude / player.speed;
        animator.SetFloat("Velocity", velocity);
        animator.SetFloat("Speed", velocity + 0.5f);       // this speeds up walking and running animation based on speed

        // feed fall to animator
        animator.SetFloat("Fall", player.body.linearVelocity.y);
    }

    // needs to be triggered separately
    public void Jump()
    {
        animator.SetTrigger("Jump");
    }
}