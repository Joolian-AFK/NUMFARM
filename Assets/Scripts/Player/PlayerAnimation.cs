using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Animator animator;
    PlayerMovement player;

    // helpers
    Vector2 horizontalVelocity;
    float velocity;

    void Start()
    {
        // get dependencies
        player = GetComponent<PlayerMovement>();
    }

    void FixedUpdate()
    {
        // determine all animations based on rigid body velocity
        horizontalVelocity = new(player.body.linearVelocity.x, player.body.linearVelocity.z);

        // feed velocity to animator to dynamically change animations
        velocity = horizontalVelocity.magnitude / player.speed;
        animator.SetFloat("Velocity", velocity);
        animator.SetFloat("Speed", velocity + 0.5f);                    // this speeds up walking and running animation based on speed
        animator.SetFloat("Vertical", player.body.linearVelocity.y);
    }

    // needs to be triggered separately
    public void Jump()
    {
        animator.SetTrigger("Jump");
    }
}