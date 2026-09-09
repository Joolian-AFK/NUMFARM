using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public PlayerInput input;
    public Rigidbody body;                  // to move the player
    public Transform viewpoint;             // camera follows this viewpoint
    public Transform feet;                  // to cast ray and check for ground below
    [Header("")]
    public PlayerAnimator animator;         // to animate player
    [Header("")]
    public LayerMask groundLayer;           // layer to check to enable jump

    [Header("MOVEMENT")]
    public float speed = 10f;               // max speed of player
    public float acceleration = 25f;        // how quickly we reach max speed

    [Header("JUMP")]
    public float jumpHeight = 5f;           // height of jump
    float groundDistanceToJump = 0.25f;     // how far we can be from ground to be able to jump

    [Header("SENSITIVITY")]
    public float lookSensitivity = 50f;     // how much camera rotates

    // tracking rotation of player
    float yaw = 0f;
    float pitch = 0f;

    void Start()
    {
        // hide cursor when controlling player
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
    }

    void FixedUpdate()
    {
        Move();
        Jump();
    }

    void Look()
    {
        // store mouse movement
        yaw += input.LookInput.x * lookSensitivity * Time.deltaTime;
        pitch -= input.LookInput.y * lookSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        // rotate view vertically
        viewpoint.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        // rotate horizontally based on mouse
        body.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        // direction changes based on where the player is facing
        Vector3 moveDirection = transform.TransformDirection(input.MoveInput);
        moveDirection.Normalize();

        // calculate velocity to reach (without interfering with gravity)
        Vector3 targetVelocity = new(
            moveDirection.x * speed,
            body.linearVelocity.y,
            moveDirection.z * speed
        );

        // reach velocity overtime
        body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, targetVelocity, Time.fixedDeltaTime * acceleration);
    }

    void Jump()
    {
        if (input.JumpInput)
        {
            if (IsGrounded())
            {
                // now jump
                body.linearVelocity = new(body.linearVelocity.x, 0f, body.linearVelocity.z);
                body.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
                animator.Jump();
            }
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(feet.position, Vector3.down, groundDistanceToJump, groundLayer);
    }
}
