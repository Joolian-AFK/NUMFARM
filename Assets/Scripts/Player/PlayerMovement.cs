using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("REFERENCES")]
    public PlayerVacuum vacuum;             // to change speed when using vacuum
    public PlayerInput input;               // I wonder why I need input to move the player?????
    public Rigidbody body;                  // to move the player
    public Transform viewpoint;             // camera follows this viewpoint
    public Transform feet;                  // to cast ray and check for ground below
    public LayerMask groundLayer;           // layer to check to enable jump
    PlayerStamina stamina;                  // to determine when we can run
    PlayerInventory inventory;              // to avoid looking around when inventory is open
    PlayerAnimator animator;                // to animate player

    [Header("SPEED")]
    public float speed = 10f;               // max speed of player
    public float runSpeed = 20f;            // max speed when running
    public float vacuumSpeed = 5f;          // max speed when using vacuum
    public float acceleration = 25f;        // how quickly we reach max speed

    [Header("JUMP")]
    public float jumpHeight = 5f;           // height of jump
    float groundDistanceToJump = 0.25f;     // how far we can be from ground to be able to jump

    [Header("SENSITIVITY")]
    public float lookSensitivity = 50f;     // how much camera rotates

    // tracking rotation of player
    float yaw = 0f;
    float pitch = 0f;

    // state of player
    public bool Running { get; private set; } = false;

    void Start()
    {
        // get our dependencies
        stamina = GetComponent<PlayerStamina>();
        inventory = GetComponent<PlayerInventory>();
        animator = GetComponent<PlayerAnimator>();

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
        Run();
    }

    void Look()
    {
        // no mouse movement when inventory is open
        if (inventory.IsOpen) return;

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
        Vector3 targetVelocity;

        // speed when running
        if (Running)
        {
            targetVelocity = new(
                moveDirection.x * runSpeed,
                body.linearVelocity.y,
                moveDirection.z * runSpeed
            );
        }

        // speed when using vacuum
        else if (vacuum.InUse())
        {
            targetVelocity = new(
                moveDirection.x * vacuumSpeed,
                body.linearVelocity.y,
                moveDirection.z * vacuumSpeed
            );
        }

        // speed when walking
        else
        {
            targetVelocity = new(
                moveDirection.x * speed,
                body.linearVelocity.y,
                moveDirection.z * speed
            );
        }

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

    public bool IsGrounded()
    {
        return Physics.Raycast(feet.position, Vector3.down, groundDistanceToJump, groundLayer);
    }

    void Run()
    {
        // detect run input and start running when possible
        if (input.RunInput && stamina.CanRun() && !vacuum.InUse())
        {
            Running = true;
        }

        // automatically stop running when stamina runs out or we aim vacuum
        else
        {
            Running = false;
        }
    }

    public Vector3 GetPosition() { return transform.position; }


    void EditSensitivity(float scrollAmount)
    {
        if (!inventory.IsOpen)
        {
            lookSensitivity += scrollAmount;
        }
    }

    void OnEnable()
    {
        input.Scrolled += EditSensitivity;
    }
}
