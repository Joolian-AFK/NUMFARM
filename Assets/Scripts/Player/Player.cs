using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("DEPENDENCIES")]
    public Rigidbody playerBody;            // to move the player
    public Transform playerViewpoint;       // camera follows this viewpoint
    public Transform playerFeet;            // to cast ray and check for ground below
    public PlayerFlashlight flashlight;     // to toggle flashlight
    public LayerMask groundLayer;           // layer to check to enable jump

    [Header("MOVEMENT")]
    public float speed = 10f;               // max speed of player
    public float acceleration = 25f;        // how quickly we reach max speed

    [Header("JUMP")]
    public float jumpHeight = 5f;           // height of jump
    bool grounded = false;
    float groundDistanceToJump = 0.25f;     // how far we can be from ground to be able to jump

    [Header("SENSITIVITY")]
    public float lookSensitivity = 50f;     // how much camera rotates

    // input variables
    Vector3 moveInput = Vector3.zero;
    Vector2 lookInput = Vector2.zero;
    bool jumpInput = false;

    // tracking rotation of player
    float yaw = 0f;
    float pitch = 0f;

    int jumpTries = 0;

    void Start()
    {
        // hide cursor when controlling player
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Look();
        // GroundCheck();
    }

    void FixedUpdate()
    {
        Move();
        Jump();
    }

    void Look()
    {
        // store mouse movement
        yaw += lookInput.x * lookSensitivity * Time.deltaTime;
        pitch -= lookInput.y * lookSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        // rotate view vertically
        playerViewpoint.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    //void GroundCheck()
    //{
    //    // check if we are standing on ground
    //    grounded = 
    //}

    bool IsGrounded()
    {
        return Physics.Raycast(playerFeet.position, Vector3.down, groundDistanceToJump, groundLayer);
    }

    void Move()
    {
        // rotate horizontally based on mouse
        playerBody.MoveRotation(Quaternion.Euler(0f, yaw, 0f));

        // direction changes based on where the player is facing
        Vector3 moveDirection = transform.TransformDirection(moveInput);
        moveDirection.Normalize();

        // calculate velocity to reach (without interfering with gravity)
        Vector3 targetVelocity = new(
            moveDirection.x * speed,
            playerBody.linearVelocity.y,
            moveDirection.z * speed
        );

        // reach velocity overtime
        playerBody.linearVelocity = Vector3.MoveTowards(playerBody.linearVelocity, targetVelocity, Time.fixedDeltaTime * acceleration);
    }

    void Jump()
    {
        if (jumpInput)
        {
            // consume jump input
            jumpInput = false;

            if (IsGrounded())
            {
                // now jump
                playerBody.linearVelocity = new(playerBody.linearVelocity.x, 0f, playerBody.linearVelocity.z);
                playerBody.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            }
        }
    }

    // --- INPUT ---

    public void OnMove(InputValue value)
    {
        // store WASD / left stick input
        moveInput.x = value.Get<Vector2>().x;
        moveInput.z = value.Get<Vector2>().y;
    }

    public void OnLook(InputValue value)
    {
        // store mouse / right stick input
        lookInput = value.Get<Vector2>();
    }

    public void OnFlashlight(InputValue value)
    {
        flashlight.Toggle();
    }

    public void OnJump(InputValue value)
    {
        // request jump
        if (value.isPressed)
        {
            jumpInput = true;
        }
    }
}
